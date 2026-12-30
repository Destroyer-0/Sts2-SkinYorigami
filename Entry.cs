using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace SkinYorigami;

[ModInitializer(nameof(Init))]
public static class Entry
{
    public static void Init() => new Harmony("skin.yorigami").PatchAll(typeof(Entry).Assembly);
}
