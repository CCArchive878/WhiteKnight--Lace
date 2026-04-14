using BepInEx;
using HarmonyLib;
using Silksong.AssetHelper.ManagedAssets;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lace2AnimeVer;

[BepInAutoPlugin(id: "io.github.ccarchive878.lace2animever")]
[BepInDependency("org.silksong-modding.assethelper")]
[BepInDependency("org.silksong-modding.fsmutil")]
public partial class Lace2AnimeVerPlugin : BaseUnityPlugin
{

    private static Harmony _harmony = null!;
    private ManagedAsset<GameObject> _slashBlade;


    private void Awake()
    {
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
        _harmony = new Harmony("LaceAnimeKnight");
        _slashBlade = ManagedAsset<GameObject>.FromNonSceneAsset(
        assetName: "Assets/Prefabs/Hornet Bosses/lace_wild_slash_blade.prefab",
        bundleName: "localpoolprefabs_assets_areasong");
       SceneManager.activeSceneChanged += OnSceneChange;
    }

    private void OnSceneChange(Scene oldScene, Scene newScene)
    {

        if (newScene.name == "Song_Tower_01")
        {
            _harmony.UnpatchSelf();
            if (GameManager.GetSaveStatsFromData(GameManager.instance.GetSaveGameData(PlayerData.instance.profileID))
           .saveGameData.playerData.defeatedLaceTower != true)
            {           
                Logger.LogMessage("Lace not defeated on this save file, therefore patching in modded boss");
                _harmony.PatchAll(typeof(LacePatches));
                return;
            }
            else
            {
                Logger.LogMessage("Lace (Cradle) is already defeated in this save file!");
                return;
            }
        }
        else
        {
            return;
        }
    }
}
