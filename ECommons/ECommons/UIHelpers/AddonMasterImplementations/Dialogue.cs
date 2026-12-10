// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using FFXIVClientStructs.FFXIV.Component.GUI;

namespace ECommons.UIHelpers.AddonMasterImplementations;
public partial class AddonMaster
{
    /// <summary>
    /// Title screen error code addon
    /// </summary>
    public unsafe class Dialogue : AddonMasterBase<AtkUnitBase>
    {
        public Dialogue(nint addon) : base(addon) { }
        public Dialogue(void* addon) : base(addon) { }

        public AtkComponentButton* OkButton => Addon->GetComponentButtonById(4);

        public override string AddonDescription { get; } = "Title screen error code window";

        public void Ok() => ClickButtonIfEnabled(OkButton);
    }
}
