// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using FFXIVClientStructs.FFXIV.Component.GUI;

namespace ECommons.UIHelpers.AddonMasterImplementations;
public partial class AddonMaster
{
    public unsafe class ShopExchangeItemDialog : AddonMasterBase<AtkUnitBase>
    {
        public ShopExchangeItemDialog(nint addon) : base(addon) { }
        public ShopExchangeItemDialog(void* addon) : base(addon) { }

        public AtkComponentButton* ExchangeButton => Addon->GetComponentButtonById(18);
        public AtkComponentButton* CancelButton => Addon->GetComponentButtonById(19);

        public override string AddonDescription { get; } = "Non-Gilshop Item Exchange Confirmation Dialog";

        public void Exchange() => ClickButtonIfEnabled(ExchangeButton);
        public void Cancel() => ClickButtonIfEnabled(CancelButton);
    }
}
