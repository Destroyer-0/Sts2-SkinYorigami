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

[HarmonyPatch(typeof(MegaCrit.Sts2.Core.Nodes.Screens.CardLibrary.NCardLibrary), "_Ready")]
internal static class CardLibraryPortrait
{
    // The card library embeds the original portrait directly in its scene.
    private static void Postfix(MegaCrit.Sts2.Core.Nodes.Screens.CardLibrary.NCardLibrary __instance)
    {
        var image = __instance.GetNodeOrNull<Godot.TextureRect>("%NecrobinderPool/Image");
        if (image == null) return;
        var portrait = Godot.GD.Load<Godot.Texture2D>("res://SkinYorigami/images/bestiary/YorigamiSister.png");
        if (portrait == null) return;
        image.Texture = portrait;
        if (image.GetNodeOrNull<Godot.TextureRect>("Shadow") is { } shadow)
            shadow.Texture = portrait;
    }
}
