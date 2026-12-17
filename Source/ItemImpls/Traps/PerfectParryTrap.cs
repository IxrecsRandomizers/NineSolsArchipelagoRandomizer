using HarmonyLib;

namespace ArchipelagoRandomizer.ItemImpls.Traps;

[HarmonyPatch]
internal class PerfectParryTrap {
    public static bool trapEffectActive = false;
    public static int millisecondsRemaining = 0;

    public static void FixedUpdate(float fixedDeltaTime) {
        if (!trapEffectActive)
            return;

        int millisecondsPassed = (int)(fixedDeltaTime * 1000);
        if (millisecondsPassed >= millisecondsRemaining) {
            trapEffectActive = false;
            millisecondsRemaining = 0;
            Log.Info($"perfect parry trap effect expired");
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
