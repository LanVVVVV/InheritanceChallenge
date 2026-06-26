using HarmonyLib;
using MBMScripts;
using System.Collections.Generic;
using System.Reflection.Emit;
using UnityEngine;

namespace InheritanceChallenge.Patches;

[HarmonyPatch(typeof(PlayData), nameof(PlayData.NewFetus))]
public static class PlayDataPatch
{
    private static bool ShouldSkipMonsterBranch(Character male)
    {
        if (male is Tentacle)
        {
            return false;
        }

        return Random.value < ModConfig.FemaleOffspringOfMonsterChance;
    }

    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions);
        //bool injected = false;

        for (int i = 0; i < codes.Count - 1; i++)
        {
            if (codes[i].opcode == OpCodes.Isinst &&
                codes[i].operand is System.Type clientType &&
                clientType == typeof(Client))
            {
                if ((codes[i + 1].opcode == OpCodes.Brtrue_S || codes[i + 1].opcode == OpCodes.Brtrue) &&
                    codes[i + 1].operand is Label femaleBranchLabel)
                {
                    var injectedCodes = new List<CodeInstruction>
                    {
                        new CodeInstruction(OpCodes.Ldarg_2), 
                        
                        new CodeInstruction(OpCodes.Call,
                            AccessTools.Method(typeof(PlayDataPatch), nameof(ShouldSkipMonsterBranch))),
                            
                        new CodeInstruction(OpCodes.Brtrue_S, femaleBranchLabel)
                    };

                    codes.InsertRange(i + 2, injectedCodes);
                    //injected = true;
                    //ModEntry.Log("[PlayDataPatch] Transpiler Injection successful!");
                    break;
                }
            }
        }
        //if (!injected)
        //{
        //    ModEntry.LogWarning("[PlayDataPatch] Transpiler Injection point not found.");
        //}
        return codes;
    }
}