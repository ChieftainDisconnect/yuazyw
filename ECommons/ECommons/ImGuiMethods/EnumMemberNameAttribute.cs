// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
﻿using System;

namespace ECommons.ImGuiMethods;

[AttributeUsage(AttributeTargets.All)]
public class EnumMemberNameAttribute(string name) : Attribute
{
    public string Name = name;
}
