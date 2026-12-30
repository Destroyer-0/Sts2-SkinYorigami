using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace SkinYorigami;

[HarmonyPatch(typeof(NCreature))]
internal static class NecrobinderPatch
{
    [HarmonyPostfix, HarmonyPatch(nameof(NCreature._Ready))]
    private static void Attach(NCreature __instance)
    {
        if (__instance.Entity.Player?.Character is Necrobinder)
            YorigamiAnimationController.Attach(__instance, false);
        else if (__instance.Entity.Monster is Osty)
            YorigamiAnimationController.Attach(__instance, true);
    }

    [HarmonyPostfix, HarmonyPatch(nameof(NCreature.SetAnimationTrigger))]
    private static void Animate(NCreature __instance, string trigger)
        => YorigamiAnimationController.Find(__instance)?.Trigger(trigger);

    [HarmonyPostfix, HarmonyPatch(nameof(NCreature.StartReviveAnim))]
    private static void Revive(NCreature __instance)
        => YorigamiAnimationController.Find(__instance)?.Revive();
}
