using System.Diagnostics.Eventing.Reader;
using System.Text.RegularExpressions;

namespace ssbot_6_cs {
    internal class ItemDatabase {
        public class Multipliers {
            public float shield;
            public float energy;
            public float shieldRegen;
            public float energyRegen;
            public float energyUseMultiplier;
            public float damage;
            public float range;
            public float rateOfFire;
            public float hostility;
            public float resistances;
            public float critChance;
            public float critDamage;
            public float transferencePower;
            public float transferenceEfficiency;
            public Modifiers modifiers = new();

            public static Multipliers One() {
                return new Multipliers {
                    shield = 1,
                    energy = 1,
                    shieldRegen = 1,
                    energyRegen = 1,
                    energyUseMultiplier = 1,
                    damage = 1,
                    range = 1,
                    rateOfFire = 1,
                    hostility = 1,
                    resistances = 1,
                    critChance = 1,
                    critDamage = 1,
                    transferencePower = 1,
                    transferenceEfficiency = 1,
                };
            }

            public static Multipliers operator +(Multipliers a, Multipliers b) {
                if (b == null) return a;
                return new Multipliers {
                    shield = a.shield + b.shield,
                    energy = a.energy + b.energy,
                    shieldRegen = a.shieldRegen + b.shieldRegen,
                    energyRegen = a.energyRegen + b.energyRegen,
                    energyUseMultiplier = a.energyUseMultiplier + b.energyUseMultiplier,
                    damage = a.damage + b.damage,
                    range = a.range + b.range,
                    rateOfFire = a.rateOfFire + b.rateOfFire,
                    hostility = a.hostility + b.hostility,
                    resistances = a.resistances + b.resistances,
                    critChance = a.critChance + b.critChance,
                    critDamage = a.critDamage + b.critDamage,
                    transferencePower = a.transferencePower + b.transferencePower,
                    transferenceEfficiency = a.transferenceEfficiency + b.transferenceEfficiency,
                };
            }
            public static Multipliers operator +(Multipliers a, Modifiers b) {
                if (b == null) return a;
                return new Multipliers {
                    shield = a.shield + b.shield,
                    energy = a.energy + b.energy,
                    shieldRegen = a.shieldRegen + b.shieldRegen,
                    energyRegen = a.energyRegen + b.energyRegen,
                    energyUseMultiplier = a.energyUseMultiplier + b.energyUseMultiplier,
                    damage = a.damage + b.damage,
                    range = a.range + b.range,
                    rateOfFire = a.rateOfFire + b.rateOfFire,
                    hostility = a.hostility + b.hostility,
                    resistances = a.resistances + b.resistances,
                    critChance = a.critChance + b.critChance,
                    critDamage = a.critDamage + b.critDamage,
                    transferencePower = a.transferencePower + b.transferencePower,
                    transferenceEfficiency = a.transferenceEfficiency + b.transferenceEfficiency,
                    modifiers = a.modifiers + b
                };
            }

            public static Multipliers operator *(Multipliers a, Multipliers b) {
                if (b == null) return a;
                return new Multipliers {
                    shield = a.shield * b.shield,
                    energy = a.energy * b.energy,
                    shieldRegen = a.shieldRegen * b.shieldRegen,
                    energyRegen = a.energyRegen * b.energyRegen,
                    energyUseMultiplier = a.energyUseMultiplier * b.energyUseMultiplier,
                    damage = a.damage * b.damage,
                    range = a.range * b.range,
                    rateOfFire = a.rateOfFire * b.rateOfFire,
                    hostility = a.hostility * b.hostility,
                    resistances = a.resistances * b.resistances,
                    critChance = a.critChance * b.critChance,
                    critDamage = a.critDamage * b.critDamage,
                    transferencePower = a.transferencePower * b.transferencePower,
                    transferenceEfficiency = a.transferenceEfficiency * b.transferenceEfficiency,
                };
            }
            private static float ProcessMultiplier(float value) {
                if (value >= 0) return value;
                var mod = 1 + value;
                var factor = -1 / mod + 1;
                return factor;
            }
            public void FinalizeMultipliers() {
                void Convert(ref float value, ref float modifierValue) {
                    if(modifierValue > 0) value = 1 + modifierValue;
                    else if(modifierValue == 0) value = 1;
                    else modifierValue = -1 / (modifierValue - 1);
                    
                }
                Convert(ref shield, ref modifiers.shield);
                Convert(ref range, ref modifiers.range);
                Convert(ref damage, ref modifiers.damage);
                Convert(ref energy, ref modifiers.energy);
                Convert(ref shieldRegen, ref modifiers.shieldRegen);
                Convert(ref energyRegen, ref modifiers.energyRegen);
                Convert(ref energyUseMultiplier, ref modifiers.energyUseMultiplier);
                Convert(ref rateOfFire, ref modifiers.rateOfFire);
                Convert(ref hostility, ref modifiers.hostility);
                Convert(ref resistances, ref modifiers.resistances);
                Convert(ref critChance, ref modifiers.critChance);
                Convert(ref critDamage, ref modifiers.critDamage);
                Convert(ref transferencePower, ref modifiers.transferencePower);
                Convert(ref transferenceEfficiency, ref modifiers.transferenceEfficiency);
            }
            public static Multipliers Parse(string modifiers) {
                Multipliers ret = new();
                const string regex = @"([A-Za-z\s]+)([+-]?\d+)%";
                var matches = Regex.Matches(modifiers, regex);
                foreach (Match match in matches) {
                    string text = match.Groups[1].Value.Trim();
                    float number = float.Parse(match.Groups[2].Value) / 100;

                    if (text == "Shield Max") ret.shield = number;
                    else if (text == "Energy Max") ret.energy = number;
                    else if (text == "Electric Tempering") ret.energyUseMultiplier = number;
                    else if (text == "Rate of Fire") ret.rateOfFire = number;
                    else if (text == "Range") ret.range = number;
                    else if (text == "Hostility") ret.hostility = number;
                    else if (text == "Resistance to Damage") ret.resistances = number;
                    else if (text == "Shield Recovery") ret.shieldRegen = number;
                    else if (text == "Energy Charge") ret.energyRegen = number;
                    else if (text == "Damage") ret.damage = number;
                    else if (text == "Critical Chance") ret.critChance = number;
                    else if (text == "Critical Damage") ret.critDamage = number;
                    //else
                    //    Program.Log(text + "/" + number);
                }
                return ret;
            }
        }

        public class Modifiers {
            public float shield;
            public float energy;
            public float shieldRegen;
            public float energyRegen;
            public float energyUseMultiplier;
            public float damage;
            public float range;
            public float rateOfFire;
            public float hostility;
            public float resistances;
            public float critChance;
            public float critDamage;
            public float transferencePower;
            public float transferenceEfficiency;

            public static Modifiers operator +(Modifiers a, Modifiers b) {
                if(b == null) return a;
                return new Modifiers {
                    shield = a.shield + b.shield,
                    energy = a.energy + b.energy,
                    shieldRegen = a.shieldRegen + b.shieldRegen,
                    energyRegen = a.energyRegen + b.energyRegen,
                    energyUseMultiplier = a.energyUseMultiplier + b.energyUseMultiplier,
                    damage = a.damage + b.damage,
                    range = a.range + b.range,
                    rateOfFire = a.rateOfFire + b.rateOfFire,
                    hostility = a.hostility + b.hostility,
                    resistances = a.resistances + b.resistances,
                    critChance = a.critChance + b.critChance,
                    critDamage = a.critDamage + b.critDamage,
                    transferencePower = a.transferencePower + b.transferencePower,
                    transferenceEfficiency = a.transferenceEfficiency + b.transferenceEfficiency,
                };
            }
        }

        public abstract class ItemData {
            public string name = "";
            public int size;

            public Modifiers? multipliers;

            public override string ToString() {
                return name;
            }
        }

        public class ShipData: ItemData {
            public int tech;
            public int augSlots;
        }

        public class WeaponData: ItemData {
            public float damage;
            public float rateOfFire;
            public float range;
            public float electricity;

            public float dps;
            public float critDamage;
            public float critDps;
            public double eps;
            public float energySutainability;
            public float sustainableFor;
            public float sustainableDps;

            public float hps;
            public float critHps;
            public float sustainableHps;

            public WeaponData(string name, float damage, float rateOfFire, float range, float electricity) {
                this.name = name;
                
                this.damage = damage;
                this.rateOfFire = rateOfFire;
                this.range = range;
                this.electricity = electricity;

                this.dps = damage * rateOfFire;
                this.eps = rateOfFire * electricity;
                this.energySutainability = 1;
                this.sustainableFor = 1;
            }

            public WeaponData(WeaponData cloneFrom) {
                this.name = cloneFrom.name;
                this.size = cloneFrom.size;

                this.damage = cloneFrom.damage;
                this.rateOfFire = cloneFrom.rateOfFire;
                this.range = cloneFrom.range;
                this.electricity = cloneFrom.electricity;

                this.dps = cloneFrom.dps;
                this.eps = cloneFrom.eps;
                this.energySutainability = cloneFrom.energySutainability;
                this.sustainableFor = cloneFrom.sustainableFor;
            }

            public void CalculateSustain(double energyRegen, double energyBank) {
                this.energySutainability = (float)(energyRegen / this.eps);
                this.sustainableFor = (float)(energyBank / eps);
            }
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
                multipliers = new() {
                    energyRegen = 0.33f,
                    damage = 0.5f,
                    hostility = 0.2f
                }
            },
            new ShipData() {
                name = "Isvas'ayu",
                tech = 22,
                augSlots = 3,
                multipliers = new() {
                    critDamage = 0.69f
                }
            },
            new ShipData() {
                name = "Prawn",
                tech = 21,
                augSlots = 3,
                multipliers = new() {
                    damage = 0.3f,
                    rateOfFire = 0.5f,
                    critDamage = 0.3f,
                }
            },
            new ShipData() {
                name = "Masala",
                tech = 23,
                augSlots = 3,
                multipliers = new() {
                    shieldRegen = 0.25f,
                    energy = 0.4f,
                    damage = 0.3f,
                    rateOfFire = 0.25f,
                    critChance = 0.2f
                }
            },
            new ShipData() {
                name = "Resistance",
                tech = 23,
                augSlots = 3,
                multipliers = new() {
                    energyUseMultiplier = -0.3f,
                    damage = 0.3f,
                    rateOfFire = 0.25f,
                    range = 0.15f
                }
            }
        };
        public static List<WeaponData> weapons = new() {
            new WeaponData("Mad Thorax", 1548, 1 / 2.9f, 450, 1190),
            new WeaponData("Lustrous Focused Ordnance Assemblage", 1062*3, 1/3.2f, 600, 5297),
            new WeaponData("Luminous Transmographic Nullification Wave", -2592, (1 / 3.1f), 300, 2540),
            new WeaponData("Imperiled Shield Revitalizer", -1157, (1 / 2.3f), 360, 972),
            new WeaponData("Luminous Transmographic Nullification Lineament", -1051, (1 / 2.1f), 470, 773)
        };
        public static List<ShieldData> shields = new() {
            new() {
                name = "Lunarian Destructor Shield",
                bank = 95100,
                regen = 1004,
                size = 156,
                elec = 87,
                multipliers = new() {
                    damage = 0.1f
                }
            },
            new() {
                name = "Mini Moe Mail",
                bank = 85300,
                regen = 1355,
                size = 275,
                elec = 19,
                multipliers = new() {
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
                multipliers = new() {
                    rateOfFire = 0.3f
                }
            },
            new() {
                name = "Wondrous Fortified Discrete Matrix",
                bank = 101000,
                regen = 1593,
                size = 266,
                elec = 132,
                multipliers = new() {
                    energyUseMultiplier = 0.1f,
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
                multipliers = new() {
                    energyUseMultiplier = -0.12f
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
                multipliers = new() {
                    shield = 1,
                    energyUseMultiplier = -0.38f,
                    rateOfFire = 1.3f,
                    range = 0.7f,
                }
            },
            new() {
                name = "Rhea+ Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 0.74f,
                    energyUseMultiplier = -0.48f
                }
            },
            new() {
                name = "Qa'ik Vazuk Akk'oj",
                tech = 22,
                multipliers = new() {
                    shield = 1.5f,
                    energyUseMultiplier = -0.2f,
                    rateOfFire = 1.3f
                }
            },
            new() {
                name = "Qa'ik Urk'qii Akk'oj",
                tech = 22,
                multipliers = new() {
                    shieldRegen = 0.55f,
                    damage = 1.55f,
                    resistances = 0.35f,
                    critChance = 0.2f,
                    critDamage = 0.6f
                }
            },
            new() {
                name = "Qa'ik Banu Akk'oj",
                tech = 22,
                multipliers = new() {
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
                multipliers = new() {
                    shield = 2.3f,
                    energyRegen = 0.45f,
                    rateOfFire = 0.7f,
                    range = 0.4f,
                    resistances = 0.27f
                }
            },
            new() {
                name = "Lunarian Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 1.65f,
                    energyUseMultiplier = -0.12f,
                    damage = 0.6f,
                    rateOfFire = 1.8f
                }
            },
            new() {
                name = "Grand Navigator's Offensive Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 1.65f,
                    energy = 2f,
                    energyUseMultiplier = -0.16f,
                    range = 0.3f,
                    rateOfFire = 1.7f,
                    resistances = 0.1f
                }
            },
            new() {
                name = "Grand Moff Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 1.7f,
                    energyUseMultiplier = -0.5f,
                    rateOfFire = 1.7f,
                    range = 0.4f,
                    resistances = 0.32f,
                    hostility = 2f,
                }
            },
            new() {
                name = "Faded Delquadrikamdon Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 0.45f,
                    energyRegen = 0.5f,
                    damage = 0.7f,
                    range = 0.5f
                }
            },
            new() {
                name = "Luminous Brace Levee Augmenter",
                tech = 23,
                multipliers = new() {
                    energy = 3f,
                    energyUseMultiplier = -0.33f,
                    damage = .38f,
                    range = .4f,
                    resistances = .19f,
                    critChance = .14f,
                    critDamage = .7f
                }
            },
            //Shield Max +175%, Energy Max +80%, Electric Tempering -25%, Damage +25%, Tracking +75%, Capacity +15%, Critical Hit Chance +20%, Critical Hit Strength +100%, Weapons Slots -1
            new() {
                name = "Luminous Intersticial Desistance Augmenter",
                tech = 23,
                multipliers = new() {
                    shield = 1.75f,
                    energy = 0.8f,
                    energyUseMultiplier = -0.25f,
                    damage = 0.25f,
                    range = 0.75f,
                    critChance = 0.2f,
                    critDamage = 1f
                }
            },
            //Luminous Munitions Amplifier Augmenter	14	Shield Max +44%, Shield Recovery +73%, Electric Tempering -31%, Damage +61%, Rate of Fire +73%, Capacity +10%
            new() {
                name = "Luminous Munitions Amplifier Augmenter",
                tech = 23,
                multipliers = new() {
                    shield = 0.44f,
                    shieldRegen = 0.73f,
                    energyUseMultiplier = -0.31f,
                    damage = 0.61f,
                    rateOfFire = 0.73f
                }
            },
            //Luminous Resplendent Fluxion Augmenter	14	Energy Max +65%, Electric Tempering -15%, Damage +65%, Rate of Fire +65%, Range +40%, Capacity +13%, Resistance to Damage +16%, Critical Hit Chance +12%, Weapons Slots +2
            new() {
                name = "Luminous Resplendent Fluxion Augmenter",
                tech = 23,
                multipliers = new() {
                    energy = 0.65f,
                    energyUseMultiplier = -0.15f,
                    damage = 0.65f,
                    rateOfFire = 0.65f,
                    range = 0.4f,
                    resistances = 0.16f,
                    critChance = 0.12f
                }
            },
            //Luminous Obliterative Integrity Augmenter	14	Damage +89%, Rate of Fire +72%, Resistance to Damage +15%, Critical Hit Chance +7%, Critical Hit Strength +70%, Weapons Slots +1
            new() {
                name = "Luminous Obliterative Integrity Augmenter",
                tech = 23,
                multipliers = new() {
                    damage = 0.89f,
                    rateOfFire = 0.72f,
                    resistances = 0.15f,
                    critChance = 0.07f,
                    critDamage = 0.7f
                }
            },
            // Luminous Ossified Buttress Augmenter	14	Shield Max +120%, Shield Recovery +100%, Energy Max +120%, Energy Charge +30%, Damage +46%, Thrust +30%, Turning +30%, Transference Power +20%, Weapons Slots -1
            new() {
                name = "Luminous Ossified Buttress Augmenter",
                tech = 23,
                multipliers = new() {
                    shield = 1.2f,
                    shieldRegen = 1f,
                    energy = 1.2f,
                    energyRegen = 0.3f,
                    damage = 0.46f,
                    transferencePower = 0.2f
                }
            },
            //Luminous Ostentatious Prestige Augmenter	14	Shield Max +90%, Electric Tempering -10%, Damage +90%, Range +35%, Hostility +100%, Resistance to Damage +18%
            new() {
                name = "Luminous Ostentatious Prestige Augmenter",
                tech = 23,
                multipliers = new() {
                    shield = 0.9f,
                    energyUseMultiplier = -0.1f,
                    damage = 0.9f,
                    range = 0.35f,
                    hostility = 1f,
                    resistances = 0.18f
                }
            },
            //Luminous Vitreous Stimulative Augmenter	14	Shield Max +70%, Shield Recovery +60%, Damage +67%, Tracking +50%, Resistance to Damage +19%, Transference Power +53%
            new() {
                name = "Luminous Vitreous Stimulative Augmenter",
                tech = 23,
                multipliers = new() {
                    shield = 0.7f,
                    shieldRegen = 0.6f,
                    damage = 0.67f,
                    resistances = 0.19f,
                    transferencePower = 0.53f
                }
            },
            //Lustrous Commination Ambit Augmenter	14	Energy Max +180%, Electric Tempering +30%, Damage +86%, Rate of Fire +75%, Range +50%, Radar +40%, Critical Hit Strength +110%, Speed -30
            new() {
                name = "Lustrous Commination Ambit Augmenter",
                tech = 23,
                multipliers = new() {
                    energy = 1.8f,
                    energyUseMultiplier = 0.3f,
                    damage = 0.86f,
                    rateOfFire = 0.75f,
                    range = 0.5f,
                    critDamage = 1.1f
                }
            },
            //Lustrous Mass Despoliation Augmenter	14	Damage +80%, Rate of Fire +155%, Tracking +35%, Speed +10%, Thrust +20%, Turning +40%
            new() {
                name = "Lustrous Mass Despoliation Augmenter",
                tech = 23,
                multipliers = new() {
                    damage = 0.8f,
                    rateOfFire = 1.55f
                }
            },
            //Lustrous Preposterous Fusillade Augmenter	14	Energy Charge +70%, Electric Tempering -35%, Damage +20%, Speed +30%, Radar +60%, Hostility +30%, Critical Hit Chance +18%, Critical Hit Strength +50%
            new() {
                name = "Lustrous Preposterous Fusillade Augmenter",
                tech = 23,
                multipliers = new() {
                    energyRegen = 0.7f,
                    energyUseMultiplier = -0.35f,
                    damage = 0.2f,
                    hostility = 0.3f,
                    critChance = 0.18f,
                    critDamage = 0.5f
                }
            },
            //Lustrous Unalloyed Promontory Augmenter	14	Damage +100%, Range +65%, Tracking +57%, Weight +200%, Resistance to Damage +37%, Critical Hit Chance +18%
            new() {
                name = "Lustrous Unalloyed Promontory Augmenter",
                tech = 23,
                multipliers = new() {
                    damage = 1f,
                    range = 0.65f,
                    resistances = 0.37f,
                    critChance = 0.18f
                }
            },
            //Glamorous Crepuscularized Potentiality Augmenter	14	Shield Recovery +40%, Energy Max +60%, Electric Tempering -10%, Damage +40%, Rate of Fire +50%, Range +46%, Resistance to Damage +28%
            new() {
                name = "Glamorous Crepuscularized Potentiality Augmenter",
                tech = 23,
                multipliers = new() {
                    shieldRegen = 0.4f,
                    energy = 0.6f,
                    energyUseMultiplier = -0.1f,
                    damage = 0.4f,
                    rateOfFire = 0.5f,
                    range = 0.46f,
                    resistances = 0.28f
                }
            },
            //Glamorous Verdured Potentiality Augmenter	14	Shield Max +40%, Energy Charge +40%, Electric Tempering -14%, Damage +60%, Rate of Fire +50%, Range +47%, Radar +30%
            new() {
                name = "Glamorous Verdured Potentiality Augmenter",
                tech = 23,
                multipliers = new() {
                    shield = 0.4f,
                    energyRegen = 0.4f,
                    energyUseMultiplier = -0.14f,
                    damage = 0.6f,
                    rateOfFire = 0.5f,
                    range = 0.47f
                }
            },
            //Wondrous Postulant Approbation Augmenter	14	Shield Recovery +48%, Energy Charge +54%, Damage +30%, Rate of Fire +38%, Capacity +13%, Resistance to Damage +14%
            new() {
                name = "Wondrous Postulant Approbation Augmenter",
                tech = 23,
                multipliers = new() {
                    shieldRegen = 0.48f,
                    energyRegen = 0.54f,
                    damage = 0.3f,
                    rateOfFire = 0.38f,
                    resistances = 0.14f
                }
            },
            //Ult. Warrior Augmenter	13	Shield Max +80%, Electric Tempering -20%, Damage +82%, Hostility +80%, Resistance to Damage +16%
            new() {
                name = "Ult. Warrior Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 0.8f,
                    energyUseMultiplier = -0.2f,
                    damage = 0.82f,
                    hostility = 0.8f,
                    resistances = 0.16f
                }
            },
            //Ult. Vanguard Augmenter	13	Shield Max +60%, Energy Charge +40%, Damage +49%, Speed +20%, Thrust +60%, Hostility +60%, Resistance to Damage +22%
            new() {
                name = "Ult. Vanguard Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 0.6f,
                    energyRegen = 0.4f,
                    damage = 0.49f,
                    hostility = 0.6f,
                    resistances = 0.22f
                }
            },
            //Ult. Stimulating Augmenter	13	Shield Max +60%, Shield Recovery +60%, Energy Max +60%, Energy Charge +60%, Damage +18%, Range +30%, Tracking +30%, Capacity +15%, Transference Power +25%
            new() {
                name = "Ult. Stimulating Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 0.6f,
                    shieldRegen = 0.6f,
                    energy = 0.6f,
                    energyRegen = 0.6f,
                    damage = 0.18f,
                    range = 0.3f,
                    transferencePower = 0.25f
                }
            },
            //Ult. Smuggling Augmenter	13	Shield Max +40%, Speed +87%, Thrust +100%, Turning +80%, Capacity +60%, Resistance to Damage +10%
            new() {
                name = "Ult. Smuggling Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 0.4f,
                    resistances = 0.1f
                }
            },
            //Ult. Scoundrel Augmenter	13	Shield Max +25%, Damage +74%, Rate of Fire +74%, Range -25%, Visibility -40%, Resistance to Damage +24%, Critical Hit Chance +10%
            new() {
                name = "Ult. Scoundrel Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 0.25f,
                    damage = 0.74f,
                    rateOfFire = 0.74f,
                    range = -0.25f,
                    resistances = 0.24f,
                    critChance = 0.1f
                }
            },
            //Ult. Reviving Augmenter	13	Shield Max +35%, Shield Recovery +100%, Rate of Fire +100%, Speed +20%, Hostility -33%, Transference Power +100%
            new() {
                name = "Ult. Reviving Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 0.35f,
                    shieldRegen = 1f,
                    rateOfFire = 1f,
                    hostility = -0.33f,
                    transferencePower = 1f
                }
            },
            //Ult. Rejuvenating Augmenter	13	Shield Max +80%, Shield Recovery +80%, Energy Charge +50%, Resistance to Damage +15%, Transference Power +89%
            new() {
                name = "Ult. Rejuvenating Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 0.8f,
                    shieldRegen = 0.8f,
                    energyRegen = 0.5f,
                    resistances = 0.15f,
                    transferencePower = 0.89f
                }
            },
            //Ult. Obliteration Augmenter	13	Damage +55%, Rate of Fire +55%, Range +110%, Critical Hit Strength +100%
            new() {
                name = "Ult. Obliteration Augmenter",
                tech = 22,
                multipliers = new() {
                    damage = 0.55f,
                    rateOfFire = 0.55f,
                    range = 1.1f,
                    critDamage = 1f
                }
            },
            //Ult. Messenger Augmenter	13	Shield Max +80%, Energy Max +80%, Speed +115%, Docking Speed +600%, Thrust +100%, Turning +60%, Weight -46%
            new() {
                name = "Ult. Messenger Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 0.8f,
                    energy = 0.8f,
                }
            },
            //Ult. Marauder Augmenter	13	Damage +100%, Speed +42%, Thrust +100%, Turning +100%, Capacity +20%, Visibility -33%, Resistance to Damage -18%
            new() {
                name = "Ult. Marauder Augmenter",
                tech = 22,
                multipliers = new() {
                    damage = 1f,
                    resistances = -0.18f
                }
            },
            //Ult. Madness Augmenter	13	Shield Max -33%, Electric Tempering -33%, Damage +20%, Rate of Fire +200%, Speed +40%, Thrust +60%, Turning +60%, Visibility +200%
            new() {
                name = "Ult. Madness Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = -0.33f,
                    energyUseMultiplier = -0.33f,
                    damage = 0.2f,
                    rateOfFire = 2f
                }
            },
            //Ult. Interceptor Augmenter	13	Energy Max +100%, Damage +45%, Tracking +100%, Speed +70%, Thrust +200%, Turning +60%, Critical Hit Chance +20%
            new() {
                name = "Ult. Interceptor Augmenter",
                tech = 22,
                multipliers = new() {
                    energy = 1f,
                    damage = 0.45f,
                    critChance = 0.2f
                }
            },
            //Ult. Insanity Augmenter	13	Shield Max -33%, Energy Charge +60%, Damage +50%, Rate of Fire +170%, Weight -18%, Resistance to Damage -5%
            new() {
                name = "Ult. Insanity Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = -0.33f,
                    energyRegen = 0.6f,
                    damage = 0.5f,
                    rateOfFire = 1.7f,
                    resistances = -0.05f
                }
            },
            //Ult. Harrier Augmenter	13	Damage +69%, Rate of Fire +60%, Range +50%, Speed +60%, Thrust +160%, Turning -33%, Visibility +100%
            new() {
                name = "Ult. Harrier Augmenter",
                tech = 22,
                multipliers = new() {
                    damage = 0.69f,
                    rateOfFire = 0.6f,
                    range = 0.5f
                }
            },
            //Ult. Frenzy Augmenter	13	Shield Max -26%, Shield Recovery -26%, Energy Max +100%, Damage +100%, Rate of Fire +100%, Range -40%, Speed +40%
            new() {
                name = "Ult. Frenzy Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = -0.26f,
                    shieldRegen = -0.26f,
                    energy = 1f,
                    damage = 1f,
                    rateOfFire = 1f,
                    range = -0.4f
                }
            },
            //Ult. Defender Augmenter	13	Shield Max +100%, Energy Charge +40%, Rate of Fire +60%, Turning +40%, Hostility +120%, Resistance to Damage +34%
            new() {
                name = "Ult. Defender Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 1f,
                    energyRegen = 0.4f,
                    rateOfFire = 0.6f,
                    hostility = 1.2f,
                    resistances = 0.34f
                }
            },
            //Ult. Barrage Augmenter	13	Energy Max +250%, Damage +60%, Rate of Fire +120%, Range +65%, Tracking -25%
            new() {
                name = "Ult. Barrage Augmenter",
                tech = 22,
                multipliers = new() {
                    energy = 2.5f,
                    damage = 0.6f,
                    rateOfFire = 1.2f,
                    range = 0.65f
                }
            },
            //Ult. Assassin Augmenter	13	Damage +50%, Speed +31%, Radar +200%, Visibility -75%, Critical Hit Strength +100%
            new() {
                name = "Ult. Assassin Augmenter",
                tech = 22,
                multipliers = new() {
                    damage = 0.5f,
                    critDamage = 1f
                }
            },
            //Ult. Artillery Augmenter	13	Damage +90%, Rate of Fire -25%, Range +110%, Tracking +100%, Critical Hit Chance +15%
            new() {
                name = "Ult. Artillery Augmenter",
                tech = 22,
                multipliers = new() {
                    damage = 0.9f,
                    rateOfFire = -0.25f,
                    range = 1.1f,
                    critChance = 0.15f
                }
            },
            //Adamanturized Rage Augmenter	11	Electric Tempering -15%, Damage +75%, Rate of Fire +150%
            new() {
                name = "Adamanturized Rage Augmenter",
                tech = 20,
                multipliers = new() {
                    energyUseMultiplier = -0.15f,
                    damage = 0.75f,
                    rateOfFire = 1.5f
                }
            },
            //Hantr Psu	13	Shield Max -30%, Range +35%, Tracking +100%, Speed +25%, Thrust +150%, Turning +100%, Visibility -75%, Critical Hit Chance +15%, Critical Hit Strength +120%, Weapon Hold +100%
            new() {
                name = "Hantr Psu",
                tech = 22,
                multipliers = new() {
                    shield = -0.3f,
                    range = 0.35f,
                    rateOfFire = 1.5f,
                    critChance = 0.15f,
                    critDamage = 1.2f
                }
            },
        };
    }
}
