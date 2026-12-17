using HarmonyLib;
using NineSolsAPI.Utils;
using UnityEngine;

namespace ArchipelagoRandomizer.ItemImpls.Traps;

/*
 * During the vanilla game's Boundless Repository gauntlet, Yanlao tries to snipe you. The code calls his weapon a "ZGun".
 * Unfortunately the code for Yanlao's Sniper/ZGun is only in the BR scene, so there's no simple way to activate it in other areas.
 * 
 * This is a typical use case for "repacking": We extract exactly the GameObjects we care about from the vanilla game's files upfront,
 * then putting them in a tiny Unity AssetBundle specific to our mod.
 * That allows us to quickly load this tiny AssetBundle during mod startup, giving us a copy of the relevant objects that we have full control over,
 * all while spending the bare minimum time/memory costs possible to load them.
 * 
 * The bundle used by this file was created using https://github.com/jakobhellermann/unity-scene-repacker
 *      unity-scene-repacker.exe --steam-game 'Nine Sols' --scene-objects .\objects.json --mode asset --output aprandomizer_yanlaozgunbundle.unity3d
 * where objects.json contains:
 *      { "A4_S4_Container_Final": ["A4_S4/ZGunAndDoor/ZGun FSM Object Variant"] }
 * 
 * Many of the implementation details here come from Yuki.kaco's Discord messages and/or Literature's BossChallengeMod code.
 */

[HarmonyPatch]
internal class YanlaoSniper {
    private static GameObject? gunObject = null;

    private static GeneralState? hiddenState = null;
    private static GeneralState? huntingPlayerState = null;

    public static void BaseUnityPluginStart() {
        var yanlaoZgunBundle = AssemblyUtils.GetEmbeddedAssetBundle("ArchipelagoRandomizer.aprandomizer_yanlaozgunbundle.unity3d")!;

        var zgunPrefab = yanlaoZgunBundle.LoadAsset<GameObject>(yanlaoZgunBundle.GetAllAssetNames()[0]);
        gunObject = UnityEngine.Object.Instantiate(zgunPrefab);

        // We need to keep the zgun object alive across all future scene changes, and RCG has a standard solution for that.
        RCGLifeCycle.DontDestroyForever(gunObject);

        // Various [Auto...] attributes are broken by the repacking process, and need to be repaired/initialized at runtime.
        // For example, GeneralState.context is [AutoParent(true)]. Without this call, it would be null and state changes would NRE.
        AutoAttributeManager.AutoReferenceAllChildren(gunObject);

        hiddenState = gunObject.transform.Find("--[States]/FSM/[State] PlayerInSafeZone").GetComponent<GeneralState>();
        huntingPlayerState = gunObject.transform.Find("--[States]/FSM/[State] Follow").GetComponent<GeneralState>();

        // Not only does this free resources, but it's essential to hot reloading, because you can't load an already loaded bundle.
        yanlaoZgunBundle.Unload(false);

        Log.Info($"finished preloading assets from embedded asset bundle");
    }

    // Testing indicates this last chunk of setup code also only needs to run once, but if we do it in Start() then it breaks the main menu.
    // Delaying until GameLevel.Awake() is the first thing I tried that seems to work reliably. No idea if there's a better solution.
    private static bool gunSetupDone = false;

    [HarmonyPrefix, HarmonyPatch(typeof(GameLevel), nameof(GameLevel.Awake))]
    private static void GameLevel_Awake(GameLevel __instance) {
        if (gunSetupDone || gunObject == null)
            return;

        Log.Info($"performing first-time in-game setup of the yanlao zgun object");

        var fsmContext = gunObject.GetComponentInChildren<GeneralFSMContext>();
        var stateMachineOwner = gunObject.GetComponent<StateMachineOwner>();
        var eventBinder = gunObject.GetComponent<RCGArgEventBinder>();
        var playerSensor = gunObject.GetComponentInChildren<PlayerSensor>();
        var playerSensorEventSender = playerSensor?.gameObject.GetComponent<RCGEventSender>() ?? null;

        if (fsmContext == null ||
            stateMachineOwner == null ||
            eventBinder == null ||
            playerSensor == null ||
            playerSensor == null ||
            playerSensorEventSender == null) {
            Log.Error($"aborting zgun setup because something is null: {fsmContext}, {stateMachineOwner}, {eventBinder}, {playerSensor}, {playerSensorEventSender}");
            return;
        }

        fsmContext.EnterLevelAwake();
        stateMachineOwner.ResetFSM();
        playerSensor.Awake();
        playerSensor.EnterLevelReset();
        eventBinder.EnterLevelAwakeReverse();
        playerSensor.PlayerEnterEvent.AddListener(playerSensorEventSender.Send);

        var enemyExplosion = gunObject.transform.Find("FSM Animator/LogicRoot/A4_S4_ZGunLogic/Aimer/Explosion/ExplosionForEnemy");
        if (enemyExplosion != null) {
            // This prevents the ZGun from insta-killing all enemies. While it would be fun for players to actively
            // turn a trap to their advantage, literally one-shotting a Sol fight is a bit too much.
            enemyExplosion.gameObject.SetActive(false);
        }

        gunSetupDone = true;
        Log.Info($"finished first-time in-game setup of the yanlao zgun object");
    }

    public static void SetYanlaoSniperActive(bool active) {
        if (!gunObject) {
            Log.Error($"cannot edit Yanlao sniper because it was never loaded");
            return;
        }
        if (!gunSetupDone) {
            Log.Error($"cannot edit Yanlao sniper because its first-time setup was never performed");
            return;
        }

        var fsmContext = gunObject.GetComponentInChildren<GeneralFSMContext>();
        if (active) {
            fsmContext.ChangeState(huntingPlayerState);
        } else {
            fsmContext.ChangeState(hiddenState);
        }
    }
}
