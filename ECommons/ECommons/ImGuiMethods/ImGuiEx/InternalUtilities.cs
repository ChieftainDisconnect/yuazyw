// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿using ECommons.Schedulers;
using System;

namespace ECommons.ImGuiMethods;
public static unsafe partial class ImGuiEx
{
    private static void Execute(Action a, bool isDelayed)
    {
        if(isDelayed)
        {
            new TickScheduler(a);
        }
        else
        {
            a();
        }
    }
}
