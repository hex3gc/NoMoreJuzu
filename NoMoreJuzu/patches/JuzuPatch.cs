using System.Collections.ObjectModel;
using System.Reflection.Emit;
using HarmonyLib;
using NoMoreJuzu.Config;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models.Relics;
using System.Runtime.InteropServices;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using BaseLib.Utils.Patching;
using BaseLib.Abstracts;

namespace NoMoreJuzu.Patches;

/// <summary>
///     Ver.1
/// </summary>
internal static class JuzuPatch
{
    // Change Juzu rarity
    [HarmonyPatch]
    internal static class JuzuPatch_JuzuBracelet_Rarity
    {
        [HarmonyPatch(typeof(JuzuBracelet), "Rarity", MethodType.Getter)]
        internal static bool Prefix(JuzuBracelet __instance, ref RelicRarity __result)
        {
            __result = RelicRarity.None;
            return false;
        }
    }

    // Remove Juzu from relic pool
    [HarmonyPatch]
    internal static class SwapPatch_SharedRelicPool_GenerateAllRelics
    {
        [HarmonyPatch(typeof(SharedRelicPool), "GenerateAllRelics")]
        internal static IEnumerable<RelicModel> Postfix(IEnumerable<RelicModel> __result)
        {
            return __result.Where(r => r != ModelDb.Relic<JuzuBracelet>());
        }
    }
}