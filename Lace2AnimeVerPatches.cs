using HarmonyLib;
using TeamCherry.Localization;
using UnityEngine;


namespace Lace2AnimeVer;
internal static class LacePatches
{

    /// <summary>
    /// Modify the boss behavior.
    /// </summary>
    /// <param name="__instance">The instance.</param>
    [HarmonyPrefix]
    [HarmonyPatch(typeof(PlayMakerFSM), "Start")]
    private static void ModifyLace(PlayMakerFSM __instance)
    {
        if (__instance.name == "Lace Boss2 New" && __instance.FsmName == "Control" &&
            __instance.gameObject.layer == LayerMask.NameToLayer("Enemies"))
        {
            __instance.gameObject.AddComponent<LaceKnightBehaviour>();
        }
    }
   

    /// <summary>
    /// Change Lace's boss title.
    /// </summary>
    /// <param name="key">The language key associated with a text value.</param>
    /// <param name="sheetTitle">The sheet title containing the language key and text value.</param>
    /// <param name="__result">The resulting localized text.</param>
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Language), nameof(Language.Get), typeof(string), typeof(string))]
    private static void ChangeBossTitle(string key, ref string __result)
    {
        __result = key switch
        {
            "LACE_MAIN" => Language.CurrentLanguage() switch
            {
                LanguageCode.EN => "LACE",
                _ => __result
            },
            "LACE_SUPER" => Language.CurrentLanguage() switch
            {
                LanguageCode.EN => "WHITE KNIGHT",
                _ => __result
            },
            _ => __result
        };
    }    


}