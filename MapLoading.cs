using HarmonyLib;

namespace BugFixes;

// On macOS, InitMap can run before Start begins PartialUILoad. The game's default value
// is true, so InitMap skips its canvas-loading wait and accesses UI singletons before
// their canvases have been activated. Start/PartialUILoad sets this back to true once
// the UI is ready, allowing InitMap to continue normally.
[HarmonyPatch(typeof(MapChoreographer), "Awake")]
public static class Patch_MapChoreographerInitializationRace
{
    static void Postfix(MapChoreographer __instance)
    {
        __instance.AreAllCanvasesLoaded = false;
    }
}
