// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿using ECommons.LanguageHelpers;
using System;

namespace ECommons.Commands;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public class SubCmdAttribute : Attribute
{
    public string SubCommand { get; }
    public string HelpMessage { get; }

    public SubCmdAttribute(string subCommand, string helpMessage = "")
    {
        SubCommand = subCommand;
        HelpMessage = helpMessage.Loc();
    }
}