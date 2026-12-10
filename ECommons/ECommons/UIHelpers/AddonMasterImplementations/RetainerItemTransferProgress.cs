// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿using FFXIVClientStructs.FFXIV.Client.UI;

namespace ECommons.UIHelpers.AddonMasterImplementations;
public partial class AddonMaster
{
    public unsafe class RetainerItemTransferProgress : AddonMasterBase<AddonRetainerItemTransferProgress>
    {
        public RetainerItemTransferProgress(nint addon) : base(addon)
        {
        }

        public RetainerItemTransferProgress(void* addon) : base(addon)
        {
        }

        public override string AddonDescription { get; } = "Entrust duplicates progress window";

        public void Close() => ClickButtonIfEnabled(Addon->CloseWindowButton);
    }
}
