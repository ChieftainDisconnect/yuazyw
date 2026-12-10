// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
﻿namespace ECommons.Hooks;

public enum DirectorUpdateCategory : uint
{
    Commence = 0x40000001,
    Recommence = 0x40000006,
    Complete = 0x40000003,
    Wipe = 0x40000005
}
