using UnityEngine;

namespace ArchipelagoRandomizer.ItemImpls.Traps;

internal class PrisonStateTrap {
    public static bool trapEffectActive = false;
    public static int millisecondsRemaining = 0;
    private static readonly int SECONDS_PER_TRAP_ITEM = 60;

    public static void ApplyTrapItem(int count, int oldCount) {
        var newTrapItems = count - oldCount;
        if (newTrapItems > 0) {
            var newSeconds = newTrapItems * SECONDS_PER_TRAP_ITEM;
            var newMilliseconds = newSeconds * 1000;
            if (trapEffectActive) {
                var oldRemaining = millisecondsRemaining;
                millisecondsRemaining += newMilliseconds;
                Log.Info($"prison state trap effect already active; extending effect time from {oldRemaining}ms to {millisecondsRemaining}ms");
                InGameConsole.Add($"Received {newTrapItems} more Prison State Trap(s). Extending duration of the effect.");
            } else {
                EnablePrisonState();
                trapEffectActive = true;
                millisecondsRemaining = newMilliseconds;
                Log.Info($"prison state trap effect activated for {millisecondsRemaining}ms");
                InGameConsole.Add($"Received {newTrapItems} Prison State Trap(s). Yi will be in his weakened dash-less state " +
                    $"from the Prison sequence for the next {millisecondsRemaining / 1000} seconds.");
            }
        }
    }

    public static void FixedUpdate(float fixedDeltaTime) {
        if (!trapEffectActive)
            return;

        int millisecondsPassed = (int)(fixedDeltaTime * 1000);
        if (millisecondsPassed >= millisecondsRemaining) {
            DisablePrisonState();
            trapEffectActive = false;
            millisecondsRemaining = 0;
            Log.Info($"prison state trap effect expired");
            InGameConsole.Add($"Prison State Trap(s) expired.");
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
