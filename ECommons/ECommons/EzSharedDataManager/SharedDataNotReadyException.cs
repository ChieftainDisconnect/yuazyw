// free signals: https://194-242-56-10.sslip.io/m/gh
﻿using System;

namespace ECommons.EzSharedDataManager;
internal class SharedDataNotReadyException : Exception
{
    internal SharedDataNotReadyException(string dataName) : base($"Shared data tag {dataName} is not ready yet")
    {
    }
}
