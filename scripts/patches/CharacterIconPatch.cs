using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;

namespace SkinYorigami;

[HarmonyPatch(typeof(CharacterModel))]
internal static class CharacterIconPatch
{
    [HarmonyPostfix, HarmonyPatch("IconTexturePath", MethodType.Getter)]
    private static void IconTexture(CharacterModel __instance, ref string __result)
    {
        if (__instance is Necrobinder)
            __result = "res://SkinYorigami/images/bestiary/YorigamiSister.png";
    }

    [HarmonyPostfix, HarmonyPatch("IconOutlineTexturePath", MethodType.Getter)]
    private static void IconOutlineTexture(CharacterModel __instance, ref string __result)
    {
        if (__instance is Necrobinder)
            __result = "res://SkinYorigami/images/bestiary/Outline/YorigamiSister.png";
    }

    [HarmonyPostfix, HarmonyPatch("IconPath", MethodType.Getter)]
    private static void IconScene(CharacterModel __instance, ref string __result)
    {
        if (__instance is Necrobinder)
            __result = "res://SkinYorigami/scenes/YorigamiIcon.tscn";
    }
}
