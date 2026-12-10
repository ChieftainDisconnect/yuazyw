// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using FFXIVClientStructs.FFXIV.Client.UI;

namespace ECommons.UIHelpers.AddonMasterImplementations;
public partial class AddonMaster
{
    public unsafe class GcArmyExpeditionResult : AddonMasterBase<AddonGcArmyExpeditionResult>
    {
        public GcArmyExpeditionResult(nint addon) : base(addon) { }
        public GcArmyExpeditionResult(void* addon) : base(addon) { }

        public override string AddonDescription { get; } = "Squadron mission result";

        public void Complete() => ClickButtonIfEnabled(Addon->CompleteButton);
    }
}
