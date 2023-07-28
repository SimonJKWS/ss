using System.Text.RegularExpressions;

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
                if(b == null) return a;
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

            public static MultiplierGroup Parse(string modifiers) {
                MultiplierGroup ret = new();
                const string regex = @"([A-Za-z\s]+)([+-]?\d+)%";
                var matches = Regex.Matches(modifiers, regex);
                foreach(Match match in matches) {
                    string text = match.Groups[1].Value.Trim();
                    float number = float.Parse(match.Groups[2].Value) / 100;

                    if(text == "Shield Max") ret.shield = number;
                    else if(text == "Energy Max") ret.energy = number;
                    else if(text == "Electric Tempering") ret.energyCostMultiplier = number;
                    else if(text == "Rate of Fire") ret.rateOfFire = number;
                    else if(text == "Range") ret.range = number;
                    else if(text == "Hostility") ret.hostility = number;
                    else if(text == "Resistance to Damage") ret.resistances = number;
                    else if(text == "Shield Recovery") ret.shieldRegen = number;
                    else if(text == "Energy Charge") ret.energyRegen = number;
                    else if(text == "Damage") ret.damage = number;
                    else if(text == "Critical Chance") ret.critChance = number;
                    else if(text == "Critical Damage") ret.critDamage = number;
                    //else
                    //    Program.Log(text + "/" + number);
                }
                return ret;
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
                //stats.weapon1 = weapon1!.weaponStats;
                //stats.weapon2 = weapon2!.weaponStats;
                //stats.weapon3 = weapon3!.weaponStats;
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

                                                                    if(ret.Count == 0 || score > ret.Last().score) {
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
        public static List<ShieldData> shields = new() {
            new() {
                name = "Lunarian Destructor Shield",
                bank = 95100,
                regen = 1004,
                size = 156,
                elec = 87,
                multiplierGroup = new() {
                    damage = 0.1f
                }
            },
            new() {
                name = "Mini Moe Mail",
                bank = 85300,
                regen = 1355,
                size = 275,
                elec = 19,
                multiplierGroup = new() {
                    damage = 0.05f,
                    rateOfFire = 0.15f
                }
            },
            new() {
                name = "UrQa Qa'Uka Juju",
                bank = 118000,
                regen = 1244,
                size = 306,
                elec = 117,
                multiplierGroup = new() {
                    rateOfFire = 0.3f
                }
            },
            new() {
                name = "Wondrous Fortified Discrete Matrix",
                bank = 101000,
                regen = 1593,
                size = 266,
                elec = 132,
                multiplierGroup = new() {
                    energyCostMultiplier = 0.1f,
                    damage = 0.1f,
                    rateOfFire = 0.25f
                }
            }
        };
        public static List<EnergyData> energies = new() {
            new() {
                name = "Amped Zeus Olympios Energy",
                bank = 14800,
                regen = 1043,
                size = 1071,
                multiplierGroup = new() {
                    energyCostMultiplier = -0.12f
                }
            }
        };
        public static List<EngineData> engines = new() {
            new() {
                name = "Placeholder"
            }
        };
        public static List<CapacitorData> capacitors = new() {
            new() {
                name = "Placeholder"
            }
        };
        public static List<ChargerData> chargers = new() { new() { name = "Placeholder" } };
        public static List<RadarData> radars = new() { new() { name = "Placeholder" } };
        public static List<CloakData> cloaks = new() { new() { name = "Placeholder" } };
        public static List<AugmenterData> augmenters = new() {
            new() {
                name = "Selenite Augmenter",
                tech = 22,
                multiplierGroup = new() {
                    shield = 1,
                    energyCostMultiplier = -0.38f,
                    rateOfFire = 1.3f,
                    range = 0.7f,
                }
            },
            new() {
                name = "Rhea+ Augmenter",
                tech = 22,
                multiplierGroup = new() {
                    shield = 0.74f,
                    energyCostMultiplier = -0.48f
                }
            },
            new() {
                name = "Qa'ik Vazuk Akk'oj",
                tech = 22,
                multiplierGroup = new() {
                    shield = 1.5f,
                    energyCostMultiplier = 0.2f,
                    rateOfFire = 1.3f
                }
            },
            new() {
                name = "Qa'ik Urk'qii Akk'oj",
                tech = 22,
                multiplierGroup = new() {
                    shieldRegen = 0.55f,
                    damage = 1.55f,
                    resistances = 0.35f,
                    critChance = 0.2f,
                    critDamage = 1.6f
                }
            },
            new() {
                name = "Qa'ik Banu Akk'oj",
                tech = 22,
                multiplierGroup = new() {
                    shield = 1.6f,
                    shieldRegen = 1.6f,
                    damage = 1.35f,
                    rateOfFire = 1.35f,
                    range = 2f
                }
            },
            new() {
                name = "Perilous Augmenter",
                tech = 22,
                multiplierGroup = new() {
                    shield = 2.3f,
                    energyCostMultiplier = 0.45f,
                    rateOfFire = 1.7f,
                    range = 1.4f,
                    resistances = 0.27f
                }
            },
            new() {
                name = "Ohm Augmenter",
                tech = 22,
                multiplierGroup = new() {
                    energy = 1.6f,
                    energyCostMultiplier = 0.6f,
                    range = 0.8f,
                    resistances = 0.4f,
                }
            },
            new() {
                name = "Lunarian Augmenter",
                tech = 22,
                multiplierGroup = new() {
                    shield = 1.65f,
                    energyCostMultiplier = 0.5f,
                    range = 0.6f,
                    rateOfFire = 1.8f
                }
            },
            new() {
                name = "Grand Navigator's Offensive Augmenter",
                tech = 22,
                multiplierGroup = new() {
                    shield = 1.65f,
                    energy = 2f,
                    energyCostMultiplier = -0.16f,
                    range = 0.3f,
                    rateOfFire = 1.7f,
                    resistances = 0.1f
                }
            },
            new() {
                name = "Grand Moff Augmenter",
                tech = 22,
                multiplierGroup = new() {
                    shield = 1.7f,
                    energyCostMultiplier = 0.5f,
                    rateOfFire = 1.7f,
                    range = 0.4f,
                    resistances = 0.32f,
                    hostility = 2f,
                }
            },
            new() {
                name = "Faded Delquadrikamdon Augmenter",
                tech = 22,
                multiplierGroup = new() {
                    shield = 0.45f,
                    energyRegen = 0.5f,
                    damage = 0.7f,
                    range = 0.5f
                }
            },
            new() {
                name = "Adamantiumized Delquadrikamdon Augmenter",
                tech = 22,

            }
        };
    }
}
