using InheritanceChallenge.Properties;
using MBM.ModLoader.Core;
using UnityEngine;

namespace InheritanceChallenge;

public static class ModEntry
{
    internal const string ModName = "InheritanceChallenge";

    public static void Load()
    {
        ModConfig.Register();

        Localization.OnLanguageChanged += OnLanguageChanged;
        Log($"{ModName} Mod loaded!");
    }

    internal static void Log(string msg) => Debug.Log($"[IC] {msg}");

    internal static void LogWarning(string msg) => Debug.LogWarning($"[IC] {msg}");

    internal static void LogError(string msg) => Debug.LogError($"[IC] {msg}");

    private static void OnLanguageChanged(string langCode)
    {
        Strings.Culture = Localization.CurrentCulture;

        ModConfig.OnLanguageChanged();

        Log($"language changed: {langCode}");
    }
}