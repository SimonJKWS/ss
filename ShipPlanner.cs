namespace ssbot_6_cs
{
    internal static class ShipPlanner
    {
        public struct Stats
        {
            public double shield;
            public double energy;
            public double shieldRegen;
            public double energyRegen;
            public double passiveEnergyDrain;
            public float energyEfficiency;
            public float hostility;
            public float resistances;
            public float dps;
            public float sustainableDps;
            public float hps;
            public float sustainableHps;

            public List<ItemDatabase.Weapon> weapons;
        }

        public static List<ItemDatabase.Weapon> inputWeapons = new();
        public static ItemDatabase.Multipliers? characterClassMultipliers = null;
        public static float score_shield;
        public static float score_shieldRegen;
        public static float score_dps;
        public static float score_sustainableDps;
        public static float score_hps;
        public static float score_sustainableHps;
        public static float score_resist;
        public static float score_elec;

        public static float minWeaponSustainability;
        public static float extraElec;
        public static double minElecRegen;
        public static int maxShipTech = 99;

        public static long PossibleCombinations()
        {
            return ItemDatabase.ships.Count * ItemDatabase.shields.Count * ItemDatabase.energies.Count
                * ItemDatabase.engines.Count * ItemDatabase.capacitors.Count
                * ItemDatabase.chargers.Count * ItemDatabase.radars.Count * ItemDatabase.cloaks.Count
                * ItemDatabase.augmenters.Count * ItemDatabase.augmenters.Count
                * ItemDatabase.augmenters.Count * ItemDatabase.augmenters.Count;
        }

        public class Build
        {
            public Stats stats;
            public ItemDatabase.Multipliers totalMultipliers = new();
            private List<ItemDatabase.Weapon> weapons = new();
            public ItemDatabase.Ship? ship;
            public ItemDatabase.Shield? shield;
            public ItemDatabase.Energy? energy;
            public ItemDatabase.Engine? engine;
            public ItemDatabase.Capacitor? capacitor;
            public ItemDatabase.Charger? charger;
            public ItemDatabase.Radar? radar;
            public ItemDatabase.Cloak? cloak;
            public ItemDatabase.Augmenter? augmenter1;
            public ItemDatabase.Augmenter? augmenter2;
            public ItemDatabase.Augmenter? augmenter3;
            public ItemDatabase.Augmenter? augmenter4;
            public ItemDatabase.Augmenter? augmenter5;
            public ItemDatabase.Augmenter? augmenter6;

            public double score;
            public void SumMultipliers()
            {
                totalMultipliers = new();
                foreach (var weapon in inputWeapons)
                {
                    if (weapon.multipliers != null) totalMultipliers += weapon.multipliers;
                }

                if (ship != null && ship.multipliers != null) totalMultipliers += ship.multipliers;
                if (shield != null && shield.multipliers != null) totalMultipliers += shield.multipliers;
                if (energy != null && energy.multipliers != null) totalMultipliers += energy.multipliers;
                if (engine != null && engine.multipliers != null) totalMultipliers += engine.multipliers;
                if (capacitor != null && capacitor.multipliers != null) totalMultipliers += capacitor.multipliers;
                if (charger != null && charger.multipliers != null) totalMultipliers += charger.multipliers;
                if (radar != null && radar.multipliers != null) totalMultipliers += radar.multipliers;
                if (cloak != null && cloak.multipliers != null) totalMultipliers += cloak.multipliers;
                if (augmenter1 != null && augmenter1.multipliers != null) totalMultipliers += augmenter1.multipliers;
                if (augmenter2 != null && augmenter2.multipliers != null) totalMultipliers += augmenter2.multipliers;
                if (augmenter3 != null && augmenter3.multipliers != null) totalMultipliers += augmenter3.multipliers;
                if (augmenter4 != null && augmenter4.multipliers != null) totalMultipliers += augmenter4.multipliers;
                if (augmenter5 != null && augmenter5.multipliers != null) totalMultipliers += augmenter5.multipliers;
                if (augmenter6 != null && augmenter6.multipliers != null) totalMultipliers += augmenter6.multipliers;
                totalMultipliers.FinalizeMultipliers();
                if (characterClassMultipliers != null) totalMultipliers *= characterClassMultipliers;
            }

            public void CalculateStats()
            {
                stats.shield = shield!.bank * totalMultipliers.shield;
                stats.energy = energy!.bank * totalMultipliers.energy;
                stats.shieldRegen = shield.regen * totalMultipliers.shieldRegen;
                stats.energyRegen = energy.regen * totalMultipliers.energyRegen + extraElec;
                stats.passiveEnergyDrain = shield.elec + charger!.elec;
                stats.energyEfficiency = 1 * totalMultipliers.energyUseMultiplier;


                float bestDps = 0;
                float bestSustainableDps = 0;
                float bestHps = 0;
                float bestSustainableHps = 0;
                weapons.Clear();
                foreach (var weapon in inputWeapons)
                {
                    ItemDatabase.Weapon w = new(weapon);
                    weapons.Add(w);
                    w.electricity *= stats.energyEfficiency;
                    w.range *= totalMultipliers.range;
                    w.damage *= totalMultipliers.damage;
                    w.rateOfFire *= totalMultipliers.rateOfFire;
                    w.rateOfFire = MathF.Min(w.rateOfFire, 6);

                    w.critDamage = w.damage * (totalMultipliers.critDamage);
                    w.eps = w.electricity * w.rateOfFire;

                    w.CalculateSustain(stats.energyRegen, stats.energy);
                    var critChance = MathF.Min(0.05f + totalMultipliers.critChance, 1);
                    if (w.damage > 0)
                    {
                        w.dps = w.damage * w.rateOfFire;
                        w.critDps = w.dps + (critChance * totalMultipliers.critDamage * w.dps);
                        w.sustainableDps = w.critDps * MathF.Min(w.energySutainability, 1);
                        if (w.critDps > bestDps)
                        {
                            bestDps = w.critDps;
                        }
                        if (w.sustainableDps > bestSustainableDps)
                        {
                            bestSustainableDps = w.sustainableDps;
                        }
                    }
                    else if (w.damage < 0)
                    {
                        w.hps = (w.damage * -1) * w.rateOfFire * totalMultipliers.transferencePower;
                        w.critHps = w.hps + (critChance * (1.5f * totalMultipliers.critDamage) * w.hps);
                        var energySustain = (float)(stats.energyRegen / w.eps);
                        var shieldPerSecond = w.critHps * (1 / totalMultipliers.transferenceEfficiency);
                        float shieldSustain = (float)(stats.shieldRegen / shieldPerSecond);
                        var acceptedSustain = MathF.Min(energySustain, shieldSustain);
                        w.sustainableHps = w.critHps * acceptedSustain;

                        if (w.critHps > bestHps)
                        {
                            bestHps = w.critHps;
                        }
                        if (w.sustainableHps > bestSustainableHps)
                        {
                            bestSustainableHps = w.sustainableHps;
                        }
                    }
                }
                if (bestDps != 0) stats.dps = bestDps;
                if (bestSustainableDps != 0) stats.sustainableDps = bestSustainableDps;
                if (bestHps != 0) stats.hps = bestHps;
                if (bestSustainableHps != 0) stats.sustainableHps = bestSustainableHps;
            }

            public double GetBuildScore()
            {
                if (!IsAcceptableBuild()) return 0;
                double total = 0;
                total += stats.shield * score_shield;
                total += stats.shieldRegen * score_shieldRegen;
                total += stats.dps * score_dps;
                total += stats.sustainableDps * score_sustainableDps;
                total += stats.resistances * score_resist;
                total += stats.energyRegen * score_elec;
                return total;
            }
            public bool IsAcceptableBuild()
            {
                bool ok = weapons.Count == 0;
                foreach (var weapon in weapons)
                {
                    if (weapon.energySutainability >= minWeaponSustainability)
                    {
                        ok = true;
                        break;
                    }
                }
                if (!ok) return false;
                if (minElecRegen >= stats.energyRegen) return false;
                return true;
            }
        }

        public static List<Build> GetBestBuilds()
        {
            List<Build> ret = new List<Build>();

            int totalCombinations = ItemDatabase.ships.Count * ItemDatabase.shields.Count * ItemDatabase.energies.Count *
                ItemDatabase.engines.Count * ItemDatabase.capacitors.Count * ItemDatabase.chargers.Count * ItemDatabase.radars.Count
                * ItemDatabase.cloaks.Count * ItemDatabase.augmenters.Count * ItemDatabase.augmenters.Count * ItemDatabase.augmenters.Count
                * ItemDatabase.augmenters.Count * ItemDatabase.augmenters.Count * ItemDatabase.augmenters.Count;

            int thisCombination = 0;
            // Generate all possible combinations of items
            foreach (var ship in ItemDatabase.ships)
            {
                if (ship.tech > maxShipTech) continue;
                foreach (var shield in ItemDatabase.shields)
                {
                    foreach (var energy in ItemDatabase.energies)
                    {
                        foreach (var engine in ItemDatabase.engines)
                        {
                            foreach (var capacitor in ItemDatabase.capacitors)
                            {
                                foreach (var charger in ItemDatabase.chargers)
                                {
                                    foreach (var radar in ItemDatabase.radars)
                                    {
                                        foreach (var cloak in ItemDatabase.cloaks)
                                        {
                                            foreach (var augmenter1 in ItemDatabase.augmenters)
                                            {
                                                if (ship.tech < augmenter1.tech) continue;
                                                foreach (var augmenter2 in ItemDatabase.augmenters)
                                                {
                                                    if (ship.tech < augmenter2.tech) continue;
                                                    foreach (var augmenter3 in ItemDatabase.augmenters)
                                                    {
                                                        if (ship.tech < augmenter3.tech) continue;
                                                        foreach (var augmenter4 in ItemDatabase.augmenters)
                                                        {
                                                            if (ship.tech < augmenter4.tech) continue;
                                                            Build build = new();
                                                            thisCombination++;

                                                            if (ship.augSlots >= 4) build.augmenter4 = augmenter4;
                                                            if (ship.augSlots >= 3) build.augmenter3 = augmenter3;
                                                            if (ship.augSlots >= 2) build.augmenter2 = augmenter2;
                                                            if (ship.augSlots >= 1) build.augmenter1 = augmenter1;

                                                            // Set the items for the build
                                                            build.ship = ship;
                                                            build.shield = shield;
                                                            build.energy = energy;
                                                            build.engine = engine;
                                                            build.capacitor = capacitor;
                                                            build.charger = charger;
                                                            build.radar = radar;
                                                            build.cloak = cloak;

                                                            build.SumMultipliers();
                                                            build.CalculateStats();

                                                            build.score = build.GetBuildScore();

                                                            if (ret.Count == 0)
                                                            {
                                                                ret.Add(build);
                                                            }
                                                            var lastScore = ret.Last().score;
                                                            if (build.score > lastScore)
                                                            {
                                                                ret.Add(build);
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            void Build()
            {

            }

            Program.Log("total evaluated: " + thisCombination);
            // Return the list of best builds sorted by score in descending order
            return ret.OrderByDescending(bs => bs.score).ToList();
        }
    }

    internal class CharacterClass
    {
        public ItemDatabase.Multipliers multipliers;

        public static CharacterClass sniper = new()
        {
            multipliers = new()
            {
                shield = 0.04f * 3,
                damage = (1.4f * 1.09f * 1.9f * 1.9f * 1.5f) - 1,
                rateOfFire = -0.3f,
                energyUseMultiplier = (1 + .05f) * (1 + .01f * 50) - 1,
                range = .4f * 3,
                critChance = 0.21f
            }
        };
    }
}