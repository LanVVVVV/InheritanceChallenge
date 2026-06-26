using HarmonyLib;
using MBMScripts;
using System;
using System.Collections.Generic;

namespace InheritanceChallenge.Patches;

[HarmonyPatch(typeof(Character))]
public static class CharacterPatch
{
    private static readonly AccessTools.FieldRef<Character, List<ETrait>> RaceTraitListRef =
    AccessTools.FieldRefAccess<Character, List<ETrait>>("m_RaceTraitList");

    private static readonly AccessTools.FieldRef<Character, List<ETrait>> TraitListRef =
        AccessTools.FieldRefAccess<Character, List<ETrait>>("m_TraitList");

    private static readonly Func<Character, SeqDictionary<ETrait, TraitInfo>> GetTraitInfoDict =
    (Func<Character, SeqDictionary<ETrait, TraitInfo>>)Delegate.CreateDelegate(
        typeof(Func<Character, SeqDictionary<ETrait, TraitInfo>>),
        AccessTools.PropertyGetter(typeof(Character), "TraitInfoDictionary")
    );

    [HarmonyPatch(nameof(Character.InitializeTrait), [typeof(Character), typeof(Character)])]
    [HarmonyPrefix]
    public static bool InitializeTraitPrefix(Character __instance, Character female, Character male)
    {
        var female_RaceTraitList = RaceTraitListRef(female);
        var male_RaceTraitList = RaceTraitListRef(male);

        var female_TraitInfoDictionary = GetTraitInfoDict(female);
        var male_TraitInfoDictionary = GetTraitInfoDict(male);

        #region Vanilla Code: RaceTrait
        __instance.OnEnableTrait();
        __instance.ClearRaceTrait();
        __instance.ClearTrait();

        if (__instance is Female)
        {
            foreach (ETrait raceTrait in female_RaceTraitList)
            {
                __instance.AddRaceTrait(raceTrait);
            }
        }
        else
        {
            foreach (ETrait raceTrait in male_RaceTraitList)
            {
                __instance.AddRaceTrait(raceTrait);
            }
        }
        #endregion

        #region Custom Code
        List<(ETrait eTrait, TraitInfo motherTrait, TraitInfo fatherTrait)> traitCandidates =
            GetTraitCandidates(female_TraitInfoDictionary, male_TraitInfoDictionary);

        var childTraits = new List<(ETrait, float)>(traitCandidates.Count);

        InheritanceMode(female, traitCandidates, childTraits);

        foreach (var (eTrait, value) in childTraits)
        {
            __instance.AddTrait(eTrait);
            __instance.AddTraitValue(eTrait, value);
        }
        #endregion

        #region Vanilla Code: Trait76 and Trait90
        if (female.TraitContains(ETrait.Trait76))
        {
            var instance_TraitList = TraitListRef(__instance);

            ETrait eTrait = instance_TraitList[UnityEngine.Random.Range(0, instance_TraitList.Count)];
            float traitValue = __instance.GetTraitValue(eTrait);
            switch (eTrait)
            {
                case ETrait.Trait93:
                    __instance.AddTraitValue(
                        eTrait,
                        DecimalAdd(traitValue, GameManager.ConfigData.MinIncreaseOrDecreaseConceptionRate)
                    );
                    break;
                case ETrait.Trait94:
                    __instance.AddTraitValue(
                        eTrait,
                        DecimalSubstract(traitValue, GameManager.ConfigData.MinIncreaseOrDecreaseGrowthTime)
                    );
                    break;
                case ETrait.Trait95:
                    __instance.AddTraitValue(
                        eTrait,
                        DecimalSubstract(traitValue, GameManager.ConfigData.MinIncreaseOrDecreaseFoodConsumption)
                    );
                    break;
                case ETrait.Trait96:
                    __instance.AddTraitValue(
                        eTrait,
                        DecimalAdd(traitValue, GameManager.ConfigData.MinIncreaseOrDecreaseHealth)
                    );
                    break;
                case ETrait.Trait97:
                    __instance.AddTraitValue(
                        eTrait,
                        DecimalAdd(traitValue, GameManager.ConfigData.MinIncreaseOrDecreaseBirthCount)
                    );
                    break;
                case ETrait.Trait98:
                    __instance.AddTraitValue(
                        eTrait,
                        DecimalAdd(traitValue, GameManager.ConfigData.MinIncreaseOrDecreaseMultiplePregnancyCount)
                    );
                    break;
                case ETrait.Trait99:
                    __instance.AddTraitValue(
                        eTrait,
                        DecimalSubstract(traitValue, GameManager.ConfigData.MinIncreaseOrDecreaseSexTime)
                    );
                    break;
                case ETrait.Trait100:
                    __instance.AddTraitValue(
                        eTrait,
                        DecimalSubstract(
                            traitValue,
                            GameManager.ConfigData.MinIncreaseOrDecreaseDecreasingMentalityOnSex
                        )
                    );
                    break;
            }
        }

        if (male.TraitContains(ETrait.Trait90) && UnityEngine.Random.Range(0f, 100f) < GameManager.GetTraitValue(ETrait.Trait90, 0))
        {
            List<ETrait> eTraitlist = new List<ETrait>();

            var instance_TraitList = TraitListRef(__instance);

            for (int l = 0; l < instance_TraitList.Count; l++)
            {
                ETrait eTrait = instance_TraitList[l];
                TraitData dataByDataId = Database<TraitData>.GetDataByDataId((int)eTrait);
                float traitValue = __instance.GetTraitValue(eTrait);
                if ((dataByDataId.IsPositive && traitValue < 0f) || (!dataByDataId.IsPositive && traitValue > 0f))
                {
                    eTraitlist.Add(eTrait);
                    //break; A suspected vanilla-version bug.
                }
            }

            if (eTraitlist.Count > 0)
            {
                //SeqUtil.ShuffleList(eTraitlist);
                //ETrait trait = eTraitlist[0];
                ETrait targetTrait = eTraitlist[UnityEngine.Random.Range(0, eTraitlist.Count)]; // modify

                float traitValue = __instance.GetTraitValue(targetTrait);
                __instance.SetTraitValue(targetTrait, -traitValue);

                female.PopUpMessage(ETrait.Trait90.GetName()); // modify
            }

            //female.PopUpMessage(ETrait.Trait90.GetName());
        }
        #endregion

        __instance.SortTrait();
        return false;
    }

    private static void InheritanceMode(Character female, List<(ETrait eTrait, TraitInfo motherTrait, TraitInfo fatherTrait)> traitCandidates, List<(ETrait, float)> childTraits)
    {
        switch (ModConfig.TargetTraitInheritanceMode)
        {
            case 0:
                InheritanceVanillaMode(female, traitCandidates, childTraits);
                break;
            case 1:
                Inheritance50_50Mode(female, traitCandidates, childTraits);
                break;
        }
    }

    private static void InheritanceVanillaMode(Character female, List<(ETrait eTrait, TraitInfo motherTrait, TraitInfo fatherTrait)> traitCandidates, List<(ETrait, float)> childTraits)
    {
        if (!female.TraitContains(ETrait.Trait67))
        {
            foreach (var (eTrait, motherTrait, fatherTrait) in traitCandidates)
            {
                float mVal = motherTrait?.Value ?? 0f;
                float fVal = fatherTrait?.Value ?? 0f;

                if (mVal == 0f && fVal == 0f) continue;

                float sum = DecimalAdd(mVal, fVal);
                if (sum != 0f)
                    childTraits.Add((eTrait, sum));
            }
        }
        else
        {
            foreach (var (eTrait, motherTrait, fatherTrait) in traitCandidates)
            {
                float mVal = motherTrait?.Value ?? 0f;
                float fVal = fatherTrait?.Value ?? 0f;

                if (mVal == 0f && fVal == 0f) continue;

                TraitData traitMetaData = Database<TraitData>.GetDataByDataId((int)eTrait);

                bool isPositive = traitMetaData.IsPositive;

                mVal = isPositive ? (mVal > 0f ? mVal : 0f) : (mVal < 0f ? mVal : 0f);
                fVal = isPositive ? (fVal > 0f ? fVal : 0f) : (fVal < 0f ? fVal : 0f);

                float sum = DecimalAdd(mVal, fVal);
                if (sum != 0)
                    childTraits.Add((eTrait, sum));
            }
        }
    }

    private static void Inheritance50_50Mode(Character female, List<(ETrait eTrait, TraitInfo motherTrait, TraitInfo fatherTrait)> traitCandidates, List<(ETrait, float)> childTraits)
    {
        if (!female.TraitContains(ETrait.Trait67))
        {
            // 50 / 50 for all traits
            foreach (var (eTrait, motherTrait, fatherTrait) in traitCandidates)
            {
                TraitInfo selectedTrait;
                if (motherTrait == null) selectedTrait = fatherTrait;
                else if (fatherTrait == null) selectedTrait = motherTrait;
                else selectedTrait = UnityEngine.Random.value < 0.5f ? motherTrait : fatherTrait;

                if (selectedTrait.Trait != ETrait.None)
                {
                    childTraits.Add((eTrait, selectedTrait.Value));
                }
            }
        }
        else
        {
            foreach (var (eTrait, motherTrait, fatherTrait) in traitCandidates)
            {
                bool hasMother = motherTrait != null && motherTrait.Trait != ETrait.None;
                bool hasFather = fatherTrait != null && fatherTrait.Trait != ETrait.None;

                if (!hasMother && !hasFather) continue;

                TraitData traitMetaData = Database<TraitData>.GetDataByDataId((int)eTrait);

                float mVal = hasMother ? motherTrait!.Value : 0f;
                float fVal = hasFather ? fatherTrait!.Value : 0f;

                bool motherBetter = hasMother && (!hasFather ||
                    (traitMetaData.IsPositive ? mVal > fVal : mVal < fVal));

                var selectedTrait = motherBetter ? motherTrait : fatherTrait;

                if (selectedTrait != null && selectedTrait.Trait != ETrait.None)
                {
                    childTraits.Add((eTrait, selectedTrait.Value));
                }
            }
        }
    }

    private static List<(ETrait eTrait, TraitInfo motherTrait, TraitInfo fatherTrait)> GetTraitCandidates(SeqDictionary<ETrait, TraitInfo> female_TraitInfoDictionary, SeqDictionary<ETrait, TraitInfo> male_TraitInfoDictionary)
    {
        var traitCandidates = new List<(ETrait eTrait, TraitInfo motherTrait, TraitInfo fatherTrait)>
            (Math.Max(female_TraitInfoDictionary.Count, male_TraitInfoDictionary.Count));

        foreach (var kvp in female_TraitInfoDictionary)
        {
            if (!male_TraitInfoDictionary.TryGetValue(kvp.Key, out var fatherTrait))
            {
                fatherTrait = null!;
            }
            traitCandidates.Add((kvp.Key, kvp.Value, fatherTrait));
        }

        foreach (var kvp in male_TraitInfoDictionary)
        {
            if (!female_TraitInfoDictionary.TryGetValue(kvp.Key, out var motherTrait))
            {
                motherTrait = null!;
                traitCandidates.Add((kvp.Key, motherTrait, kvp.Value));
            }
        }

        return traitCandidates;
    }

    private static float DecimalAdd(float x, float y)
    {
        //return (float)((decimal)x + (decimal)y);
        return x + y;
    }

    private static float DecimalSubstract(float x, float y)
    {
        //return (float)((decimal)x - (decimal)y);
        return x - y;
    }
}