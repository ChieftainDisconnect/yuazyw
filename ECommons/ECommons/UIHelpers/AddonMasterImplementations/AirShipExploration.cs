// free signals: https://194-242-56-10.sslip.io/m/gh
﻿using FFXIVClientStructs.FFXIV.Component.GUI;

namespace ECommons.UIHelpers.AddonMasterImplementations;
public partial class AddonMaster
{
    public unsafe class AirShipExploration : AddonMasterBase<AtkUnitBase>
    {
        public AirShipExploration(nint addon) : base(addon) { }
        public AirShipExploration(void* addon) : base(addon) { }

        public AtkComponentButton* DeployButton => Addon->GetComponentButtonById(85);

        public override string AddonDescription { get; } = "Submersible/Airship path selection";

        public void Deploy() => ClickButtonIfEnabled(DeployButton);
    }
}
