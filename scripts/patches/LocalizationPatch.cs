using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;

namespace SkinYorigami;

[HarmonyPatch]
internal static class LocalizationPatch
{
    private static readonly ConcurrentDictionary<string, ReplacementConfig?> Cache = new();

    private static ReplacementConfig? GetConfig(string? language)
    {
        if (string.IsNullOrEmpty(language)) return null;
        return Cache.GetOrAdd(language, static lang =>
        {
            var path = $"res://SkinYorigami/localization/{lang}/text_replacements.json";
            if (!Godot.FileAccess.FileExists(path)) return null;

            try
            {
                using var file = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Read);
                if (file == null) return null;
                var json = file.GetAsText();
                return JsonSerializer.Deserialize<ReplacementConfig>(json);
            }
            catch (Exception ex)
            {
                Log.Error($"[SkinYorigami] Failed to load text replacements from {path}: {ex}");
                return null;
            }
        });
    }

    private static bool IsExcluded(List<ExcludeRule>? excludes, string? table, string? key)
    {
        if (excludes == null || excludes.Count == 0) return false;
        foreach (var exclude in excludes)
        {
            if (!string.Equals(exclude.Table, table, StringComparison.Ordinal)) continue;
            if (exclude.Keys != null && key != null && exclude.Keys.Contains(key)) return true;
        }
        return false;
    }

    [HarmonyPostfix, HarmonyPatch(typeof(LocTable), nameof(LocTable.GetRawText))]
    private static void Rename(ref string __result)
    {
        if (string.IsNullOrEmpty(__result)) return;
        var config = GetConfig(LocManager.Instance?.Language);
        if (config?.RawReplacements == null) return;

        foreach (var rule in config.RawReplacements)
        {
            if (!string.IsNullOrEmpty(rule.From))
                __result = __result.Replace(rule.From, rule.To ?? string.Empty);
        }
    }

    // SmartFormat can insert a character title after the raw lookup.
    [HarmonyPostfix, HarmonyPatch(typeof(LocString), nameof(LocString.GetFormattedText))]
    private static void InText(LocString __instance, ref string __result)
    {
        if (string.IsNullOrEmpty(__result)) return;
        var config = GetConfig(LocManager.Instance?.Language);
        if (config?.FormattedReplacements == null) return;

        foreach (var rule in config.FormattedReplacements)
        {
            if (string.IsNullOrEmpty(rule.From) || !__result.Contains(rule.From)) continue;
            if (IsExcluded(rule.Exclude, __instance.LocTable, __instance.LocEntryKey)) continue;
            __result = __result.Replace(rule.From, rule.To ?? string.Empty);
        }
    }

    private sealed class ReplacementConfig
    {
        [JsonPropertyName("raw_replacements")]
        public List<ReplacementRule>? RawReplacements { get; set; }

        [JsonPropertyName("formatted_replacements")]
        public List<FormattedReplacementRule>? FormattedReplacements { get; set; }
    }

    private sealed class ReplacementRule
    {
        [JsonPropertyName("from")]
        public string? From { get; set; }

        [JsonPropertyName("to")]
        public string? To { get; set; }
    }

    private sealed class FormattedReplacementRule
    {
        [JsonPropertyName("from")]
        public string? From { get; set; }

        [JsonPropertyName("to")]
        public string? To { get; set; }

        [JsonPropertyName("exclude")]
        public List<ExcludeRule>? Exclude { get; set; }
    }

    private sealed class ExcludeRule
    {
        [JsonPropertyName("table")]
        public string? Table { get; set; }

        [JsonPropertyName("keys")]
        public List<string>? Keys { get; set; }
    }
}
