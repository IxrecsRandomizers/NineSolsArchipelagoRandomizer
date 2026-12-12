using HarmonyLib;

namespace ArchipelagoRandomizer.Items.ItemImpls.Traps;

[HarmonyPatch]
internal class Parries {
    public static bool preventRecoverableDamageOnImperfectParries = false;

    [HarmonyPostfix, HarmonyPatch(typeof(PlayerParryState), "NonAccurateParry")]
    private static void NonAccurateParry_Postfix(PlayerParryState __instance, ref EffectHitData hitData, ref ParryParam param, ref DamageDealer bindDamage) {
        if (!preventRecoverableDamageOnImperfectParries)
            return;

        var health = Player.i.health;

        Log.Info($"auto-deleting {health.CurrentInternalInjury} internal damage");

        health.CurrentInternalInjury = 0;
        health.ResetRecoverableTime();
    }
}
