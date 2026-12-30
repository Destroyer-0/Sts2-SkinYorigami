using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace SkinYorigami;

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterSummon))]
internal static class OstyPatch
{
    // Includes summons from relics and increases to an existing pet's HP.
    private static void Prefix(Player summoner)
    {
        var room = NCombatRoom.Instance;
        if (room == null || !summoner.IsOstyAlive) return;
        YorigamiAnimationController.Find(room.GetCreatureNode(summoner.Creature))?.Summon();
        YorigamiAnimationController.Find(room.GetCreatureNode(summoner.Osty))?.Summon();
    }
}
