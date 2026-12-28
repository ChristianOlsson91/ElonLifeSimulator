using System;
using System.Collections.Generic;
using ElonLifeSim.Core.Content;
using ElonLifeSim.Core.Models;

namespace ElonLifeSim.Core.Services
{
    /// <summary>
    /// Facade over Inbox + Travel + Dialogue + Companies + Act1 for a play session.
    /// Pure C# — GameBootstrap (Unity) creates one instance and wires UI to it.
    ///
    /// Progression: Act1 beats → unlock Canada → later acts (when present on the branch)
    /// → company founding and inbox problems.
    /// </summary>
    public sealed class GameSession
    {
        public InboxService Inbox { get; }
        public TravelService Travel { get; }
        public DialogueRunner Dialogue { get; }
        public CompanyManager Companies { get; }
        public Act1Progression Act1 { get; }
        public CampaignProgression Campaign { get; }

        public string ActiveTicketId { get; private set; }
        public bool HasStarted { get; private set; }
        public bool Zip2TicketsDelivered { get; private set; }
        public bool XComTicketsDelivered { get; private set; }
        public string LastResolutionNarration { get; private set; }

        public event Action SessionStarted;
        public event Action<InboxTicket> TicketAccepted;
        public event Action TravelCompleted;
        public event Action Act1Completed;
        public event Action<string> CompanyFounded;
        public event Action<string, ProblemChoice> ProblemResolved;

        public GameSession()
            : this(new InboxService(), new TravelService(), new DialogueRunner(),
                new CompanyManager(), new Act1Progression(), new CampaignProgression())
        {
        }

        public GameSession(
            InboxService inbox,
            TravelService travel,
            DialogueRunner dialogue,
            CompanyManager companies,
            Act1Progression act1,
            CampaignProgression campaign = null)
        {
            Inbox = inbox ?? throw new ArgumentNullException(nameof(inbox));
            Travel = travel ?? throw new ArgumentNullException(nameof(travel));
            Dialogue = dialogue ?? throw new ArgumentNullException(nameof(dialogue));
            Companies = companies ?? throw new ArgumentNullException(nameof(companies));
            Act1 = act1 ?? throw new ArgumentNullException(nameof(act1));
            Campaign = campaign ?? new CampaignProgression();
            Dialogue.ChoiceMade += OnDialogueChoice;
        }

        private void OnDialogueChoice(DialogueChoice choice)
        {
            Act1.ApplyChoice(choice);
        }

        /// <summary>
        /// Starts Act 1: locations, companies (not founded), Pretoria unlocked, Act1 at the first beat.
        /// </summary>
        public void StartNewGame()
        {
            Inbox.Clear();
            Companies.Clear();
            Act1.Reset();
            Campaign.Reset();
            ActiveTicketId = null;
            Zip2TicketsDelivered = false;
            XComTicketsDelivered = false;
            LastResolutionNarration = null;

            Travel.RegisterLocations(PrototypeContent.CreateLocations());
            Travel.SetStartingLocation(PrototypeContent.LocationPretoria);

            Companies.RegisterMany(CompanyContent.CreateStartingCompanies());
            Act1.Begin();

            HasStarted = true;
            SessionStarted?.Invoke();
        }

        public DialogueDefinition GetAct1Dialogue()
        {
            return Act1.GetCurrentDialogue();
        }

        public bool AdvanceAct1Beat()
        {
            if (Act1.IsComplete)
                return false;

            var finished = Act1.CurrentBeat;
            var ok = Act1.Advance();
            if (ok)
                DeliverAct1Inbox(finished);
            if (Act1.IsComplete)
                OnAct1Complete();
            return ok;
        }

        private void DeliverAct1Inbox(Act1Progression.Beat finishedBeat)
        {
            foreach (var ticket in Act1Content.CreateInboxForCompletedBeat(finishedBeat))
                Inbox.ReceiveTicket(ticket);
        }

        private void OnAct1Complete()
        {
            Travel.Unlock(PrototypeContent.LocationToronto);
            ArchiveAct1Clippings();
            Inbox.ReceiveTicket(new InboxTicket(
                id: "act1_travel_canada",
                companyId: "personal",
                companyDisplayName: "Personal Journey",
                locationId: PrototypeContent.LocationToronto,
                locationDisplayName: "Toronto, Canada",
                title: "North to Canada",
                description:
                    "A letter, not a company memo. The passport worked. Canada is unlocked. " +
                    "Travel to Toronto. Zip2 waits until you found it from Companies.",
                difficulty: 1,
                rewardDescription: "Arrive in Canada · Found Zip2 available"));
            Act1Completed?.Invoke();
            if (Campaign.HasAct(2))
                BeginCampaignAct(2);
        }

        public void BeginCampaignAct(int actNumber)
        {
            var act = Campaign.Find(actNumber);
            if (act == null)
                return;
            Campaign.BeginAct(actNumber);
            if (!string.IsNullOrEmpty(act.LocationId))
                Travel.Unlock(act.LocationId);
            foreach (var problem in act.Problems)
                Inbox.ReceiveTicket(problem.ToTicket());
        }

        public DialogueDefinition GetCurrentStoryDialogue()
        {
            if (!Act1.IsComplete)
                return GetAct1Dialogue();
            return Campaign.CurrentBeat?.Dialogue;
        }

        public bool AdvanceCurrentStoryBeat()
        {
            if (!Act1.IsComplete)
                return AdvanceAct1Beat();

            var act = Campaign.CurrentAct;
            if (act == null || Campaign.CurrentActBeatsComplete)
                return false;

            var ok = Campaign.AdvanceBeat();
            if (ok && Campaign.CurrentActBeatsComplete)
                OnCampaignActComplete(act);
            return ok;
        }

        private void OnCampaignActComplete(CampaignAct act)
        {
            if (!string.IsNullOrEmpty(act.UnlockLocationOnComplete))
                Travel.Unlock(act.UnlockLocationOnComplete);

            int next = act.Number + 1;
            if (Campaign.HasAct(next))
                BeginCampaignAct(next);

            if (!string.IsNullOrEmpty(act.HandOffTitle))
            {
                string loc = act.UnlockLocationOnComplete ?? act.LocationId;
                string locName = loc;
                if (Travel.TryGetLocation(loc, out var location))
                    locName = location.DisplayName;
                Inbox.ReceiveTicket(new InboxTicket(
                    id: act.Id + "_handoff",
                    companyId: "personal",
                    companyDisplayName: "Personal Journey",
                    locationId: loc,
                    locationDisplayName: locName,
                    title: act.HandOffTitle,
                    description: act.HandOffBody ?? act.HandOffTitle,
                    difficulty: 1,
                    rewardDescription: "Next chapter"));
            }
        }

        public bool CanFoundCompany(string companyId)
        {
            if (string.IsNullOrEmpty(companyId))
                return false;
            if (companyId == CompanyContent.Zip2)
                return CanFoundZip2();
            if (companyId == CompanyContent.XCom)
                return CanFoundXCom();
            if (!Companies.TryGet(companyId, out var c))
                return false;
            if (c.Status != CompanyStatus.NotFounded)
                return false;
            foreach (var act in Campaign.Acts)
            {
                if (act.CompanyId == companyId && !string.IsNullOrEmpty(act.FoundActionLabel))
                    return Campaign.IsActComplete(act.Number - 1) || Act1.IsComplete && act.Number == 2;
            }
            return false;
        }

        public bool FoundCompany(string companyId)
        {
            if (companyId == CompanyContent.Zip2)
                return FoundZip2();
            if (companyId == CompanyContent.XCom)
                return FoundXCom();
            if (!CanFoundCompany(companyId))
                return false;

            int money = 40;
            foreach (var act in Campaign.Acts)
            {
                if (act.CompanyId == companyId)
                    money = act.FoundStartingMoney > 0 ? act.FoundStartingMoney : 40;
            }

            if (!Companies.Found(companyId, money))
                return false;
            CompanyFounded?.Invoke(companyId);
            return true;
        }

        private void ArchiveAct1Clippings()
        {
            var ids = new List<string>();
            foreach (var t in Inbox.ListTickets())
            {
                if (t.Id == "act1_travel_canada")
                    continue;
                if (TryGetProblem(t.Id, out _))
                    continue;
                ids.Add(t.Id);
            }

            foreach (var id in ids)
            {
                if (!Inbox.TryGet(id, out var ticket))
                    continue;
                if (ticket.Status == TicketStatus.Pending)
                    Inbox.AcceptTicket(id);
                if (Inbox.TryGet(id, out ticket) &&
                    (ticket.Status == TicketStatus.Accepted || ticket.Status == TicketStatus.InProgress))
                    Inbox.CompleteTicket(id);
            }
        }

        public bool FoundZip2()
        {
            if (!CanFoundZip2())
                return false;
            if (!Companies.Found(CompanyContent.Zip2, startingMoney: 25))
                return false;

            Travel.Unlock(PrototypeContent.LocationPaloAlto);
            DeliverZip2Tickets();
            CompanyFounded?.Invoke(CompanyContent.Zip2);
            return true;
        }

        public bool FoundXCom()
        {
            if (!Companies.TryGet(CompanyContent.Zip2, out var zip2))
                return false;
            if (zip2.Status != CompanyStatus.Sold && zip2.Status != CompanyStatus.Merged)
                return false;

            if (!Companies.Found(CompanyContent.XCom, startingMoney: 80))
                return false;

            Travel.Unlock(PrototypeContent.LocationPaloAlto);
            DeliverXComTickets();
            CompanyFounded?.Invoke(CompanyContent.XCom);
            return true;
        }

        public int DeliverZip2Tickets()
        {
            if (Zip2TicketsDelivered)
                return 0;
            if (!Companies.TryGet(CompanyContent.Zip2, out var z) || z.Status == CompanyStatus.NotFounded)
                return 0;

            int n = 0;
            foreach (var problem in CompanyProblemsContent.CreateZip2Problems())
            {
                if (Inbox.ReceiveTicket(problem.ToTicket()))
                    n++;
            }
            Zip2TicketsDelivered = true;
            return n;
        }

        public int DeliverXComTickets()
        {
            if (XComTicketsDelivered)
                return 0;
            if (!Companies.TryGet(CompanyContent.XCom, out var x) || x.Status == CompanyStatus.NotFounded)
                return 0;

            int n = 0;
            foreach (var problem in CompanyProblemsContent.CreateXComProblems())
            {
                if (Inbox.ReceiveTicket(problem.ToTicket()))
                    n++;
            }
            XComTicketsDelivered = true;
            return n;
        }

        public bool TryGetProblem(string problemId, out ProblemDefinition problem)
        {
            return CampaignContent.TryGetProblem(problemId, out problem);
        }

        public bool AcceptTicket(string ticketId)
        {
            if (!Inbox.AcceptTicket(ticketId))
                return false;

            ActiveTicketId = ticketId;
            if (Inbox.TryGet(ticketId, out var ticket))
                TicketAccepted?.Invoke(ticket);
            return true;
        }

        public bool TravelToActiveTicketLocation()
        {
            if (string.IsNullOrEmpty(ActiveTicketId))
                return false;
            if (!Inbox.TryGet(ActiveTicketId, out var ticket))
                return false;

            if (!Travel.IsUnlocked(ticket.LocationId))
                Travel.Unlock(ticket.LocationId);

            if (!Travel.TravelForTicket(ticket))
                return false;

            CompleteGuidanceTicketIfNeeded(ActiveTicketId, ticket.LocationId);

            TravelCompleted?.Invoke();
            return true;
        }

        public bool TravelTo(string locationId)
        {
            if (!Travel.TravelTo(locationId))
                return false;

            CompleteGuidanceTicketsAtLocation(locationId);

            TravelCompleted?.Invoke();
            return true;
        }

        private void CompleteGuidanceTicketIfNeeded(string ticketId, string arrivedLocationId)
        {
            if (string.IsNullOrEmpty(ticketId))
                return;
            if (!Inbox.TryGet(ticketId, out var ticket))
                return;
            if (ticket.LocationId != arrivedLocationId)
                return;
            if (TryGetProblem(ticketId, out _))
                return;
            if (ticket.Status == TicketStatus.Completed || ticket.Status == TicketStatus.Failed)
                return;

            if (ticket.Status == TicketStatus.Pending)
                Inbox.AcceptTicket(ticketId);

            Inbox.CompleteTicket(ticketId);
            if (ActiveTicketId == ticketId)
                ActiveTicketId = null;
        }

        private void CompleteGuidanceTicketsAtLocation(string locationId)
        {
            foreach (var t in Inbox.ListTickets())
            {
                if (t.LocationId != locationId)
                    continue;
                if (TryGetProblem(t.Id, out _))
                    continue;
                if (t.Status == TicketStatus.Completed || t.Status == TicketStatus.Failed)
                    continue;
                CompleteGuidanceTicketIfNeeded(t.Id, locationId);
            }
        }

        public bool ResolveProblem(string ticketId, int choiceIndex)
        {
            if (string.IsNullOrEmpty(ticketId))
                return false;
            if (!CampaignContent.TryGetProblem(ticketId, out var problem))
                return false;
            if (choiceIndex < 0 || choiceIndex >= problem.Choices.Count)
                return false;

            if (!Inbox.TryGet(ticketId, out var ticket))
                return false;
            if (ticket.Status == TicketStatus.Pending)
            {
                if (!Inbox.AcceptTicket(ticketId))
                    return false;
            }
            else if (ticket.Status != TicketStatus.Accepted && ticket.Status != TicketStatus.InProgress)
            {
                return false;
            }

            var choice = problem.Choices[choiceIndex];
            if (!Companies.ApplyChoice(problem.CompanyId, choice))
                return false;

            LastResolutionNarration = choice.OutcomeNarration;
            Inbox.CompleteTicket(ticketId);
            if (ActiveTicketId == ticketId)
                ActiveTicketId = null;

            if (problem.CompanyId == CompanyContent.Zip2 &&
                Companies.TryGet(CompanyContent.Zip2, out var zip2) &&
                zip2.Status == CompanyStatus.Sold)
            {
                Inbox.ReceiveTicket(new InboxTicket(
                    id: "found_xcom_hint",
                    companyId: "personal",
                    companyDisplayName: "Personal Journey",
                    locationId: PrototypeContent.LocationPaloAlto,
                    locationDisplayName: "Palo Alto / Silicon Valley",
                    title: "What next after Zip2?",
                    description:
                        "Zip2 is sold. Capital and lessons are yours. From the Companies panel you can " +
                        "found X.com and step into online banking and payments.",
                    difficulty: 2,
                    rewardDescription: "Unlock founding X.com"));
            }

            ProblemResolved?.Invoke(ticketId, choice);
            return true;
        }

        public bool CompleteActiveTicket()
        {
            if (string.IsNullOrEmpty(ActiveTicketId))
                return false;
            var ok = Inbox.CompleteTicket(ActiveTicketId);
            if (ok)
                ActiveTicketId = null;
            return ok;
        }

        public bool CanFoundZip2()
        {
            if (Campaign.HasAct(2) && !Campaign.IsActComplete(2))
                return false;
            if (!Act1.IsComplete && !Act1.Zip2FoundingUnlocked)
                return false;
            if (!Companies.TryGet(CompanyContent.Zip2, out var z))
                return false;
            return z.Status == CompanyStatus.NotFounded;
        }

        public bool CanFoundXCom()
        {
            if (!Companies.TryGet(CompanyContent.Zip2, out var zip2))
                return false;
            if (zip2.Status != CompanyStatus.Sold && zip2.Status != CompanyStatus.Merged)
                return false;
            if (!Companies.TryGet(CompanyContent.XCom, out var x))
                return false;
            return x.Status == CompanyStatus.NotFounded;
        }

        public IReadOnlyList<ProblemDefinition> ListKnownProblems()
        {
            return CampaignContent.CreateAllProblems();
        }

        public SessionSave CaptureSave()
        {
            var save = new SessionSave
            {
                Act1Beat = (int)Act1.CurrentBeat,
                Act1Complete = Act1.IsComplete,
                Focus = Act1.Focus,
                ThickSkin = Act1.ThickSkin,
                ExitPlan = Act1.ExitPlan,
                Act1Money = Act1.Money,
                Tags = string.Join(",", Act1.Tags),
                CurrentLocationId = Travel.CurrentLocationId ?? string.Empty,
                ActiveTicketId = ActiveTicketId ?? string.Empty,
                Zip2TicketsDelivered = Zip2TicketsDelivered,
                XComTicketsDelivered = XComTicketsDelivered,
                HighestCompletedAct = Campaign.HighestCompleted > 0
                    ? Campaign.HighestCompleted
                    : (Act1.IsComplete ? 1 : 0),
                CurrentCampaignAct = Campaign.CurrentActNumber,
                CampaignBeatIndex = Campaign.BeatIndex,
                CompletedCampaignActs = string.Join(",", Campaign.CompletedActs)
            };

            var unlocked = new List<string>();
            foreach (var loc in Travel.GetUnlockedLocations())
                unlocked.Add(loc.Id);
            save.UnlockedLocations = string.Join(",", unlocked);

            foreach (var ticket in Inbox.ListTickets())
                save.TicketLines.Add(SessionSave.EncodeTicket(ticket));
            foreach (var company in Companies.ListCompanies())
                save.CompanyLines.Add(SessionSave.EncodeCompany(company));
            return save;
        }

        public bool ApplySave(SessionSave save)
        {
            if (save == null)
                return false;

            Inbox.Clear();
            Companies.Clear();
            Act1.Reset();
            Campaign.Reset();
            ActiveTicketId = null;
            LastResolutionNarration = null;

            Travel.RegisterLocations(PrototypeContent.CreateLocations());
            Companies.RegisterMany(CompanyContent.CreateStartingCompanies());

            var tags = string.IsNullOrEmpty(save.Tags)
                ? Array.Empty<string>()
                : save.Tags.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            Act1.Restore(
                (Act1Progression.Beat)save.Act1Beat,
                save.Act1Complete,
                save.Act1Complete,
                save.Focus,
                save.ThickSkin,
                save.ExitPlan,
                save.Act1Money,
                tags);

            var unlocked = string.IsNullOrEmpty(save.UnlockedLocations)
                ? Array.Empty<string>()
                : save.UnlockedLocations.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            Travel.Restore(
                string.IsNullOrEmpty(save.CurrentLocationId)
                    ? PrototypeContent.LocationPretoria
                    : save.CurrentLocationId,
                unlocked);

            foreach (var line in save.CompanyLines)
            {
                if (SessionSave.TryDecodeCompany(line, out var company))
                    Companies.Restore(company);
            }

            foreach (var line in save.TicketLines)
            {
                if (SessionSave.TryDecodeTicket(line, out var ticket))
                    Inbox.RestoreTicket(ticket);
            }

            ActiveTicketId = string.IsNullOrEmpty(save.ActiveTicketId) ? null : save.ActiveTicketId;
            Zip2TicketsDelivered = save.Zip2TicketsDelivered;
            XComTicketsDelivered = save.XComTicketsDelivered;
            var completed = new List<int>();
            if (!string.IsNullOrEmpty(save.CompletedCampaignActs))
            {
                foreach (var part in save.CompletedCampaignActs.Split(','))
                {
                    int n;
                    if (int.TryParse(part, out n))
                        completed.Add(n);
                }
            }
            Campaign.Restore(save.CurrentCampaignAct, save.CampaignBeatIndex, completed);
            HasStarted = true;
            SessionStarted?.Invoke();
            return true;
        }
    }
}
