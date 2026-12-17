using UnityEngine;

namespace ArchipelagoRandomizer.ItemImpls.Traps;

internal class PrisonStateTrap {
    public static bool trapEffectActive = false;
    public static int millisecondsRemaining = 0;

    public static void FixedUpdate(float fixedDeltaTime) {
        if (!trapEffectActive)
            return;

        int millisecondsPassed = (int)(fixedDeltaTime * 1000);
        if (millisecondsPassed >= millisecondsRemaining) {
            DisablePrisonState();
            trapEffectActive = false;
            millisecondsRemaining = 0;
            Log.Info($"yanlao sniper trap effect expired");
        } else {
            millisecondsRemaining -= millisecondsPassed;
        }
    }

    private static PlayerAbilityScenarioModifyPack GetPrisonStateFlag() {
        return (PlayerAbilityScenarioModifyPack)SaveManager.Instance.allFlags.FlagDict["df6a9a9f7748f4baba6207afdf10ea31PlayerAbilityScenarioModifyPack"];
    }
    public static void EnablePrisonState() {
        var weakenedPrisonStateFlag = GetPrisonStateFlag();
        weakenedPrisonStateFlag.ApplyOverriding(weakenedPrisonStateFlag);
    }
    public static void DisablePrisonState() {
        var weakenedPrisonStateFlag = GetPrisonStateFlag();
        weakenedPrisonStateFlag.RevertApply(weakenedPrisonStateFlag);

        // if we're in Prison, then the current application will be "owned" by a special Action component, so this second step is also necessary to truly disable the state
        var applyWeaknessAction = GameObject.Find("A5_S2/[能力包] Player Ability Buff Debuff Override Pack FSM Variant/General FSM Object/--[States]/FSM/[State] Apply/[Action] PlayerAbilityModifyPackApplyAction")
            ?.GetComponent<RCGFSM.PlayerAbility.PlayerAbilityModifyPackApplyAction>();
        if (applyWeaknessAction != null) {
            weakenedPrisonStateFlag.RevertApply(applyWeaknessAction);
        }
    }
}
