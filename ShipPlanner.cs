namespace ssbot_6_cs {
    internal static class ShipPlanner {
        public struct StatGroup {
            public double shield;
            public double energy;
            public double shieldRegen;
            public double energyRegen;
            public double passiveEnergyDrain;
            public float energyCostMultiplier;
            public float hostility;
            public float resistances;
            public float dps;

            public ItemDatabase.WeaponStats weapon1;
            public ItemDatabase.WeaponStats weapon2;
            public ItemDatabase.WeaponStats weapon3;
        }

        public class MultiplierGroup {
            public float shield;
            public float energy;
            public float shieldRegen;
            public float energyRegen;
            public float energyCostMultiplier;
            public float damage;
            public float range;
            public float rateOfFire;
            public float hostility;
            public float resistances;
            public float critChance;
            public float critDamage;

            public void Apply(Build build) {
                build.stats.shield *= shield;
                build.stats.energy *= energy;
                build.stats.shieldRegen *= shieldRegen;
                build.stats.energyRegen *= energyRegen;
                build.stats.energyCostMultiplier *= energyCostMultiplier;
                build.stats.hostility *= hostility;
                build.stats.resistances *= resistances;

                build.stats.dps = 1 + (damage + rateOfFire);

                void DoWeapons(ref ItemDatabase.WeaponStats weaponStats) {
                    weaponStats.damage *= damage;
                    weaponStats.range *= range;
                    weaponStats.rateOfFire *= rateOfFire;
                    weaponStats.dps = (1 + damage) * (1 + rateOfFire) * (MathF.Min(critChance + 0.01f, 1) * critDamage);
                    weaponStats.electricity *= energyCostMultiplier;

                    weaponStats.eps = weaponStats.electricity * weaponStats.rateOfFire;
                    weaponStats.sustainability = (float)(weaponStats.eps - build.energy.regen);
                }
                DoWeapons(ref build.stats.weapon1);
                DoWeapons(ref build.stats.weapon2);
                DoWeapons(ref build.stats.weapon3);
            }

            public static MultiplierGroup operator +(MultiplierGroup a, MultiplierGroup b) {
                return new MultiplierGroup {
                    shield = a.shield + b.shield,
                    energy = a.energy + b.energy,
                    shieldRegen = a.shieldRegen + b.shieldRegen,
                    energyRegen = a.energyRegen + b.energyRegen,
                    energyCostMultiplier = a.energyCostMultiplier + b.energyCostMultiplier,
                    rateOfFire = a.rateOfFire + b.rateOfFire,
                    hostility = a.hostility + b.hostility,
                    resistances = a.resistances + b.resistances,
                };
            }
            public static MultiplierGroup operator -(MultiplierGroup a, MultiplierGroup b) {
                return new MultiplierGroup {
                    shield = a.shield - b.shield,
                    energy = a.energy - b.energy,
                    shieldRegen = a.shieldRegen - b.shieldRegen,
                    energyRegen = a.energyRegen - b.energyRegen,
                    energyCostMultiplier = a.energyCostMultiplier - b.energyCostMultiplier,
                    damage = a.damage - b.damage,
                    rateOfFire = a.rateOfFire - b.rateOfFire,
                    hostility = a.hostility - b.hostility,
                    resistances = a.resistances - b.resistances,
                };
            }

        }


        public static float score_shield;
        public static float score_shieldRegen;
        public static float score_dps;
        public static float score_resist;
        public static float score_elec;
        public static bool mustSustainWeapon1;
        public static bool mustSustainWeapon2;
        public static bool mustSustainWeapon3;
        public static bool extraElec;
        public static double minElecRegen;

        public class Build {
            public StatGroup stats;
            public MultiplierGroup totalMultipliers;
            public ItemDatabase.WeaponData? weapon1;
            public ItemDatabase.WeaponData? weapon2;
            public ItemDatabase.WeaponData? weapon3;
            public ItemDatabase.ShieldData? shield;
            public ItemDatabase.EnergyData? energy;
            public ItemDatabase.EngineData? engine;
            public ItemDatabase.CapacitorData? capacitor;
            public ItemDatabase.ChargerData? charger;
            public ItemDatabase.RadarData? radar;
            public ItemDatabase.CloakData? cloak;
            public ItemDatabase.AugmenterData? augmenter1;
            public ItemDatabase.AugmenterData? augmenter2;
            public ItemDatabase.AugmenterData? augmenter3;
            public ItemDatabase.AugmenterData? augmenter4;
            public ItemDatabase.AugmenterData? augmenter5;
            public ItemDatabase.AugmenterData? augmenter6;

            public void SumMultipliers() {
                totalMultipliers = new();
                if(weapon1 != null) totalMultipliers += weapon1.multiplierGroup;
                if(weapon2 != null) totalMultipliers += weapon2.multiplierGroup;
                if(weapon3 != null) totalMultipliers += weapon3.multiplierGroup;
                if(shield != null) totalMultipliers += shield.multiplierGroup;
                if(energy != null) totalMultipliers += energy.multiplierGroup;
                if(engine != null) totalMultipliers += engine.multiplierGroup;
                if(capacitor != null) totalMultipliers += capacitor.multiplierGroup;
                if(charger != null) totalMultipliers += charger.multiplierGroup;
                if(radar != null) totalMultipliers += radar.multiplierGroup;
                if(cloak != null) totalMultipliers += cloak.multiplierGroup;
                if(augmenter1 != null) totalMultipliers += augmenter1.multiplierGroup;
                if(augmenter2 != null) totalMultipliers += augmenter2.multiplierGroup;
                if(augmenter3 != null) totalMultipliers += augmenter3.multiplierGroup;
                if(augmenter4 != null) totalMultipliers += augmenter4.multiplierGroup;
                if(augmenter5 != null) totalMultipliers += augmenter5.multiplierGroup;
                if(augmenter6 != null) totalMultipliers += augmenter6.multiplierGroup;
            }
            public void UpdateStats() {
                stats.shield = shield!.bank;
                stats.energy = energy!.bank;
                stats.shieldRegen = shield.regen;
                stats.energyRegen = energy.regen;
                stats.passiveEnergyDrain = shield.elec + charger!.elec;
                stats.energyCostMultiplier = 1;
                stats.weapon1 = weapon1!.weaponStats;
                stats.weapon2 = weapon2!.weaponStats;
                stats.weapon3 = weapon3!.weaponStats;
            }
            public void ApplyMultipliers() {
                totalMultipliers.Apply(this);
            }

            public double GetBuildScore() {
                if(!IsAcceptableBuild()) return 0;
                double total = 0;
                total += stats.shield * score_shield;
                total += stats.shieldRegen * score_shieldRegen;
                total += stats.dps * score_dps;
                total += stats.resistances * score_resist;
                total += stats.energyRegen * score_elec;
                return total;
            }
            public bool IsAcceptableBuild() {
                if(mustSustainWeapon1 && weapon1.weaponStats.sustainability < 0) return false;
                if(mustSustainWeapon2 && weapon2.weaponStats.sustainability < 0) return false;
                if(mustSustainWeapon3 && weapon3.weaponStats.sustainability < 0) return false;
                if(minElecRegen > stats.energyRegen) return false;
                return true;
            }
        }

        public struct BuildScore {
            public Build build;
            public double score;
        }
        public static List<BuildScore> GetBestBuilds() {
            List<BuildScore> ret = new List<BuildScore>();

            int totalCombinations = ItemDatabase.ships.Count * ItemDatabase.shields.Count * ItemDatabase.energies.Count *
                ItemDatabase.engines.Count * ItemDatabase.capacitors.Count * ItemDatabase.chargers.Count * ItemDatabase.radars.Count
                * ItemDatabase.cloaks.Count * ItemDatabase.augmenters.Count * ItemDatabase.augmenters.Count * ItemDatabase.augmenters.Count
                * ItemDatabase.augmenters.Count * ItemDatabase.augmenters.Count * ItemDatabase.augmenters.Count;

            int thisCombination = 0;
            // Generate all possible combinations of items
            foreach(var ship in ItemDatabase.ships) {
                foreach(var shield in ItemDatabase.shields) {
                    foreach(var energy in ItemDatabase.energies) {
                        foreach(var engine in ItemDatabase.engines) {
                            foreach(var capacitor in ItemDatabase.capacitors) {
                                foreach(var charger in ItemDatabase.chargers) {
                                    foreach(var radar in ItemDatabase.radars) {
                                        foreach(var cloak in ItemDatabase.cloaks) {
                                            foreach(var augmenter1 in ItemDatabase.augmenters) {
                                                foreach(var augmenter2 in ItemDatabase.augmenters) {
                                                    foreach(var augmenter3 in ItemDatabase.augmenters) {
                                                        foreach(var augmenter4 in ItemDatabase.augmenters) {
                                                            foreach(var augmenter5 in ItemDatabase.augmenters) {
                                                                foreach(var augmenter6 in ItemDatabase.augmenters) {
                                                                    thisCombination++;

                                                                    if(ship.tech < augmenter1.tech) continue;
                                                                    if(ship.tech < augmenter2.tech) continue;
                                                                    if(ship.tech < augmenter3.tech) continue;
                                                                    if(ship.tech < augmenter4.tech) continue;
                                                                    if(ship.tech < augmenter5.tech) continue;
                                                                    if(ship.tech < augmenter6.tech) continue;

                                                                    // Create a new build instance
                                                                    Build build = new Build();

                                                                    // Set the items for the build
                                                                    build.shield = shield;
                                                                    build.energy = energy;
                                                                    build.engine = engine;
                                                                    build.capacitor = capacitor;
                                                                    build.charger = charger;
                                                                    build.radar = radar;
                                                                    build.cloak = cloak;

                                                                    if(ship.augSlots >= 1) build.augmenter1 = augmenter1;
                                                                    else build.augmenter1 = null;
                                                                    if(ship.augSlots >= 2) build.augmenter2 = augmenter2;
                                                                    else build.augmenter2 = null;
                                                                    if(ship.augSlots >= 3) build.augmenter3 = augmenter3;
                                                                    else build.augmenter3 = null;
                                                                    if(ship.augSlots >= 4) build.augmenter4 = augmenter4;
                                                                    else build.augmenter4 = null;
                                                                    if(ship.augSlots >= 5) build.augmenter5 = augmenter5;
                                                                    else build.augmenter5 = null;
                                                                    if(ship.augSlots >= 6) build.augmenter6 = augmenter6;
                                                                    else build.augmenter6 = null;

                                                                    build.SumMultipliers();
                                                                    build.UpdateStats();

                                                                    build.ApplyMultipliers();

                                                                    double score = build.GetBuildScore();

                                                                    if(ret.Count == 0 && score > ret.Last().score) {
                                                                        ret.Add(new BuildScore { build = build, score = score });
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
                }
            }

            // Return the list of best builds sorted by score in descending order
            return ret.OrderByDescending(bs => bs.score).ToList();
        }
    }

    internal static class ItemDatabase {
        public abstract class ItemData {
            public string? name;
            public int size;

            public ShipPlanner.MultiplierGroup multiplierGroup;
        }
        public struct WeaponStats {
            public float damage;
            public float rateOfFire;
            public float dps;
            public float range;
            public float electricity;

            public double eps;
            public float sustainability;
        }

        public class ShipData: ItemData {
            public int tech;
            public int augSlots;
        }

        public class WeaponData: ItemData {
            public WeaponStats weaponStats;
        }


        public class ShieldData: ItemData {
            public double bank;
            public double regen;
            public double elec;
        }

        public class EnergyData: ItemData {
            public double bank;
            public double regen;
        }

        public class EngineData: ItemData {

        }
        public class CapacitorData: ItemData {
            public double shieldBank;
            public double energyBank;
        }
        public class ChargerData: ItemData {
            public double regen;
            public double elec;
        }
        public class RadarData: ItemData {

        }
        public class CloakData: ItemData {

        }
        public class AugmenterData: ItemData {
            public int tech;
        }
        public static List<ShipData> ships = new() {
            new ShipData() {
                name = "Kalthi Wrathful Warrior",
                tech = 22,
                augSlots = 3,
                multiplierGroup = new() {
                    energyRegen = 0.33f,
                    damage = 0.5f,
                    hostility = 0.2f
                }
            },
            new ShipData() {
                name = "Isvas'ayu",
                tech = 22,
                augSlots = 3,
                multiplierGroup = new() {
                    critDamage = 0.69f
                }
            },
            new ShipData() {
                name = "Prawn",
                tech = 21,
                augSlots = 3,
                multiplierGroup = new() {
                    damage = 0.3f,
                    rateOfFire = 0.5f,
                    critDamage = 0.3f,
                }
            },
        };
        public static List<WeaponData> weapons = new() {
            new WeaponData() {
                name = "Mad Thorax",
                weaponStats = new() {
                    damage = 5,
                    rateOfFire = 1,
                }
            }
        };
        public static List<ShieldData> shields = new();
        public static List<EnergyData> energies = new();
        public static List<EngineData> engines = new();
        public static List<CapacitorData> capacitors = new();
        public static List<ChargerData> chargers = new();
        public static List<RadarData> radars = new();
        public static List<CloakData> cloaks = new();
        public static List<AugmenterData> augmenters = new();
    }
}
