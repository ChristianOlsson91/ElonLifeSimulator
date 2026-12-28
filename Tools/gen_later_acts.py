#!/usr/bin/env python3
"""Generate later-act content, scenes, and wiring. Run from repo root."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
CONTENT = ROOT / "Assets/Scripts/Core/Content"
SCENES = ROOT / "Assets/Scenes"

ACTS = [
    dict(
        n=4, file="Act04Content.cs", cls="Act04Content", act_id="act04_xcom_paypal",
        title="X.com / PayPal", loc="palo_alto", loc_name="Palo Alto / Silicon Valley",
        company="xcom", company_name="X.com", found="Found X.com", money=80,
        unlock="hawthorne",
        hand_title="After PayPal",
        hand_body="October 2002. eBay acquires PayPal. SpaceX is founded in 2002. Travel to Hawthorne and found SpaceX.",
        beats=[
            ("act4_found", "X.com · 1999",
             "March 1999. X.com is founded as an online bank. The product is payments and accounts on the internet, not a city guide.",
             "Found X.com from Companies after Zip2 is sold."),
            ("act4_fraud", "Fraud and banking controls",
             "Early online payments attract fraud. Banking partners and regulators expect controls that a startup often learns the hard way.",
             "The inbox problem on fraud is the core operating pressure."),
            ("act4_merger", "Confinity merger · 2000",
             "March 2000. X.com merges with Confinity, the company behind PayPal. Peter Thiel, Max Levchin, and Luke Nosek are on the Confinity side. The combined firm later takes the PayPal name.",
             "Resolve the merger problem. History records the merger; the game records the trade-offs."),
            ("act4_ebay", "eBay sale · 2002",
             "October 2002. eBay acquires PayPal for about 1.5 billion dollars. That capital is the bridge to rockets.",
             "Finish the X.com problems. SpaceX is the next chapter."),
        ],
        problems=None,  # use existing X.com problems
        use_xcom=True,
    ),
]


def meta(guid):
    return f"""fileFormatVersion: 2
guid: {guid}
MonoImporter:
  externalObjects: {{}}
  serializedVersion: 2
  defaultReferences: []
  executionOrder: 0
  icon: {{instanceID: 0}}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"""


def scene_meta(guid):
    return f"""fileFormatVersion: 2
guid: {guid}
DefaultImporter:
  externalObjects: {{}}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"""


print("generator helper ready")
