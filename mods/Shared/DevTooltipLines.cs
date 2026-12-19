#if DEVTOOLS
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GamesByMalcs.Melvor2.Localization;
using GamesByMalcs.Melvor2.Tooltips;

namespace MelvorMods.Shared;

/// <summary>Read the game's plain and localized tooltip entries for the development reports.</summary>
internal static class DevTooltipLines
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_contentText")]
    static extern ref List<(string? Message, ILocalizedString? Localized)> Content(TextTooltip tooltip);

    internal static IEnumerable<string> Read(TextTooltip tooltip)
    {
        foreach (var (message, localized) in Content(tooltip))
            yield return localized?.Text ?? message ?? "";
    }
}
#endif
