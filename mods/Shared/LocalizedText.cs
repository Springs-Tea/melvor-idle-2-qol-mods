global using UiText = MelvorMods.Shared.LocalizedText;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using Godot;

namespace MelvorMods.Shared;

/// <summary>Each translated mod carries its own text and a copy of the shared window text in its DLL.</summary>
internal static class LocalizedText
{
    sealed record Catalog(CultureInfo Culture, Dictionary<string, string> Messages);

    static readonly Catalog? Selected = Load();
    internal static bool IsLocalized => Selected != null;
    internal static CultureInfo Culture => Selected?.Culture ?? CultureInfo.CurrentCulture;

    internal static string Get(string english) =>
        Selected != null && Selected.Messages.TryGetValue(english, out string? text) ? text : english;

    internal static string Format(FormattableString message) =>
        string.Format(Culture, Get(message.Format), message.GetArguments());

    static Catalog? Load()
    {
        const string option = "--qol-language=";
        var arg = OS.GetCmdlineUserArgs().LastOrDefault(s => s.StartsWith(option, StringComparison.OrdinalIgnoreCase));
        var (resource, culture) = arg?[option.Length..].ToLowerInvariant() switch
        {
            "tr" => ("Turkish", "tr-TR"),
            "es" => ("Spanish", "es-ES"),
            _ => ("", ""),
        };
        if (resource.Length == 0) return null;
        var assembly = typeof(LocalizedText).Assembly;
        using var local = assembly.GetManifestResourceStream($"QoL.{resource}.json");
        if (local == null) return null;
        try
        {
            using var shared = assembly.GetManifestResourceStream($"QoL.Shared.{resource}.json");
            var messages = shared == null ? new Dictionary<string, string>() :
                JsonSerializer.Deserialize<Dictionary<string, string>>(shared) ?? new();
            foreach (var entry in JsonSerializer.Deserialize<Dictionary<string, string>>(local) ?? new())
                messages[entry.Key] = entry.Value;
            return new Catalog(CultureInfo.GetCultureInfo(culture), messages);
        }
        catch (Exception error) when (error is JsonException or CultureNotFoundException)
        {
            GD.PushWarning($"Could not read the {resource} text for {assembly.GetName().Name}: {error.Message}");
            return null;
        }
    }
}
