// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using FFXIVClientStructs.FFXIV.Component.GUI;

namespace ECommons.UIHelpers.AddonMasterImplementations;
public partial class AddonMaster
{
    public unsafe class AirShipExplorationResult : AddonMasterBase<AtkUnitBase>
    {
        public AirShipExplorationResult(nint addon) : base(addon) { }

        public AirShipExplorationResult(void* addon) : base(addon) { }

        public AtkComponentButton* RedeployButton => Addon->GetComponentButtonById(47);
        public AtkComponentButton* FinalizeReportButton => Addon->GetComponentButtonById(48);

        public override string AddonDescription { get; } = "Submersible/Airship exploration result window";

        public void Redeploy() => ClickButtonIfEnabled(RedeployButton);
        public void FinalizeReport() => ClickButtonIfEnabled(FinalizeReportButton);
    }
}
