using HarmonyLib;

namespace ArchipelagoRandomizer.ItemImpls.Traps;

[HarmonyPatch]
internal class PerfectParryTrap {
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
                Log.Info($"perfect parry trap effect already active; extending effect time from {oldRemaining}ms to {millisecondsRemaining}ms");
                InGameConsole.Add($"Received {newTrapItems} more Perfect Parry Trap(s). Extending duration of the effect.");
            } else {
                // no special Enable() method; the entire impl is a patch that checks the trapEffectActive flag
                trapEffectActive = true;
                millisecondsRemaining = newMilliseconds;
                Log.Info($"perfect parry trap effect activated for {millisecondsRemaining}ms");
                InGameConsole.Add($"Received {newTrapItems} Perfect Parry Trap(s). All parries must be perfect " +
                    $"for the next {millisecondsRemaining/1000} seconds; imperfect parries will no longer protect you from direct damage.");
            }
        }
    }


    public static void FixedUpdate(float fixedDeltaTime) {
        if (!trapEffectActive)
            return;

        int millisecondsPassed = (int)(fixedDeltaTime * 1000);
        if (millisecondsPassed >= millisecondsRemaining) {
            // no special Disable() method; the entire impl is a patch that checks the trapEffectActive flag
            trapEffectActive = false;
            millisecondsRemaining = 0;
            Log.Info($"perfect parry trap effect expired");
            InGameConsole.Add($"Perfect Parry Trap(s) expired. Imperfect parries will now work normally again.");
        } else {
            millisecondsRemaining -= millisecondsPassed;
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(PlayerParryState), "NonAccurateParry")]
    private static void NonAccurateParry_Postfix(PlayerParryState __instance, ref EffectHitData hitData, ref ParryParam param, ref DamageDealer bindDamage) {
        if (!trapEffectActive)
            return;

        var health = Player.i.health;

        Log.Info($"auto-deleting {health.CurrentInternalInjury} internal damage");

        health.CurrentInternalInjury = 0;
        health.ResetRecoverableTime();
    }
}
