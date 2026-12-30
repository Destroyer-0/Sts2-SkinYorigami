using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;

namespace SkinYorigami;

[HarmonyPatch(typeof(CharacterModel))]
internal static class HandTexturePatch
{
    private const string Root = "res://SkinYorigami/images/hands/v2/multiplayer_hand_joon_";

    [HarmonyPostfix, HarmonyPatch("ArmPointingTexturePath", MethodType.Getter)]
    private static void Pointing(CharacterModel __instance, ref string __result)
    {
        if (__instance is Necrobinder)
            __result = Root + "point.png";
    }

    [HarmonyPostfix, HarmonyPatch("ArmRockTexturePath", MethodType.Getter)]
    private static void Rock(CharacterModel __instance, ref string __result)
    {
        if (__instance is Necrobinder)
            __result = Root + "rock.png";
    }

    [HarmonyPostfix, HarmonyPatch("ArmPaperTexturePath", MethodType.Getter)]
    private static void Paper(CharacterModel __instance, ref string __result)
    {
        if (__instance is Necrobinder)
            __result = Root + "paper.png";
    }

    [HarmonyPostfix, HarmonyPatch("ArmScissorsTexturePath", MethodType.Getter)]
    private static void Scissors(CharacterModel __instance, ref string __result)
    {
        if (__instance is Necrobinder)
            __result = Root + "scissors.png";
    }
}
