using Godot;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;

namespace SkinYorigami;

[HarmonyPatch(typeof(CharacterModel))]
internal static class CharacterSelectPatch
{
    [HarmonyPostfix, HarmonyPatch(nameof(CharacterModel.CharacterSelectBg), MethodType.Getter)]
    private static void Background(CharacterModel __instance, ref string __result)
    {
        if (__instance is Necrobinder)
            __result = "res://SkinYorigami/scenes/CharacterSelectBackground.tscn";
    }

    [HarmonyPostfix, HarmonyPatch("CharacterSelectIconPath", MethodType.Getter)]
    private static void Portrait(CharacterModel __instance, ref string __result)
    {
        if (__instance is Necrobinder)
            __result = "res://SkinYorigami/images/character_select/icon.png";
    }
}

[HarmonyPatch]
internal static class ButtonPortrait
{
    private static IEnumerable<System.Reflection.MethodBase> TargetMethods()
    {
        foreach (var name in new[] { "Init", "InitAsRotating", "DebugUnlock", "UnlockIfPossible", "RefreshState" })
            yield return AccessTools.Method(typeof(NCharacterSelectButton), name);
    }

    private static void Postfix(NCharacterSelectButton __instance)
    {
        var icon = __instance.GetNodeOrNull<TextureRect>("%Icon");
        if (icon?.Texture?.ResourcePath != "res://SkinYorigami/images/character_select/icon.png") return;
        var scene = GD.Load<PackedScene>("res://SkinYorigami/scenes/CharacterSelect.tscn");
        var portrait = scene.Instantiate<TextureRect>();
        icon.Texture = portrait.Texture;
        portrait.Free();
    }
}
