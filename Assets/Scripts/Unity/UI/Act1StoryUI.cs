using ElonLifeSim.Core.Services;
using ElonLifeSim.Unity.Bootstrap;
using UnityEngine;
using UnityEngine.UI;

namespace ElonLifeSim.Unity.UI
{
    /// <summary>
    /// Drives the current story beat from the centered Story sheet.
    /// Act 1 uses Act1Progression; later acts use CampaignProgression.
    /// </summary>
    public sealed class Act1StoryUI : MonoBehaviour
    {
        [SerializeField] private Button continueButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private Text statusLabel;
        [SerializeField] private Text topBarStatus;

        private GameSession _session;
        private bool _playing;

        public void Bind(GameSession session, Button continueBtn, Text sheetStatus,
            Text topStatus = null, Button close = null)
        {
            _session = session;
            continueButton = continueBtn;
            statusLabel = sheetStatus;
            topBarStatus = topStatus;
            closeButton = close;
            Wire();
            RefreshStatus();
        }

        private void Start()
        {
            if (_session == null)
                _session = GameBootstrap.RequireSession();
            Wire();
            RefreshStatus();
        }

        private void Wire()
        {
            if (continueButton != null)
            {
                continueButton.onClick.RemoveAllListeners();
                continueButton.onClick.AddListener(PlayCurrentBeat);
            }
            if (closeButton != null)
            {
                closeButton.onClick.RemoveAllListeners();
                closeButton.onClick.AddListener(ReturnToMenu);
            }
        }

        private static void ReturnToMenu()
        {
            var hud = HudPanelController.Find();
            if (hud != null)
                hud.Close();
        }

        public void PlayCurrentBeat()
        {
            if (_playing) return;
            if (_session == null)
                _session = GameBootstrap.RequireSession();
            if (_session == null) return;

            if (StoryFinished())
            {
                RefreshStatus();
                return;
            }

            var dialogue = _session.GetCurrentStoryDialogue();
            if (dialogue == null)
            {
                _session.AdvanceCurrentStoryBeat();
                RefreshStatus();
                return;
            }

            var dialogueUi = FindFirstObjectByType<DialogueUI>();
            if (dialogueUi == null)
            {
                _session.AdvanceCurrentStoryBeat();
                RefreshStatus();
                return;
            }

            HudPanelController.Find()?.PrepareForDialogueOrStory();
            _playing = true;
            dialogueUi.Play(dialogue, onComplete: () =>
            {
                _playing = false;
                _session.AdvanceCurrentStoryBeat();
                RefreshStatus();

                if (StoryFinished() || (_session.Act1.IsComplete && _session.Campaign.CurrentActBeatsComplete))
                    FindFirstObjectByType<InboxUI>()?.Show();
            });
        }

        public void RefreshStatus()
        {
            if (_session == null)
                _session = GameBootstrap.RequireSession();
            if (_session == null) return;

            string sheet;
            string bar;
            if (!_session.Act1.IsComplete)
            {
                var beat = "Act 1  ·  " + _session.Act1.GetBeatLocationLabel();
                sheet = beat;
                bar = beat;
            }
            else if (_session.Campaign.CurrentAct != null && !_session.Campaign.CurrentActBeatsComplete)
            {
                var act = _session.Campaign.CurrentAct;
                var label = _session.Campaign.CurrentBeat != null
                    ? _session.Campaign.CurrentBeat.Label
                    : act.Title;
                sheet = "Act " + act.Number + "  ·  " + label;
                bar = sheet;
            }
            else if (_session.Campaign.CurrentAct != null)
            {
                sheet = "Act " + _session.Campaign.CurrentAct.Number + " complete  ·  " +
                        (_session.Campaign.CurrentAct.HandOffTitle ?? "Continue");
                bar = "Act " + _session.Campaign.CurrentAct.Number + " complete";
            }
            else
            {
                sheet = "Act 1 complete  ·  Canada unlocked";
                bar = "Act 1 complete";
            }

            if (statusLabel != null)
                statusLabel.text = sheet;
            if (topBarStatus != null)
                topBarStatus.text = bar;

            if (continueButton != null)
                continueButton.gameObject.SetActive(!StoryFinished());
        }

        public void TryAutoStart()
        {
            if (_session == null)
                _session = GameBootstrap.RequireSession();
            if (_session == null) return;
            if (!_session.Act1.IsComplete &&
                _session.Act1.CurrentBeat == Act1Progression.Beat.HomeChoice)
            {
                PlayCurrentBeat();
                return;
            }

            if (_session.Act1.IsComplete &&
                _session.Campaign.CurrentBeat != null &&
                _session.Campaign.BeatIndex == 0)
            {
                PlayCurrentBeat();
            }
        }

        private bool StoryFinished()
        {
            if (!_session.Act1.IsComplete)
                return false;
            if (_session.Campaign.CurrentAct == null)
                return true;
            return _session.Campaign.CurrentActBeatsComplete;
        }
    }
}
