using InheritanceChallenge.Properties;
using MBM.ModLoader.Settings;

namespace InheritanceChallenge;

public static class ModConfig
{
    private const string NameFemaleOffspringOfMonsterChance = "Female Offspring Of Monster Chance";
    private const string NameTraitInheritanceMode = "Trait Inheritance System Mode";

    private static string[] TraitInheritanceModeLabels => [Strings.Label_Vanilla, Strings.Label_Inheritance50_50];

    public static float FemaleOffspringOfMonsterChance { get; set; }
    public static int TargetTraitInheritanceMode { get; set; }

    public static void Register()
    {
        FemaleOffspringOfMonsterChanceRegister();
        TraitInheritanceModeRegister();
    }

    private static void FemaleOffspringOfMonsterChanceRegister()
    {
        ModSettings.RegisterFloat(ModEntry.ModName, NameFemaleOffspringOfMonsterChance, 0.2f, Strings.Config_FemaleOffspringOfMonsterChance);
        FemaleOffspringOfMonsterChance = ModSettings.GetFloat(ModEntry.ModName, NameFemaleOffspringOfMonsterChance);
        ModSettings.OnChanged(ModEntry.ModName, NameFemaleOffspringOfMonsterChance, v =>
        {
            if (FemaleOffspringOfMonsterChance == (float)v) return;
            FemaleOffspringOfMonsterChance = (float)v;
            ModEntry.Log($"{NameFemaleOffspringOfMonsterChance} = {FemaleOffspringOfMonsterChance}");
        });
    }

    private static void TraitInheritanceModeRegister()
    {
        ModSettings.RegisterDropdown(ModEntry.ModName, NameTraitInheritanceMode, TraitInheritanceModeLabels, 1, Strings.Config_TraitInheritanceMode);
        TargetTraitInheritanceMode = ModSettings.GetDropdown(ModEntry.ModName, NameTraitInheritanceMode);
        ModSettings.OnChanged(ModEntry.ModName, NameTraitInheritanceMode, v =>
        {
            TargetTraitInheritanceMode = (int)v;
            ModEntry.Log($"{NameTraitInheritanceMode} = {TraitInheritanceModeLabels[TargetTraitInheritanceMode]}");
        });
    }

    public static void OnLanguageChanged()
    {
        ModSettings.SetDescription(ModEntry.ModName, NameFemaleOffspringOfMonsterChance, Strings.Config_FemaleOffspringOfMonsterChance);
        ModSettings.RegisterDropdown(ModEntry.ModName, NameTraitInheritanceMode, TraitInheritanceModeLabels, TargetTraitInheritanceMode, Strings.Config_TraitInheritanceMode);
    }
}

