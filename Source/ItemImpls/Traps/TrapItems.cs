using ArchipelagoRandomizer.ItemImpls.Useful;
using ArchipelagoRandomizer.Items;

namespace ArchipelagoRandomizer.ItemImpls.Traps;

internal class TrapItems {
    public static GameFlagDescriptable? GetDisplayGFDFor(Item item) {
        // For now let's use Life Recovery as the icon for traps, since
        // Yi's face + a tianhuo flower sorta implies a harmful item.
        if (
            item == Item.YanlaoSniperTrap ||
            item == Item.PrisonStateTrap ||
            item == Item.PerfectParriesTrap
        ) {
            return Skills.GetDisplayGFDFor(Item.LifeRecovery);
        }

        return null;
    }

    public static bool ApplyTrapToPlayer(Item item, int count, int oldCount) {
        if (item == Item.YanlaoSniperTrap) {
            YanlaoSniperTrap.ApplyTrapItem(count, oldCount);
            NotifyAndSave.WithCustomText(Skills.GetDisplayGFDFor(Item.LifeRecovery)!, "Collected Yanlao Sniper Trap.", count, oldCount);
            return true;
        } else if (item == Item.PrisonStateTrap) {
            PrisonStateTrap.ApplyTrapItem(count, oldCount);
            NotifyAndSave.WithCustomText(Skills.GetDisplayGFDFor(Item.LifeRecovery)!, "Collected Prison State Trap.", count, oldCount);
            return true;
        } else if (item == Item.PerfectParriesTrap) {
            PerfectParryTrap.ApplyTrapItem(count, oldCount);
            NotifyAndSave.WithCustomText(Skills.GetDisplayGFDFor(Item.LifeRecovery)!, "Collected Perfect Parries Trap.", count, oldCount);
            return true;
        }

        return false;
    }
}
