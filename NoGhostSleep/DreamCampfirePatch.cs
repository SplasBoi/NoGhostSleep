using HarmonyLib;
using OWML.ModHelper;

namespace NoGhostSleep;

[HarmonyPatch]
public class DreamCampfirePatch
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(DreamCampfire), nameof(DreamCampfire.ShouldWakeUp))]
    public static bool DreamCampfire_ShouldWakeUp_Prefix(ref bool __result)
    {
        OWItem heldItem = Locator.GetToolModeSwapper().GetItemCarryTool().GetHeldItem();
        bool shouldWakeUp = IsValidLantern(heldItem);
        __result = shouldWakeUp;
        return !shouldWakeUp;
    }

    public static bool IsValidLantern(DreamLanternItem dreamLantern)
    {
        return dreamLantern.GetLanternType() is
            DreamLanternType.Functioning or 
            DreamLanternType.Malfunctioning;
    }

    public static bool IsValidLantern(OWItem item)
    {
        if (item is DreamLanternItem dreamLantern)
            return IsValidLantern(dreamLantern);
        
        return false;
    }
}