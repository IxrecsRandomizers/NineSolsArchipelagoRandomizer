using ArchipelagoRandomizer.Items;

namespace ArchipelagoRandomizer.ItemImpls.Traps;

internal class YanlaoSniperTrap {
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
                Log.Info($"yanlao sniper trap effect already active; extending effect time from {oldRemaining}ms to {millisecondsRemaining}ms");
                InGameConsole.Add($"Received {newTrapItems} more Yanlao Sniper Trap(s). Extending duration of the effect.");
            } else {
                YanlaoSniper.SetYanlaoSniperActive(true);
                trapEffectActive = true;
                millisecondsRemaining = newMilliseconds;
                Log.Info($"yanlao sniper trap effect activated for {millisecondsRemaining}ms");
                InGameConsole.Add($"Received {newTrapItems} Yanlao Sniper Trap(s). You'll have to avoid his shots for the next {millisecondsRemaining / 1000} seconds.");
            }
        }
    }

    public static void FixedUpdate(float fixedDeltaTime) {
        if (!trapEffectActive)
            return;

        int millisecondsPassed = (int)(fixedDeltaTime * 1000);
        if (millisecondsPassed >= millisecondsRemaining) {
            YanlaoSniper.SetYanlaoSniperActive(false);
            trapEffectActive = false;
            millisecondsRemaining = 0;
            Log.Info($"yanlao sniper trap effect expired");
            InGameConsole.Add($"Yanlao Sniper Trap(s) expired.");
        } else {
            millisecondsRemaining -= millisecondsPassed;
        }
    }
}
