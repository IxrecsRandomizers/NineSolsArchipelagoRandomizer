using HarmonyLib;

/*
 * In the vanilla game, the Central Transport Hub can only be entered from the top,
 * forcing you to descend the large elevator through a one-off scripted enemy gauntlet.
 * 
 * This elevator is problematic in the randomizer because:
 * - There's an AP location partway up (down?) the elevator shaft.
 *   - This location can be easily checked with no items during the initial enemy gauntlet, but that's missable.
 *     - If a non-vanilla spawn or ER makes you enter CTH from below the elevator, you simply never get the initial enemy gauntlet,
 *     so it's not only "missable" but potentially unavailable.
 *   - The un-missable way to check this location requires AP items to climb green walls then jump across the elevator shaft.
 * - Unlike many Nine Sols elevators, you can't "call" it to where you are, and you can't send it away without riding it,
 * and (after the enemy gauntlet) you can't run off it mid-ride since it triggers a mini-cutscene.
 *   - This is why (if this file didn't exist) it wouldn't be safe for logic to assume you can simply fall down
 *   the elevator shaft to reach the aforementioned AP location.
 *   - In ER, if you enter CTH from below the elevator, ride it up and exit CTH from the top, then die or teleport away
 *   before finding a root node on the other side, the elevator is just stuck up there. That's a softlock.
 * 
 * To both prevent this softlock and make the location consistently checkable, we force the elevator to its lower position
 * anytime you enter CTH after the terminal at the bottom of the elevator shaft has been hacked.
 */

namespace ArchipelagoRandomizer.PatchLinearAreas;

[HarmonyPatch]
internal class CTHElevator {
    [HarmonyPriority(Priority.Normal)] // run after ER potentially edits the scene/connection id
    [HarmonyPrefix, HarmonyPatch(typeof(GameCore), "ChangeScene", [typeof(SceneConnectionPoint.ChangeSceneData), typeof(bool), typeof(bool), typeof(float)])]
    static void GameCore_ChangeScene(GameCore __instance, SceneConnectionPoint.ChangeSceneData changeSceneData) {
        if (changeSceneData.sceneName != "A2_S6_LogisticCenter_Final") // the CTH scene
            return;

        var cthAlarmHacked = (ScriptableDataBool)SingletonBehaviour<SaveManager>.Instance.allFlags.FlagDict["7b2e0669-5a09-4f3b-8671-9c44cb9d2fc8_cb3bbfb9ba35a544984803710f5abefaScriptableDataBool"];
        if (cthAlarmHacked.CurrentValue == false) {
            Log.Info($"CTHElevator Patch: entering CTH but doing nothing because alarm not yet hacked");
            return; // the initial enemy gauntlet + elevator hack haven't happened yet, let those play out normally
        }

        var cthElevatorPosition = (GameFlagInt)SingletonBehaviour<SaveManager>.Instance.allFlags.FlagDict["00b3ee0e54498472e93c9a9522217ce3GameFlagInt"];
        // 1 = top of the shaft, 2 = bottom of the shaft; I'm not aware of any other position values
        if (cthElevatorPosition.CurrentValue == 1) {
            cthElevatorPosition.CurrentValue = 2;
            InGameConsole.Add($"forcing the CTH elevator back down to avoid potential softlocks");
        } else {
            Log.Info($"CTHElevator Patch: entering CTH but doing nothing because elevator already down");
        }
    }
}
