namespace ArchipelagoRandomizer.ItemImpls.Traps;

internal class YanlaoSniperTrap {
    public static bool trapEffectActive = false;
    public static int millisecondsRemaining = 0;

    public static void FixedUpdate(float fixedDeltaTime) {
        if (!trapEffectActive)
            return;

        int millisecondsPassed = (int)(fixedDeltaTime * 1000);
        if (millisecondsPassed >= millisecondsRemaining) {
            YanlaoSniper.SetYanlaoSniperActive(false);
            trapEffectActive = false;
            millisecondsRemaining = 0;
            Log.Info($"yanlao sniper trap effect expired");
        } else {
            millisecondsRemaining -= millisecondsPassed;
        }
    }
}
