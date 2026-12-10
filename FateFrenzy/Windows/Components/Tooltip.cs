// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using Dalamud.Bindings.ImGui;

namespace FateFrenzy.Windows.Components;

internal static class Tooltip
{
    public static void For(string text)
    {
        if (!ImGui.IsItemHovered()) return;
        ImGui.BeginTooltip();
        ImGui.PushTextWrapPos(360f);
        ImGui.TextUnformatted(text);
        ImGui.PopTextWrapPos();
        ImGui.EndTooltip();
    }
}
