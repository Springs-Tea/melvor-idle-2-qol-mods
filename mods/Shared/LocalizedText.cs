global using UiText = MelvorMods.Shared.LocalizedText;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using Godot;

namespace MelvorMods.Shared;

/// <summary>Mod-owned text. Each translated mod embeds its own catalog and the shared window strings.</summary>
internal static class LocalizedText
{
    static readonly Dictionary<string, string>? Messages = LoadTurkish();
    internal static bool Turkish => Messages != null;
    internal static CultureInfo Culture => Turkish ? CultureInfo.GetCultureInfo("tr-TR") : CultureInfo.CurrentCulture;

    internal static string Get(string english) =>
        Messages != null && Messages.TryGetValue(english, out string? text) ? text : english;

    internal static string Format(FormattableString message) =>
        string.Format(Culture, Get(message.Format), message.GetArguments());

    static Dictionary<string, string>? LoadTurkish()
    {
        if (!OS.GetCmdlineUserArgs().Contains("--qol-language=tr", StringComparer.OrdinalIgnoreCase)) return null;
        var assembly = typeof(LocalizedText).Assembly;
        using var local = assembly.GetManifestResourceStream("QoL.Turkish.json");
        if (local == null) return null;
        try
        {
            using var shared = assembly.GetManifestResourceStream("QoL.Shared.Turkish.json");
            var result = shared == null ? new Dictionary<string, string>() :
                JsonSerializer.Deserialize<Dictionary<string, string>>(shared) ?? new();
            foreach (var entry in JsonSerializer.Deserialize<Dictionary<string, string>>(local) ?? new())
                result[entry.Key] = entry.Value;
            return result;
        }
        catch (JsonException error)
        {
            GD.PushWarning($"Could not read the Turkish text for {assembly.GetName().Name}: {error.Message}");
            return null;
        }
    }
}
