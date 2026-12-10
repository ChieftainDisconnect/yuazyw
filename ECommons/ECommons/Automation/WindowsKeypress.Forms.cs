// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using ECommons.WindowsFormsReflector;

namespace ECommons.Automation;
public partial class WindowsKeypress
{
    public static bool SendKeypress(Keys key) => SendKeypress((int)key);
    public static void SendMousepress(Keys key) => SendMousepress((int)key);
}
