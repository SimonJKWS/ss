using System.Security.Cryptography.X509Certificates;
using static ssbot_6_cs.ShipPlanner;

namespace ssbot_6_cs {
    internal class ItemDatabase {
        public struct Multipliers {
            public struct Multiplier {
                public List<float> additive;
                public List<float> multiplicative;

                public Multiplier() {
                    additive = new List<float>();
                    multiplicative = new List<float>();
                }
                public static implicit operator Multiplier(float value) {
                    return new Multiplier() {
                        additive = new List<float> { value },
                        multiplicative = new List<float>()
                    };
                }
                //public static Multiplier operator +(Multiplier a, Multiplier b) {
                //    var ret = new Multiplier {
                //        additive = new List<float>(a.additive.Count + b.additive.Count),
                //        multiplicative = new List<float>(a.multiplicative.Count + b.multiplicative.Count)
                //    };
                //    ret.additive.AddRange(a.additive);
                //    ret.additive.AddRange(b.additive);
                //    ret.multiplicative.AddRange(a.multiplicative);
                //    ret.multiplicative.AddRange(b.multiplicative);
                //    return ret;
                //}
                //public static Multiplier operator *(Multiplier a, Multiplier b) {
                //    var ret = new Multiplier {
                //        additive = new List<float>(a.additive.Count),
                //        multiplicative = new List<float>(a.multiplicative.Count + 1)
                //    };
                //    ret.additive.AddRange(a.additive);
                //    ret.multiplicative.AddRange(a.multiplicative);
                //    ret.multiplicative.Add(b.GetFinalValue());
                //    return ret;
                //}

                public readonly void Add(Multiplier other) {
                    if (other.additive != null) additive.AddRange(other.additive);
                    if (other.multiplicative != null) multiplicative.AddRange(other.multiplicative);
                }
                public readonly void Multiply(Multiplier other) {
                    multiplicative.Add(other.GetFinalValue());
                }
                public readonly float GetFinalValue() {
                    float result = 1;
                    for (int i = 0; i < additive.Count; i++) {
                        result += additive[i];
                    }
                    for (int i = 0; i < multiplicative.Count; i++) {
                        result *= multiplicative[i];
                    }
                    return result;
                }

                public bool IsEmpty() {
                    if (additive == null) additive = new();
                    if (multiplicative == null) multiplicative = new();
                    return additive.Count == 0 && multiplicative.Count == 0;
                }
            }

            public Multiplier shield;
            public Multiplier energy;
            public Multiplier shieldRegen;
            public Multiplier energyRegen;
            public Multiplier energyUseMultiplier;
            public Multiplier damage;
            public Multiplier range;
            public Multiplier firingCooldownDivider;
            public Multiplier hostility;
            public Multiplier resistances;
            public Multiplier critChance;
            public Multiplier critDamage;
            public Multiplier transferencePower;
            public Multiplier transferenceEfficiency;

            public Multipliers() {
                shield = new();
                energy = new();
                shieldRegen = new();
                energyRegen = new();
                energyUseMultiplier = new();
                damage = new();
                range = new();
                firingCooldownDivider = new();
                hostility = new();
                resistances = new();
                critChance = new();
                critDamage = new();
                transferencePower = new();
                transferenceEfficiency = new();
            }

            //public static Multipliers operator +(Multipliers a, Multipliers b) {
            //    return new Multipliers {
            //        shield = a.shield + b.shield,
            //        energy = a.energy + b.energy,
            //        shieldRegen = a.shieldRegen + b.shieldRegen,
            //        energyRegen = a.energyRegen + b.energyRegen,
            //        energyUseMultiplier = a.energyUseMultiplier + b.energyUseMultiplier,
            //        damage = a.damage + b.damage,
            //        range = a.range + b.range,
            //        firingCooldownDivider = a.firingCooldownDivider + b.firingCooldownDivider,
            //        hostility = a.hostility + b.hostility,
            //        resistances = a.resistances + b.resistances,
            //        critChance = a.critChance + b.critChance,
            //        critDamage = a.critDamage + b.critDamage,
            //        transferencePower = a.transferencePower + b.transferencePower,
            //        transferenceEfficiency = a.transferenceEfficiency + b.transferenceEfficiency,
            //    };
            //}

            //public static Multipliers operator *(Multipliers a, Multipliers b) {
            //    return new Multipliers {
            //        shield = a.shield * b.shield,
            //        energy = a.energy * b.energy,
            //        shieldRegen = a.shieldRegen * b.shieldRegen,
            //        energyRegen = a.energyRegen * b.energyRegen,
            //        energyUseMultiplier = a.energyUseMultiplier * b.energyUseMultiplier,
            //        damage = a.damage * b.damage,
            //        range = a.range * b.range,
            //        firingCooldownDivider = a.firingCooldownDivider * b.firingCooldownDivider,
            //        hostility = a.hostility * b.hostility,
            //        resistances = a.resistances * b.resistances,
            //        critChance = a.critChance * b.critChance,
            //        critDamage = a.critDamage * b.critDamage,
            //        transferencePower = a.transferencePower * b.transferencePower,
            //        transferenceEfficiency = a.transferenceEfficiency * b.transferenceEfficiency,
            //    };
            //}

            public readonly void Add(Multipliers other) {
                shield.Add(other.shield);
                energy.Add(other.energy);
                shieldRegen.Add(other.shieldRegen);
                energyRegen.Add(other.energyRegen);
                energyUseMultiplier.Add(other.energyUseMultiplier);
                damage.Add(other.damage);
                range.Add(other.range);
                firingCooldownDivider.Add(other.firingCooldownDivider);
                hostility.Add(other.hostility);
                resistances.Add(other.resistances);
                critChance.Add(other.critChance);
                critDamage.Add(other.critDamage);
                transferencePower.Add(other.transferencePower);
                transferenceEfficiency.Add(other.transferenceEfficiency);
            }

            public  readonly void Multiply(Multipliers other) {
                shield.Multiply(other.shield);
                energy.Multiply(other.energy);
                shieldRegen.Multiply(other.shieldRegen);
                energyRegen.Multiply(other.energyRegen);
                energyUseMultiplier.Multiply(other.energyUseMultiplier);
                damage.Multiply(other.damage);
                range.Multiply(other.range);
                firingCooldownDivider.Multiply(other.firingCooldownDivider);
                hostility.Multiply(other.hostility);
                resistances.Multiply(other.resistances);
                critChance.Multiply(other.critChance);
                critDamage.Multiply(other.critDamage);
                transferencePower.Multiply(other.transferencePower);
                transferenceEfficiency.Multiply(other.transferenceEfficiency);
            }

            public bool IsEmpty() {
                return shield.IsEmpty() 
                    && energy.IsEmpty() 
                    && shieldRegen.IsEmpty() 
                    && energyRegen.IsEmpty() 
                    && energyUseMultiplier.IsEmpty() 
                    && damage.IsEmpty() 
                    && range.IsEmpty() 
                    && firingCooldownDivider.IsEmpty() 
                    && hostility.IsEmpty() 
                    && resistances.IsEmpty() 
                    && critChance.IsEmpty() 
                    && critDamage.IsEmpty() 
                    && transferencePower.IsEmpty() 
                    && transferenceEfficiency.IsEmpty();
            }
        }

        public abstract class ItemData {
            public string name = "";
            public int tech;
            public int size;

            public Multipliers multipliers;
            public bool hasAnyMultipiers { get; private set; }

            public override string ToString() {
                return name;
            }
            public void CheckIfHasMultipliers() {
                hasAnyMultipiers = multipliers.IsEmpty() == false;
            }
        }

        public static List<T> FilterItems<T>(
                List<T> items,
                List<(Func<T, double> Selector, bool HigherIsBetter)> criteria,
                int maxPerField = 5, bool filterExceptionForMultiplliers = false) where T : ItemData {
            var result = new HashSet<T>();
            foreach (var criterion in criteria) {
                List<T> sorted;
                if (criterion.HigherIsBetter)
                    sorted = items.OrderByDescending(criterion.Selector).ToList();
                else
                    sorted = items.OrderBy(criterion.Selector).ToList();
                foreach (var item in sorted.Take(maxPerField))
                    result.Add(item);
            }
            if (filterExceptionForMultiplliers) {
                foreach (var item in items)
                    if (item.multipliers.IsEmpty() == false)
                        result.Add(item);
            }
            if(result.Count == 0) {
                result.Add(items[0]);
            }
            return result.ToList();
        }

        public static void FixMultiplierShittery() {
            var allItems = new List<ItemData>();
            allItems.AddRange(ships);
            allItems.AddRange(weapons);
            allItems.AddRange(shields);
            allItems.AddRange(energies);
            allItems.AddRange(engines);
            allItems.AddRange(capacitors);
            allItems.AddRange(shieldchargers);
            allItems.AddRange(radars);
            allItems.AddRange(cloaks);
            allItems.AddRange(augmenters);
            allItems.AddRange(overloaders);

            foreach (var item in allItems) {
                item.CheckIfHasMultipliers();
            }
        }

        public class Ship: ItemData {
            public int augSlots;
        }

        public class Weapon: ItemData {
            public float damage;
            public float firingCooldown;
            public float range;
            public float energyUse;

            public float dps;
            public float dpe;
            public float critDamage;
            public float critDps;
            public float energyDrainPerSecond;
            public float sustainableFor;
            public float sustainableDps;

            public float hps;
            public float critHps;
            public float sustainableHps;

            public Weapon(string name, int tech, int size,  float damage, float rateOfFire, float range, float electricity) {
                this.name = name;
                this.tech = tech;
                this.size = size;
                this.damage = damage;
                this.firingCooldown = rateOfFire;
                this.range = range;
                this.energyUse = electricity;

                this.dps = damage * rateOfFire;
                this.energyDrainPerSecond = rateOfFire * electricity;
                this.sustainableFor = 1;
            }

            public Weapon(Weapon cloneFrom) {
                this.name = cloneFrom.name;
                this.size = cloneFrom.size;

                this.damage = cloneFrom.damage;
                this.firingCooldown = cloneFrom.firingCooldown;
                this.range = cloneFrom.range;
                this.energyUse = cloneFrom.energyUse;

                this.dps = cloneFrom.dps;
                this.energyDrainPerSecond = cloneFrom.energyDrainPerSecond;
                this.sustainableFor = cloneFrom.sustainableFor;
            }

            public void CalculateStats(float energyRegen, float energyBank, float energyUseMult,
                float rangeMult, float damageMult, float additionalDPS, float cooldownDivider,
                float critDamageMult, float critChance,
                float transferencePowerMult, float transferenceEffMult, float shieldRegen) {
                energyUse *= energyUseMult;
                range *= rangeMult;
                damage = (damage + firingCooldown * additionalDPS) * damageMult;
                firingCooldown = MathF.Max(firingCooldown / cooldownDivider, 0.1f);

                critDamage = damage * critDamageMult;
                energyDrainPerSecond = energyUse * firingCooldown;

                dps = damage / firingCooldown;
                critDps = dps + (critChance * critDamageMult * dps);
                float sustainPercent = 1;
                float energyNet = energyRegen - energyDrainPerSecond;
                if (energyNet < 0) {
                    sustainPercent = energyRegen / energyDrainPerSecond;
                }
                sustainableDps = critDps * sustainPercent;
                if (damage < 0) {
                    hps = -dps * transferencePowerMult;
                    critHps = -critDps * transferencePowerMult;
                    float shieldPerSecond = critHps / transferenceEffMult;
                    float shieldSustain = shieldRegen / shieldPerSecond;
                    float acceptedSustain = MathF.Min(sustainPercent, shieldSustain);
                    sustainableHps = critHps * acceptedSustain;
                }

                dpe = damage / energyUse;
                float finalEnergyDrain = MathF.Max((float)(energyDrainPerSecond - energyRegen), 0.01f);
                this.sustainableFor = (float)(energyBank / finalEnergyDrain);
            }

            public float GetHostilityPerSecond(float hostility) {
                return dps * hostility;
            }
        }


        public class Shield: ItemData {
            public float bank;
            public float regen;
            public float elec;
        }
        public class Energy: ItemData {
            public float bank;
            public float regen;
        }
        public class Engine: ItemData {

        }
        public class Capacitor: ItemData {
            public float shieldBank;
            public float energyBank;
        }
        public class ShieldCharger: ItemData {
            public float regen;
            public float elec;
        }
        public class Radar: ItemData {

        }
        public class Cloak: ItemData {
            public float elec;
        }
        public class Overloader: ItemData {
            public float elec;
        }
        public class Augmenter: ItemData {
            public int tech;
        }
        public static List<Ship> ships = new() {
            new Ship() {
    name = "Micro Zebu",
    tech = 0,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Mini Volcom",
    tech = 0,
    augSlots = 0,
    multipliers = new() {
        damage = 0.2f,
        hostility = 0.3f,
    }
},

new Ship() {
    name = "Phunka.dll",
    tech = 0,
    augSlots = 1,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Phunka.dll+",
    tech = 0,
    augSlots = 1,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Zebucart",
    tech = 0,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Zebucart+",
    tech = 0,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Heavy Zebucart",
    tech = 1,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Volcom",
    tech = 1,
    augSlots = 3,
    multipliers = new() {
        damage = 0.2f,
        hostility = 0.3f,
    }
},

new Ship() {
    name = "Volcom+",
    tech = 1,
    augSlots = 3,
    multipliers = new() {
        damage = 0.2f,
        hostility = 0.3f,
    }
},

new Ship() {
    name = "Wingship",
    tech = 1,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Wingship+",
    tech = 1,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Helga",
    tech = 2,
    augSlots = 1,
    multipliers = new() {
        range = 0.15f,
    }
},

new Ship() {
    name = "Helga+",
    tech = 2,
    augSlots = 1,
    multipliers = new() {
        range = 0.15f,
    }
},

new Ship() {
    name = "Salvaged Space Blue",
    tech = 2,
    augSlots = 4,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Space Blue Prototype",
    tech = 2,
    augSlots = 2,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Aether Scout",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        shield = 0.1f,
        damage = -0.51f,
    }
},

new Ship() {
    name = "Aether Scout+",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        shield = 0.1f,
        damage = -0.51f,
    }
},

new Ship() {
    name = "Brigand's Volcom",
    tech = 3,
    augSlots = 4,
    multipliers = new() {
        damage = 0.2f,
        hostility = 0.3f,
    }
},

new Ship() {
    name = "Flyswatter Maggot",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Goldenboy Pyrite",
    tech = 3,
    augSlots = 1,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Ice Shard",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        range = 0.2f,
    }
},

new Ship() {
    name = "Mini Kasper",
    tech = 3,
    augSlots = 4,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Mzungu Acolyte",
    tech = 3,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Outlaw's Volcom",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        damage = 0.2f,
        hostility = 0.3f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Pax Felicitas",
    tech = 3,
    augSlots = 1,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Ship() {
    name = "Restless Soul",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Space Blue Alpha Scout",
    tech = 3,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Tear",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Ampage",
    tech = 4,
    augSlots = 1,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Cruiser",
    tech = 4,
    augSlots = 3,
    multipliers = new() {
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "Goldenboy Ingot",
    tech = 4,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Goldenboy Nugget",
    tech = 4,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Salty Tear",
    tech = 4,
    augSlots = 2,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Serpica|Serpica_(Ship)",
    tech = 4,
    augSlots = 2,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Space Blue Hunter",
    tech = 4,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Wingship II",
    tech = 4,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Wingship II Pro",
    tech = 4,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Wingship II+",
    tech = 4,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Hotrod",
    tech = 5,
    augSlots = 5,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Hotrod+",
    tech = 5,
    augSlots = 5,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Kasper",
    tech = 5,
    augSlots = 4,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Kasper+",
    tech = 5,
    augSlots = 4,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Monochrome Tint",
    tech = 5,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Mzungu Disk",
    tech = 5,
    augSlots = 4,
    multipliers = new() {
        shield = 0.15f,
        damage = 0.4f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Space Blue Alpha",
    tech = 5,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Tanzanite",
    tech = 5,
    augSlots = 4,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyRegen = -0.1f,
    }
},

new Ship() {
    name = "Anachron",
    tech = 6,
    augSlots = 3,
    multipliers = new() {
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Anachron+",
    tech = 6,
    augSlots = 3,
    multipliers = new() {
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Mini Rag",
    tech = 6,
    augSlots = 4,
    multipliers = new() {
        energy = 0.4f,
    }
},

new Ship() {
    name = "Banshee",
    tech = 7,
    augSlots = 3,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Banshee+",
    tech = 7,
    augSlots = 3,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Ghostship",
    tech = 7,
    augSlots = 2,
    multipliers = new() {
        shield = 0.1f,
        damage = -0.51f,
    }
},

new Ship() {
    name = "Ghostship+",
    tech = 7,
    augSlots = 2,
    multipliers = new() {
        shield = 0.1f,
        damage = -0.51f,
    }
},

new Ship() {
    name = "Hotrod Mega",
    tech = 7,
    augSlots = 5,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Space Blue Alpha Interceptor",
    tech = 7,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Space Blue Alpha Transwarp",
    tech = 7,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "UnderScout",
    tech = 7,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.45f,
        energyRegen = 0.5f,
    }
},

new Ship() {
    name = "Wingship III",
    tech = 7,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Wingship III+",
    tech = 7,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Space Blue Alpha Advanced x1",
    tech = 8,
    augSlots = 4,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Faranji Wingship",
    tech = 9,
    augSlots = 5,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Wyrm",
    tech = 9,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Wyrm+",
    tech = 9,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Bule Saudaron",
    tech = 10,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.45f,
        energyRegen = 0.5f,
        damage = 0.1f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Mzungu Liquid",
    tech = 10,
    augSlots = 4,
    multipliers = new() {
        shield = 0.15f,
        damage = 0.54f,
    }
},

new Ship() {
    name = "Pretty Boy",
    tech = 10,
    augSlots = 2,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Saudara",
    tech = 10,
    augSlots = 2,
    multipliers = new() {
        shieldRegen = 0.45f,
        energyRegen = 0.5f,
    }
},

new Ship() {
    name = "Saudara+",
    tech = 10,
    augSlots = 2,
    multipliers = new() {
        shieldRegen = 0.45f,
        energyRegen = 0.5f,
    }
},

new Ship() {
    name = "Stalker",
    tech = 10,
    augSlots = 4,
    multipliers = new() {
        damage = 0.2f,
        hostility = 0.3f,
    }
},

new Ship() {
    name = "Leopard",
    tech = 12,
    augSlots = 4,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.35f,
        energyRegen = 0.15f,
        damage = 0.1f,
    }
},

new Ship() {
    name = "Pretty Girl",
    tech = 12,
    augSlots = 2,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Wingship IV",
    tech = 12,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Wingship IV+",
    tech = 12,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Astrodust",
    tech = 13,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Green Kasper",
    tech = 13,
    augSlots = 4,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Primal Leopard",
    tech = 14,
    augSlots = 4,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.35f,
        energyRegen = 0.15f,
        damage = 0.1f,
    }
},

new Ship() {
    name = "Spearhead",
    tech = 14,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Spearhead+",
    tech = 14,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Crawl Wyrm",
    tech = 16,
    augSlots = 4,
    multipliers = new() {
        damage = 0.3f,
    }
},

new Ship() {
    name = "Faranji Stinger",
    tech = 16,
    augSlots = 4,
    multipliers = new() {
        damage = 0.12f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Willow O' Wisp",
    tech = 16,
    augSlots = 4,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Wingship V",
    tech = 16,
    augSlots = 4,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Ship() {
    name = "Ancient Scoutship",
    tech = 17,
    augSlots = 4,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Anthos",
    tech = 18,
    augSlots = 4,
    multipliers = new() {
        shieldRegen = 0.25f,
        energy = 0.4f,
        damage = 0.3f,
        firingCooldownDivider = 0.38f,
    }
},

new Ship() {
    name = "Mini-marinus",
    tech = 18,
    augSlots = 4,
    multipliers = new() {
        shieldRegen = 0.25f,
        energy = 0.4f,
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "Cherub",
    tech = 19,
    augSlots = 4,
    multipliers = new() {
        shieldRegen = 0.15f,
        damage = 0.1f,
        critChance = 0.1f,
    }
},

new Ship() {
    name = "Hotrod Ultimate",
    tech = 19,
    augSlots = 4,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Locution",
    tech = 19,
    augSlots = 4,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Locution+",
    tech = 19,
    augSlots = 4,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Operative",
    tech = 19,
    augSlots = 4,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Unt Faranji Wingship",
    tech = 19,
    augSlots = 4,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "UrQa Suqqa Vazuk",
    tech = 19,
    augSlots = 4,
    multipliers = new() {
        damage = 0.33f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Christmas Spirit",
    tech = 20,
    augSlots = 4,
    multipliers = new() {
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Death Striker",
    tech = 20,
    augSlots = 4,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Death Striker+",
    tech = 20,
    augSlots = 4,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Eyezer of Light",
    tech = 20,
    augSlots = 4,
    multipliers = new() {
        shieldRegen = 0.1f,
        energyRegen = 0.5f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Kalos Anthos",
    tech = 20,
    augSlots = 4,
    multipliers = new() {
        shieldRegen = 0.25f,
        energy = 0.4f,
        damage = 0.3f,
        firingCooldownDivider = 0.38f,
    }
},

new Ship() {
    name = "Panther",
    tech = 20,
    augSlots = 4,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.35f,
        energyRegen = 0.15f,
        damage = 0.23f,
    }
},

new Ship() {
    name = "Pax Vestigo",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Ship() {
    name = "Riftjumper",
    tech = 20,
    augSlots = 4,
    multipliers = new() {
        energy = 1.5f,
        energyUseMultiplier = -0.3f,
    }
},

new Ship() {
    name = "Unt Faranji Wingship X",
    tech = 20,
    augSlots = 4,
    multipliers = new() {
        shield = 0.15f,
        energyUseMultiplier = -0.14f,
        critDamage = 0.3f,
    }
},

new Ship() {
    name = "Vulture",
    tech = 20,
    augSlots = 4,
    multipliers = new() {
        range = -0.1f,
        critChance = 0.05f,
        critDamage = 0.2f,
    }
},

new Ship() {
    name = "Zauron's Floating Eyezer",
    tech = 20,
    augSlots = 4,
    multipliers = new() {
        energyRegen = 0.5f,
    }
},

new Ship() {
    name = "Ares War Chariot",
    tech = 21,
    augSlots = 4,
    multipliers = new() {
        damage = 0.1f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Ares War Chariot+",
    tech = 21,
    augSlots = 4,
    multipliers = new() {
        damage = 0.1f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Argeiphontes Hermes",
    tech = 21,
    augSlots = 4,
    multipliers = new() {
        damage = 0.1f,
        firingCooldownDivider = 0.1f,
        critChance = 0.2f,
        critDamage = 0.3f,
    }
},

new Ship() {
    name = "Argeiphontes Hermes+",
    tech = 21,
    augSlots = 4,
    multipliers = new() {
        damage = 0.1f,
        firingCooldownDivider = 0.1f,
        critChance = 0.2f,
        critDamage = 0.3f,
    }
},

new Ship() {
    name = "Death Obliterator",
    tech = 21,
    augSlots = 4,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
        damage = 0.1f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Death Obliterator+",
    tech = 21,
    augSlots = 4,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
        damage = 0.43f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Hawk",
    tech = 21,
    augSlots = 4,
    multipliers = new() {
        damage = 0.2f,
        firingCooldownDivider = 0.1f,
        range = -0.1f,
        critChance = 0.05f,
        critDamage = 0.2f,
    }
},

new Ship() {
    name = "Heaven's Descent",
    tech = 21,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Hybridized Panther",
    tech = 21,
    augSlots = 4,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.1f,
        energy = 0.35f,
        energyRegen = 0.27f,
        damage = 0.1f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Pax Sheliak",
    tech = 21,
    augSlots = 4,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Ship() {
    name = "Queen Wasp",
    tech = 21,
    augSlots = 4,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Twisted Pod",
    tech = 21,
    augSlots = 0,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Bule Eradicator",
    tech = 22,
    augSlots = 4,
    multipliers = new() {
        damage = 0.21f,
        critChance = 0.2f,
        critDamage = 0.3f,
    }
},

new Ship() {
    name = "Car'ayu",
    tech = 22,
    augSlots = 4,
    multipliers = new() {
        shieldRegen = 0.1f,
        energy = 0.5f,
        energyRegen = 0.32f,
    }
},

new Ship() {
    name = "Domesticated Sahvitra",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.1f,
        energyRegen = 0.1f,
    }
},

new Ship() {
    name = "Glaucopennia",
    tech = 22,
    augSlots = 4,
    multipliers = new() {
        shield = 0.15f,
        energyUseMultiplier = -0.3f,
        range = -0.1f,
        critChance = 0.05f,
        critDamage = 0.2f,
    }
},

new Ship() {
    name = "Harrier",
    tech = 22,
    augSlots = 4,
    multipliers = new() {
        damage = 0.2f,
        firingCooldownDivider = 0.1f,
        range = -0.1f,
        critChance = 0.05f,
        critDamage = 0.2f,
    }
},

new Ship() {
    name = "Hybridized Sheliak",
    tech = 22,
    augSlots = 4,
    multipliers = new() {
        shieldRegen = 0.43f,
        energyRegen = 0.1f,
    }
},

new Ship() {
    name = "Kalthi Armored Stinger",
    tech = 22,
    augSlots = 4,
    multipliers = new() {
        energyRegen = 0.6f,
        range = 0.3f,
    }
},

new Ship() {
    name = "Kalthi Stinger",
    tech = 22,
    augSlots = 4,
    multipliers = new() {
        energyRegen = 0.6f,
    }
},

new Ship() {
    name = "Kalthi Wrathful Stinger",
    tech = 22,
    augSlots = 4,
    multipliers = new() {
        energyRegen = 0.6f,
        damage = 0.05f,
        hostility = 0.2f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Phoenix",
    tech = 22,
    augSlots = 4,
    multipliers = new() {
        damage = 0.3f,
        range = -0.1f,
        critChance = 0.26f,
        critDamage = 0.2f,
    }
},

new Ship() {
    name = "Rajanicar'ayu",
    tech = 22,
    augSlots = 4,
    multipliers = new() {
        shieldRegen = 0.1f,
        energyRegen = 0.1f,
        critChance = 0.2f,
        critDamage = 0.3f,
    }
},

new Ship() {
    name = "Silent Night",
    tech = 22,
    augSlots = 4,
    multipliers = new() {
        damage = 0.1f,
        critChance = 0.2f,
        critDamage = 0.3f,
    }
},

new Ship() {
    name = "UrQa Vo'kii Uka Uu'Qa",
    tech = 22,
    augSlots = 4,
    multipliers = new() {
        energyUseMultiplier = -0.14f,
        damage = 0.33f,
        firingCooldownDivider = 0.21f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Vacohar'ayu",
    tech = 22,
    augSlots = 4,
    multipliers = new() {
        shieldRegen = 0.1f,
        energyRegen = 0.1f,
        energyUseMultiplier = -0.3f,
        damage = 0.3f,
    }
},

new Ship() {
    name = "Crystalline Shard",
    tech = 23,
    augSlots = 4,
    multipliers = new() {
        energy = 0.25f,
        energyRegen = 0.35f,
        damage = 0.2f,
        firingCooldownDivider = 0.1f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Empyreal Aphelion",
    tech = 23,
    augSlots = 4,
    multipliers = new() {
        shield = 0.3f,
        energy = 0.35f,
        energyUseMultiplier = 0.1f,
        damage = 0.23f,
        firingCooldownDivider = 0.4f,
    }
},

new Ship() {
    name = "Empyreal Equinox",
    tech = 23,
    augSlots = 4,
    multipliers = new() {
        shield = 0.3f,
        energy = 0.35f,
        energyUseMultiplier = 0.1f,
        damage = 0.1f,
        firingCooldownDivider = 0.35f,
    }
},

new Ship() {
    name = "Empyreal Perihelion",
    tech = 23,
    augSlots = 4,
    multipliers = new() {
        shield = 0.3f,
        energy = 0.35f,
        energyUseMultiplier = 0.1f,
        damage = 0.1f,
        firingCooldownDivider = 0.75f,
    }
},

new Ship() {
    name = "Pax Pugio",
    tech = 23,
    augSlots = 4,
    multipliers = new() {
        shieldRegen = 0.4f,
        energy = 2.25f,
        energyRegen = -0.2f,
        energyUseMultiplier = 0.15f,
        damage = 0.51f,
        firingCooldownDivider = 0.86f,
        critChance = -0.2f,
    }
},

new Ship() {
    name = "Ruined Haraka",
    tech = 23,
    augSlots = 4,
    multipliers = new() {
        shield = 0.33f,
        damage = 0.05f,
        range = 0.15f,
        critDamage = 0.82f,
    }
},

new Ship() {
    name = "Recommissioned Cadet",
    tech = 1,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Zebu Gunship",
    tech = 2,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Cadet",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Giant Volcom",
    tech = 3,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Jujuso'qii",
    tech = 3,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Oversized Zebucart",
    tech = 3,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Roswell",
    tech = 3,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
    }
},

new Ship() {
    name = "Roswell+",
    tech = 3,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
    }
},

new Ship() {
    name = "Azurite",
    tech = 4,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyRegen = -0.1f,
    }
},

new Ship() {
    name = "Frost Shard",
    tech = 4,
    augSlots = 3,
    multipliers = new() {
        range = 0.2f,
    }
},

new Ship() {
    name = "Rosburst",
    tech = 4,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
    }
},

new Ship() {
    name = "Rosburst+",
    tech = 4,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
    }
},

new Ship() {
    name = "Enforcer",
    tech = 5,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Glacial Shard",
    tech = 5,
    augSlots = 2,
    multipliers = new() {
        range = 0.2f,
    }
},

new Ship() {
    name = "Goldenboy Statue",
    tech = 5,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Oversized Wingship",
    tech = 5,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Restless Spirit",
    tech = 5,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Aquamarine",
    tech = 6,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
        shieldRegen = 0.2f,
        energyRegen = -0.1f,
    }
},

new Ship() {
    name = "Kelvin",
    tech = 6,
    augSlots = 3,
    multipliers = new() {
        range = 0.15f,
    }
},

new Ship() {
    name = "Kelvin+",
    tech = 6,
    augSlots = 3,
    multipliers = new() {
        range = 0.15f,
    }
},

new Ship() {
    name = "Oversized Helga",
    tech = 6,
    augSlots = 2,
    multipliers = new() {
        range = 0.15f,
    }
},

new Ship() {
    name = "Vazaha Prototype",
    tech = 6,
    augSlots = 3,
    multipliers = new() {
        shield = 0.27f,
        shieldRegen = 0.1f,
        energy = 0.4f,
        firingCooldownDivider = 0.05f,
    }
},

new Ship() {
    name = "Monochrome Tinge",
    tech = 7,
    augSlots = 0,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Subspace Enforcer",
    tech = 7,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Inferno",
    tech = 8,
    augSlots = 3,
    multipliers = new() {
        firingCooldownDivider = -0.05f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Inferno+",
    tech = 8,
    augSlots = 3,
    multipliers = new() {
        firingCooldownDivider = -0.05f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Rosfire",
    tech = 8,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
    }
},

new Ship() {
    name = "Rosfire+",
    tech = 8,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
    }
},

new Ship() {
    name = "Sergeant's Enforcer",
    tech = 8,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Ship() {
    name = "Absolution|Absolution_(Ship)",
    tech = 9,
    augSlots = 2,
    multipliers = new() {
        shield = 0.15f,
        shieldRegen = 0.15f,
        critChance = 0.1f,
    }
},

new Ship() {
    name = "Blaze Inferno",
    tech = 9,
    augSlots = 3,
    multipliers = new() {
        firingCooldownDivider = 0.19f,
    }
},

new Ship() {
    name = "Ragnarock",
    tech = 9,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Ship() {
    name = "Ragnarok",
    tech = 9,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Ship() {
    name = "Ragnarok+",
    tech = 9,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Ship() {
    name = "Voltage",
    tech = 9,
    augSlots = 1,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
        range = 0.5f,
    }
},

new Ship() {
    name = "Agamemnon",
    tech = 10,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Ship() {
    name = "Agamemnon+",
    tech = 10,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Ship() {
    name = "Astro-Grinch Sleigh",
    tech = 10,
    augSlots = 3,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = -0.04f,
        energyUseMultiplier = 0.15f,
        firingCooldownDivider = -0.27f,
    }
},

new Ship() {
    name = "Baby Troll",
    tech = 10,
    augSlots = 2,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Ship() {
    name = "Buccaneer's Cruiser",
    tech = 10,
    augSlots = 3,
    multipliers = new() {
        damage = 0.2f,
        hostility = 0.3f,
    }
},

new Ship() {
    name = "Constable",
    tech = 10,
    augSlots = 3,
    multipliers = new() {
        damage = 0.2f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Giant Goblin",
    tech = 10,
    augSlots = 3,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
        firingCooldownDivider = -0.05f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Hybridized Ragnarok",
    tech = 10,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.1f,
        energyRegen = 0.1f,
        damage = 0.1f,
    }
},

new Ship() {
    name = "Space Blue Beta",
    tech = 10,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Tortuga Ragnarock",
    tech = 10,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Valentine",
    tech = 10,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "The Hanged Man",
    tech = 11,
    augSlots = 3,
    multipliers = new() {
        damage = 0.44f,
        firingCooldownDivider = 0.51f,
        hostility = 0.3f,
    }
},

new Ship() {
    name = "Beta Monster",
    tech = 12,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Monkey",
    tech = 12,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.35f,
        energyRegen = 0.15f,
    }
},

new Ship() {
    name = "Tiger",
    tech = 12,
    augSlots = 3,
    multipliers = new() {
        shield = 0.44f,
        energy = 0.35f,
        energyRegen = 0.15f,
        energyUseMultiplier = -0.15f,
    }
},

new Ship() {
    name = "Troll",
    tech = 12,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Ship() {
    name = "Zebu Master",
    tech = 12,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Zebu Master+",
    tech = 12,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Big Roswell",
    tech = 13,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
    }
},

new Ship() {
    name = "Big Roswell+",
    tech = 13,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
    }
},

new Ship() {
    name = "Parsley",
    tech = 13,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.25f,
        energy = 0.4f,
        damage = 0.1f,
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "Seraph",
    tech = 13,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.15f,
        critChance = 0.1f,
    }
},

new Ship() {
    name = "Space Blue Gamma Scout",
    tech = 13,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Gnarly Troll",
    tech = 14,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Ship() {
    name = "Primal Monkey",
    tech = 14,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.35f,
        energyRegen = 0.15f,
    }
},

new Ship() {
    name = "Primal Tiger",
    tech = 14,
    augSlots = 3,
    multipliers = new() {
        shield = 0.44f,
        energy = 0.35f,
        energyRegen = 0.15f,
        energyUseMultiplier = -0.15f,
    }
},

new Ship() {
    name = "Vicar",
    tech = 14,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.15f,
        critChance = 0.1f,
    }
},

new Ship() {
    name = "Basil",
    tech = 15,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.3f,
        energy = 0.4f,
        firingCooldownDivider = 0.2f,
    }
},

new Ship() {
    name = "Space Blue Gamma",
    tech = 15,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Tortoise",
    tech = 15,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Tortoise+",
    tech = 15,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Ship() {
    name = "Bule Super Sidhe",
    tech = 16,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Chromatichrome",
    tech = 16,
    augSlots = 3,
    multipliers = new() {
        range = 0.15f,
    }
},

new Ship() {
    name = "Mzungu Fluid",
    tech = 16,
    augSlots = 3,
    multipliers = new() {
        energy = 1.5f,
    }
},

new Ship() {
    name = "Pax Latis Recta",
    tech = 16,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.3f,
        energyUseMultiplier = -0.14f,
    }
},

new Ship() {
    name = "Rackham's Parsley",
    tech = 16,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.25f,
        energy = 0.4f,
        damage = 0.1f,
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "Rock Troll",
    tech = 16,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Ship() {
    name = "Scorch's Cleft Thorn",
    tech = 16,
    augSlots = 3,
    multipliers = new() {
        damage = 0.3f,
        firingCooldownDivider = -0.05f,
    }
},

new Ship() {
    name = "Sidhe",
    tech = 16,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Sidhe+",
    tech = 16,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Warden",
    tech = 16,
    augSlots = 3,
    multipliers = new() {
        damage = 0.21f,
    }
},

new Ship() {
    name = "Porpoise",
    tech = 17,
    augSlots = 3,
    multipliers = new() {
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Porpoise+",
    tech = 17,
    augSlots = 3,
    multipliers = new() {
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Santa's Mystical Porpoise",
    tech = 17,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Shrimp",
    tech = 17,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Ship() {
    name = "Shrimp+",
    tech = 17,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Ship() {
    name = "Bygone Basilus",
    tech = 18,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
        shieldRegen = 0.3f,
        energy = 0.4f,
        damage = 0.1f,
        firingCooldownDivider = 0.2f,
    }
},

new Ship() {
    name = "Equaminizer",
    tech = 18,
    augSlots = 3,
    multipliers = new() {
        energyRegen = 0.5f,
    }
},

new Ship() {
    name = "Hybridized Shrimp",
    tech = 18,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.1f,
        energyRegen = 0.1f,
        damage = 0.1f,
    }
},

new Ship() {
    name = "Mini Delquadrakimdan",
    tech = 18,
    augSlots = 2,
    multipliers = new() {
        shieldRegen = 0.45f,
        energyRegen = 0.5f,
    }
},

new Ship() {
    name = "Bule Abadi Spectre",
    tech = 19,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Golagoay Vazaha Archtype",
    tech = 19,
    augSlots = 3,
    multipliers = new() {
        shield = 0.6f,
        shieldRegen = 0.25f,
        firingCooldownDivider = 0.15f,
    }
},

new Ship() {
    name = "Marshal",
    tech = 19,
    augSlots = 3,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Snowflake",
    tech = 19,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "UrQa Suqqa Ukuk",
    tech = 19,
    augSlots = 3,
    multipliers = new() {
        damage = 0.21f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Absconditus",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Absentis",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Bule Abadi Spectre X",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
        energyUseMultiplier = -0.3f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Equanimizer",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        energyRegen = 0.5f,
    }
},

new Ship() {
    name = "Equanimizer+",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        energyRegen = 0.5f,
    }
},

new Ship() {
    name = "Jujuso'rka",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Lion",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.35f,
        energyRegen = 0.15f,
        energyUseMultiplier = -0.14f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Reaver",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        damage = 0.3f,
    }
},

new Ship() {
    name = "Reaver+",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        damage = 0.3f,
    }
},

new Ship() {
    name = "Rosmarinus",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.44f,
        energy = 0.4f,
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "Rosmarinus+",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.44f,
        energy = 0.4f,
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "Rotting Equanimizer",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        energyRegen = 0.5f,
    }
},

new Ship() {
    name = "Sansho",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.25f,
        energy = 0.4f,
        damage = 0.1f,
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "Super Phunka",
    tech = 20,
    augSlots = 1,
    multipliers = new() {
        shield = 0.15f,
        shieldRegen = 0.45f,
        energyRegen = 0.5f,
    }
},

new Ship() {
    name = "Undead Baby Narwhal",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
        damage = 0.1f,
    }
},

new Ship() {
    name = "Zebra",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        energy = 1.03f,
        energyRegen = 0.38f,
    }
},

new Ship() {
    name = "Delquadrikamdan",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        damage = 0.3f,
        firingCooldownDivider = 0.5f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Delquadrikamdon",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        energyUseMultiplier = -0.14f,
        damage = 0.3f,
        range = 0.3f,
    }
},

new Ship() {
    name = "Evening Fury",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        firingCooldownDivider = 0.8f,
    }
},

new Ship() {
    name = "Hybridized Lion",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.1f,
        energy = 0.35f,
        energyRegen = 0.27f,
        energyUseMultiplier = -0.14f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Hybridized Zebra",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.1f,
        energy = 1.03f,
        energyRegen = 0.52f,
    }
},

new Ship() {
    name = "Pax Venaticora",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
        shieldRegen = 0.3f,
    }
},

new Ship() {
    name = "Poseidon Wave",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        shield = 0.33f,
        energy = 0.5f,
        energyRegen = 0.2f,
        damage = 0.3f,
    }
},

new Ship() {
    name = "Poseidon Wave+",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        shield = 0.33f,
        energy = 0.5f,
        energyRegen = 0.2f,
        damage = 0.3f,
    }
},

new Ship() {
    name = "Prawn",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        damage = 0.3f,
        firingCooldownDivider = 0.5f,
        critDamage = 0.3f,
    }
},

new Ship() {
    name = "Wattage",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
        energyUseMultiplier = -0.3f,
        damage = 0.3f,
    }
},

new Ship() {
    name = "Zebu Titan",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Adamantium Delquadrikamdon",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        shield = 0.33f,
        shieldRegen = 0.1f,
        energy = 0.4f,
        damage = 0.1f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Ayudhinayu",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.1f,
        energy = 0.5f,
        energyRegen = 0.32f,
    }
},

new Ship() {
    name = "Faded Delquadrikamdon",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        shield = 0.33f,
        damage = 0.3f,
    }
},

new Ship() {
    name = "Hybridized Venaticora",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
        shieldRegen = 0.43f,
        energyRegen = 0.1f,
    }
},

new Ship() {
    name = "Isvas'ayu",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.1f,
        energyRegen = 0.1f,
        critDamage = 0.69f,
    }
},

new Ship() {
    name = "Kalthi Armored Warrior",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        energyRegen = 0.33f,
        energyUseMultiplier = -0.3f,
        damage = 0.1f,
    }
},

new Ship() {
    name = "Kalthi Warrior",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        energyRegen = 0.33f,
        damage = 0.1f,
    }
},

new Ship() {
    name = "Kalthi Wrathful Warrior",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        energyRegen = 0.33f,
        damage = 0.5f,
        hostility = 0.2f,
    }
},

new Ship() {
    name = "Resistance|Resistance_(Ship)",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        energyUseMultiplier = -0.3f,
        damage = 0.3f,
        firingCooldownDivider = 0.25f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Subhatt'ayu",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.32f,
        energyRegen = 0.1f,
        energyUseMultiplier = -0.14f,
        damage = 0.1f,
    }
},

new Ship() {
    name = "Twisted Vanguard",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
        range = 0.15f,
        critChance = 0.2f,
        critDamage = 0.3f,
    }
},

new Ship() {
    name = "Unholy Venaticora",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
        shieldRegen = 0.3f,
    }
},

new Ship() {
    name = "Bisarme",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.33f,
        energy = 0.35f,
        energyRegen = 0.15f,
        damage = 0.05f,
        critChance = 0.2f,
        critDamage = 0.4f,
    }
},

new Ship() {
    name = "Cybernetic Nullifier Edge",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.66f,
        energy = 0.5f,
        energyRegen = 0.2f,
        damage = 0.62f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Empyreal Aelia",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shield = 0.3f,
        energy = 1.03f,
        energyRegen = 0.2f,
        energyUseMultiplier = 0.1f,
        firingCooldownDivider = 0.35f,
    }
},

new Ship() {
    name = "Empyreal Estelle",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shield = 0.3f,
        energy = 0.35f,
        energyUseMultiplier = 0.1f,
        damage = 0.1f,
        firingCooldownDivider = 0.35f,
    }
},

new Ship() {
    name = "Empyreal Saros",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shield = 0.3f,
        energy = 0.35f,
        energyUseMultiplier = 0.1f,
        damage = 0.1f,
        firingCooldownDivider = 0.35f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Masala",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.25f,
        energy = 0.4f,
        damage = 0.3f,
        firingCooldownDivider = 0.25f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Pax Gladius",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shield = 0.5f,
        shieldRegen = 0.4f,
        energy = 2.25f,
        energyRegen = -0.2f,
        energyUseMultiplier = 0.15f,
        damage = 0.62f,
        firingCooldownDivider = 0.32f,
        critChance = -0.2f,
    }
},

new Ship() {
    name = "Redbeard's Rogue",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shield = -0.1f,
        energyUseMultiplier = -0.14f,
        damage = 0.1f,
        critChance = 0.05f,
        critDamage = 0.3f,
    }
},

new Ship() {
    name = "Resplendent Nullifier Edge",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.66f,
        energy = 0.5f,
        energyRegen = 0.2f,
        damage = 0.62f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Zebu Freighter",
    tech = 0,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Academy Freighter",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Paximinus",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Ship() {
    name = "Bule Stealth Trader",
    tech = 4,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Bulk Trader",
    tech = 4,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Bulk Trader+",
    tech = 4,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Hybridized Paximinus",
    tech = 4,
    augSlots = 2,
    multipliers = new() {
        shieldRegen = 0.43f,
        energyRegen = 0.1f,
    }
},

new Ship() {
    name = "Asteroid Freighter",
    tech = 5,
    augSlots = 1,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Goldenboy Coin",
    tech = 5,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Goldenboy Sovereign",
    tech = 5,
    augSlots = 3,
    multipliers = new() {
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "NCC-Bulk",
    tech = 5,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Pax Christmasicus",
    tech = 5,
    augSlots = 1,
    multipliers = new() {
        shieldRegen = 0.3f,
        energyRegen = 0.07f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Rime Shard",
    tech = 5,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Santa's Special Sleigh",
    tech = 5,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Zircon",
    tech = 5,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
        shieldRegen = 0.2f,
        energyRegen = -0.1f,
    }
},

new Ship() {
    name = "Goldenboy Bar",
    tech = 6,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Goldenboy Minted Bar",
    tech = 6,
    augSlots = 3,
    multipliers = new() {
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "Bulk Trader II",
    tech = 7,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Bulk Trader II+",
    tech = 7,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "NCC-Special",
    tech = 7,
    augSlots = 3,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Paxian Prismatica",
    tech = 7,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Ship() {
    name = "Hybridized Prismatica",
    tech = 8,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.1f,
        energyRegen = 0.1f,
        damage = 0.1f,
    }
},

new Ship() {
    name = "Mini Mad Scientist",
    tech = 8,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Oversized Rosburst",
    tech = 8,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
    }
},

new Ship() {
    name = "Constable's Aid",
    tech = 10,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.2f,
        transferencePower = 0.1f,
    }
},

new Ship() {
    name = "Didus Ineptus",
    tech = 11,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Didus Ineptus+",
    tech = 11,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Oversized Rosfire",
    tech = 11,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
    }
},

new Ship() {
    name = "Elephant",
    tech = 12,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.35f,
        energyRegen = 0.15f,
        transferencePower = 0.32f,
        transferenceEfficiency = 0.1f,
    }
},

new Ship() {
    name = "Pax Celestica",
    tech = 12,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Ship() {
    name = "Serenity",
    tech = 12,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Ship() {
    name = "Hybridized Celestica",
    tech = 13,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.43f,
        energyRegen = 0.1f,
    }
},

new Ship() {
    name = "Hybridized Serenity",
    tech = 13,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.43f,
        energyRegen = 0.1f,
    }
},

new Ship() {
    name = "Weevil",
    tech = 13,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.1f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Primal Elephant",
    tech = 14,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.35f,
        energyRegen = 0.15f,
        transferencePower = 0.32f,
        transferenceEfficiency = 0.1f,
    }
},

new Ship() {
    name = "Turtle",
    tech = 14,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Turtle+",
    tech = 14,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Orca",
    tech = 16,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.15f,
    }
},

new Ship() {
    name = "Orca+",
    tech = 16,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.15f,
    }
},

new Ship() {
    name = "Stag",
    tech = 16,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.1f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Oversized Tortoise",
    tech = 17,
    augSlots = 3,
    multipliers = new() {
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Paxian Selenologica",
    tech = 17,
    augSlots = 3,
    multipliers = new() {
        damage = 0.1f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Hybridized Selenologica",
    tech = 18,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.1f,
        energyRegen = 0.1f,
        damage = 0.1f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Scarab",
    tech = 18,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.1f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Scrupling",
    tech = 18,
    augSlots = 3,
    multipliers = new() {
        shield = 0.15f,
        damage = 0.1f,
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "Golden Man",
    tech = 19,
    augSlots = 3,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.28f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Kikale Mzungu Frigate",
    tech = 19,
    augSlots = 3,
    multipliers = new() {
        energy = 2.75f,
        damage = 0.1f,
    }
},

new Ship() {
    name = "Testudo",
    tech = 19,
    augSlots = 3,
    multipliers = new() {
        energyRegen = 0.15f,
        transferencePower = 0.27f,
    }
},

new Ship() {
    name = "Apprentice's Ward",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Apprentice's Ward+",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Assault Behemoth",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        shield = 0.33f,
        energy = 0.5f,
        energyRegen = 0.2f,
        firingCooldownDivider = 0.25f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Assault Behemoth+",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        shield = 0.33f,
        energy = 0.5f,
        energyRegen = 0.2f,
        firingCooldownDivider = 0.25f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Emperor's Crown",
    tech = 20,
    augSlots = 1,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Golagoay Vazaha Archetype X",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        shield = 0.6f,
        shieldRegen = 0.5f,
        damage = 0.1f,
        firingCooldownDivider = 0.44f,
        transferencePower = 0.35f,
    }
},

new Ship() {
    name = "Pax Astronomica",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.3f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Pax Astronomica+",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.3f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Rhino",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.35f,
        energyRegen = 0.23f,
        damage = 0.1f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Unholy Pax",
    tech = 20,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.3f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Flamberge",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.28f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Hephaestus Machine",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        energyRegen = 0.32f,
        damage = 0.1f,
        transferencePower = 0.61f,
    }
},

new Ship() {
    name = "Hephaestus Machine+",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        energyRegen = 0.32f,
        damage = 0.1f,
        transferencePower = 0.61f,
    }
},

new Ship() {
    name = "Hybridized Astronomica",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.43f,
        energyRegen = 0.1f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Hybridized Rhino",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.1f,
        energy = 0.35f,
        energyRegen = 0.35f,
        damage = 0.1f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Hybridized Ward",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.1f,
        energyRegen = 0.1f,
    }
},

new Ship() {
    name = "Pax Levitas",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.3f,
        energyRegen = 0.28f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Pax Scutelogica",
    tech = 21,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.3f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Bhisajayu",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.61f,
        energyRegen = 0.1f,
        critChance = 0.2f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Dhatriayu",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.1f,
        energyRegen = 0.1f,
        damage = 0.1f,
    }
},

new Ship() {
    name = "Hybridized Scutelogica",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.43f,
        energyRegen = 0.1f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Kalthi Armored Deployer",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        energy = 1.5f,
        energyRegen = 0.6f,
    }
},

new Ship() {
    name = "Kalthi Deployer",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        energyRegen = 0.6f,
    }
},

new Ship() {
    name = "Kalthi Wrathful Deployer",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyRegen = 0.6f,
        damage = 0.05f,
        hostility = 0.2f,
        transferencePower = 0.35f,
    }
},

new Ship() {
    name = "Samgrahak'ayu",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.1f,
        energy = 0.5f,
        energyRegen = 0.69f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Twisted Nikola Support Freighter",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.2f,
        energy = 1.5f,
        energyRegen = 0.19f,
        damage = 0.1f,
        transferencePower = 0.49f,
        transferenceEfficiency = 0.03f,
    }
},

new Ship() {
    name = "Voulge",
    tech = 22,
    augSlots = 3,
    multipliers = new() {
        energy = 0.5f,
        energyRegen = 0.66f,
        transferencePower = 0.27f,
    }
},

new Ship() {
    name = "Cybernetic Nullifier Shell",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 1.0f,
        energy = 0.5f,
        energyRegen = 0.2f,
        damage = 0.62f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Empyreal Apex",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 0.46f,
        energy = 0.35f,
        energyUseMultiplier = 0.1f,
        firingCooldownDivider = 0.35f,
        critChance = 0.2f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Empyreal Ascension",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 0.21f,
        energy = 0.35f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Empyreal Zenith",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 0.1f,
        energy = 1.03f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Pax Scutum",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 1.1f,
        energy = 2.25f,
        energyRegen = -0.2f,
        energyUseMultiplier = 0.15f,
        damage = 0.35f,
        firingCooldownDivider = 0.2f,
        critChance = -0.2f,
        transferencePower = 0.32f,
        transferenceEfficiency = 0.1f,
    }
},

new Ship() {
    name = "Resplendent Nullifier Shell",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 1.0f,
        energy = 0.5f,
        energyRegen = 0.2f,
        damage = 0.62f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Ruined Kuhani",
    tech = 23,
    augSlots = 3,
    multipliers = new() {
        shieldRegen = 0.33f,
        energy = 0.5f,
        energyRegen = 0.2f,
        range = 0.15f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Academy Thatch",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Gelato",
    tech = 10,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Gelato+",
    tech = 10,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Massif",
    tech = 10,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Massif+",
    tech = 10,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Unforge",
    tech = 12,
    augSlots = 1,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Massif II",
    tech = 13,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Massif II+",
    tech = 13,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Industrial Thatch",
    tech = 15,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Thatch",
    tech = 15,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Thatch+",
    tech = 15,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Leviathan",
    tech = 16,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Leviathan+",
    tech = 16,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Behemoth",
    tech = 19,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Behemoth+",
    tech = 19,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Emperor's Behemoth",
    tech = 19,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Massif III",
    tech = 19,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Dark Freighter",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Dark Freighter+",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Singularity Sphere",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Zaphragi Ark",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Massif IV",
    tech = 21,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Dark Cyborg Freighter",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Divine Behemoth",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Merchant Navy Contriver",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Celestial Oracle",
    tech = 23,
    augSlots = 2,
    multipliers = new() {
        shield = 0.05f,
        energy = 0.25f,
        firingCooldownDivider = 0.35f,
    }
},

new Ship() {
    name = "Honey Badger",
    tech = 23,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Flamlite",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        shield = 1.3f,
        energy = 1.3f,
    }
},

new Ship() {
    name = "Pax Lyrae",
    tech = 5,
    augSlots = 2,
    multipliers = new() {
        shield = 1.5f,
        shieldRegen = 0.3f,
        energy = 1.5f,
    }
},

new Ship() {
    name = "Roscap",
    tech = 7,
    augSlots = 2,
    multipliers = new() {
        shield = 1.9f,
        energy = 1.7f,
    }
},

new Ship() {
    name = "Pax Vega",
    tech = 9,
    augSlots = 2,
    multipliers = new() {
        shield = 1.9f,
        shieldRegen = 0.3f,
        energy = 1.9f,
    }
},

new Ship() {
    name = "Earthforce Frigate",
    tech = 10,
    augSlots = 2,
    multipliers = new() {
        shield = 2.0f,
        energy = 2.88f,
        energyRegen = 0.2f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Hybridized Frigate",
    tech = 11,
    augSlots = 2,
    multipliers = new() {
        shield = 2.1f,
        shieldRegen = 0.1f,
        energy = 2.98f,
        energyRegen = 0.32f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Interdiction Frigate",
    tech = 11,
    augSlots = 2,
    multipliers = new() {
        shield = 2.1f,
        energy = 2.35f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Recon Frigate",
    tech = 11,
    augSlots = 2,
    multipliers = new() {
        shield = 2.1f,
        energy = 2.35f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Bear",
    tech = 12,
    augSlots = 2,
    multipliers = new() {
        shield = 2.4f,
        energy = 2.55f,
        energyRegen = 0.15f,
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "Earthforce Destroyer",
    tech = 13,
    augSlots = 2,
    multipliers = new() {
        shield = 2.3f,
        energy = 3.18f,
        energyRegen = 0.2f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Gareth",
    tech = 13,
    augSlots = 2,
    multipliers = new() {
        shield = 2.3f,
        energy = 2.8f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Hybridized Destroyer",
    tech = 14,
    augSlots = 2,
    multipliers = new() {
        shield = 2.4f,
        shieldRegen = 0.1f,
        energy = 3.28f,
        energyRegen = 0.32f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Primal Bear",
    tech = 14,
    augSlots = 2,
    multipliers = new() {
        shield = 2.6f,
        energy = 2.75f,
        energyRegen = 0.15f,
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "Slimeberg",
    tech = 14,
    augSlots = 2,
    multipliers = new() {
        shield = 2.4f,
        energy = 2.4f,
    }
},

new Ship() {
    name = "Battle Thatch",
    tech = 15,
    augSlots = 2,
    multipliers = new() {
        shield = 2.5f,
        energy = 2.5f,
        energyRegen = -0.34f,
        energyUseMultiplier = 0.5f,
        firingCooldownDivider = -0.3f,
        hostility = 0.5f,
    }
},

new Ship() {
    name = "Earthforce Cruiser",
    tech = 16,
    augSlots = 2,
    multipliers = new() {
        shield = 2.6f,
        energy = 3.48f,
        energyRegen = 0.2f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Gawain",
    tech = 16,
    augSlots = 2,
    multipliers = new() {
        shield = 2.6f,
        energy = 3.1f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Earthforce Battlecruiser",
    tech = 17,
    augSlots = 2,
    multipliers = new() {
        shield = 2.7f,
        energy = 3.58f,
        energyRegen = 0.2f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Hybridized Cruiser",
    tech = 17,
    augSlots = 2,
    multipliers = new() {
        shield = 2.7f,
        shieldRegen = 0.1f,
        energy = 3.58f,
        energyRegen = 0.32f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Friar's Lantern",
    tech = 18,
    augSlots = 2,
    multipliers = new() {
        shield = 2.8f,
        energy = 2.8f,
    }
},

new Ship() {
    name = "Hybridized Battlecruiser",
    tech = 18,
    augSlots = 2,
    multipliers = new() {
        shield = 2.8f,
        shieldRegen = 0.1f,
        energy = 3.68f,
        energyRegen = 0.32f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Mordred",
    tech = 18,
    augSlots = 2,
    multipliers = new() {
        shield = 2.8f,
        energy = 3.3f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Earthforce Battleship",
    tech = 19,
    augSlots = 2,
    multipliers = new() {
        shield = 2.9f,
        energy = 3.78f,
        energyRegen = 0.2f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Earthforce Overload Prototype",
    tech = 19,
    augSlots = 2,
    multipliers = new() {
        shield = 2.9f,
        energy = 3.15f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Lyceum Exploration Cruiser",
    tech = 19,
    augSlots = 2,
    multipliers = new() {
        shield = 3.23f,
        energy = 2.9f,
        energyRegen = 0.08f,
    }
},

new Ship() {
    name = "Anise",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        shield = 3.0f,
        shieldRegen = 0.25f,
        energy = 3.4f,
        damage = 0.3f,
        firingCooldownDivider = 0.56f,
    }
},

new Ship() {
    name = "Battle Sphere",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        shield = 3.0f,
        energy = 3.0f,
        energyRegen = -0.34f,
        energyUseMultiplier = 0.5f,
        damage = 0.1f,
        firingCooldownDivider = -0.12f,
        hostility = 0.5f,
    }
},

new Ship() {
    name = "Blue Photon Corvette",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        shield = 3.0f,
        energy = 3.0f,
        energyRegen = 0.2f,
        damage = -0.1f,
        firingCooldownDivider = 1.0f,
        range = 0.5f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Earthforce Dreadnought",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        shield = 3.0f,
        energy = 3.88f,
        energyRegen = 0.2f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Hybridized Battleship",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        shield = 3.0f,
        shieldRegen = 0.1f,
        energy = 3.88f,
        energyRegen = 0.32f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Kikale Mzungu Frigate X",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        shield = 3.33f,
        energy = 5.75f,
        damage = 0.1f,
    }
},

new Ship() {
    name = "Mastodon",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        shield = 3.2f,
        energy = 5.38f,
        energyRegen = 0.15f,
        energyUseMultiplier = -0.14f,
        damage = 0.3f,
    }
},

new Ship() {
    name = "Paxian Battle Frigate",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        shield = 3.0f,
        shieldRegen = 0.3f,
        energy = 3.0f,
        damage = 1.0f,
        firingCooldownDivider = -0.33f,
        critChance = 0.05f,
    }
},

new Ship() {
    name = "Trepidation Frigate",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        shield = 3.0f,
        shieldRegen = 0.2f,
        energy = 3.0f,
        damage = 0.3f,
    }
},

new Ship() {
    name = "Trepidation Turret",
    tech = 20,
    augSlots = 2,
    multipliers = new() {
        shield = 3.0f,
        energy = 3.0f,
        damage = 0.43f,
        firingCooldownDivider = 0.2f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Greenish Battleship",
    tech = 21,
    augSlots = 2,
    multipliers = new() {
        shield = 3.25f,
        energy = 3.6f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Honey Comb",
    tech = 21,
    augSlots = 2,
    multipliers = new() {
        shield = 3.25f,
        energy = 5.85f,
        energyRegen = 0.2f,
        energyUseMultiplier = -0.14f,
    }
},

new Ship() {
    name = "Hybridized Dreadnought",
    tech = 21,
    augSlots = 2,
    multipliers = new() {
        shield = 3.1f,
        shieldRegen = 0.1f,
        energy = 3.98f,
        energyRegen = 0.32f,
        range = 0.2f,
    }
},

new Ship() {
    name = "Hybridized Mastodon",
    tech = 21,
    augSlots = 2,
    multipliers = new() {
        shield = 3.3f,
        shieldRegen = 0.1f,
        energy = 5.48f,
        energyRegen = 0.27f,
        energyUseMultiplier = -0.14f,
        damage = 0.3f,
    }
},

new Ship() {
    name = "Mulligan's Zebu Titan",
    tech = 21,
    augSlots = 2,
    multipliers = new() {
        shield = 3.1f,
        energy = 3.1f,
    }
},

new Ship() {
    name = "Pax Coronae",
    tech = 21,
    augSlots = 2,
    multipliers = new() {
        shield = 3.1f,
        shieldRegen = 0.3f,
        energy = 3.1f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Red Photon Carrier",
    tech = 21,
    augSlots = 2,
    multipliers = new() {
        shield = 3.1f,
        energy = 3.6f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Red Photon Logistics Cruiser",
    tech = 21,
    augSlots = 2,
    multipliers = new() {
        shield = 3.1f,
        energy = 4.35f,
        energyRegen = 0.44f,
    }
},

new Ship() {
    name = "Red Photon Support Cruiser",
    tech = 21,
    augSlots = 2,
    multipliers = new() {
        shield = 3.54f,
        shieldRegen = 0.44f,
        energy = 3.1f,
        transferencePower = 0.21f,
    }
},

new Ship() {
    name = "Red Photon Warship",
    tech = 21,
    augSlots = 2,
    multipliers = new() {
        shield = 3.1f,
        energy = 3.1f,
        energyUseMultiplier = -0.14f,
        damage = 0.1f,
        range = 0.15f,
        critChance = 0.2f,
    }
},

new Ship() {
    name = "Zeus Throne",
    tech = 21,
    augSlots = 2,
    multipliers = new() {
        shield = 3.1f,
        shieldRegen = 0.2f,
        energy = 3.6f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Zeus Throne+",
    tech = 21,
    augSlots = 2,
    multipliers = new() {
        shield = 3.1f,
        shieldRegen = 0.2f,
        energy = 3.6f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "Antuayu",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        shield = 3.53f,
        shieldRegen = 0.1f,
        energy = 3.7f,
        energyRegen = 0.32f,
        firingCooldownDivider = 0.5f,
    }
},

new Ship() {
    name = "Hybridized Coronae",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        shield = 3.2f,
        shieldRegen = 0.43f,
        energy = 3.2f,
        energyRegen = 0.1f,
        range = 0.15f,
    }
},

new Ship() {
    name = "Kalthi Armored Commander",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        shield = 3.2f,
        energy = 3.2f,
        energyRegen = 0.33f,
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "Kalthi Commander",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        shield = 3.2f,
        energy = 3.2f,
        energyRegen = 0.33f,
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "Kalthi Wrathful Commander",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        shield = 3.2f,
        energy = 3.2f,
        energyRegen = 0.33f,
        damage = 0.2f,
        firingCooldownDivider = 0.25f,
        hostility = 0.2f,
    }
},

new Ship() {
    name = "Pax Heliosoleta",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        shield = 3.2f,
        shieldRegen = 0.3f,
        energy = 3.2f,
        energyRegen = 0.15f,
        transferencePower = 0.27f,
    }
},

new Ship() {
    name = "Pax Stratos",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        shield = 3.2f,
        shieldRegen = 0.3f,
        energy = 3.2f,
        energyUseMultiplier = -0.14f,
        firingCooldownDivider = 0.25f,
    }
},

new Ship() {
    name = "Sutaatiguruayu",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        shield = 3.2f,
        shieldRegen = 0.1f,
        energy = 3.7f,
        energyRegen = 0.32f,
    }
},

new Ship() {
    name = "Twisted Fate of Death",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        shield = 3.4f,
        energy = 3.7f,
        energyRegen = 0.2f,
        energyUseMultiplier = -0.07f,
        damage = 0.3f,
        firingCooldownDivider = 0.63f,
        critChance = 0.28f,
        critDamage = 0.45f,
    }
},

new Ship() {
    name = "Twisted Honey",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        shield = 3.53f,
        energy = 5.95f,
        energyRegen = 0.2f,
    }
},

new Ship() {
    name = "UrQa'qa Qu'ishi Qa",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        shield = 3.2f,
        energy = 4.7f,
        damage = 0.43f,
        firingCooldownDivider = 0.1f,
    }
},

new Ship() {
    name = "Vaziayu",
    tech = 22,
    augSlots = 2,
    multipliers = new() {
        shield = 4.04f,
        shieldRegen = 0.32f,
        energy = 3.2f,
        energyRegen = 0.1f,
        transferencePower = 0.1f,
    }
},

new Ship() {
    name = "Crystalline Chelonia",
    tech = 23,
    augSlots = 2,
    multipliers = new() {
        shield = 3.69f,
        shieldRegen = 0.21f,
        energy = 3.5f,
        energyRegen = 0.4f,
    }
},

new Ship() {
    name = "Empyreal Analemma",
    tech = 23,
    augSlots = 2,
    multipliers = new() {
        shield = 3.6f,
        energy = 3.65f,
        energyUseMultiplier = 0.1f,
        damage = 0.1f,
        firingCooldownDivider = 0.35f,
    }
},

new Ship() {
    name = "Empyreal Eclipse",
    tech = 23,
    augSlots = 2,
    multipliers = new() {
        shield = 3.6f,
        energy = 3.65f,
        energyUseMultiplier = 0.1f,
        damage = 0.1f,
        firingCooldownDivider = 0.69f,
    }
},

new Ship() {
    name = "Empyreal Grand Eclipse",
    tech = 23,
    augSlots = 2,
    multipliers = new() {
        shield = 4.12f,
        energy = 3.0f,
        energyUseMultiplier = 0.2f,
        damage = 0.1f,
        firingCooldownDivider = 1.03f,
        critChance = 0.07f,
        critDamage = 0.45f,
    }
},

new Ship() {
    name = "Empyreal Noctis",
    tech = 23,
    augSlots = 2,
    multipliers = new() {
        shield = 3.6f,
        shieldRegen = 0.21f,
        energy = 3.65f,
        transferencePower = 0.15f,
    }
},

new Ship() {
    name = "Empyreal Total Eclipse",
    tech = 23,
    augSlots = 2,
    multipliers = new() {
        shield = 4.12f,
        energy = 3.0f,
        energyUseMultiplier = 0.2f,
        damage = 0.1f,
        firingCooldownDivider = 0.65f,
        critChance = 0.07f,
        critDamage = 0.45f,
    }
},

new Ship() {
    name = "Pax Spatha",
    tech = 23,
    augSlots = 2,
    multipliers = new() {
        shield = 3.5f,
        shieldRegen = 0.61f,
        energy = 5.55f,
        energyRegen = -0.2f,
        energyUseMultiplier = 0.15f,
        damage = 0.35f,
        firingCooldownDivider = 0.2f,
        range = 0.4f,
        critChance = -0.2f,
    }
},

new Ship() {
    name = "Ruined Shujaa",
    tech = 23,
    augSlots = 2,
    multipliers = new() {
        shield = 4.3f,
        energy = 3.3f,
        energyUseMultiplier = -0.1f,
        firingCooldownDivider = 0.5f,
        range = 0.15f,
        critChance = 0.2f,
        critDamage = 0.95f,
    }
},

new Ship() {
    name = "Psionic Burst",
    tech = 0,
    augSlots = 0,
    multipliers = new() {
        energy = 0.5f,
    }
},

new Ship() {
    name = "Rat Kitten",
    tech = 0,
    augSlots = 0,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Rat+",
    tech = 2,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Undead Rat King",
    tech = 7,
    augSlots = 1,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Diseased Flylet",
    tech = 0,
    augSlots = 0,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Diseased Larvae",
    tech = 0,
    augSlots = 0,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Flyswatter Embryo",
    tech = 0,
    augSlots = 1,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Flyswatter Egg",
    tech = 1,
    augSlots = 1,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Flyswatter Larva",
    tech = 2,
    augSlots = 1,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Blasting Powder Flyswatter Flylet",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Flyswatter Flylet",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Maggot Master",
    tech = 3,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Flylet Master",
    tech = 4,
    augSlots = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Ship() {
    name = "Flyswatter Flyboy",
    tech = 4,
    augSlots = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},
        };
        public static List<Weapon> weapons = new() {
            // Name, Tech, Size, Damage, Range, 1 / Recoil, Elec
            new Weapon("Arcadian Laser", 0, 28, 157, 260, 1/1.2f, 446),
            new Weapon("Arcadian Pulse Gun", 0, 37, 214, 230, 1/1f, 445),
            new Weapon("Dung Pellets", 0, 2, 22, 330, 1/0.5f, 31),
            new Weapon("Fizzler", 0, 3, 38, 200, 1/0.5f, 45),
            new Weapon("Gigantic Ion Peashooter", 0, 56, 75, 375, 1/0.6f, 125),
            new Weapon("Gigantic Light Laser", 0, 32, 97, 262, 1/0.9f, 221),
            new Weapon("Gigantic Pulse Gun", 0, 60, 111, 225, 1/0.7f, 185),
            new Weapon("Ion Peashooter", 0, 14, 60, 300, 1/0.6f, 100),
            new Weapon("Ion Peashooter+", 0, 13, 63, 315, 1/0.6f, 100),
            new Weapon("IonCannon", 0, 13, 45, 500, 1/0.7f, 90),
            new Weapon("Light Laser", 0, 8, 78, 210, 1/0.9f, 177),
            new Weapon("Light Laser+", 0, 7, 81, 220, 1/0.9f, 177),
            new Weapon("Micro Ion Peashooter", 0, 7, 56, 270, 1/0.6f, 90),
            new Weapon("Micro Light Laser", 0, 4, 73, 189, 1/0.9f, 159),
            new Weapon("Micro Pulse Gun", 0, 8, 84, 162, 1/0.7f, 133),
            new Weapon("Nano Ion Peashooter", 0, 4, 55, 255, 1/0.6f, 85),
            new Weapon("Nano Light Laser", 0, 2, 71, 178, 1/0.9f, 150),
            new Weapon("Nano Pulse Gun", 0, 4, 82, 153, 1/0.7f, 125),
            new Weapon("Oversized Ion Peashooter", 0, 28, 69, 345, 1/0.6f, 114),
            new Weapon("Oversized Light Laser", 0, 16, 89, 241, 1/0.9f, 203),
            new Weapon("Oversized Pulse Gun", 0, 30, 102, 206, 1/0.7f, 170),
            new Weapon("Plasma Vents", 0, 9, 39, 400, 1/0.7f, 70),
            new Weapon("Pulse Gun", 0, 15, 89, 180, 1/0.7f, 148),
            new Weapon("Pulse Gun+", 0, 14, 93, 189, 1/0.7f, 148),
            new Weapon("Santa's Coal Shooter", 0, 1, 10, 200, 1/3f, 10),
            new Weapon("SludgeSpewer", 0, 4, 10, 200, 1/0.5f, 8),
            new Weapon("Apricot Jux", 1, 8, 65, 310, 1/2.55f, 130),
            new Weapon("Gigantic Invertoblast", 1, 76, 122, 375, 1/0.7f, 200),
            new Weapon("Gigantic Sebastapol", 1, 72, 150, 187, 1/0.6f, 163),
            new Weapon("Gigantic Torpedo", 1, 84, 575, 637, 1/2.3f, 1250),
            new Weapon("Invertoblast", 1, 19, 98, 300, 1/0.7f, 160),
            new Weapon("Invertoblast+", 1, 17, 102, 315, 1/0.7f, 160),
            new Weapon("IonBlaster", 1, 18, 76, 300, 1/0.8f, 149),
            new Weapon("Micro Invertoblast", 1, 10, 92, 270, 1/0.7f, 144),
            new Weapon("Micro Sebastapol", 1, 9, 111, 135, 1/0.6f, 117),
            new Weapon("Micro Torpedo", 1, 11, 436, 459, 1/2.3f, 900),
            new Weapon("Nano Invertoblast", 1, 5, 90, 255, 1/0.7f, 136),
            new Weapon("Oversized Invertoblast", 1, 38, 112, 345, 1/0.7f, 184),
            new Weapon("Oversized Sebastapol", 1, 36, 138, 172, 1/0.6f, 150),
            new Weapon("Oversized Torpedo", 1, 42, 529, 586, 1/2.3f, 1150),
            new Weapon("Parasitic Flare Gun", 1, 2, 10, 200, 1/1.5f, 25),
            new Weapon("Pulse Shotgun", 1, 18, 114, 80, 1/0.7f, 186),
            new Weapon("Pulse Shotgun+", 1, 16, 118, 84, 1/0.7f, 186),
            new Weapon("Sebastapol", 1, 18, 120, 150, 1/0.6f, 131),
            new Weapon("Sebastapol+", 1, 16, 126, 157, 1/0.6f, 131),
            new Weapon("Torpedo", 1, 21, 460, 510, 1/2.3f, 1000),
            new Weapon("Torpedo+", 1, 19, 483, 535, 1/2.3f, 1000),
            new Weapon("Bule Blaster", 2, 23, 137, 300, 1/0.8f, 220),
            new Weapon("Bule Craziness", 2, 29, 171, 200, 1/0.6f, 185),
            new Weapon("Faranji Gatling Laser", 2, 13, 79, 210, 1/0.5f, 125),
            new Weapon("Ganglinite MagCannon", 2, 16, 83, 400, 1/0.8f, 145),
            new Weapon("Gigantic MagCannon", 2, 76, 115, 625, 1/0.9f, 220),
            new Weapon("Gigantic Medium Laser", 2, 48, 147, 262, 1/1f, 318),
            new Weapon("Jelly's Spit Spitter", 2, 10, 10, 150, 1/0.5f, 25),
            new Weapon("MagCannon", 2, 19, 92, 500, 1/0.9f, 176),
            new Weapon("MagCannon+", 2, 17, 96, 525, 1/0.9f, 176),
            new Weapon("Medium Laser", 2, 12, 118, 210, 1/1f, 255),
            new Weapon("Medium Laser+", 2, 11, 123, 220, 1/1f, 255),
            new Weapon("Micro MagCannon", 2, 10, 87, 450, 1/0.9f, 158),
            new Weapon("Micro Medium Laser", 2, 6, 111, 189, 1/1f, 229),
            new Weapon("Mzungu Invertoblast", 2, 23, 137, 300, 1/0.8f, 220),
            new Weapon("Nano MagCannon", 2, 5, 84, 425, 1/0.9f, 149),
            new Weapon("Nano Medium Laser", 2, 3, 108, 178, 1/1f, 216),
            new Weapon("Oversized MagCannon", 2, 38, 105, 575, 1/0.9f, 202),
            new Weapon("Oversized Medium Laser", 2, 24, 135, 241, 1/1f, 293),
            new Weapon("Antimatter Device", 3, 5, 1, 100, 1/1.5f, 50),
            new Weapon("Antimatter Device+", 3, 4, 1, 115, 1/1.3f, 45),
            new Weapon("Black Hole Generator", 3, 17, 90, 400, 1/0.9f, 154),
            new Weapon("Black Hole Pulse Gun", 3, 19, 106, 240, 1/0.7f, 152),
            new Weapon("Blue Bullets Mini Alpha", 3, 18, 125, 240, 1/0.8f, 180),
            new Weapon("Bronze Thorax", 3, 28, 426, 390, 1/2f, 443),
            new Weapon("Bronze Thorax+", 3, 25, 447, 409, 1/2f, 443),
            new Weapon("C-beam", 3, 14, 108, 210, 1/1.1f, 345),
            new Weapon("C-beam+", 3, 13, 113, 220, 1/1.1f, 345),
            new Weapon("Faranji Oversized Gatling Laser", 3, 54, 116, 260, 1/0.5f, 306),
            new Weapon("Frost Shards", 3, 27, 172, 300, 1/0.9f, 273),
            new Weapon("Gigantic Bronze Thorax", 3, 112, 532, 487, 1/2f, 553),
            new Weapon("Gigantic C-beam", 3, 56, 135, 262, 1/1.1f, 431),
            new Weapon("Gigantic Squat Laser", 3, 48, 478, 137, 1/1.7f, 927),
            new Weapon("Ice Shards", 3, 23, 151, 300, 1/0.9f, 239),
            new Weapon("MagCannon Turret", 3, 23, 96, 500, 1/0.9f, 181),
            new Weapon("MagCannon Turret+", 3, 21, 100, 525, 1/0.9f, 181),
            new Weapon("Micro Bronze Thorax", 3, 14, 404, 351, 1/2f, 398),
            new Weapon("Micro C-beam", 3, 7, 102, 189, 1/1.1f, 310),
            new Weapon("Micro Squat Laser", 3, 6, 363, 99, 1/1.7f, 667),
            new Weapon("Mzungu Pulse Shotgun", 3, 27, 190, 180, 1/0.9f, 301),
            new Weapon("Nano C-beam", 3, 4, 99, 178, 1/1.1f, 293),
            new Weapon("Nano Squat Laser", 3, 3, 353, 93, 1/1.7f, 630),
            new Weapon("Oversized Bronze Thorax", 3, 56, 489, 448, 1/2f, 509),
            new Weapon("Oversized C-beam", 3, 28, 124, 241, 1/1.1f, 396),
            new Weapon("Oversized Squat Laser", 3, 24, 440, 126, 1/1.7f, 853),
            new Weapon("Pulsating Shotgun", 3, 24, 174, 180, 1/0.9f, 276),
            new Weapon("Santa's Naughty Beam", 3, 15, 116, 210, 1/1.1f, 371),
            new Weapon("Squat Laser", 3, 12, 383, 110, 1/1.7f, 742),
            new Weapon("Squat Laser+", 3, 11, 402, 115, 1/1.7f, 742),
            new Weapon("Stapleton Acid Shooter", 3, 10, 33, 320, 1/0.75f, 96),
            new Weapon("Stapleton's Acid Shooter", 3, 10, 11, 320, 1/0.75f, 32),
            new Weapon("Stemworm Syringe", 3, 2, 10, 200, 1/1.5f, 210),
            new Weapon("Vazaha Invertoblast", 3, 27, 173, 300, 1/0.9f, 274),
            new Weapon("Volcom's Mini-Pulse", 3, 29, 190, 300, 1/0.9f, 301),
            new Weapon("Volcom's Pulse", 3, 27, 190, 180, 1/0.9f, 301),
            new Weapon("Aurora Beam", 4, 17, 129, 210, 1/1.2f, 380),
            new Weapon("Aurora Bloom", 4, 38, 124, 350, 1/1.2f, 365),
            new Weapon("Bule Insanity", 4, 37, 252, 200, 1/0.7f, 268),
            new Weapon("Dung Pellets 2", 4, 11, 81, 230, 1/0.8f, 120),
            new Weapon("Faranji Gigantic Gatling Laser", 4, 148, 166, 320, 1/0.5f, 359),
            new Weapon("Fighter Pulse Gun II", 4, 28, 300, 300, 1/1.5f, 468),
            new Weapon("Frosty Shards", 4, 18, 116, 240, 1/0.8f, 257),
            new Weapon("Gigantic Heavy Tracking Laser", 4, 296, 255, 325, 1/1.1f, 723),
            new Weapon("Gigantic MagCannon II", 4, 100, 173, 625, 1/1.1f, 321),
            new Weapon("Gigantic Pulse Gun II", 4, 112, 225, 375, 1/0.9f, 351),
            new Weapon("Heavy Tracking Laser", 4, 74, 204, 260, 1/1.1f, 579),
            new Weapon("Heavy Tracking Laser+", 4, 67, 214, 273, 1/1.1f, 579),
            new Weapon("MagCannon II", 4, 25, 139, 500, 1/1.1f, 257),
            new Weapon("MagCannon II+", 4, 23, 145, 525, 1/1.1f, 257),
            new Weapon("Micro Heavy Tracking Laser", 4, 37, 193, 234, 1/1.1f, 521),
            new Weapon("Micro MagCannon II", 4, 13, 131, 450, 1/1.1f, 231),
            new Weapon("Micro Pulse Gun II", 4, 14, 170, 270, 1/0.9f, 252),
            new Weapon("Mini Shockwave", 4, 21, 155, 360, 1/0.9f, 220),
            new Weapon("Mzungu Cannon", 4, 27, 122, 500, 1/1f, 225),
            new Weapon("Mzungu Super Pulse Gun", 4, 30, 213, 400, 1/1f, 332),
            new Weapon("Nano Heavy Tracking Laser", 4, 19, 188, 221, 1/1.1f, 492),
            new Weapon("Nano MagCannon II", 4, 6, 128, 425, 1/1.1f, 218),
            new Weapon("Nano Pulse Gun II", 4, 7, 165, 255, 1/0.9f, 238),
            new Weapon("Oversized Heavy Tracking Laser", 4, 148, 234, 299, 1/1.1f, 665),
            new Weapon("Oversized MagCannon II", 4, 50, 159, 575, 1/1.1f, 295),
            new Weapon("Oversized Pulse Gun II", 4, 56, 206, 345, 1/0.9f, 323),
            new Weapon("Peach Jux", 4, 12, 100, 340, 1/2.75f, 200),
            new Weapon("Pink Aurora Beam", 4, 17, 185, 210, 1/1.2f, 382),
            new Weapon("Pulse Gun II", 4, 28, 180, 300, 1/0.9f, 281),
            new Weapon("Pulse Gun II+", 4, 25, 189, 315, 1/0.9f, 281),
            new Weapon("Blue Bullets Alpha", 5, 31, 197, 400, 1/1f, 303),
            new Weapon("Bule Invertoblast", 5, 33, 233, 300, 1/1f, 358),
            new Weapon("Bule Pulse Shotgun", 5, 33, 232, 300, 1/1f, 356),
            new Weapon("Bule Tracking Laser", 5, 27, 175, 210, 1/1f, 388),
            new Weapon("Gigantic Heavy Laser", 5, 292, 227, 487, 1/1.4f, 772),
            new Weapon("Gigantic Nova", 5, 128, 337, 100, 1/1f, 518),
            new Weapon("Heavy Laser", 5, 73, 182, 390, 1/1.4f, 618),
            new Weapon("Heavy Laser+", 5, 66, 191, 409, 1/1.4f, 618),
            new Weapon("Light of Mythos", 5, 19, 201, 210, 1/1.2f, 406),
            new Weapon("Micro Heavy Laser", 5, 37, 172, 351, 1/1.4f, 556),
            new Weapon("Micro Nova", 5, 16, 256, 72, 1/1f, 373),
            new Weapon("Mini Pulse", 5, 22, 187, 140, 1/0.9f, 261),
            new Weapon("Mzungu Oversized Pulse Gun", 5, 77, 436, 380, 1/1.3f, 838),
            new Weapon("Nano Heavy Laser", 5, 18, 167, 331, 1/1.4f, 525),
            new Weapon("Nano Nova", 5, 8, 248, 68, 1/1f, 352),
            new Weapon("Nova", 5, 32, 270, 80, 1/1f, 415),
            new Weapon("Nova+", 5, 29, 283, 84, 1/1f, 415),
            new Weapon("Oversized Heavy Laser", 5, 146, 209, 448, 1/1.4f, 710),
            new Weapon("Oversized Nova", 5, 64, 310, 92, 1/1f, 477),
            new Weapon("Particle Blaster I", 5, 31, 214, 300, 1/1f, 329),
            new Weapon("Redgrove's Thumper", 5, 38, 833, 530, 1/2.5f, 1666),
            new Weapon("Silver Thorax", 5, 36, 547, 390, 1/2.1f, 547),
            new Weapon("Surge", 5, 31, 219, 300, 1/1f, 336),
            new Weapon("Vervaardiger EM-D", 5, 33, 309, 90, 1/0.8f, 325),
            new Weapon("Ares Laser", 6, 135, 391, 440, 1/1.8f, 965),
            new Weapon("Ares Laser+", 6, 122, 410, 462, 1/1.8f, 965),
            new Weapon("Blowworm Syringe", 6, 2, 10, 200, 1/2f, 348),
            new Weapon("Bule OversizedTracking Laser", 6, 94, 407, 260, 1/1.5f, 1105),
            new Weapon("Faranji Gatling Laser II", 6, 20, 113, 210, 1/0.5f, 163),
            new Weapon("Gigantic Pulse Gun III", 6, 136, 296, 375, 1/1f, 448),
            new Weapon("Gigantic Torpedo II", 6, 152, 1032, 662, 1/2.5f, 2023),
            new Weapon("Ice Sludger", 6, 3, 25, 200, 1/2f, 40),
            new Weapon("Micro Pulse Gun III", 6, 17, 224, 270, 1/1f, 323),
            new Weapon("Micro Torpedo II", 6, 19, 783, 477, 1/2.5f, 1457),
            new Weapon("Mzungu Gigantic Pulse Gun", 6, 178, 867, 450, 1/1.8f, 1876),
            new Weapon("Nano Pulse Gun III", 6, 9, 218, 255, 1/1f, 305),
            new Weapon("Oversized Pulse Gun III", 6, 68, 272, 345, 1/1f, 412),
            new Weapon("Oversized Torpedo II", 6, 76, 949, 609, 1/2.5f, 1861),
            new Weapon("Pulse Gun III", 6, 34, 237, 300, 1/1f, 359),
            new Weapon("Pulse Gun III+", 6, 31, 248, 315, 1/1f, 359),
            new Weapon("Tinted Torpedo", 6, 42, 895, 530, 1/2.5f, 1762),
            new Weapon("Torpedo II", 6, 38, 826, 530, 1/2.5f, 1619),
            new Weapon("Torpedo II+", 6, 34, 867, 556, 1/2.5f, 1619),
            new Weapon("Vazaha Blast", 6, 37, 303, 80, 1/1f, 459),
            new Weapon("Blue Bullets Alpha Advanced", 7, 40, 224, 300, 1/1.1f, 928),
            new Weapon("Bule Big Pulse", 7, 40, 299, 300, 1/1.1f, 446),
            new Weapon("Bule Gigantic Tracking Laser", 7, 292, 622, 320, 1/1.8f, 1890),
            new Weapon("Bule Random Craziness", 7, 50, 372, 200, 1/0.8f, 383),
            new Weapon("Faranji Oversized Gatling Laser II", 7, 69, 174, 260, 1/0.5f, 308),
            new Weapon("Gigantic Golden Thorax", 7, 172, 827, 500, 1/2.2f, 795),
            new Weapon("Gigantic Huge Tracking Laser", 7, 888, 342, 550, 1/1.3f, 910),
            new Weapon("Gigantic MagCannon III", 7, 132, 260, 625, 1/1.3f, 455),
            new Weapon("Gigantic Vortex Laser", 7, 52, 453, 125, 1/1.6f, 975),
            new Weapon("Golden Thorax", 7, 43, 662, 400, 1/2.2f, 636),
            new Weapon("Golden Thorax+", 7, 39, 695, 420, 1/2.2f, 636),
            new Weapon("Huge Tracking Laser", 7, 222, 274, 440, 1/1.3f, 728),
            new Weapon("Huge Tracking Laser+", 7, 200, 287, 462, 1/1.3f, 728),
            new Weapon("MagCannon III", 7, 33, 208, 500, 1/1.3f, 364),
            new Weapon("MagCannon III+", 7, 30, 218, 525, 1/1.3f, 364),
            new Weapon("Micro Golden Thorax", 7, 22, 628, 360, 1/2.2f, 572),
            new Weapon("Micro Huge Tracking Laser", 7, 111, 259, 396, 1/1.3f, 655),
            new Weapon("Micro MagCannon III", 7, 17, 197, 450, 1/1.3f, 327),
            new Weapon("Micro Vortex Laser", 7, 7, 344, 90, 1/1.6f, 702),
            new Weapon("Molten Copper", 7, 38, 224, 450, 1/1.1f, 334),
            new Weapon("Nano Huge Tracking Laser", 7, 56, 252, 374, 1/1.3f, 618),
            new Weapon("Nano MagCannon III", 7, 8, 191, 425, 1/1.3f, 309),
            new Weapon("Nano Vortex Laser", 7, 3, 334, 85, 1/1.6f, 663),
            new Weapon("Oversized Golden Thorax", 7, 86, 761, 459, 1/2.2f, 731),
            new Weapon("Oversized Huge Tracking Laser", 7, 444, 315, 505, 1/1.3f, 837),
            new Weapon("Oversized MagCannon III", 7, 66, 239, 575, 1/1.3f, 418),
            new Weapon("Oversized Vortex Laser", 7, 26, 417, 114, 1/1.6f, 896),
            new Weapon("Smashing Shiv", 7, 37, 273, 80, 1/1f, 407),
            new Weapon("Ur Pulsegun", 7, 93, 602, 230, 1/1.4f, 1123),
            new Weapon("Vazaha Cannon", 7, 36, 220, 500, 1/1.3f, 385),
            new Weapon("Vazaha Pulse Shotgun", 7, 40, 298, 300, 1/1.1f, 444),
            new Weapon("Vervaardiger 'Berhinger I' EX", 7, 73, 501, 170, 1/0.9f, 573),
            new Weapon("Vortex Laser", 7, 13, 363, 100, 1/1.6f, 780),
            new Weapon("Vortex Laser+", 7, 12, 381, 105, 1/1.6f, 780),
            new Weapon("Bule Blaster 2", 8, 43, 319, 300, 1/1.1f, 469),
            new Weapon("Faranji Gigantic Gatling Laser II", 8, 253, 201, 320, 1/0.5f, 543),
            new Weapon("Faranji Side Blast", 8, 39, 198, 500, 1/1.2f, 341),
            new Weapon("Gigantic Jade Ion Laser", 8, 240, 848, 325, 1/2.3f, 1472),
            new Weapon("Great Vortex Laser", 8, 39, 286, 110, 1/1.4f, 1063),
            new Weapon("Jade Ion Laser", 8, 60, 679, 260, 1/2.3f, 1178),
            new Weapon("Jade Ion Laser+", 8, 54, 712, 273, 1/2.3f, 1178),
            new Weapon("Micro Jade Ion Laser", 8, 30, 644, 234, 1/2.3f, 1060),
            new Weapon("Nano Jade Ion Laser", 8, 15, 626, 221, 1/2.3f, 1001),
            new Weapon("Oversized Jade Ion Laser", 8, 120, 780, 299, 1/2.3f, 1354),
            new Weapon("Plum Jux", 8, 12, 170, 380, 1/2.1f, 340),
            new Weapon("Shockwave", 8, 100, 705, 500, 1/1.7f, 1295),
            new Weapon("Ariba Torpedo", 9, 49, 1073, 550, 1/2.7f, 1987),
            new Weapon("Bule Random Insanity", 9, 58, 480, 200, 1/0.9f, 484),
            new Weapon("Gigantic MagCannon IV", 9, 152, 306, 625, 1/1.4f, 520),
            new Weapon("Jade Thorax", 9, 53, 828, 410, 1/2.3f, 766),
            new Weapon("MagCannon IV", 9, 38, 246, 500, 1/1.4f, 416),
            new Weapon("MagCannon IV+", 9, 34, 258, 525, 1/1.4f, 416),
            new Weapon("Oversized MagCannon IV", 9, 76, 282, 575, 1/1.4f, 478),
            new Weapon("Particle Blaster II", 9, 43, 340, 300, 1/1.2f, 492),
            new Weapon("Semi Big Pulse", 9, 44, 347, 300, 1/1.2f, 502),
            new Weapon("Armageddon Laser", 10, 291, 390, 440, 1/1.5f, 975),
            new Weapon("Armageddon Laser+", 10, 262, 409, 462, 1/1.5f, 975),
            new Weapon("Baby Troll Laser", 10, 144, 552, 390, 1/1.9f, 1115),
            new Weapon("Blue Bullets Beta", 10, 46, 323, 400, 1/1.2f, 461),
            new Weapon("Condemned Jade Ion Laser", 10, 228, 507, 440, 1/2.2f, 1646),
            new Weapon("Faranji Gatling Laser III", 10, 33, 130, 210, 1/0.5f, 236),
            new Weapon("Gigantic Pulsification", 10, 184, 493, 225, 1/1.2f, 705),
            new Weapon("Gremcannon", 10, 29, 65, 240, 1/1.3f, 98),
            new Weapon("Hairsprayer", 10, 41, 172, 500, 1/1.4f, 286),
            new Weapon("Ice Cannon", 10, 43, 272, 500, 1/1.4f, 453),
            new Weapon("Micro Armageddon Laser", 10, 146, 369, 396, 1/1.5f, 877),
            new Weapon("Micro Pulsification", 10, 23, 374, 162, 1/1.2f, 507),
            new Weapon("Mzungu Blackhole Generator", 10, 50, 2, 300, 1/1.2f, 100),
            new Weapon("Mzungu Great Sebastapol", 10, 63, 630, 150, 1/1f, 630),
            new Weapon("Mzungu Greatest Sebastapol", 10, 105, 855, 170, 1/1.1f, 950),
            new Weapon("Nano Armageddon Laser", 10, 73, 359, 374, 1/1.5f, 828),
            new Weapon("Nano Pulsification", 10, 12, 364, 153, 1/1.2f, 479),
            new Weapon("Oversized Armageddon Laser", 10, 582, 448, 505, 1/1.5f, 1121),
            new Weapon("Oversized Pulsification", 10, 92, 454, 206, 1/1.2f, 648),
            new Weapon("Pulsification", 10, 46, 395, 180, 1/1.2f, 564),
            new Weapon("Pulsification+", 10, 41, 414, 189, 1/1.2f, 564),
            new Weapon("Sawed Off", 10, 48, 414, 180, 1/1.2f, 591),
            new Weapon("Sawed Off+", 10, 43, 434, 189, 1/1.2f, 591),
            new Weapon("Seer's Blinder", 10, 2, 10, 150, 1/2f, 100),
            new Weapon("Suicidal Tendency", 10, 54, 603, 90, 1/1f, 603),
            new Weapon("Acolyte's Plasma Bore", 11, 54, 532, 300, 1/1.4f, 749),
            new Weapon("Faranji Flower", 11, 80, 444, 550, 1/1.7f, 808),
            new Weapon("Faranji Oversized Gatling Laser III", 11, 93, 213, 260, 1/0.5f, 348),
            new Weapon("Gigantic Torpedo III", 11, 224, 1532, 700, 1/2.8f, 2736),
            new Weapon("MagCannon V", 11, 45, 297, 500, 1/1.5f, 486),
            new Weapon("MagCannon V+", 11, 41, 309, 525, 1/1.5f, 486),
            new Weapon("Micro Torpedo III", 11, 28, 1163, 504, 1/2.8f, 1970),
            new Weapon("Mzungu Big Pulse", 11, 90, 751, 330, 1/1.6f, 1175),
            new Weapon("Oversized Torpedo III", 11, 112, 1409, 644, 1/2.8f, 2517),
            new Weapon("Torpedo III", 11, 56, 1226, 560, 1/2.8f, 2189),
            new Weapon("Torpedo III+", 11, 50, 1287, 588, 1/2.8f, 2189),
            new Weapon("Vervaardiger EM-U", 11, 53, 585, 90, 1/1f, 579),
            new Weapon("Banana Jux", 12, 24, 250, 380, 1/2.5f, 500),
            new Weapon("Bule Chaotic Craziness", 12, 71, 630, 200, 1/1f, 617),
            new Weapon("Crimson Fist", 12, 135, 2606, 770, 1/3.4f, 7619),
            new Weapon("Crimson Fist+", 12, 122, 2736, 808, 1/3.4f, 7619),
            new Weapon("Faranji Blossom", 12, 51, 390, 300, 1/1.6f, 629),
            new Weapon("Faranji Gigantic Gatling Laser III", 12, 281, 265, 320, 1/0.5f, 485),
            new Weapon("Gigantic Crimson Fist", 12, 540, 3257, 962, 1/3.4f, 9523),
            new Weapon("Light of Peace", 12, 30, 409, 210, 1/1.8f, 715),
            new Weapon("Light of Truce", 12, 69, 692, 230, 1/2f, 1344),
            new Weapon("Micro Crimson Fist", 12, 68, 2472, 693, 1/3.4f, 6857),
            new Weapon("Monkey Cannon", 12, 78, 389, 550, 1/1.7f, 697),
            new Weapon("Mzungu Oversized Pulse", 12, 95, 836, 330, 1/1.7f, 1290),
            new Weapon("Oversized Crimson Fist", 12, 270, 2996, 885, 1/3.4f, 8761),
            new Weapon("Super Ice Sludger", 12, 30, 50, 200, 1/1.2f, 125),
            new Weapon("Troll Laser", 12, 163, 634, 390, 1/2f, 1231),
            new Weapon("Vazaha Twit", 12, 57, 741, 180, 1/1.6f, 1029),
            new Weapon("Bule Chaotic Insanity", 13, 75, 726, 200, 1/1.1f, 704),
            new Weapon("Faranji Paragon", 13, 124, 804, 380, 1/2.2f, 1595),
            new Weapon("Gigantic Hunleyite", 13, 236, 2042, 775, 1/3.1f, 4695),
            new Weapon("Heavenly Laser", 13, 34, 462, 210, 1/1.8f, 792),
            new Weapon("Hunleyite", 13, 59, 1634, 620, 1/3.1f, 3756),
            new Weapon("Hunleyite+", 13, 53, 1715, 651, 1/3.1f, 3756),
            new Weapon("MagCannon VI", 13, 50, 346, 500, 1/1.6f, 549),
            new Weapon("MagCannon VI+", 13, 45, 362, 525, 1/1.6f, 549),
            new Weapon("Micro Hunleyite", 13, 30, 1550, 558, 1/3.1f, 3380),
            new Weapon("Mzungu Gigantic Pulse", 13, 139, 1256, 380, 1/2.1f, 2150),
            new Weapon("Oversized Hunleyite", 13, 118, 1879, 713, 1/3.1f, 4319),
            new Weapon("Particle Blaster III", 13, 55, 482, 300, 1/1.4f, 660),
            new Weapon("Rackham's Bigger Pulse", 13, 101, 924, 330, 1/1.8f, 1406),
            new Weapon("Vervaardiger 'Berhinger II' EX-U", 13, 109, 945, 170, 1/1.2f, 1019),
            new Weapon("Bule Blaster 3", 14, 64, 545, 300, 1/1.4f, 736),
            new Weapon("Corundum Thorax", 14, 81, 1318, 430, 1/2.6f, 1116),
            new Weapon("Gnarly Troll Laser", 14, 182, 750, 390, 1/2.2f, 1402),
            new Weapon("Lance", 14, 125, 627, 470, 1/2.2f, 774),
            new Weapon("Micro Really Big Laser", 14, 167, 471, 396, 1/1.8f, 1035),
            new Weapon("Nano Really Big Laser", 14, 84, 458, 374, 1/1.8f, 977),
            new Weapon("Oversized Really Big Laser", 14, 668, 571, 505, 1/1.8f, 1322),
            new Weapon("Primal Monkey Cannon", 14, 111, 328, 500, 1/1.6f, 512),
            new Weapon("Really Big Laser", 14, 334, 497, 440, 1/1.8f, 1150),
            new Weapon("Really Big Laser+", 14, 301, 521, 462, 1/1.8f, 1150),
            new Weapon("Topaz Thorax", 14, 72, 1162, 430, 1/2.6f, 984),
            new Weapon("Basil Bacteria Blaster", 15, 81, 653, 400, 1/1.5f, 874),
            new Weapon("Blacklight", 15, 121, 381, 90, 1/1.4f, 692),
            new Weapon("Blue Bullets Gamma", 15, 58, 477, 400, 1/1.5f, 636),
            new Weapon("Blue Bullets Omega", 15, 70, 574, 400, 1/1.5f, 765),
            new Weapon("Defender Beam MkIII", 15, 74, 460, 350, 1/2f, 760),
            new Weapon("Delayed Blast Hunleyite", 15, 135, 2936, 700, 1/3.4f, 7249),
            new Weapon("Equalazer", 15, 121, 318, 350, 1/1.4f, 578),
            new Weapon("Equaray", 15, 138, 360, 350, 1/1.4f, 654),
            new Weapon("Faranji Flower Power", 15, 100, 384, 550, 1/2.1f, 2336),
            new Weapon("Fist of Light", 15, 69, 1907, 630, 1/3.2f, 4237),
            new Weapon("Globule Smasher", 15, 70, 637, 300, 1/1.5f, 849),
            new Weapon("Gremconjuror", 15, 39, 79, 400, 1/1.6f, 110),
            new Weapon("Hyper Nova", 15, 70, 765, 80, 1/1.5f, 1020),
            new Weapon("Impulse", 15, 63, 570, 300, 1/1.5f, 760),
            new Weapon("MagCannon VII", 15, 56, 420, 500, 1/1.8f, 646),
            new Weapon("MagCannon VII+", 15, 50, 441, 525, 1/1.8f, 646),
            new Weapon("McCoy's Bubble Splatterer", 15, 67, 810, 300, 1/1.7f, 1080),
            new Weapon("Rackham's Bigger MagCannon", 15, 138, 716, 630, 1/2.2f, 1376),
            new Weapon("Shattering Hunyelite", 15, 142, 3083, 700, 1/3.4f, 7612),
            new Weapon("Super Nova", 15, 58, 637, 80, 1/1.5f, 849),
            new Weapon("Vazaha Blackhole Generator", 15, 65, 8, 325, 1/1.8f, 400),
            new Weapon("Warden Sidearm", 15, 87, 540, 350, 1/2f, 892),
            new Weapon("Zazatamzu Tra", 15, 69, 470, 350, 1/2.3f, 863),
            new Weapon("Greater Vortex Laser", 16, 294, 537, 110, 1/1.9f, 1712),
            new Weapon("Jade Quark Laser", 16, 120, 972, 390, 1/2.8f, 1285),
            new Weapon("Rock Troll Laser", 16, 201, 873, 390, 1/2.4f, 1574),
            new Weapon("Sleet Sludger", 16, 39, 561, 140, 1/1.3f, 626),
            new Weapon("The Fast and the Pulsius", 16, 124, 712, 440, 1/1.6f, 1040),
            new Weapon("Vervaardiger EM-T", 16, 76, 954, 90, 1/1.2f, 900),
            new Weapon("Defender Beam MkIV", 17, 82, 512, 350, 1/2.1f, 816),
            new Weapon("Gigo Laser", 17, 134, 325, 470, 1/1.5f, 570),
            new Weapon("Improved Massive Defensive Tracking Laser", 17, 944, 1434, 700, 1/3.2f, 3870),
            new Weapon("Oversized Gigo Laser", 17, 308, 693, 440, 1/2f, 1519),
            new Weapon("Particle Blaster IV", 17, 68, 638, 300, 1/1.6f, 828),
            new Weapon("Vervaardiger 'Berhinger III' EX-T", 17, 134, 1299, 170, 1/1.4f, 1348),
            new Weapon("Capital Light of Peace", 18, 143, 301, 470, 1/1.7f, 741),
            new Weapon("Faranji Gatling Laser X", 18, 43, 188, 210, 1/0.5f, 216),
            new Weapon("Levasseur's Large Pulse", 18, 129, 1430, 330, 1/2.2f, 2037),
            new Weapon("MagCannon VIII", 18, 64, 514, 500, 1/2f, 755),
            new Weapon("MagCannon VIII+", 18, 58, 538, 525, 1/2f, 755),
            new Weapon("More Molten Copper", 18, 72, 642, 400, 1/1.7f, 823),
            new Weapon("Morgan's Explosive Pulse", 18, 129, 645, 330, 1/2.1f, 2449),
            new Weapon("Omega Beam", 18, 85, 668, 530, 1/2.6f, 767),
            new Weapon("Reaver Laser", 18, 242, 675, 390, 1/2.3f, 1293),
            new Weapon("Super Duper Ice Sludger", 18, 45, 280, 200, 1/1.4f, 560),
            new Weapon("Unt Faranji Gatling X", 18, 210, 245, 260, 1/0.5f, 352),
            new Weapon("Bule Blaster 4", 19, 135, 1139, 330, 1/2f, 1601),
            new Weapon("Damaged Nemesis Pulse Cannon", 19, 186, 1372, 500, 1/2.3f, 2170),
            new Weapon("Golagoay Vazaha Big Pulse", 19, 85, 1022, 300, 1/1.9f, 1293),
            new Weapon("Venusian Jackhammer", 19, 34, 668, 60, 1/1.5f, 676),
            new Weapon("Venusian MagCannon", 19, 152, 938, 830, 1/2.8f, 1699),
            new Weapon("Venusian Pulse Gun", 19, 74, 649, 400, 1/1.7f, 821),
            new Weapon("Venusian Ray", 19, 97, 643, 350, 1/2.3f, 990),
            new Weapon("Zazatamzu Katur", 19, 82, 594, 350, 1/2.6f, 1016),
            new Weapon("Anise Energy Rocket", 20, 168, 898, 330, 1/2.3f, 3325),
            new Weapon("Brutal Thorax", 20, 245, 2871, 560, 1/3.3f, 2760),
            new Weapon("Bule Abadi Blaster", 20, 88, 897, 300, 1/1.8f, 1121),
            new Weapon("Bule Blackhole Generator", 20, 80, 16, 350, 1/2.4f, 800),
            new Weapon("Dark Fist", 20, 87, 2406, 660, 1/3.5f, 4935),
            new Weapon("Greminvoker", 20, 49, 92, 400, 1/1.8f, 119),
            new Weapon("Hephaestus' Blazing Mallet", 20, 93, 606, 350, 1/2.3f, 918),
            new Weapon("Hephaestus' Flashing Mallet", 20, 93, 606, 350, 1/2.3f, 918),
            new Weapon("Ice Laser", 20, 134, 721, 210, 1/2.1f, 1201),
            new Weapon("Kalos Anthos Pulse Cannon", 20, 101, 828, 300, 1/1.6f, 1035),
            new Weapon("Lion V1 Bomb", 20, 216, 2187, 190, 1/1.9f, 2102),
            new Weapon("Lion V2 Rocket", 20, 199, 2795, 680, 1/3.6f, 5375),
            new Weapon("Lion V3 Rocket", 20, 251, 1762, 680, 1/3.6f, 5533),
            new Weapon("Mad Thorax", 20, 94, 1548, 450, 1/2.9f, 1190),
            new Weapon("Mercurian Disentegrator", 20, 65, 1004, 60, 1/1.7f, 1140),
            new Weapon("Mercurian Emission", 20, 109, 711, 350, 1/2.3f, 1077),
            new Weapon("Mercurian MagCannon", 20, 186, 1172, 830, 1/2.9f, 2092),
            new Weapon("Mercurian Pulse Gun", 20, 151, 1328, 330, 1/2.1f, 1844),
            new Weapon("Midas Touch", 20, 78, 1859, 360, 1/2.6f, 1733),
            new Weapon("Nemesis Heavy Pulse Cannon", 20, 437, 2811, 600, 1/3.2f, 5019),
            new Weapon("Nemesis Pulse Cannon", 20, 209, 1590, 500, 1/2.4f, 2484),
            new Weapon("Panther Paws", 20, 58, 698, 140, 1/1.6f, 793),
            new Weapon("Primal Lion V2 Rocket", 20, 216, 2979, 680, 1/3.6f, 5728),
            new Weapon("Primal Panther Paws", 20, 63, 759, 140, 1/1.6f, 862),
            new Weapon("Ruination Pulse Cannon", 20, 209, 1473, 380, 1/2.2f, 2301),
            new Weapon("Shorted Zeus Bolt", 20, 75, 702, 350, 1/2.7f, 780),
            new Weapon("Smashing Tusks", 20, 84, 828, 80, 1/1.6f, 1035),
            new Weapon("Solarblast Pulse Cannon", 20, 97, 984, 300, 1/1.8f, 1257),
            new Weapon("Solarlance Pulse Cannon", 20, 469, 2424, 600, 1/2.9f, 4427),
            new Weapon("Stygian Fist", 20, 227, 4511, 830, 1/4f, 11566),
            new Weapon("Titan Laser", 20, 73, 474, 350, 1/2.3f, 718),
            new Weapon("Titan Laser+", 20, 65, 497, 367, 1/2.3f, 718),
            new Weapon("Titan Laser+2", 20, 58, 521, 385, 1/2.3f, 718),
            new Weapon("Titan MagCannon", 20, 124, 868, 630, 1/2.9f, 1550),
            new Weapon("Titan MagCannon+", 20, 112, 911, 661, 1/2.9f, 1550),
            new Weapon("Titan MagCannon+2", 20, 100, 954, 693, 1/2.9f, 1550),
            new Weapon("Titan Pulse Gun", 20, 139, 1178, 380, 1/2.4f, 1840),
            new Weapon("Titan Pulse Gun+", 20, 125, 1236, 399, 1/2.4f, 1840),
            new Weapon("Titan Pulse Gun+2", 20, 113, 1295, 418, 1/2.4f, 1840),
            new Weapon("Titan Torpedo", 20, 156, 2519, 750, 1/3.8f, 4844),
            new Weapon("Titan Torpedo+", 20, 140, 2644, 787, 1/3.8f, 4844),
            new Weapon("Unt Faranji Paragon", 20, 125, 852, 550, 1/2.4f, 1352),
            new Weapon("Amped Chain Lightning", 21, 214, 1382, 440, 1/3.9f, 2860),
            new Weapon("Amped Jupiter Bolt", 21, 214, 1438, 390, 1/3.3f, 1746),
            new Weapon("Amped Zeus Bolt", 21, 155, 1339, 390, 1/3.3f, 1625),
            new Weapon("Amplified Jupiter Arc Lightning", 21, 230, 1484, 440, 1/3.9f, 3071),
            new Weapon("Ball Lightning", 21, 249, 571, 390, 1/2.3f, 1485),
            new Weapon("Bule Outbreak", 21, 122, 1227, 300, 1/1.8f, 1514),
            new Weapon("Captain Kidd Blaster", 21, 217, 1702, 500, 1/2.5f, 2626),
            new Weapon("Chain Lightning", 21, 223, 921, 440, 1/3.9f, 2859),
            new Weapon("Dark Ion Laser", 21, 114, 759, 350, 1/2.4f, 1131),
            new Weapon("Flaming SnowCannon", 21, 179, 1146, 830, 1/3f, 2025),
            new Weapon("Hephaestus' Blazing Hammer", 21, 96, 966, 350, 1/2.8f, 1055),
            new Weapon("Hephaestus' Blazing Maul", 21, 114, 531, 350, 1/2.4f, 1130),
            new Weapon("Hephaestus' Blazing Striker", 21, 114, 569, 350, 1/2.4f, 1284),
            new Weapon("Hephaestus' Flashing Hammer", 21, 96, 966, 350, 1/2.8f, 1055),
            new Weapon("Hephaestus' Flashing Maul", 21, 114, 531, 350, 1/2.4f, 1130),
            new Weapon("Hephaestus' Flashing Striker", 21, 114, 569, 350, 1/2.4f, 1284),
            new Weapon("Jupiter Arc Lightning", 21, 239, 989, 440, 1/3.9f, 3070),
            new Weapon("Jupiter Radial Lightning", 21, 348, 675, 390, 1/2.3f, 1756),
            new Weapon("MagCannon IX", 21, 73, 612, 500, 1/2.2f, 861),
            new Weapon("MagCannon IX+", 21, 66, 642, 525, 1/2.2f, 861),
            new Weapon("Massif Torch", 21, 0, 20, 30, 1/0.1f, 60),
            new Weapon("Nectar Torch", 21, 25, 20, 30, 1/0.1f, 60),
            new Weapon("Prometheus' Death Trebuchet", 21, 78, 642, 500, 1/2.2f, 924),
            new Weapon("Really Big Lightning Bolt", 21, 580, 321, 510, 1/1.9f, 1328),
            new Weapon("Singular Jupiter Bolt", 21, 103, 433, 260, 1/1.8f, 516),
            new Weapon("Singular Zeus Bolt", 21, 53, 403, 260, 1/1.8f, 480),
            new Weapon("Smashing Cestus", 21, 94, 975, 80, 1/1.7f, 1203),
            new Weapon("Solarian Beam", 21, 105, 703, 350, 1/2.4f, 1047),
            new Weapon("Solarian MagCannon", 21, 179, 1151, 830, 1/3f, 2026),
            new Weapon("Solarian Pulse Gun", 21, 201, 1751, 380, 1/2.5f, 2702),
            new Weapon("Solarian Pulverizer", 21, 62, 1012, 60, 1/1.8f, 1135),
            new Weapon("Vervaardiger EM-X", 21, 102, 1422, 90, 1/1.4f, 1281),
            new Weapon("Vulcan's Blazing Impact", 21, 122, 571, 350, 1/2.4f, 1215),
            new Weapon("Vulcan's Blazing Malleus", 21, 122, 815, 350, 1/2.4f, 1214),
            new Weapon("Vulcan's Blazing Percussor", 21, 122, 611, 350, 1/2.4f, 1379),
            new Weapon("Vulcan's Flashing Impact", 21, 122, 571, 350, 1/2.4f, 1215),
            new Weapon("Zeus Bolt", 21, 89, 852, 350, 1/2.8f, 931),
            new Weapon("Zeus Lightning Torpedo", 21, 259, 1914, 830, 1/4f, 7269),
            new Weapon("Antu Zakti", 22, 145, 1378, 400, 1/2.2f, 1718),
            new Weapon("Antu Zaktisamvita", 22, 156, 1378, 400, 1/2.2f, 1718),
            new Weapon("Cara Zuladur'ara", 22, 212, 1042, 730, 1/2.6f, 1608),
            new Weapon("Cara Zuladura", 22, 186, 965, 730, 1/2.6f, 1489),
            new Weapon("Corrupted Cyborg Emission", 22, 299, 1440, 260, 1/3.1f, 2903),
            new Weapon("Corrupted Cyborg Thorax", 22, 110, 1812, 460, 1/3f, 1352),
            new Weapon("Dark Wave", 22, 226, 1009, 380, 1/2.6f, 4101),
            new Weapon("Faded Omega Laser", 22, 248, 2178, 440, 1/4f, 2927),
            new Weapon("Flicker Clench", 22, 79, 1883, 370, 1/2.7f, 1703),
            new Weapon("Fractal Beam", 22, 93, 947, 350, 1/2.9f, 1018),
            new Weapon("Gigantic Solarian MagCannon", 22, 419, 1564, 1000, 1/3.4f, 3103),
            new Weapon("Gigantic Solarian Pulse Gun", 22, 472, 2583, 600, 1/3.1f, 4500),
            new Weapon("Gigantic Solarian Pulverizer", 22, 472, 3846, 270, 1/3.4f, 6700),
            new Weapon("Hazardous Psycho Nuclear Burst", 22, 137, 1435, 300, 1/1.9f, 1750),
            new Weapon("Hazardous Psycho Nuclear Burst+", 22, 123, 1505, 315, 1/1.9f, 1750),
            new Weapon("Light of War", 22, 78, 513, 370, 1/2.2f, 683),
            new Weapon("MagCannon X", 22, 74, 614, 500, 1/2.2f, 852),
            new Weapon("Omega Laser", 22, 167, 1480, 390, 1/3.4f, 1768),
            new Weapon("Paxian Purifier", 22, 186, 1104, 630, 1/2.8f, 1960),
            new Weapon("Quantum Cannon", 22, 209, 1869, 380, 1/2.6f, 2849),
            new Weapon("Smashing Talon", 22, 105, 1072, 80, 1/1.7f, 1307),
            new Weapon("Solarian Nova", 22, 255, 1300, 90, 1/2.6f, 5284),
            new Weapon("Spiral Surge", 22, 228, 695, 510, 1/2.3f, 1245),
            new Weapon("Twisted Torch", 22, 25, 20, 30, 1/0.1f, 60),
            new Weapon("Vigorous Clench", 22, 79, 1883, 370, 1/2.7f, 1703),
            new Weapon("Vyakula Zakti", 22, 44, 153, 380, 1/1.8f, 170),
            new Weapon("Zazatamzu Pajca", 22, 108, 824, 350, 1/2.9f, 1342),
            new Weapon("Celestial Particle Cannon", 23, 234, 1464, 380, 1/2.9f, 7849),
            new Weapon("Celestial Wither", 23, 240, 2333, 260, 1/4.1f, 3085),
            new Weapon("Empyreal Pulse Cannon", 23, 234, 2563, 380, 1/2.9f, 3859),
            new Weapon("Fallen Secondary Desolation Beam", 23, 551, 3660, 320, 1/5f, 5532),
            new Weapon("Fleeting Strikes", 23, 310, 1656, 110, 1/3.2f, 3285),
            new Weapon("Imperiled Fractal Beam", 23, 104, 1080, 350, 1/3f, 1142),
            new Weapon("Imperiled Quantum Cannon", 23, 234, 2068, 380, 1/2.6f, 3114),
            new Weapon("Imperiled Spiral Surge", 23, 255, 800, 510, 1/2.4f, 1410),
            new Weapon("Lustrous Focused Ordnance Assemblage", 23, 552, 3078, 600, 1/3.2f, 5297),
            new Weapon("Pretty Spray", 23, 64, 348, 530, 1/2f, 433),
            new Weapon("Red Bullets Alpha", 23, 182, 669, 200, 1/2.1f, 3504),
            new Weapon("Super Molten Copper", 24, 163, 1339, 440, 1/2.3f, 1771),
            new Weapon("Basic Welding Beam", 1, 4, 71, 90, 1/1f, 211),
            new Weapon("Zobitan Beam", 2, 14, 88, 210, 1/1f, 238),
            new Weapon("Urqa'Qii", 3, 22, 77, 500, 1/1f, 167),
            new Weapon("Heat Pulse", 4, 26, 94, 300, 1/0.8f, 169),
            new Weapon("Molten Splash", 4, 17, 83, 210, 1/1.2f, 306),
            new Weapon("Orange Aurora Beam", 4, 17, 148, 210, 1/1.2f, 305),
            new Weapon("Fire Cannon", 5, 30, 111, 500, 1/1.1f, 233),
            new Weapon("Vulcanite Magma Pulse", 5, 29, 141, 300, 1/1f, 250),
            new Weapon("Immolation", 6, 40, 234, 90, 1/0.8f, 304),
            new Weapon("Incineration", 6, 43, 252, 90, 1/0.8f, 328),
            new Weapon("Molten Chain", 6, 21, 112, 210, 1/1.3f, 419),
            new Weapon("Vulcanite Bigger Magma Pulse", 7, 67, 279, 330, 1/1.2f, 534),
            new Weapon("Vulcanite Fire Spray", 7, 38, 194, 300, 1/1.1f, 334),
            new Weapon("Ray of Mythos", 8, 88, 347, 390, 1/2f, 618),
            new Weapon("Urqa'ka", 9, 38, 171, 500, 1/1.4f, 334),
            new Weapon("Condemned Immolation", 10, 62, 435, 90, 1/1f, 543),
            new Weapon("Fire Beam", 10, 59, 277, 230, 1/1.7f, 769),
            new Weapon("Fire Bolt", 10, 28, 181, 230, 1/0.9f, 238),
            new Weapon("Searing Beam", 10, 35, 224, 210, 1/1.5f, 560),
            new Weapon("Seer's Fire", 10, 21, 696, 100, 1/2.2f, 1031),
            new Weapon("Jack 'o Lantern Thorax", 11, 60, 687, 420, 1/2.5f, 708),
            new Weapon("Cremater", 12, 70, 486, 90, 1/1f, 595),
            new Weapon("Tiger Breath", 12, 57, 393, 90, 1/1f, 481),
            new Weapon("Burning Petals", 13, 82, 280, 550, 1/1.7f, 570),
            new Weapon("Conflagrater", 14, 131, 855, 100, 1/1.3f, 1141),
            new Weapon("Great Immolation", 14, 69, 507, 150, 1/1.1f, 562),
            new Weapon("Hell Fire", 14, 60, 354, 300, 1/1.4f, 552),
            new Weapon("Hell Raiser", 14, 67, 397, 300, 1/1.4f, 619),
            new Weapon("Primal Tiger Breath", 14, 69, 516, 90, 1/1.1f, 620),
            new Weapon("Calcinator", 16, 145, 999, 100, 1/1.4f, 1869),
            new Weapon("Death Heated Over", 16, 74, 488, 300, 1/1.6f, 943),
            new Weapon("Death Warmed Over", 16, 65, 427, 300, 1/1.6f, 825),
            new Weapon("Reach of Prometheus", 16, 93, 287, 470, 1/1.9f, 679),
            new Weapon("Scorch's Immolation", 16, 145, 999, 100, 1/1.4f, 1869),
            new Weapon("Seer's Fiery Fire", 16, 137, 1008, 100, 1/2.8f, 1333),
            new Weapon("Snipers Fire", 16, 73, 481, 300, 1/1.6f, 930),
            new Weapon("Prometheus' Thorax", 17, 83, 956, 440, 1/2.8f, 1133),
            new Weapon("Uu Quu", 17, 66, 288, 300, 1/1.7f, 767),
            new Weapon("Doomed Great Immolation", 18, 110, 807, 90, 1/1.3f, 1334),
            new Weapon("Jelly Laser", 18, 149, 675, 350, 1/2.6f, 895),
            new Weapon("Plasmite Laser", 18, 85, 388, 210, 1/2.2f, 1085),
            new Weapon("Sivar's Broken Glare", 18, 73, 369, 350, 1/2.6f, 944),
            new Weapon("Great Uu Quu", 19, 94, 783, 150, 1/1.3f, 1055),
            new Weapon("Burning Bloom", 20, 125, 460, 730, 1/2.2f, 967),
            new Weapon("Faulty Hermes Fire Starter", 20, 173, 626, 630, 1/2.6f, 1642),
            new Weapon("Hephaestus' Burning Mallet", 20, 93, 419, 350, 1/2.3f, 932),
            new Weapon("Jiji Quu", 20, 120, 409, 350, 1/2.1f, 1001),
            new Weapon("Lion Breath", 20, 129, 784, 330, 1/2.1f, 1600),
            new Weapon("Lion Incinerator", 20, 84, 753, 90, 1/1.4f, 1222),
            new Weapon("Primal Lion Breath", 20, 140, 835, 330, 1/2.1f, 1704),
            new Weapon("Primal Lion Incinerator", 20, 91, 819, 90, 1/1.4f, 1329),
            new Weapon("Radish Torch", 20, 25, 20, 30, 1/0.1f, 60),
            new Weapon("Seer's Searing Fire", 20, 163, 1280, 100, 1/3.2f, 1580),
            new Weapon("Sivar's Glare", 20, 93, 473, 350, 1/2.7f, 1170),
            new Weapon("Ukukuu Qu", 20, 91, 516, 300, 1/1.6f, 947),
            new Weapon("Burning Flower", 21, 193, 726, 830, 1/2.7f, 1693),
            new Weapon("Dark Immolation", 21, 171, 1284, 100, 1/1.6f, 2295),
            new Weapon("Dark Infernal Armament", 21, 53, 1534, 660, 1/3.6f, 2767),
            new Weapon("Darkness Warmed Over", 21, 157, 945, 330, 1/2.1f, 1905),
            new Weapon("De-Focused Plasma Particle Distributor", 21, 237, 1730, 330, 1/2.3f, 3487),
            new Weapon("Hephaestus' Burning Hammer", 21, 96, 669, 350, 1/2.8f, 1074),
            new Weapon("Hephaestus' Burning Maul", 21, 114, 368, 350, 1/2.4f, 1151),
            new Weapon("Hephaestus' Burning Striker", 21, 114, 394, 350, 1/2.4f, 1307),
            new Weapon("Hermes Fire Maker", 21, 208, 782, 630, 1/2.7f, 2023),
            new Weapon("Hermes Fire Starter", 21, 194, 725, 630, 1/2.7f, 1875),
            new Weapon("Mercurius Comet Blazer", 21, 223, 840, 630, 1/2.7f, 2173),
            new Weapon("Vulcan's Burning Impact", 21, 122, 395, 350, 1/2.4f, 1235),
            new Weapon("Vulcan's Burning Malleus", 21, 122, 565, 350, 1/2.4f, 1237),
            new Weapon("Vulcan's Burning Percussor", 21, 122, 423, 350, 1/2.4f, 1403),
            new Weapon("Amzuadizagni'a", 22, 349, 594, 390, 1/2f, 1564),
            new Weapon("Amzuagni", 22, 195, 483, 210, 1/1.7f, 779),
            new Weapon("Antu Agniparvata", 22, 263, 309, 390, 1/2.3f, 1849),
            new Weapon("Antu Agniparvatasamvita", 22, 300, 333, 390, 1/2.3f, 1993),
            new Weapon("Burning Blossom", 22, 216, 824, 830, 1/2.8f, 1895),
            new Weapon("Caracara Talons", 22, 186, 782, 380, 1/2.8f, 1697),
            new Weapon("Cracked Kalthi Fist", 22, 122, 1881, 740, 1/3.9f, 6112),
            new Weapon("Divine Immolation", 22, 264, 984, 110, 1/1.9f, 5229),
            new Weapon("Faded Assault Cannon", 22, 97, 891, 500, 1/2.6f, 1237),
            new Weapon("Faulty Kalthi Fiery Pulse", 22, 65, 441, 400, 1/1.9f, 712),
            new Weapon("Faulty Kalthi Fire", 22, 67, 472, 350, 1/2.9f, 745),
            new Weapon("Flaming Clench", 22, 79, 1305, 370, 1/2.7f, 1734),
            new Weapon("Fractured Kalthi Maul", 22, 144, 277, 390, 1/2.6f, 1042),
            new Weapon("Hazardous Ruthless Burst", 22, 137, 995, 300, 1/1.9f, 1783),
            new Weapon("Hazardous Ruthless Burst+", 22, 123, 1040, 315, 1/1.9f, 1401),
            new Weapon("Janayitrideva Zazatagni", 22, 102, 270, 370, 1/2f, 794),
            new Weapon("Jiqaz'Uu qa", 22, 183, 2294, 670, 1/3.7f, 4392),
            new Weapon("Kalthi Fiery Pulse", 22, 98, 660, 400, 1/1.9f, 1066),
            new Weapon("Kalthi Fire", 22, 100, 708, 350, 1/2.9f, 1118),
            new Weapon("Kalthi Fist", 22, 183, 2821, 740, 1/3.9f, 9167),
            new Weapon("Kalthi Immolation", 22, 114, 1146, 90, 1/1.5f, 1827),
            new Weapon("Kalthi Maul", 22, 217, 435, 390, 1/2.6f, 1636),
            new Weapon("Lunarian Pulse Gun", 22, 164, 946, 440, 1/2.2f, 1698),
            new Weapon("Malfunctioning Kalthi Immolation", 22, 76, 760, 90, 1/1.5f, 1211),
            new Weapon("Titan's Fire", 22, 201, 1011, 630, 1/3.1f, 2579),
            new Weapon("Ukukuu Quu", 22, 226, 1173, 380, 1/2.4f, 2064),
            new Weapon("Urqa Ukukuu Ki Qu", 22, 109, 642, 300, 1/1.7f, 904),
            new Weapon("Cyborg Pulse Gun", 23, 170, 903, 330, 1/2.1f, 1776),
            new Weapon("Empyreal Cascade", 23, 504, 1680, 230, 1/2.2f, 3929),
            new Weapon("Empyreal Flame Cannon", 23, 234, 1432, 380, 1/2.6f, 3169),
            new Weapon("Empyreal Incinerator", 23, 184, 1620, 100, 1/1.8f, 2844),
            new Weapon("Empyreal Wave Manipulator", 23, 826, 2313, 600, 1/3.9f, 6300),
            new Weapon("Fallen Firestarter", 23, 310, 956, 440, 1/3.2f, 2787),
            new Weapon("Incineration Rocket", 23, 261, 2569, 690, 1/3.8f, 6940),
            new Weapon("Wildfire Bomb", 23, 545, 2419, 230, 1/2.2f, 3734),
            new Weapon("Gigantic Mining Laser", 1, 12, 122, 112, 1/1f, 301),
            new Weapon("Micro Mining Laser", 1, 2, 92, 81, 1/1f, 216),
            new Weapon("Mining Laser", 1, 3, 98, 90, 1/1f, 241),
            new Weapon("Mining Laser Deluxe", 1, 4, 87, 90, 1/0.9f, 235),
            new Weapon("Mining Laser+", 1, 3, 102, 94, 1/1f, 241),
            new Weapon("Nano Mining Laser", 1, 1, 90, 76, 1/1f, 204),
            new Weapon("Oversized Mining Laser", 1, 6, 112, 103, 1/1f, 277),
            new Weapon("Gigantic Mining Laser II", 4, 60, 188, 262, 1/1.2f, 432),
            new Weapon("Green Aurora Beam", 4, 17, 165, 210, 1/1.2f, 378),
            new Weapon("Micro Mining Laser II", 4, 8, 143, 189, 1/1.2f, 311),
            new Weapon("Mining Laser II", 4, 15, 151, 210, 1/1.2f, 346),
            new Weapon("Mining Laser II+", 4, 14, 158, 220, 1/1.2f, 346),
            new Weapon("Mining Laser Supreme", 4, 49, 146, 230, 1/0.9f, 409),
            new Weapon("Nano Mining Laser II", 4, 4, 139, 178, 1/1.2f, 294),
            new Weapon("Oversized Mining Laser II", 4, 30, 173, 241, 1/1.2f, 397),
            new Weapon("Mzungu Trading Defense", 5, 69, 127, 350, 1/0.9f, 313),
            new Weapon("Gigantic Mining Laser III", 7, 180, 255, 437, 1/1.4f, 547),
            new Weapon("Micro Mining Laser III", 7, 23, 193, 315, 1/1.4f, 394),
            new Weapon("Mining Laser III", 7, 45, 204, 350, 1/1.4f, 438),
            new Weapon("Mining Laser III+", 7, 41, 214, 367, 1/1.4f, 438),
            new Weapon("Nano Mining Laser III", 7, 11, 188, 297, 1/1.4f, 372),
            new Weapon("Oversized Mining Laser III", 7, 90, 234, 402, 1/1.4f, 503),
            new Weapon("Abstructor", 9, 42, 200, 500, 1/1.3f, 376),
            new Weapon("Mining Laser IV", 10, 60, 293, 350, 1/1.6f, 591),
            new Weapon("Mzungu Trading Cover", 10, 104, 210, 350, 1/1.1f, 466),
            new Weapon("Anti-Capital System Mk I", 12, 51, 276, 300, 1/1.4f, 494),
            new Weapon("Bear Maul", 12, 183, 336, 390, 1/1.5f, 797),
            new Weapon("Capital Armageddon Laser Core", 13, 184, 231, 470, 1/1.3f, 484),
            new Weapon("Cardinal's Excommunicator", 13, 124, 535, 630, 1/2f, 1179),
            new Weapon("Excommunicator", 13, 54, 280, 500, 1/1.5f, 493),
            new Weapon("Primal Bear Fury", 14, 100, 246, 350, 1/1.6f, 766),
            new Weapon("Primal Bear Maul", 14, 246, 293, 390, 1/1.5f, 1014),
            new Weapon("Mining Laser V", 15, 74, 408, 350, 1/2f, 749),
            new Weapon("Mzungu Trading Riposte", 15, 140, 325, 350, 1/1.4f, 656),
            new Weapon("Seer's Underminer", 15, 130, 999, 100, 1/2.7f, 1494),
            new Weapon("The Preacher", 15, 63, 335, 500, 1/1.6f, 585),
            new Weapon("Anti-Capital System Mk II", 16, 63, 352, 500, 1/1.7f, 592),
            new Weapon("Capital Armageddon Laser Prototype", 16, 145, 297, 470, 1/1.4f, 589),
            new Weapon("Capital Laser Prototype", 16, 134, 275, 470, 1/1.4f, 545),
            new Weapon("Demolishing Discharge", 17, 157, 1000, 500, 1/2.2f, 1803),
            new Weapon("Capital Armageddon Laser", 18, 158, 337, 470, 1/1.5f, 645),
            new Weapon("Capital Laser", 18, 147, 312, 470, 1/1.5f, 597),
            new Weapon("Green Battle Laser", 18, 235, 312, 470, 1/1.5f, 597),
            new Weapon("Anti-Capital System Mk III", 19, 72, 432, 500, 1/1.9f, 695),
            new Weapon("Seer's Over-underminer", 19, 156, 1345, 100, 1/3.1f, 1876),
            new Weapon("Vervaardiger 'Rock Crusher' MG-X", 19, 87, 930, 150, 1/1.3f, 948),
            new Weapon("Advanced Capital Armageddon Laser", 20, 172, 378, 470, 1/1.6f, 700),
            new Weapon("Advanced Capital Laser", 20, 159, 350, 470, 1/1.6f, 648),
            new Weapon("Anti-Capital System Mk IV", 20, 75, 444, 500, 1/1.9f, 704),
            new Weapon("Demolishing Pulse", 20, 194, 1296, 500, 1/2.4f, 2250),
            new Weapon("Great Open Uu Quu Excommunicator", 20, 100, 724, 300, 1/1.6f, 1028),
            new Weapon("Hephaestus' Forging Mallet", 20, 93, 592, 210, 1/2.3f, 996),
            new Weapon("Kikale Mzungu Warfare", 20, 175, 425, 350, 1/1.6f, 787),
            new Weapon("Mzungu Mkingaji", 20, 603, 878, 440, 1/2.2f, 2032),
            new Weapon("Urquan Uppercut", 20, 151, 357, 350, 1/1.9f, 1001),
            new Weapon("Zebra Spitter", 20, 76, 546, 500, 1/2.1f, 866),
            new Weapon("Advanced Red Photon Asteroid Drill", 21, 249, 747, 390, 1/2.3f, 1511),
            new Weapon("Anti-Capital System Mk V", 21, 78, 476, 500, 1/2f, 744),
            new Weapon("Dark Diablo's Fork", 21, 209, 820, 390, 1/2.6f, 1659),
            new Weapon("Dark Flaming Excommunicator", 21, 84, 515, 500, 1/2f, 824),
            new Weapon("Dark Gyre Mining Laser", 21, 190, 1069, 230, 1/2.8f, 1966),
            new Weapon("Demolishing Surge", 21, 217, 1498, 500, 1/2.5f, 2568),
            new Weapon("Hephaestus' Forging Hammer", 21, 96, 945, 210, 1/2.8f, 1147),
            new Weapon("Hephaestus' Forging Maul", 21, 114, 519, 210, 1/2.4f, 1227),
            new Weapon("Hephaestus' Forging Striker", 21, 114, 556, 210, 1/2.4f, 1394),
            new Weapon("Red Photon Asteroid Drill", 21, 231, 692, 390, 1/2.3f, 1400),
            new Weapon("Strontium Miner", 21, 121, 518, 350, 1/2.2f, 965),
            new Weapon("Vulcan's Forging Impact", 21, 122, 558, 210, 1/2.4f, 1319),
            new Weapon("Vulcan's Forging Malleus", 21, 122, 797, 210, 1/2.4f, 1319),
            new Weapon("Vulcan's Forging Percussor", 21, 122, 598, 210, 1/2.4f, 1500),
            new Weapon("Adamantiumized Titan Mining Laser", 22, 519, 2771, 530, 1/4.8f, 4729),
            new Weapon("Akara Zuladura", 22, 160, 694, 730, 1/2.6f, 3305),
            new Weapon("Amzuzazat Rasas", 22, 180, 1413, 390, 1/3.4f, 1875),
            new Weapon("Antu Pralinata", 22, 263, 595, 390, 1/2.3f, 1795),
            new Weapon("Antu Pralinatasamvita", 22, 300, 642, 390, 1/2.3f, 1936),
            new Weapon("Defective Kalthi Planetary Blaster", 22, 150, 657, 230, 1/2.6f, 2967),
            new Weapon("Defective Kalthi Planetary Demolisher", 22, 154, 1442, 110, 1/4f, 2153),
            new Weapon("Demolishing Blast", 22, 243, 1717, 500, 1/2.6f, 2908),
            new Weapon("Dhatri Akramavar", 22, 210, 1352, 550, 1/2.6f, 2318),
            new Weapon("Dhatri Devazaktirasa", 22, 222, 1025, 550, 1/2.6f, 1757),
            new Weapon("Dhatri Zaktirasa", 22, 186, 950, 550, 1/2.6f, 1628),
            new Weapon("Empyreal Comet Cracker", 22, 525, 2376, 1140, 1/4.8f, 11605),
            new Weapon("Gigantic Mining Rocket", 22, 376, 2075, 687, 1/3.3f, 3440),
            new Weapon("Kalthi Capital Planetary Demolisher", 22, 518, 2333, 320, 1/4.1f, 5429),
            new Weapon("Kalthi Planetary Blaster", 22, 226, 986, 230, 1/2.6f, 4453),
            new Weapon("Kalthi Planetary Demolisher", 22, 231, 2163, 110, 1/4f, 3230),
            new Weapon("Lunarian Beam", 22, 228, 686, 390, 1/2.3f, 1365),
            new Weapon("Lunarian Ray", 22, 246, 741, 390, 1/2.3f, 1475),
            new Weapon("Micro Mining Rocket", 22, 47, 1574, 495, 1/3.3f, 2476),
            new Weapon("Mining Rocket", 22, 94, 1660, 550, 1/3.3f, 2752),
            new Weapon("Mining Rocket+", 22, 85, 1743, 577, 1/3.3f, 2752),
            new Weapon("Mining Rocket+2", 22, 76, 1826, 605, 1/3.3f, 2752),
            new Weapon("Nano Mining Rocket", 22, 24, 1530, 467, 1/3.3f, 2339),
            new Weapon("Oversized Mining Rocket", 22, 188, 1908, 632, 1/3.3f, 3164),
            new Weapon("Seer's Sideminer", 22, 176, 1579, 100, 1/3.4f, 2096),
            new Weapon("Selenite Pulverizer", 22, 98, 1002, 180, 1/1.9f, 1357),
            new Weapon("Titan Mining Laser", 22, 231, 1802, 440, 1/4f, 2691),
            new Weapon("Empyreal Extracting Cannon", 23, 170, 910, 440, 1/2.5f, 4818),
            new Weapon("Kuhani Repeater", 23, 224, 1214, 630, 1/2.9f, 2309),
            new Weapon("Luminous Focused Excavation Distributor", 23, 269, 2454, 190, 1/2.1f, 3016),
            new Weapon("Lustrous Continuous Gyroscopic Borer", 23, 109, 1070, 440, 1/2.6f, 2358),
            new Weapon("Operative's Crusher", 23, 353, 966, 580, 1/2.8f, 2129),
            new Weapon("Wondrous Engrossed Boring Distributor", 23, 94, 954, 150, 1/1.5f, 938),
            new Weapon("Arcadian Dung Spray", 0, 1, 30, 130, 1/1f, 0),
            new Weapon("Fly Pellet", 0, 3, 27, 200, 1/0.5f, 21),
            new Weapon("Harassment Pellets", 0, 10, 23, 320, 1/0.6f, 23),
            new Weapon("Ogvassal Pellet Gun", 1, 18, 66, 300, 1/0.9f, 86),
            new Weapon("Cadet Catapult", 2, 23, 104, 180, 1/0.8f, 111),
            new Weapon("Gigantic Retreator", 3, 100, 113, 375, 1/0.9f, 120),
            new Weapon("Oversized Retreator", 3, 50, 104, 345, 1/0.9f, 110),
            new Weapon("Retreator", 3, 25, 91, 300, 1/0.9f, 96),
            new Weapon("Retreator+", 3, 23, 95, 315, 1/0.9f, 96),
            new Weapon("Vulcanite Shards", 3, 23, 111, 300, 1/0.9f, 117),
            new Weapon("Paint Abuser", 4, 27, 124, 300, 1/0.9f, 129),
            new Weapon("Paint Abuser+", 4, 24, 130, 315, 1/0.9f, 129),
            new Weapon("Egg Shooter", 5, 33, 152, 400, 1/1f, 155),
            new Weapon("Enforcer Catapult", 5, 33, 181, 180, 1/1f, 185),
            new Weapon("Undead Dungspray", 5, 30, 124, 300, 1/1.1f, 150),
            new Weapon("Gigantic Ploughboy", 6, 140, 258, 100, 1/1f, 261),
            new Weapon("Mason Mini Mass D", 6, 20, 127, 230, 1/0.8f, 102),
            new Weapon("Micro Ploughboy", 6, 18, 196, 72, 1/1f, 188),
            new Weapon("Nano Ploughboy", 6, 9, 190, 68, 1/1f, 177),
            new Weapon("Oversized Ploughboy", 6, 70, 238, 92, 1/1f, 240),
            new Weapon("Ploughboy", 6, 35, 207, 80, 1/1f, 209),
            new Weapon("Ploughboy+", 6, 32, 217, 84, 1/1f, 209),
            new Weapon("Swabbies Musket", 6, 52, 291, 180, 1/1.2f, 293),
            new Weapon("Big ol' Rifle", 8, 70, 431, 330, 1/1.5f, 469),
            new Weapon("Buccaneer's Blunderbuss", 8, 68, 338, 300, 1/1.3f, 331),
            new Weapon("Gigantic Mass Driver", 8, 164, 263, 375, 1/1.1f, 257),
            new Weapon("Mass Driver", 8, 41, 211, 300, 1/1.1f, 206),
            new Weapon("Mass Driver+", 8, 37, 221, 315, 1/1.1f, 206),
            new Weapon("Micro Mass Driver", 8, 21, 200, 270, 1/1.1f, 185),
            new Weapon("Nano Mass Driver", 8, 10, 194, 255, 1/1.1f, 175),
            new Weapon("Oversized Mass Driver", 8, 82, 242, 345, 1/1.1f, 236),
            new Weapon("Rinduan Missilecannon", 8, 34, 120, 500, 1/1.2f, 137),
            new Weapon("Scratch Maker", 8, 38, 196, 300, 1/1.1f, 192),
            new Weapon("Scratch Maker+", 8, 34, 205, 315, 1/1.1f, 192),
            new Weapon("Sergeant's Catapult", 8, 43, 344, 180, 1/1.3f, 337),
            new Weapon("Mzungu Pellet Stream", 9, 47, 260, 300, 1/1.2f, 251),
            new Weapon("Astral Pellets", 10, 45, 198, 500, 1/1.4f, 220),
            new Weapon("Barbe Rouge's Cannon", 10, 89, 448, 180, 1/1.4f, 426),
            new Weapon("Constable Catapult", 10, 53, 436, 180, 1/1.4f, 415),
            new Weapon("Dust Launcher", 10, 41, 184, 500, 1/1.4f, 204),
            new Weapon("Mzungu Oversized Pellet Stream", 10, 50, 275, 300, 1/1.2f, 261),
            new Weapon("Shaolin Kick Torpedo", 10, 57, 942, 550, 1/2.8f, 1141),
            new Weapon("Shaolin Strike Torpedo", 10, 64, 1069, 550, 1/2.8f, 1295),
            new Weapon("Earthshaking Driver", 11, 114, 740, 230, 1/1.9f, 868),
            new Weapon("Mzungu Gigantic Pellet Stream", 11, 90, 447, 330, 1/1.5f, 466),
            new Weapon("Hole Driller", 12, 41, 236, 300, 1/1.3f, 218),
            new Weapon("Hole Driller+", 12, 37, 247, 315, 1/1.3f, 218),
            new Weapon("Monkey Fling", 12, 87, 450, 330, 1/1.5f, 464),
            new Weapon("Elmer's Rifle", 13, 101, 688, 440, 1/1.9f, 698),
            new Weapon("Vazaha Twerp", 13, 60, 546, 180, 1/1.6f, 498),
            new Weapon("Primal Monkey Fling", 14, 100, 509, 330, 1/1.7f, 799),
            new Weapon("Vazaha Lout", 14, 64, 603, 180, 1/1.7f, 543),
            new Weapon("Face Hugger Acid Spit", 15, 63, 634, 140, 1/1.5f, 512),
            new Weapon("Vervaardiger 'Kamikaze' PS-Y", 15, 141, 1059, 100, 1/1.3f, 747),
            new Weapon("Glue Gun", 16, 69, 478, 300, 1/1.6f, 428),
            new Weapon("Metal Decapitator", 16, 51, 341, 300, 1/1.6f, 299),
            new Weapon("Metal Decapitator+", 16, 46, 358, 315, 1/1.6f, 299),
            new Weapon("Shard Grenade", 16, 141, 568, 330, 1/2.1f, 1476),
            new Weapon("Catapult", 17, 113, 899, 330, 1/2.2f, 864),
            new Weapon("Executionner Catapult", 17, 129, 1027, 330, 1/2.2f, 987),
            new Weapon("Gigantic Catapult", 17, 452, 1123, 412, 1/2.2f, 1080),
            new Weapon("Glue Sprayer", 17, 77, 525, 300, 1/1.6f, 464),
            new Weapon("Oversized Catapult", 17, 226, 1033, 379, 1/2.2f, 993),
            new Weapon("Repulsor", 17, 52, 426, 60, 1/1.4f, 335),
            new Weapon("Vervaardiger 'Lance IV' PS-T", 17, 95, 810, 90, 1/2.5f, 631),
            new Weapon("Egg Chain Gun", 18, 77, 726, 300, 1/1.9f, 620),
            new Weapon("Rock Launcher", 18, 66, 500, 300, 1/2.2f, 490),
            new Weapon("Hot Glue Gun", 19, 79, 558, 300, 1/1.7f, 481),
            new Weapon("Siege Catapult", 19, 85, 804, 300, 1/2f, 678),
            new Weapon("Vigilante Catapult", 19, 81, 765, 300, 1/2f, 645),
            new Weapon("Warm Death Catapult", 19, 72, 508, 500, 1/2.2f, 501),
            new Weapon("Antimatter Driver", 20, 88, 632, 300, 1/1.8f, 526),
            new Weapon("Earthshaking Cannon", 20, 194, 1587, 230, 1/2.7f, 1653),
            new Weapon("Faulty Hermes Caduceus", 20, 185, 741, 100, 1/2.7f, 831),
            new Weapon("Flaming Swingarm Catapult", 20, 209, 1268, 230, 1/2.4f, 1501),
            new Weapon("Hailstorm", 20, 72, 578, 240, 1/1.6f, 437),
            new Weapon("Hot Glue Sprayer", 20, 83, 750, 300, 1/2f, 639),
            new Weapon("Lion Quick Snap", 20, 144, 1886, 660, 1/3.5f, 2149),
            new Weapon("Medium Powered Knocker", 20, 84, 532, 400, 1/1.8f, 443),
            new Weapon("Primal Lion Quick Snap", 20, 94, 1899, 660, 1/3.5f, 2596),
            new Weapon("Primal Rhino Cannon", 20, 181, 893, 630, 1/2.9f, 1063),
            new Weapon("Primal Rhino Cannons", 20, 217, 1314, 630, 1/3.2f, 1564),
            new Weapon("Primal Rhino Ray", 20, 117, 464, 90, 1/2.1f, 515),
            new Weapon("Primal Rhino Rays", 20, 211, 486, 350, 1/2.1f, 540),
            new Weapon("Primal Zebra Bite Lasergun", 20, 151, 1097, 100, 1/3.2f, 902),
            new Weapon("Primal Zebra Hooves Torpedoe", 20, 99, 1412, 600, 1/3.4f, 1448),
            new Weapon("Pulsius Sharpshooter", 20, 95, 546, 450, 1/1.8f, 455),
            new Weapon("Pulsius Sharpshooter+", 20, 86, 573, 472, 1/1.8f, 455),
            new Weapon("Rhino Cannon", 20, 166, 821, 630, 1/2.9f, 977),
            new Weapon("Rhino Cannons", 20, 217, 1314, 630, 1/3.2f, 1564),
            new Weapon("Rhino Ray", 20, 98, 565, 90, 1/2.3f, 570),
            new Weapon("Rhino Rays", 20, 191, 585, 350, 1/2.3f, 590),
            new Weapon("Titanium Shredder", 20, 60, 433, 300, 1/1.8f, 360),
            new Weapon("Titanium Shredder+", 20, 54, 454, 315, 1/1.8f, 360),
            new Weapon("Undead Rat Breath", 20, 72, 657, 240, 1/1.7f, 497),
            new Weapon("Veneration Cylinder", 20, 147, 910, 330, 1/2.1f, 842),
            new Weapon("Vervaardiger 'Lance V' PS-Y", 20, 108, 945, 90, 1/2.7f, 700),
            new Weapon("Zebra Bite Lasergun", 20, 138, 1060, 100, 1/3.2f, 872),
            new Weapon("Zebra Hooves Torpedoe", 20, 91, 1558, 600, 1/3.4f, 1597),
            new Weapon("Blockade Runner", 21, 84, 528, 400, 1/1.8f, 434),
            new Weapon("Captain Bling Mass Driver", 21, 242, 1334, 500, 1/2.5f, 1372),
            new Weapon("Corrupted Pulse", 21, 201, 1538, 380, 1/2.8f, 1582),
            new Weapon("Earthshaking Onslaught", 21, 217, 1824, 230, 1/2.8f, 1876),
            new Weapon("Frag Grenade", 21, 242, 1062, 380, 1/2.9f, 2913),
            new Weapon("Giant High Powered Knockers", 21, 217, 1178, 500, 1/2.5f, 1211),
            new Weapon("Hermes Caduceus", 21, 213, 900, 100, 1/2.8f, 993),
            new Weapon("Hermes Stinging Caduceus", 21, 260, 1720, 110, 1/3.9f, 1566),
            new Weapon("Hermes Triflic Caduceus", 21, 227, 972, 100, 1/2.8f, 1073),
            new Weapon("High Powered Knocker", 21, 87, 546, 400, 1/1.8f, 449),
            new Weapon("High Powered Knockers", 21, 94, 590, 400, 1/1.8f, 485),
            new Weapon("Scythe's Edge", 21, 23, 428, 200, 1/1.3f, 257),
            new Weapon("Trident Prongs", 21, 87, 591, 180, 1/1.8f, 486),
            new Weapon("Undead Narwhal Horn", 21, 161, 1250, 100, 1/3.3f, 1011),
            new Weapon("Ayudhin Dvezakti", 22, 137, 984, 300, 1/2.2f, 800),
            new Weapon("Ayudhin Dvezaktikrura", 22, 175, 1064, 300, 1/2.2f, 865),
            new Weapon("Dangerous Dung", 22, 272, 1507, 500, 1/2.6f, 1566),
            new Weapon("Delquadrikamdon's Cannon", 22, 251, 1424, 500, 1/2.6f, 1447),
            new Weapon("Earthshaking Barrage", 22, 243, 2010, 230, 1/2.8f, 2042),
            new Weapon("Faded Torpedo", 22, 28, 1124, 410, 1/2.9f, 798),
            new Weapon("Savika Azurasa", 22, 108, 716, 300, 1/1.9f, 582),
            new Weapon("Bors Lance", 23, 489, 2621, 600, 1/3.7f, 3007),
            new Weapon("Carcinizer Claw", 23, 234, 1574, 230, 1/2.6f, 1580),
            new Weapon("Celestial Trebuchet", 23, 261, 3614, 960, 1/4.5f, 4921),
            new Weapon("Empyreal Breaker Cannon", 23, 234, 904, 380, 1/2.9f, 2420),
            new Weapon("Empyreal Heavy Driver", 23, 234, 1879, 380, 1/2.9f, 1886),
            new Weapon("Luminous Impeded Trifurcated Arsenal", 23, 251, 1230, 630, 1/3f, 1404),
            new Weapon("Lustrous Tempered Bifurcated Arsenal", 23, 224, 1096, 630, 1/3f, 1251),
            new Weapon("Molten Metal Sprayer", 23, 217, 1380, 380, 1/2.6f, 1417),
            new Weapon("Outrider Light Torpedo", 23, 114, 2432, 680, 1/3.8f, 3179),
            new Weapon("Ruined Forerunner Torpedo", 23, 122, 908, 370, 1/2.8f, 1453),
            new Weapon("The Five Piece", 23, 234, 1805, 380, 1/2.9f, 1812),
            new Weapon("Bule Systems Jammer", 0, 15, 0, 300, 1/5f, 5000),
            new Weapon("Ethereal Prototype", 1, 11, 92, 210, 1/1f, 254),
            new Weapon("Gigantic Neutron Laser", 1, 12, 108, 112, 1/1f, 301),
            new Weapon("Micro Neutron Laser", 1, 2, 82, 81, 1/1f, 216),
            new Weapon("Nano Neutron Laser", 1, 1, 80, 76, 1/1f, 204),
            new Weapon("Neutron Laser", 1, 3, 87, 90, 1/1f, 241),
            new Weapon("Neutron Laser+", 1, 3, 91, 94, 1/1f, 241),
            new Weapon("Oversized Neutron Laser", 1, 6, 100, 103, 1/1f, 277),
            new Weapon("Jelly's Laser Beam", 2, 10, 84, 210, 1/1.2f, 238),
            new Weapon("Point Defense", 2, 18, 43, 210, 1/0.5f, 127),
            new Weapon("Prototype Prismatic Conversion", 2, 9, 0, 60, 1/0.6f, 0),
            new Weapon("Ethereal Laser", 3, 14, 121, 210, 1/1.1f, 319),
            new Weapon("Ethereal Laser+", 3, 13, 127, 220, 1/1.1f, 319),
            new Weapon("Gigantic Ethereal Laser", 3, 56, 151, 262, 1/1.1f, 398),
            new Weapon("Micro Ethereal Laser", 3, 7, 114, 189, 1/1.1f, 287),
            new Weapon("Nano Ethereal Laser", 3, 4, 111, 178, 1/1.1f, 271),
            new Weapon("Oversized Ethereal Laser", 3, 28, 139, 241, 1/1.1f, 366),
            new Weapon("Prismatic Conversion", 3, 11, 0, 230, 1/0.6f, 0),
            new Weapon("Beta Gatling Laser", 4, 15, 75, 210, 1/0.5f, 142),
            new Weapon("Gigantic Neutron Laser II", 4, 64, 181, 262, 1/1.2f, 467),
            new Weapon("Micro Neutron Laser II", 4, 8, 137, 189, 1/1.2f, 336),
            new Weapon("Nano Neutron Laser II", 4, 4, 133, 178, 1/1.2f, 317),
            new Weapon("Neutron Laser II", 4, 16, 145, 210, 1/1.2f, 374),
            new Weapon("Neutron Laser II+", 4, 14, 152, 220, 1/1.2f, 374),
            new Weapon("Oversized Neutron Laser II", 4, 32, 166, 241, 1/1.2f, 430),
            new Weapon("Point Defense Beta", 4, 23, 53, 210, 1/0.5f, 150),
            new Weapon("White Aurora Beam", 4, 17, 154, 210, 1/1.2f, 397),
            new Weapon("Radiation Blast", 5, 40, 302, 300, 1/1.1f, 580),
            new Weapon("Radiation Gun", 5, 26, 143, 500, 1/1.2f, 325),
            new Weapon("Voltage Laser", 5, 19, 128, 210, 1/1.1f, 355),
            new Weapon("Bule Invader", 6, 33, 132, 500, 1/1.1f, 294),
            new Weapon("Bule Trans-Dim Laser", 6, 51, 204, 350, 1/1.3f, 503),
            new Weapon("Ethereal Laser II", 6, 21, 154, 210, 1/1.2f, 418),
            new Weapon("Ethereal Laser II+", 6, 19, 161, 220, 1/1.2f, 418),
            new Weapon("Gigantic Ethereal Laser II", 6, 84, 192, 262, 1/1.2f, 522),
            new Weapon("Micro Ethereal Laser II", 6, 11, 146, 189, 1/1.2f, 376),
            new Weapon("Nano Ethereal Laser II", 6, 5, 141, 178, 1/1.2f, 355),
            new Weapon("Oversized Ethereal Laser II", 6, 42, 177, 241, 1/1.2f, 480),
            new Weapon("Swabbies Dirk", 6, 28, 222, 210, 1/1.3f, 548),
            new Weapon("Corsair's Convertor", 7, 18, 0, 230, 1/0.7f, 0),
            new Weapon("Momma's Slicer", 7, 28, 160, 210, 1/1.1f, 425),
            new Weapon("Buccaneer's Cutlass", 8, 38, 290, 210, 1/1.5f, 686),
            new Weapon("Gamma Gatling Laser", 8, 22, 100, 210, 1/0.5f, 173),
            new Weapon("Ghostly Beam", 8, 60, 192, 350, 1/1.3f, 500),
            new Weapon("Jij'uku Qo", 8, 50, 386, 230, 1/1.7f, 1015),
            new Weapon("Point Defense Gamma", 8, 34, 71, 210, 1/0.5f, 184),
            new Weapon("Sangrenel Cannon", 8, 46, 426, 180, 1/1.3f, 783),
            new Weapon("Soul Beam", 8, 57, 183, 350, 1/1.3f, 476),
            new Weapon("Soul Beam Refraction", 8, 24, 120, 210, 1/1.5f, 405),
            new Weapon("Capital Vortex Laser", 9, 129, 216, 390, 1/1.6f, 874),
            new Weapon("Gigantic Neutron Laser III", 9, 36, 345, 112, 1/1.5f, 800),
            new Weapon("Micro Neutron Laser III", 9, 5, 261, 81, 1/1.5f, 576),
            new Weapon("Nano Neutron Laser III", 9, 2, 254, 76, 1/1.5f, 544),
            new Weapon("Neutron Laser III", 9, 9, 276, 90, 1/1.5f, 640),
            new Weapon("Neutron Laser III+", 9, 8, 289, 94, 1/1.5f, 640),
            new Weapon("Oversized Neutron Laser III", 9, 18, 317, 103, 1/1.5f, 736),
            new Weapon("Oversized Soul Beam", 9, 206, 406, 440, 1/1.9f, 1294),
            new Weapon("Swirlation", 9, 11, 334, 90, 1/1.5f, 774),
            new Weapon("Zig Zag and Swirl", 9, 10, 294, 90, 1/1.5f, 681),
            new Weapon("Ethereal Laser III", 10, 61, 215, 350, 1/1.5f, 537),
            new Weapon("Ethereal Laser III+", 10, 55, 225, 367, 1/1.5f, 537),
            new Weapon("Gigantic Ethereal Laser III", 10, 244, 268, 437, 1/1.5f, 671),
            new Weapon("Gigantic Soul Beam", 10, 279, 707, 320, 1/2.4f, 2525),
            new Weapon("Micro Ethereal Laser III", 10, 31, 203, 315, 1/1.5f, 483),
            new Weapon("Nano Ethereal Laser III", 10, 15, 198, 297, 1/1.5f, 456),
            new Weapon("Oversized Ethereal Laser III", 10, 122, 247, 402, 1/1.5f, 617),
            new Weapon("Sniper's Spotty Beam", 10, 25, 84, 350, 1/1.2f, 100),
            new Weapon("Bule Calumniator", 12, 65, 440, 300, 1/1.3f, 763),
            new Weapon("Bule Inquisitor", 12, 57, 388, 300, 1/1.3f, 673),
            new Weapon("Delta Gatling Laser", 12, 29, 121, 210, 1/0.5f, 193),
            new Weapon("Ethereal Laser X", 12, 95, 667, 260, 1/2.4f, 1822),
            new Weapon("Ethereal Laser X+", 12, 86, 700, 273, 1/2.4f, 1822),
            new Weapon("Gigantic Ethereal Laser X", 12, 380, 833, 325, 1/2.4f, 2277),
            new Weapon("Micro Ethereal Laser X", 12, 48, 632, 234, 1/2.4f, 1639),
            new Weapon("Nano Ethereal Laser X", 12, 24, 614, 221, 1/2.4f, 1548),
            new Weapon("Oversized Ethereal Laser X", 12, 190, 767, 299, 1/2.4f, 2095),
            new Weapon("Point Defense Delta", 12, 45, 86, 210, 1/0.5f, 206),
            new Weapon("Tiger Claw", 12, 86, 904, 260, 1/2.8f, 1810),
            new Weapon("Green Point Defense", 13, 30, 90, 170, 1/0.5f, 192),
            new Weapon("Green Radiation Blast", 13, 52, 389, 240, 1/1.2f, 605),
            new Weapon("Alpha Beam", 14, 254, 753, 440, 1/2.6f, 1980),
            new Weapon("Primal Tiger Claw", 14, 108, 1126, 260, 1/3f, 2172),
            new Weapon("Basil Chill Ray", 15, 106, 272, 350, 1/1.8f, 618),
            new Weapon("Ethereal Laser U", 15, 89, 375, 210, 1/1.8f, 852),
            new Weapon("Gigantic Neutronia", 15, 240, 672, 287, 1/2.3f, 1543),
            new Weapon("Mercedian Nano Reaver", 15, 127, 306, 210, 1/1.4f, 695),
            new Weapon("Micro Neutronia", 15, 30, 510, 207, 1/2.3f, 1111),
            new Weapon("Nano Neutronia", 15, 15, 496, 195, 1/2.3f, 1049),
            new Weapon("Neutronia", 15, 112, 538, 230, 1/2.3f, 1235),
            new Weapon("Neutronia+", 15, 54, 564, 241, 1/2.3f, 1235),
            new Weapon("Oversized Neutronia", 15, 120, 618, 264, 1/2.3f, 1420),
            new Weapon("Reaver's Convertor", 15, 32, 47, 230, 1/1f, 64),
            new Weapon("Epsilon Gatling Laser", 16, 78, 139, 210, 1/0.5f, 206),
            new Weapon("Point Defense Epsilon", 16, 117, 98, 210, 1/0.5f, 218),
            new Weapon("Radiation Cone", 16, 76, 875, 180, 1/1.8f, 1439),
            new Weapon("Gigantic Gigo Laser", 17, 729, 937, 530, 1/2.4f, 2935),
            new Weapon("Reaver's Breath", 17, 69, 486, 300, 1/1.9f, 906),
            new Weapon("Bule Defiler", 18, 77, 634, 300, 1/1.7f, 1016),
            new Weapon("Ethereal Laser S", 18, 102, 454, 210, 1/2f, 978),
            new Weapon("Neutron Point Defense", 18, 126, 111, 350, 1/0.5f, 239),
            new Weapon("Damaged Irradiating Pulse", 19, 81, 588, 300, 1/1.7f, 1453),
            new Weapon("Doomsday Bomb", 19, 95, 2231, 650, 1/3.5f, 5809),
            new Weapon("MoveZigZagger", 19, 110, 668, 210, 1/2.3f, 1286),
            new Weapon("Neutralizing Discharge", 19, 171, 1042, 500, 1/2.3f, 2060),
            new Weapon("Neutron Bomb", 19, 90, 1718, 600, 1/3.3f, 3355),
            new Weapon("Neutronia Big MagCannon", 19, 178, 1122, 380, 1/2.8f, 2540),
            new Weapon("ZigZagger", 19, 105, 694, 90, 1/2.3f, 1336),
            new Weapon("Brackish Poseidon Current", 20, 97, 379, 350, 1/2.1f, 789),
            new Weapon("Bule Abadi Befouler", 20, 88, 746, 300, 1/1.8f, 1165),
            new Weapon("Dark Curse Gatling", 20, 175, 215, 230, 1/0.5f, 331),
            new Weapon("Hephaestus' Glowing Mallet", 20, 93, 555, 210, 1/2.3f, 1051),
            new Weapon("Irradiating Pulse", 20, 209, 1326, 380, 1/2.4f, 4046),
            new Weapon("Lion Scratch", 20, 102, 461, 210, 1/2.1f, 960),
            new Weapon("Neutralizing Pulse", 20, 194, 1215, 500, 1/2.4f, 2373),
            new Weapon("Point Defense Zeta", 20, 140, 109, 210, 1/0.5f, 227),
            new Weapon("Primal Lion Scratch", 20, 111, 501, 210, 1/2.1f, 1043),
            new Weapon("Sterile Cannon", 20, 172, 655, 940, 1/2.6f, 1462),
            new Weapon("Sucky Ares Sapper", 20, 53, 370, 420, 1/2.4f, 467),
            new Weapon("The Emperor's Drone Controller", 20, 137, 489, 210, 1/1.9f, 1018),
            new Weapon("The Emperor's Ray", 20, 182, 859, 390, 1/2.7f, 1807),
            new Weapon("The Emperors Ray", 20, 23, 232, 230, 1/1.5f, 313),
            new Weapon("Unholy Laser", 20, 93, 835, 210, 1/2.7f, 1159),
            new Weapon("Zeta Gatling Laser", 20, 93, 154, 210, 1/0.5f, 213),
            new Weapon("Amplificative Oscillation Ion Emitter", 21, 224, 578, 390, 1/2.6f, 1880),
            new Weapon("Ares Sapper", 21, 64, 452, 420, 1/2.5f, 561),
            new Weapon("Bloodstained Ares Sapper", 21, 69, 538, 370, 1/2.5f, 668),
            new Weapon("Bloodstained Mars Sapper", 21, 74, 578, 370, 1/2.5f, 717),
            new Weapon("Dark Maelstrom's Rocket", 21, 114, 1860, 540, 1/3.2f, 3522),
            new Weapon("Dark Scorch's Hecatomb", 21, 72, 999, 70, 1/1.3f, 1022),
            new Weapon("Distilled Neptune Current", 21, 96, 403, 280, 1/1.9f, 750),
            new Weapon("Distilled Poseidon Current", 21, 89, 375, 280, 1/1.9f, 698),
            new Weapon("Ethereal Laser Z", 21, 116, 537, 210, 1/2.2f, 1100),
            new Weapon("Heavy Ares Sapper", 21, 96, 631, 530, 1/2.8f, 862),
            new Weapon("Heavy Bloodstained Ares Sapper", 21, 96, 697, 470, 1/2.8f, 952),
            new Weapon("Heavy Bloodstained Mars Sapper", 21, 104, 748, 470, 1/2.8f, 1021),
            new Weapon("Heavy Mars Sapper", 21, 104, 678, 530, 1/2.8f, 926),
            new Weapon("Hephaestus' Glowing Hammer", 21, 96, 886, 210, 1/2.8f, 1210),
            new Weapon("Hephaestus' Glowing Maul", 21, 114, 487, 210, 1/2.4f, 1296),
            new Weapon("Hephaestus' Glowing Striker", 21, 114, 522, 210, 1/2.4f, 1473),
            new Weapon("Nanite Ares Sapper", 21, 45, 326, 390, 1/2.1f, 356),
            new Weapon("Nanite Mars Sapper", 21, 48, 351, 390, 1/2.1f, 383),
            new Weapon("Neptune Hippios Current", 21, 134, 472, 470, 1/2.2f, 967),
            new Weapon("Neutralizing Surge", 21, 217, 1405, 500, 1/2.5f, 2710),
            new Weapon("Poseidon Current", 21, 116, 465, 350, 1/2.2f, 952),
            new Weapon("Poseidon Hippios Current", 21, 125, 439, 470, 1/2.2f, 899),
            new Weapon("Surging Neptune Current", 21, 224, 787, 390, 1/2.6f, 1791),
            new Weapon("Surging Neptune Hippios Current", 21, 224, 688, 510, 1/2.6f, 1566),
            new Weapon("Surging Poseidon Current", 21, 209, 732, 390, 1/2.6f, 1666),
            new Weapon("Surging Poseidon Hippios Current", 21, 209, 641, 510, 1/2.6f, 1459),
            new Weapon("Vulcan's Flashing Malleus", 21, 122, 679, 350, 1/2.4f, 1264),
            new Weapon("Vulcan's Flashing Percussor", 21, 122, 509, 350, 1/2.4f, 1436),
            new Weapon("Vulcan's Glowing Impact", 21, 122, 523, 210, 1/2.4f, 1391),
            new Weapon("Vulcan's Glowing Malleus", 21, 122, 747, 210, 1/2.4f, 1391),
            new Weapon("Vulcan's Glowing Percussor", 21, 122, 560, 210, 1/2.4f, 1580),
            new Weapon("Ayudhin Akrama", 22, 120, 686, 350, 1/2.5f, 1257),
            new Weapon("Ayudhin Akramakrura", 22, 149, 741, 350, 1/2.5f, 1358),
            new Weapon("Bule Abadi Transgressor", 22, 91, 789, 300, 1/1.9f, 1202),
            new Weapon("Cirdan's Proton Stream", 22, 172, 1283, 330, 1/2.2f, 2173),
            new Weapon("Corrupted Conversion Ray", 22, 22, 21, 310, 1/1.6f, 28),
            new Weapon("Corrupted Cyborg Neutronizer", 22, 231, 1859, 260, 1/4f, 3123),
            new Weapon("Damaged Kalthi Scopic Blaster", 22, 134, 989, 630, 1/3.4f, 2146),
            new Weapon("Damaged Kalthi Striker", 22, 98, 269, 210, 1/2f, 821),
            new Weapon("Hazardous Oomping Burst", 22, 137, 1195, 300, 1/1.9f, 1821),
            new Weapon("Hazardous Oomping Burst+", 22, 123, 1250, 315, 1/1.9f, 1821),
            new Weapon("Kalthi Elucidator Beam", 22, 260, 1207, 260, 1/3.4f, 2765),
            new Weapon("Kalthi Scopic Blaster", 22, 201, 1484, 630, 1/3.4f, 3220),
            new Weapon("Kalthi Striker", 22, 148, 404, 210, 1/2f, 1234),
            new Weapon("Lunarian Pulverizer", 22, 98, 1026, 80, 1/1.9f, 1564),
            new Weapon("Neutralizing Blast", 22, 243, 1609, 500, 1/2.6f, 3065),
            new Weapon("Neutron Clench", 22, 79, 1569, 370, 1/2.7f, 1774),
            new Weapon("Point Defense Xray", 22, 34, 55, 140, 1/0.5f, 120),
            new Weapon("Polarized Catapult", 22, 209, 1542, 380, 1/2.6f, 2938),
            new Weapon("Rajanicaravizvadrz Matra", 22, 271, 589, 230, 1/2.3f, 1884),
            new Weapon("Salvaged Kalthi Elucidator Beam", 22, 173, 804, 260, 1/3.4f, 1842),
            new Weapon("Selenite Beam", 22, 277, 1111, 260, 1/3.1f, 2799),
            new Weapon("Selenite Ray", 22, 299, 1200, 260, 1/3.1f, 3024),
            new Weapon("Subjugator Laser", 22, 197, 203, 350, 1/1.7f, 759),
            new Weapon("Vazi Pralinata", 22, 263, 371, 390, 1/2.3f, 1888),
            new Weapon("Vazi Pralinatasamvita", 22, 300, 401, 390, 1/2.3f, 2041),
            new Weapon("Withering Burst", 22, 102, 1957, 610, 1/3.5f, 3651),
            new Weapon("Celestial Defiler", 23, 114, 2736, 680, 1/3.8f, 6705),
            new Weapon("Empyreal Solar Pulse", 23, 234, 1281, 380, 1/2.9f, 8584),
            new Weapon("Imperiled Polarized Catapult", 23, 234, 1704, 380, 1/2.6f, 3207),
            new Weapon("Imperiled Withering Burst", 23, 114, 2222, 620, 1/3.6f, 4084),
            new Weapon("Luminous Accelerated Accretion Applicator", 23, 300, 4991, 850, 1/4.2f, 15291),
            new Weapon("Luminous Distended Refractive Emission", 23, 356, 1747, 440, 1/3.5f, 3938),
            new Weapon("Operative's Blaster", 23, 234, 1302, 230, 1/2.5f, 6808),
            new Weapon("Out of Phase", 23, 435, 1564, 750, 1/3.6f, 3825),
            new Weapon("Point Defense Omega", 23, 261, 201, 260, 1/0.5f, 453),
            new Weapon("Red Beam Alpha", 23, 186, 1375, 230, 1/3.5f, 2296),
            new Weapon("Wondrous Swelled Refractive Emission", 23, 106, 687, 350, 1/3f, 1376),
            new Weapon("Cadet Beam", 1, 7, 65, 250, 1/0.6f, 159),
            new Weapon("Cadet's Beam", 1, 12, 95, 210, 1/0.9f, 331),
            new Weapon("Gigantic Surgical Laser", 1, 28, 198, 125, 1/1.1f, 698),
            new Weapon("Micro Surgical Laser", 1, 4, 150, 90, 1/1.1f, 503),
            new Weapon("Nano Surgical Laser", 1, 2, 146, 85, 1/1.1f, 475),
            new Weapon("Oversized Surgical Laser", 1, 14, 182, 114, 1/1.1f, 642),
            new Weapon("Surgical Laser", 1, 7, 159, 100, 1/1.1f, 559),
            new Weapon("Surgical Laser+", 1, 6, 166, 105, 1/1.1f, 559),
            new Weapon("Volcom's Beam", 3, 30, 191, 350, 1/1.3f, 423),
            new Weapon("Gigantic X-Surgical Laser", 4, 64, 471, 137, 1/1.6f, 1737),
            new Weapon("Micro X-Surgical Laser", 4, 8, 357, 99, 1/1.6f, 1251),
            new Weapon("Nano X-Surgical Laser", 4, 4, 347, 93, 1/1.6f, 1181),
            new Weapon("Oversized X-Surgical Laser", 4, 32, 433, 126, 1/1.6f, 1598),
            new Weapon("X-Surgical Laser", 4, 16, 377, 110, 1/1.6f, 1390),
            new Weapon("X-Surgical Laser+", 4, 14, 395, 115, 1/1.6f, 1390),
            new Weapon("Precision X-Surgical Laser", 5, 11, 466, 100, 1/1.7f, 1095),
            new Weapon("Psionic Wave Amplifier Alpha", 7, 23, 657, 110, 1/2.2f, 1664),
            new Weapon("Stock Cutting Beam", 7, 23, 286, 210, 1/1.4f, 790),
            new Weapon("Corticotomy Laser", 8, 22, 422, 210, 1/1.7f, 837),
            new Weapon("Plunder Beam", 8, 26, 341, 210, 1/1.5f, 922),
            new Weapon("Lancing Shiv", 9, 43, 360, 80, 1/1.1f, 745),
            new Weapon("Lobectomy Laser", 11, 34, 484, 210, 1/1.7f, 1232),
            new Weapon("Vazaha Kiss", 11, 79, 2141, 130, 1/3.2f, 5711),
            new Weapon("Leopard Scratch", 12, 32, 470, 210, 1/1.8f, 1173),
            new Weapon("Psionic Wave Amplifier Beta", 12, 36, 1250, 110, 1/2.8f, 2861),
            new Weapon("Slate Thorax", 12, 64, 1095, 420, 1/2.5f, 1372),
            new Weapon("Thyme Cannon", 12, 85, 520, 550, 1/1.8f, 1336),
            new Weapon("Vervaardiger 'Lancetor' SG-U", 12, 62, 708, 90, 1/1f, 991),
            new Weapon("Liposuction", 13, 55, 510, 300, 1/1.4f, 998),
            new Weapon("The Swan Maker", 13, 63, 582, 300, 1/1.4f, 1138),
            new Weapon("Mass Lipo Driver", 14, 64, 571, 300, 1/1.4f, 1102),
            new Weapon("Open Heart Laser", 14, 76, 486, 350, 1/1.9f, 1168),
            new Weapon("Primal Leopard Scratch", 14, 54, 577, 210, 1/1.9f, 1387),
            new Weapon("Transmyocardial Revascularization Laser", 14, 74, 696, 350, 1/2.2f, 1227),
            new Weapon("Vazaha Embrace", 14, 94, 2777, 130, 1/3.7f, 6996),
            new Weapon("Cutpurse Laser", 15, 235, 1552, 110, 1/2.7f, 4580),
            new Weapon("Horoscopist Thorax", 15, 79, 1337, 430, 1/2.6f, 1591),
            new Weapon("Lacerating Petals", 15, 92, 514, 550, 1/1.9f, 1283),
            new Weapon("Open Heart Lantern", 15, 142, 536, 390, 1/2.3f, 2130),
            new Weapon("Open Heart Excommunication", 16, 63, 420, 500, 1/1.7f, 909),
            new Weapon("Overdone Liposuction", 16, 65, 653, 300, 1/1.6f, 1227),
            new Weapon("Psionic Wave Amplifier Gamma", 16, 189, 1477, 110, 1/3.3f, 3139),
            new Weapon("Anterolateral Thoracotomy Laser", 17, 86, 868, 350, 1/2.5f, 1450),
            new Weapon("Improved Massive Offensive Tracking Laser", 17, 518, 1183, 530, 1/2.8f, 4235),
            new Weapon("Nyunachid Amzu", 17, 159, 500, 210, 1/1.5f, 1253),
            new Weapon("Vazaha Caress", 17, 419, 3127, 130, 1/4.1f, 7463),
            new Weapon("Vervaardiger 'Luxator' SG-T", 17, 80, 1050, 90, 1/1.2f, 1401),
            new Weapon("Bule Stethl", 18, 438, 3201, 130, 1/4.3f, 7508),
            new Weapon("Larceny Laser", 18, 270, 1881, 110, 1/3f, 5264),
            new Weapon("Love Cylinder", 18, 63, 532, 500, 1/2f, 1117),
            new Weapon("Morgan's Liposuction", 18, 55, 802, 140, 1/1.6f, 1335),
            new Weapon("Prognosticator Cylinder", 18, 72, 592, 500, 1/2f, 1243),
            new Weapon("Vampyre Fang", 18, 140, 432, 210, 1/1.5f, 1064),
            new Weapon("Damaged Excise Pulse Cannon", 19, 186, 1452, 500, 1/2.3f, 3282),
            new Weapon("Toomuch Liposuction", 19, 74, 763, 300, 1/1.7f, 1379),
            new Weapon("Excise Pulse Cannon", 20, 209, 1684, 500, 1/2.4f, 3758),
            new Weapon("Hephaestus' Paring Mallet", 20, 93, 641, 350, 1/2.3f, 1387),
            new Weapon("Lacerating Bloom", 20, 125, 676, 730, 1/2.2f, 1567),
            new Weapon("Lancing Tusks", 20, 84, 876, 80, 1/1.6f, 1564),
            new Weapon("Panther Fang", 20, 138, 1514, 100, 1/3.2f, 2670),
            new Weapon("Panther Fangs", 20, 271, 1881, 100, 1/3.2f, 3317),
            new Weapon("Primal Panther Fangs", 20, 151, 1567, 100, 1/3.2f, 2763),
            new Weapon("Psionic Wave Amplifier Delta", 20, 225, 1890, 110, 1/3.8f, 3750),
            new Weapon("Sweeney T's Razor", 20, 120, 625, 350, 1/2.1f, 1488),
            new Weapon("Dark Diablo's Trident", 21, 209, 977, 390, 1/2.6f, 2542),
            new Weapon("Hephaestus' Paring Hammer", 21, 96, 1022, 350, 1/2.8f, 1595),
            new Weapon("Hephaestus' Paring Maul", 21, 114, 562, 350, 1/2.4f, 1709),
            new Weapon("Hephaestus' Paring Striker", 21, 114, 602, 350, 1/2.4f, 1941),
            new Weapon("Kleptomaniac Laser", 21, 306, 2224, 110, 1/3.3f, 5918),
            new Weapon("Lacerating Flower", 21, 193, 1068, 830, 1/2.7f, 2747),
            new Weapon("Lancing Cestus", 21, 94, 1032, 80, 1/1.7f, 1820),
            new Weapon("Strontium Cannon", 21, 188, 1412, 630, 1/3f, 3632),
            new Weapon("Vervaardiger 'Lacerator' SG-X", 21, 102, 1506, 90, 1/1.4f, 1938),
            new Weapon("Vulcan's Paring Impact", 21, 122, 604, 350, 1/2.4f, 1837),
            new Weapon("Vulcan's Paring Malleus", 21, 122, 863, 350, 1/2.4f, 1837),
            new Weapon("Vulcan's Paring Percussor", 21, 122, 647, 350, 1/2.4f, 2087),
            new Weapon("Capital Death Trebuchet Driver", 22, 496, 3144, 450, 1/3.1f, 8002),
            new Weapon("Capital Lipo Driver", 22, 159, 1811, 330, 1/2.4f, 3505),
            new Weapon("Cara Amzuchid", 22, 73, 905, 170, 1/2.5f, 1263),
            new Weapon("Cara Amzuchidara", 22, 99, 977, 170, 1/2.5f, 1364),
            new Weapon("Chid Adiz Mardana", 22, 84, 1191, 240, 1/1.8f, 1886),
            new Weapon("Corrupted Cyborg Incision", 22, 299, 1524, 260, 1/3.1f, 4389),
            new Weapon("Corrupted Cyborg Reach", 22, 46, 457, 390, 1/2.1f, 561),
            new Weapon("Harrier Talons", 22, 186, 1176, 630, 1/2.8f, 2916),
            new Weapon("Hazardous PUT-TY Burst", 22, 137, 1520, 300, 1/1.9f, 2648),
            new Weapon("Hazardous PUT-TY Burst+", 22, 123, 1595, 315, 1/1.9f, 2648),
            new Weapon("Lacerating Blossom", 22, 216, 1216, 830, 1/2.8f, 3084),
            new Weapon("Lancing Talon", 22, 105, 1136, 80, 1/1.7f, 1979),
            new Weapon("Phased Cannon", 22, 151, 1306, 200, 1/2f, 2528),
            new Weapon("Rajanicaragupta Amzuchid", 22, 110, 1134, 350, 1/2.9f, 1741),
            new Weapon("Resection Clench", 22, 79, 1992, 370, 1/2.7f, 2574),
            new Weapon("Selenite Pulse Gun", 22, 226, 2136, 380, 1/2.6f, 4651),
            new Weapon("Single Lacerating Blossom", 22, 216, 1222, 830, 1/2.8f, 3099),
            new Weapon("Vampyre Large Fang", 22, 274, 782, 230, 1/2f, 2002),
            new Weapon("Crystalline Cannon", 23, 193, 1803, 380, 1/3.3f, 4410),
            new Weapon("Empyreal Divide", 23, 464, 2494, 320, 1/5f, 8160),
            new Weapon("Imperiled Phased Cannon", 23, 170, 1518, 200, 1/2.1f, 2903),
            new Weapon("Luminous Destabilizing Implosion Rigidifier", 23, 618, 2450, 600, 1/3.4f, 21445),
            new Weapon("Luminous Discrete Oscillator Cluster", 23, 575, 4089, 130, 1/5f, 8830),
            new Weapon("Luminous Iterative Focusing Emitter", 23, 131, 3099, 460, 1/3.1f, 4340),
            new Weapon("Operative's Barrage", 23, 435, 2562, 750, 1/4f, 7162),
            new Weapon("Slice and Dice", 23, 170, 1590, 330, 1/2.2f, 3040),
            new Weapon("Wondrous Weakened Ruptured Rigidifier", 23, 74, 877, 240, 1/1.7f, 1372),
            new Weapon("Gigantic Shield Transference", 1, 24, 47, 237, 1/0.5f, 40),
            new Weapon("Micro Shield Transference", 1, 3, 36, 171, 1/0.5f, 28),
            new Weapon("Monkey Shield Transference", 1, 12, 38, 240, 1/0.5f, 35),
            new Weapon("Nano Shield Transference", 1, 2, 35, 161, 1/0.5f, 27),
            new Weapon("Oversized Shield Transference", 1, 12, 43, 218, 1/0.5f, 36),
            new Weapon("Shield Transference", 1, 6, 38, 190, 1/0.5f, 32),
            new Weapon("Shield Transference+", 1, 5, 39, 199, 1/0.5f, 32),
            new Weapon("Jack Healer", 2, 14, 51, 240, 1/0.5f, 45),
            new Weapon("Gigantic Shield Transference II", 4, 104, 76, 375, 1/0.6f, 65),
            new Weapon("Micro Shield Transference II", 4, 13, 57, 270, 1/0.6f, 46),
            new Weapon("Monkey Shield Transference II", 4, 28, 53, 300, 1/0.6f, 45),
            new Weapon("Nano Shield Transference II", 4, 7, 56, 255, 1/0.6f, 44),
            new Weapon("Oversized Shield Transference II", 4, 52, 70, 345, 1/0.6f, 59),
            new Weapon("Rime Shield Transference", 4, 18, 75, 240, 1/0.6f, 64),
            new Weapon("Shield Transference II", 4, 26, 61, 300, 1/0.6f, 52),
            new Weapon("Shield Transference II+", 4, 23, 64, 315, 1/0.6f, 52),
            new Weapon("Healing Burst I", 7, 35, 183, 250, 1/0.9f, 161),
            new Weapon("Parasitic Shield Transference I", 7, 35, 75, 190, 1/0.6f, 54),
            new Weapon("Gigantic Shield Transference III", 8, 80, 87, 300, 1/0.6f, 62),
            new Weapon("Micro Shield Transference III", 8, 10, 66, 216, 1/0.6f, 45),
            new Weapon("Monkey Shield Transference III", 8, 41, 82, 300, 1/0.7f, 64),
            new Weapon("Nano Shield Transference III", 8, 5, 64, 204, 1/0.6f, 42),
            new Weapon("Oversized Shield Transference III", 8, 40, 80, 276, 1/0.6f, 57),
            new Weapon("Shield Transference III", 8, 20, 70, 240, 1/0.6f, 50),
            new Weapon("Shield Transference III+", 8, 18, 73, 252, 1/0.6f, 50),
            new Weapon("Constable Wand", 10, 56, 176, 240, 1/0.8f, 131),
            new Weapon("Engineer Chain Gatling Transfer MK I", 10, 65, 81, 300, 1/0.5f, 60),
            new Weapon("Anti UnDe-Puzzler", 11, 55, 145, 300, 1/0.8f, 106),
            new Weapon("De-Puzzeler", 11, 48, 128, 300, 1/0.8f, 93),
            new Weapon("Healing Burst II", 11, 47, 274, 250, 1/1.1f, 222),
            new Weapon("Monkey De-Puzzeler", 11, 55, 116, 300, 1/0.8f, 85),
            new Weapon("Parasitic Shield Transference II", 11, 63, 123, 190, 1/0.8f, 82),
            new Weapon("Elephant Beam", 12, 218, 169, 550, 1/0.9f, 134),
            new Weapon("De-UnMaker", 14, 65, 183, 300, 1/0.9f, 126),
            new Weapon("Engineer Chain Gatling Transfer MK II", 14, 180, 86, 500, 1/0.5f, 59),
            new Weapon("Monkey Reformatter", 14, 65, 147, 300, 1/0.9f, 101),
            new Weapon("Primal Elephant Beam", 14, 264, 174, 550, 1/1f, 133),
            new Weapon("Reformatter", 14, 58, 162, 300, 1/0.9f, 112),
            new Weapon("Healing Burst III", 15, 166, 375, 250, 1/1.3f, 281),
            new Weapon("Parasitic Shield Transference III", 15, 152, 160, 190, 1/0.9f, 98),
            new Weapon("Parasitic Shield Transference III+", 15, 82, 168, 199, 1/0.9f, 98),
            new Weapon("Lover's Embrace", 16, 234, 260, 330, 1/1.1f, 192),
            new Weapon("Engineer Chain Gatling Transfer MK III", 17, 211, 94, 500, 1/0.5f, 62),
            new Weapon("Monkey Un-Reformatter", 17, 167, 179, 300, 1/1f, 117),
            new Weapon("Re-Engineerer", 17, 129, 438, 90, 1/1.2f, 285),
            new Weapon("Un-Reformatter", 17, 159, 213, 300, 1/1f, 139),
            new Weapon("Vazaha Monkey Re-structron", 17, 137, 373, 90, 1/1.2f, 243),
            new Weapon("Vazaha Re-structron", 17, 131, 444, 90, 1/1.2f, 289),
            new Weapon("Apprentice's Wand", 18, 118, 170, 240, 1/0.9f, 99),
            new Weapon("Master Chain Gatling Transfer Prototype", 18, 367, 131, 330, 1/0.5f, 93),
            new Weapon("Golagoay Vazaha Re-structron", 19, 168, 286, 100, 1/1.1f, 180),
            new Weapon("Healing Burst IV", 19, 200, 484, 250, 1/1.5f, 338),
            new Weapon("Parasitic Shield Transference IV", 19, 192, 199, 190, 1/1f, 114),
            new Weapon("Parasitic Shield Transference IV+", 19, 107, 208, 199, 1/1f, 114),
            new Weapon("Armada Chain Gatling Transfer", 20, 239, 102, 500, 1/0.5f, 63),
            new Weapon("Armada Charge Wand", 20, 201, 255, 300, 1/1f, 158),
            new Weapon("Armada Wand", 20, 154, 194, 300, 1/1f, 120),
            new Weapon("Brackish Poseidon Shield Transference", 20, 146, 147, 500, 1/1f, 91),
            new Weapon("Bunny Resurrection", 20, 129, 339, 500, 1/1.3f, 210),
            new Weapon("Chain Gatling Overcharger", 20, 276, 91, 330, 1/0.5f, 63),
            new Weapon("Lover's Protection", 20, 279, 315, 330, 1/1.2f, 217),
            new Weapon("Master Chain Gatling Transfer", 20, 399, 126, 330, 1/0.5f, 87),
            new Weapon("Primal Rhino Restructuranter", 20, 312, 692, 280, 1/1.8f, 534),
            new Weapon("Rhino Restructuranter", 20, 338, 531, 300, 1/1.5f, 410),
            new Weapon("The Emperor's Wand", 20, 164, 250, 400, 1/1.1f, 155),
            new Weapon("Distilled Neptune Shield Transference", 21, 131, 183, 320, 1/1f, 102),
            new Weapon("Distilled Poseidon Shield Transference", 21, 134, 142, 400, 1/1f, 79),
            new Weapon("Faranji Gatling Shield Transference", 21, 332, 125, 300, 1/0.5f, 76),
            new Weapon("Neptune Hippios Shield Transference", 21, 202, 210, 500, 1/1.1f, 128),
            new Weapon("Parasitic Shield Transference V", 21, 224, 208, 190, 1/1f, 115),
            new Weapon("Parasitic Shield Transference V+", 21, 131, 218, 199, 1/1f, 115),
            new Weapon("Poseidon Hippios Shield Transference", 21, 188, 196, 500, 1/1.1f, 120),
            new Weapon("Poseidon Shield Transference", 21, 174, 181, 500, 1/1.1f, 110),
            new Weapon("Surging Neptune Hippios Shield Transference", 21, 359, 850, 280, 1/1.8f, 646),
            new Weapon("Surging Neptune Shield Transference", 21, 422, 556, 300, 1/1.6f, 422),
            new Weapon("Surging Poseidon Hippios Shield Transference", 21, 393, 563, 300, 1/1.6f, 428),
            new Weapon("Surging Poseidon Shield Transference", 21, 432, 378, 380, 1/1.4f, 287),
            new Weapon("Vazaha Chain Gatling Bound", 21, 584, 189, 380, 1/0.5f, 144),
            new Weapon("Alien Regenerative Burst", 22, 197, 347, 400, 1/1.2f, 209),
            new Weapon("Dhatri Bhisaj", 22, 180, 220, 500, 1/1.1f, 132),
            new Weapon("Dhatri Bhisajdeva", 22, 195, 233, 500, 1/1.1f, 140),
            new Weapon("Dhatri Bhisajdeva'a", 22, 209, 258, 500, 1/1.1f, 155),
            new Weapon("Healing Burst V", 22, 225, 552, 250, 1/1.6f, 367),
            new Weapon("Kalthi Aid", 22, 177, 299, 400, 1/1.2f, 179),
            new Weapon("Mythos Stream", 22, 180, 222, 500, 1/1.1f, 133),
            new Weapon("Oozing Parasitic Shield Transference", 22, 281, 254, 190, 1/1.1f, 138),
            new Weapon("Oozing Parasitic Shield Transference+", 22, 174, 266, 199, 1/1.1f, 138),
            new Weapon("Oozing Parasitic Shield Transference+2", 22, 156, 279, 209, 1/1.1f, 138),
            new Weapon("Point Defense Gatling Shield Transference", 22, 63, 60, 500, 1/0.5f, 26),
            new Weapon("Shattered Kalthi Aid", 22, 118, 191, 400, 1/1.2f, 115),
            new Weapon("Shield Revitalizer", 22, 789, 830, 360, 1/2f, 709),
            new Weapon("Vaidaya Bhisajamzu", 22, 485, 385, 330, 1/1.3f, 256),
            new Weapon("Celestial Astrarium Wand", 23, 972, 686, 750, 1/1.8f, 577),
            new Weapon("Celestial Surge Transference", 23, 423, 598, 300, 1/1.7f, 440),
            new Weapon("Empyreal Transference", 23, 392, 664, 300, 1/1.7f, 488),
            new Weapon("Imperiled Shield Revitalizer", 23, 884, 915, 360, 1/2f, 769),
            new Weapon("Luminous Transmographic Nullification Lineament", 23, 413, 951, 470, 1/1.9f, 699),
        };
        public static List<Shield> shields = new()
        {
            new Shield() {
    name = "Arcadian Shield",
    tech = 0,
    bank = 1700,
    regen = 26,
    size = 11,
    elec = 10,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Cadet's FirstLine",
    tech = 0,
    bank = 910,
    regen = 21,
    size = 3,
    elec = 8,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Defective FirstLine",
    tech = 0,
    bank = 82,
    regen = 0,
    size = 2,
    elec = 0,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Faranji Supreme Defence",
    tech = 0,
    bank = 1900,
    regen = 4,
    size = 2,
    elec = 1,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "FeatherWall",
    tech = 0,
    bank = 1100,
    regen = 25,
    size = 3,
    elec = 10,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "FeatherWall+",
    tech = 0,
    bank = 1200,
    regen = 28,
    size = 3,
    elec = 11,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "FirstLine",
    tech = 0,
    bank = 1000,
    regen = 29,
    size = 3,
    elec = 17,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "FirstLine+",
    tech = 0,
    bank = 1100,
    regen = 32,
    size = 3,
    elec = 19,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Flyswatter Carapace",
    tech = 0,
    bank = 600,
    regen = 9,
    size = 2,
    elec = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Foundry",
    tech = 0,
    bank = 1300,
    regen = 30,
    size = 4,
    elec = 12,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Foundry+",
    tech = 0,
    bank = 1400,
    regen = 33,
    size = 3,
    elec = 13,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Fractured Flyswatter Carapace",
    tech = 0,
    bank = 350,
    regen = 8,
    size = 2,
    elec = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gigantic Foundry",
    tech = 0,
    bank = 1500,
    regen = 36,
    size = 11,
    elec = 14,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Micro Foundry",
    tech = 0,
    bank = 1100,
    regen = 26,
    size = 2,
    elec = 10,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nano Foundry",
    tech = 0,
    bank = 1000,
    regen = 24,
    size = 2,
    elec = 9,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nonregen Missile Shielding",
    tech = 0,
    bank = 2200,
    regen = 5,
    size = 4,
    elec = 2,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized Foundry",
    tech = 0,
    bank = 1500,
    regen = 34,
    size = 6,
    elec = 13,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "FeatherWall De-lux",
    tech = 1,
    bank = 1700,
    regen = 39,
    size = 4,
    elec = 15,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gigantic Guardian",
    tech = 1,
    bank = 2500,
    regen = 37,
    size = 16,
    elec = 14,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Guardian",
    tech = 1,
    bank = 2200,
    regen = 34,
    size = 5,
    elec = 13,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Guardian+",
    tech = 1,
    bank = 2500,
    regen = 37,
    size = 5,
    elec = 14,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Micro Guardian",
    tech = 1,
    bank = 2000,
    regen = 30,
    size = 3,
    elec = 12,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nano Guardian",
    tech = 1,
    bank = 1700,
    regen = 25,
    size = 2,
    elec = 10,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Old Man Block",
    tech = 1,
    bank = 2500,
    regen = 26,
    size = 4,
    elec = 10,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized Guardian",
    tech = 1,
    bank = 2600,
    regen = 39,
    size = 9,
    elec = 15,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Toughened Flyswatter Carapace",
    tech = 1,
    bank = 1100,
    regen = 9,
    size = 3,
    elec = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Haven 1",
    tech = 1,
    bank = 3300,
    regen = 50,
    size = 6,
    elec = 20,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Shield() {
    name = "Vazaha Protector 1",
    tech = 1,
    bank = 2500,
    regen = 57,
    size = 3,
    elec = 22,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Sanctuary 1",
    tech = 1,
    bank = 3800,
    regen = 39,
    size = 6,
    elec = 15,
    multipliers = new() {
        resistances = 0.04f,
    }
},

new Shield() {
    name = "Cadet Blockade",
    tech = 2,
    bank = 3500,
    regen = 50,
    size = 4,
    elec = 20,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Ganglinite Alphawall",
    tech = 2,
    bank = 3500,
    regen = 51,
    size = 6,
    elec = 20,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Hardened Flyswatter Carapace",
    tech = 2,
    bank = 1600,
    regen = 4,
    size = 7,
    elec = 1,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Ice Shield",
    tech = 2,
    bank = 2600,
    regen = 37,
    size = 4,
    elec = 14,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Jelly's Carapace",
    tech = 2,
    bank = 2400,
    regen = 66,
    size = 3,
    elec = 39,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Jetstream",
    tech = 2,
    bank = 2200,
    regen = 41,
    size = 5,
    elec = 8,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Mythstream",
    tech = 2,
    bank = 2000,
    regen = 38,
    size = 5,
    elec = 3,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Photon Barricade",
    tech = 2,
    bank = 3600,
    regen = 35,
    size = 6,
    elec = 14,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Slipstream",
    tech = 2,
    bank = 2100,
    regen = 40,
    size = 5,
    elec = 8,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Slipstream+",
    tech = 2,
    bank = 2300,
    regen = 44,
    size = 5,
    elec = 8,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Haven 2",
    tech = 2,
    bank = 4600,
    regen = 66,
    size = 6,
    elec = 26,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Shield() {
    name = "Vazaha Protector 2",
    tech = 2,
    bank = 3700,
    regen = 80,
    size = 4,
    elec = 32,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Sanctuary 2",
    tech = 2,
    bank = 5600,
    regen = 55,
    size = 9,
    elec = 22,
    multipliers = new() {
        resistances = 0.04f,
    }
},

new Shield() {
    name = "Volcom Armor",
    tech = 2,
    bank = 3200,
    regen = 31,
    size = 5,
    elec = 12,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Bionic Rat Shield",
    tech = 3,
    bank = 1300,
    regen = 33,
    size = 9,
    elec = 13,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Biowall",
    tech = 3,
    bank = 2900,
    regen = 108,
    size = 9,
    elec = 86,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Frost Shield",
    tech = 3,
    bank = 3700,
    regen = 52,
    size = 6,
    elec = 20,
    multipliers = new() {
        range = 0.05f,
    }
},

new Shield() {
    name = "Gigantic Ion Wall",
    tech = 3,
    bank = 5900,
    regen = 57,
    size = 33,
    elec = 22,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Ion Wall",
    tech = 3,
    bank = 5000,
    regen = 48,
    size = 8,
    elec = 19,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Ion Wall+",
    tech = 3,
    bank = 5500,
    regen = 53,
    size = 8,
    elec = 21,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Micro Ion Wall",
    tech = 3,
    bank = 4400,
    regen = 43,
    size = 4,
    elec = 17,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nano Ion Wall",
    tech = 3,
    bank = 4000,
    regen = 39,
    size = 3,
    elec = 15,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized Ion Wall",
    tech = 3,
    bank = 5600,
    regen = 54,
    size = 16,
    elec = 21,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Haven 3",
    tech = 3,
    bank = 6300,
    regen = 88,
    size = 8,
    elec = 35,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Shield() {
    name = "Vazaha Protector 3",
    tech = 3,
    bank = 5100,
    regen = 107,
    size = 5,
    elec = 42,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Sanctuary 3",
    tech = 3,
    bank = 7600,
    regen = 74,
    size = 11,
    elec = 29,
    multipliers = new() {
        resistances = 0.04f,
    }
},

new Shield() {
    name = "Bule Angelic Paintjob",
    tech = 4,
    bank = 6900,
    regen = 95,
    size = 6,
    elec = 38,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gigantic Pink Envelope",
    tech = 4,
    bank = 5500,
    regen = 142,
    size = 37,
    elec = 85,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Micro Pink Envelope",
    tech = 4,
    bank = 4100,
    regen = 105,
    size = 5,
    elec = 63,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nano Pink Envelope",
    tech = 4,
    bank = 3700,
    regen = 96,
    size = 3,
    elec = 57,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized Pink Envelope",
    tech = 4,
    bank = 5300,
    regen = 136,
    size = 18,
    elec = 81,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Pink Envelope",
    tech = 4,
    bank = 4600,
    regen = 119,
    size = 9,
    elec = 71,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Pink Envelope+",
    tech = 4,
    bank = 5100,
    regen = 130,
    size = 9,
    elec = 78,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Rime Shield",
    tech = 4,
    bank = 4900,
    regen = 67,
    size = 7,
    elec = 26,
    multipliers = new() {
        energyRegen = 0.04f,
    }
},

new Shield() {
    name = "Topaz Traveler",
    tech = 4,
    bank = 4700,
    regen = 96,
    size = 7,
    elec = 38,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Blue Shield",
    tech = 5,
    bank = 7100,
    regen = 142,
    size = 12,
    elec = 47,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Faranji Traveller",
    tech = 5,
    bank = 4300,
    regen = 152,
    size = 4,
    elec = 101,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Flux Encasement",
    tech = 5,
    bank = 8500,
    regen = 78,
    size = 13,
    elec = 26,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Flux Encasement+",
    tech = 5,
    bank = 9400,
    regen = 86,
    size = 13,
    elec = 28,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Ghoststream",
    tech = 5,
    bank = 4900,
    regen = 86,
    size = 10,
    elec = 5,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gigantic Flux Encasement",
    tech = 5,
    bank = 10000,
    regen = 92,
    size = 54,
    elec = 30,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Glacial Shield",
    tech = 5,
    bank = 6300,
    regen = 84,
    size = 8,
    elec = 28,
    multipliers = new() {
        energyUseMultiplier = -0.08f,
    }
},

new Shield() {
    name = "Micro Flux Encasement",
    tech = 5,
    bank = 7600,
    regen = 69,
    size = 7,
    elec = 23,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Mythos Web",
    tech = 5,
    bank = 9300,
    regen = 20,
    size = 13,
    elec = 6,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nano Flux Encasement",
    tech = 5,
    bank = 6900,
    regen = 63,
    size = 4,
    elec = 21,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized Flux Encasement",
    tech = 5,
    bank = 9600,
    regen = 88,
    size = 27,
    elec = 29,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Santa's Sleighstream",
    tech = 5,
    bank = 6100,
    regen = 107,
    size = 12,
    elec = 17,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Haven 4",
    tech = 5,
    bank = 10700,
    regen = 143,
    size = 12,
    elec = 47,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Shield() {
    name = "Vazaha Protector 4",
    tech = 5,
    bank = 8700,
    regen = 174,
    size = 8,
    elec = 58,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Sanctuary 4",
    tech = 5,
    bank = 13100,
    regen = 120,
    size = 18,
    elec = 40,
    multipliers = new() {
        resistances = 0.04f,
    }
},

new Shield() {
    name = "Ares Shield",
    tech = 6,
    bank = 10300,
    regen = 203,
    size = 63,
    elec = 58,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Ares Shield+",
    tech = 6,
    bank = 11300,
    regen = 223,
    size = 62,
    elec = 63,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Entomber",
    tech = 6,
    bank = 12000,
    regen = 157,
    size = 6,
    elec = 44,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gigantic Rush Paste",
    tech = 6,
    bank = 4400,
    regen = 341,
    size = 45,
    elec = 292,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Helium Wall",
    tech = 6,
    bank = 13200,
    regen = 28,
    size = 64,
    elec = 8,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Jetflow",
    tech = 6,
    bank = 6400,
    regen = 111,
    size = 10,
    elec = 15,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Micro Rush Paste",
    tech = 6,
    bank = 3400,
    regen = 264,
    size = 6,
    elec = 226,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nano Rush Paste",
    tech = 6,
    bank = 3000,
    regen = 235,
    size = 3,
    elec = 201,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized Rush Paste",
    tech = 6,
    bank = 4200,
    regen = 327,
    size = 22,
    elec = 280,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Rush Paste",
    tech = 6,
    bank = 3700,
    regen = 290,
    size = 11,
    elec = 248,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Rush Paste+",
    tech = 6,
    bank = 4100,
    regen = 319,
    size = 11,
    elec = 273,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Swabbies Mop",
    tech = 6,
    bank = 12200,
    regen = 159,
    size = 18,
    elec = 45,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Shield() {
    name = "Vazaha Defense Unit",
    tech = 6,
    bank = 11700,
    regen = 153,
    size = 14,
    elec = 43,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Aratta Krmikosalaghu",
    tech = 7,
    bank = 10700,
    regen = 94,
    size = 12,
    elec = 23,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Bule Bionic Wall",
    tech = 7,
    bank = 12300,
    regen = 206,
    size = 25,
    elec = 10,
    multipliers = new() {
        resistances = 0.2f,
    }
},

new Shield() {
    name = "Enforcer's Blockade",
    tech = 7,
    bank = 13600,
    regen = 174,
    size = 20,
    elec = 43,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Ensoothe Shield",
    tech = 7,
    bank = 11100,
    regen = 214,
    size = 18,
    elec = 53,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Ensoothe Shield+",
    tech = 7,
    bank = 12300,
    regen = 236,
    size = 18,
    elec = 59,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Expeditionary Blockade",
    tech = 7,
    bank = 11200,
    regen = 143,
    size = 13,
    elec = 35,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Shield() {
    name = "Gigantic White Prism",
    tech = 7,
    bank = 14800,
    regen = 190,
    size = 83,
    elec = 47,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Micro White Prism",
    tech = 7,
    bank = 10700,
    regen = 137,
    size = 9,
    elec = 34,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nano White Prism",
    tech = 7,
    bank = 10000,
    regen = 128,
    size = 5,
    elec = 32,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized White Prism",
    tech = 7,
    bank = 13900,
    regen = 178,
    size = 40,
    elec = 44,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Tourmaline Traveler",
    tech = 7,
    bank = 11300,
    regen = 145,
    size = 19,
    elec = 36,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Haven 5",
    tech = 7,
    bank = 16600,
    regen = 213,
    size = 18,
    elec = 53,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Shield() {
    name = "Vazaha Protector 5",
    tech = 7,
    bank = 13400,
    regen = 258,
    size = 11,
    elec = 64,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Sanctuary 5",
    tech = 7,
    bank = 20200,
    regen = 178,
    size = 26,
    elec = 44,
    multipliers = new() {
        resistances = 0.04f,
    }
},

new Shield() {
    name = "White Prism",
    tech = 7,
    bank = 12700,
    regen = 163,
    size = 19,
    elec = 40,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "White Prism+",
    tech = 7,
    bank = 14000,
    regen = 179,
    size = 19,
    elec = 44,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Argon Wall",
    tech = 8,
    bank = 18600,
    regen = 38,
    size = 46,
    elec = 8,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Buccaneer's Buckler",
    tech = 8,
    bank = 20200,
    regen = 254,
    size = 45,
    elec = 56,
    multipliers = new() {
        resistances = 0.05f,
    }
},

new Shield() {
    name = "Deadstop",
    tech = 8,
    bank = 17800,
    regen = 36,
    size = 23,
    elec = 8,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Fire Shield",
    tech = 8,
    bank = 12100,
    regen = 229,
    size = 16,
    elec = 50,
    multipliers = new() {
        energyRegen = 0.05f,
    }
},

new Shield() {
    name = "Firestream",
    tech = 8,
    bank = 8600,
    regen = 203,
    size = 18,
    elec = 67,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gigantic Quark Web",
    tech = 8,
    bank = 17000,
    regen = 147,
    size = 222,
    elec = 32,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Micro Quark Web",
    tech = 8,
    bank = 14600,
    regen = 126,
    size = 40,
    elec = 28,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Mythic Web",
    tech = 8,
    bank = 17400,
    regen = 219,
    size = 38,
    elec = 48,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nano Quark Web",
    tech = 8,
    bank = 11300,
    regen = 98,
    size = 13,
    elec = 21,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized Quark Web",
    tech = 8,
    bank = 17000,
    regen = 147,
    size = 222,
    elec = 32,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Paxian Constitutional Explorer",
    tech = 8,
    bank = 11900,
    regen = 197,
    size = 22,
    elec = 21,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Paxian Excelsior Explorer",
    tech = 8,
    bank = 10800,
    regen = 178,
    size = 11,
    elec = 19,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Quark Web",
    tech = 8,
    bank = 16000,
    regen = 138,
    size = 85,
    elec = 30,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Quark Web+",
    tech = 8,
    bank = 17600,
    regen = 152,
    size = 84,
    elec = 33,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Stiffened Alien Cocoon",
    tech = 8,
    bank = 6800,
    regen = 224,
    size = 10,
    elec = 99,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Strontium Starter Shield",
    tech = 8,
    bank = 18900,
    regen = 237,
    size = 59,
    elec = 52,
    multipliers = new() {
        energyUseMultiplier = 0.1f,
        damage = 0.05f,
    }
},

new Shield() {
    name = "Suqq'uka'urqa",
    tech = 8,
    bank = 14900,
    regen = 246,
    size = 35,
    elec = 27,
    multipliers = new() {
        damage = 0.02f,
    }
},

new Shield() {
    name = "Defunctstop",
    tech = 9,
    bank = 21500,
    regen = 43,
    size = 40,
    elec = 8,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Deimos Blockade",
    tech = 9,
    bank = 16800,
    regen = 273,
    size = 26,
    elec = 27,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Epsilon Ice",
    tech = 9,
    bank = 16100,
    regen = 299,
    size = 25,
    elec = 59,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Epsilon Ice+",
    tech = 9,
    bank = 17700,
    regen = 329,
    size = 25,
    elec = 65,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gigantic Epsilon Ice",
    tech = 9,
    bank = 18000,
    regen = 335,
    size = 107,
    elec = 67,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Hidden Castle",
    tech = 9,
    bank = 14900,
    regen = 242,
    size = 23,
    elec = 9,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Johannson's Blockade",
    tech = 9,
    bank = 15500,
    regen = 252,
    size = 24,
    elec = 25,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Micro Epsilon Ice",
    tech = 9,
    bank = 14000,
    regen = 260,
    size = 12,
    elec = 52,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Mzungu Armorite",
    tech = 9,
    bank = 29600,
    regen = 252,
    size = 19,
    elec = 50,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nano Epsilon Ice",
    tech = 9,
    bank = 13100,
    regen = 243,
    size = 7,
    elec = 48,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized Epsilon Ice",
    tech = 9,
    bank = 20200,
    regen = 249,
    size = 56,
    elec = 49,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Haven 6",
    tech = 9,
    bank = 24100,
    regen = 297,
    size = 25,
    elec = 59,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Shield() {
    name = "Vazaha Protector 6",
    tech = 9,
    bank = 19400,
    regen = 360,
    size = 15,
    elec = 72,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Sanctuary 6",
    tech = 9,
    bank = 29300,
    regen = 249,
    size = 38,
    elec = 49,
    multipliers = new() {
        resistances = 0.04f,
    }
},

new Shield() {
    name = "Airstream",
    tech = 10,
    bank = 12900,
    regen = 236,
    size = 18,
    elec = 42,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Condemned Shielding",
    tech = 10,
    bank = 18700,
    regen = 342,
    size = 31,
    elec = 62,
    multipliers = new() {
        energy = 0.5f,
    }
},

new Shield() {
    name = "Constable's Blockade",
    tech = 10,
    bank = 23300,
    regen = 425,
    size = 34,
    elec = 77,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Faranji Hiker",
    tech = 10,
    bank = 12300,
    regen = 394,
    size = 13,
    elec = 143,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gamma Field",
    tech = 10,
    bank = 18300,
    regen = 292,
    size = 28,
    elec = 26,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gamma Field+",
    tech = 10,
    bank = 20100,
    regen = 321,
    size = 27,
    elec = 29,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gigantic Gamma Field",
    tech = 10,
    bank = 21900,
    regen = 351,
    size = 126,
    elec = 31,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Jetflood",
    tech = 10,
    bank = 15300,
    regen = 244,
    size = 27,
    elec = 22,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "LifelessStop",
    tech = 10,
    bank = 26300,
    regen = 52,
    size = 64,
    elec = 9,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Micro Gamma Field",
    tech = 10,
    bank = 14400,
    regen = 229,
    size = 12,
    elec = 8,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nano Gamma Field",
    tech = 10,
    bank = 13400,
    regen = 214,
    size = 7,
    elec = 7,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized Gamma Field",
    tech = 10,
    bank = 21400,
    regen = 343,
    size = 62,
    elec = 31,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Sleighstream",
    tech = 10,
    bank = 14200,
    regen = 227,
    size = 26,
    elec = 20,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Spiritstream",
    tech = 10,
    bank = 12000,
    regen = 191,
    size = 17,
    elec = 6,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Suqq'uka'qo",
    tech = 10,
    bank = 20900,
    regen = 335,
    size = 48,
    elec = 30,
    multipliers = new() {
        damage = 0.02f,
    }
},

new Shield() {
    name = "Vanity Mirror",
    tech = 10,
    bank = 22100,
    regen = 268,
    size = 24,
    elec = 48,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Aratta Krmikos'aguru",
    tech = 11,
    bank = 21200,
    regen = 175,
    size = 22,
    elec = 29,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gigantic Strep Paste",
    tech = 11,
    bank = 10400,
    regen = 734,
    size = 51,
    elec = 367,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Lyceum Stealth Matrix",
    tech = 11,
    bank = 19100,
    regen = 300,
    size = 29,
    elec = 25,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Micro Strep Paste",
    tech = 11,
    bank = 8000,
    regen = 566,
    size = 11,
    elec = 283,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nano Strep Paste",
    tech = 11,
    bank = 7400,
    regen = 528,
    size = 6,
    elec = 264,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized Strep Paste",
    tech = 11,
    bank = 9000,
    regen = 639,
    size = 23,
    elec = 319,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Rubber Ducky",
    tech = 11,
    bank = 9100,
    regen = 646,
    size = 16,
    elec = 323,
    multipliers = new() {
        damage = 0.15f,
    }
},

new Shield() {
    name = "Storm Gate",
    tech = 11,
    bank = 9000,
    regen = 639,
    size = 23,
    elec = 319,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Strep Paste",
    tech = 11,
    bank = 8600,
    regen = 608,
    size = 17,
    elec = 304,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Strep Paste+",
    tech = 11,
    bank = 9400,
    regen = 669,
    size = 17,
    elec = 334,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Haven 7",
    tech = 11,
    bank = 33200,
    regen = 396,
    size = 34,
    elec = 66,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Shield() {
    name = "Vazaha Protector 7",
    tech = 11,
    bank = 26700,
    regen = 481,
    size = 20,
    elec = 80,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Sanctuary 7",
    tech = 11,
    bank = 40400,
    regen = 332,
    size = 51,
    elec = 55,
    multipliers = new() {
        resistances = 0.04f,
    }
},

new Shield() {
    name = "Bear Pelt",
    tech = 12,
    bank = 36100,
    regen = 293,
    size = 71,
    elec = 45,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Doomed Shielding",
    tech = 12,
    bank = 28900,
    regen = 341,
    size = 51,
    elec = 52,
    multipliers = new() {
        energy = 0.5f,
        firingCooldownDivider = 0.2f,
    }
},

new Shield() {
    name = "Elephant Hide",
    tech = 12,
    bank = 33100,
    regen = 390,
    size = 91,
    elec = 60,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gigantic Protein Strand Armor",
    tech = 12,
    bank = 35900,
    regen = 291,
    size = 187,
    elec = 44,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Juju'qo",
    tech = 12,
    bank = 25100,
    regen = 390,
    size = 55,
    elec = 12,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Leopard Fur",
    tech = 12,
    bank = 17200,
    regen = 266,
    size = 20,
    elec = 8,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Lunar Blockade",
    tech = 12,
    bank = 26400,
    regen = 409,
    size = 30,
    elec = 31,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Micro Protein Strand Armor",
    tech = 12,
    bank = 26500,
    regen = 215,
    size = 19,
    elec = 33,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Monkey Skin",
    tech = 12,
    bank = 23900,
    regen = 424,
    size = 36,
    elec = 65,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nano Protein Strand Armor",
    tech = 12,
    bank = 24700,
    regen = 200,
    size = 10,
    elec = 30,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized Protein Strand Armor",
    tech = 12,
    bank = 34400,
    regen = 279,
    size = 90,
    elec = 42,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Paxian Ambassador's Explorer",
    tech = 12,
    bank = 21300,
    regen = 330,
    size = 39,
    elec = 25,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Paxian Galactic Explorer",
    tech = 12,
    bank = 20200,
    regen = 314,
    size = 37,
    elec = 24,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Protein Strand Armor",
    tech = 12,
    bank = 29900,
    regen = 242,
    size = 40,
    elec = 37,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Protein Strand Armor+",
    tech = 12,
    bank = 32900,
    regen = 267,
    size = 40,
    elec = 41,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Simple Space Troll Shield",
    tech = 12,
    bank = 12800,
    regen = 897,
    size = 47,
    elec = 414,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Strengthened Alien Cocoon",
    tech = 12,
    bank = 12900,
    regen = 400,
    size = 18,
    elec = 123,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Thunder Gate",
    tech = 12,
    bank = 10400,
    regen = 728,
    size = 26,
    elec = 336,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Tiger Armor",
    tech = 12,
    bank = 32000,
    regen = 377,
    size = 66,
    elec = 58,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Hail Gate",
    tech = 13,
    bank = 11900,
    regen = 824,
    size = 29,
    elec = 353,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Pearly Gate",
    tech = 13,
    bank = 23500,
    regen = 360,
    size = 27,
    elec = 10,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Undeadstop",
    tech = 13,
    bank = 37800,
    regen = 72,
    size = 35,
    elec = 10,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Haven 8",
    tech = 13,
    bank = 44000,
    regen = 511,
    size = 44,
    elec = 73,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Shield() {
    name = "Vazaha Protector 8",
    tech = 13,
    bank = 35500,
    regen = 621,
    size = 26,
    elec = 88,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Sanctuary 8",
    tech = 13,
    bank = 53600,
    regen = 429,
    size = 67,
    elec = 61,
    multipliers = new() {
        resistances = 0.04f,
    }
},

new Shield() {
    name = "Basil Sheath",
    tech = 14,
    bank = 39800,
    regen = 687,
    size = 111,
    elec = 91,
    multipliers = new() {
        damage = 0.12f,
    }
},

new Shield() {
    name = "Blizzard Gate",
    tech = 14,
    bank = 13600,
    regen = 926,
    size = 33,
    elec = 370,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Diamond Sheath",
    tech = 14,
    bank = 32400,
    regen = 489,
    size = 70,
    elec = 13,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Diamond Sheath+",
    tech = 14,
    bank = 35700,
    regen = 538,
    size = 69,
    elec = 14,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gigantic Diamond Sheath",
    tech = 14,
    bank = 32600,
    regen = 492,
    size = 185,
    elec = 13,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Micro Diamond Sheath",
    tech = 14,
    bank = 25200,
    regen = 379,
    size = 29,
    elec = 10,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nano Diamond Sheath",
    tech = 14,
    bank = 22500,
    regen = 339,
    size = 10,
    elec = 9,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized Diamond Sheath",
    tech = 14,
    bank = 31300,
    regen = 472,
    size = 90,
    elec = 12,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Primal Bear Pelt",
    tech = 14,
    bank = 51200,
    regen = 405,
    size = 102,
    elec = 54,
    multipliers = new() {
        resistances = 0.01f,
    }
},

new Shield() {
    name = "Primal Elephant Hide",
    tech = 14,
    bank = 47100,
    regen = 540,
    size = 131,
    elec = 72,
    multipliers = new() {
        energyRegen = 0.03f,
    }
},

new Shield() {
    name = "Primal Leopard Fur",
    tech = 14,
    bank = 24400,
    regen = 368,
    size = 28,
    elec = 9,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Primal Monkey Skin",
    tech = 14,
    bank = 34000,
    regen = 587,
    size = 52,
    elec = 78,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Primal Tiger Armor",
    tech = 14,
    bank = 45500,
    regen = 522,
    size = 95,
    elec = 69,
    multipliers = new() {
        energyUseMultiplier = -0.04f,
    }
},

new Shield() {
    name = "Slimeberg Debouncer",
    tech = 14,
    bank = 19700,
    regen = 447,
    size = 47,
    elec = 29,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "ZombieStop",
    tech = 14,
    bank = 44300,
    regen = 83,
    size = 54,
    elec = 11,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Aratta Krmikosaguruka",
    tech = 15,
    bank = 36300,
    regen = 283,
    size = 36,
    elec = 35,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Basil Mega Sheath",
    tech = 15,
    bank = 48600,
    regen = 828,
    size = 143,
    elec = 103,
    multipliers = new() {
        damage = 0.15f,
    }
},

new Shield() {
    name = "Face Hugger's Husk",
    tech = 15,
    bank = 38300,
    regen = 85,
    size = 13,
    elec = 0,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Faranji Expeditor",
    tech = 15,
    bank = 36500,
    regen = 622,
    size = 30,
    elec = 77,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Flood Gate",
    tech = 15,
    bank = 15400,
    regen = 1035,
    size = 37,
    elec = 388,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "GhoulStop",
    tech = 15,
    bank = 55700,
    regen = 104,
    size = 100,
    elec = 13,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gigantic Radiated Shell",
    tech = 15,
    bank = 48500,
    regen = 550,
    size = 262,
    elec = 68,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Heavenly Gate",
    tech = 15,
    bank = 38900,
    regen = 580,
    size = 55,
    elec = 14,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Lil' Thang",
    tech = 15,
    bank = 33000,
    regen = 704,
    size = 14,
    elec = 132,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Mercedian Durasteel Plating",
    tech = 15,
    bank = 28700,
    regen = 429,
    size = 14,
    elec = 26,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Micro Radiated Shell",
    tech = 15,
    bank = 30700,
    regen = 458,
    size = 24,
    elec = 28,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nano Radiated Shell",
    tech = 15,
    bank = 25400,
    regen = 379,
    size = 11,
    elec = 9,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized Radiated Shell",
    tech = 15,
    bank = 46500,
    regen = 527,
    size = 127,
    elec = 65,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Phantomstream",
    tech = 15,
    bank = 22600,
    regen = 336,
    size = 21,
    elec = 8,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Phobos Blockade",
    tech = 15,
    bank = 35900,
    regen = 537,
    size = 40,
    elec = 33,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Radiated Shell",
    tech = 15,
    bank = 40400,
    regen = 458,
    size = 56,
    elec = 57,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Radiated Shell+",
    tech = 15,
    bank = 44500,
    regen = 504,
    size = 55,
    elec = 63,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Strontium Shield",
    tech = 15,
    bank = 53100,
    regen = 602,
    size = 185,
    elec = 75,
    multipliers = new() {
        hostility = -0.2f,
        transferencePower = 0.2f,
        transferenceEfficiency = 0.2f,
    }
},

new Shield() {
    name = "Vazaha Haven 9",
    tech = 15,
    bank = 56600,
    regen = 642,
    size = 57,
    elec = 80,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Shield() {
    name = "Vazaha Protector 9",
    tech = 15,
    bank = 45700,
    regen = 780,
    size = 33,
    elec = 97,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Sanctuary 9",
    tech = 15,
    bank = 69000,
    regen = 539,
    size = 86,
    elec = 67,
    multipliers = new() {
        resistances = 0.04f,
    }
},

new Shield() {
    name = "Demented Lil' Thang",
    tech = 16,
    bank = 32800,
    regen = 651,
    size = 15,
    elec = 114,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Hell's Gate",
    tech = 16,
    bank = 44500,
    regen = 657,
    size = 63,
    elec = 38,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Lil' O Wisp",
    tech = 16,
    bank = 36200,
    regen = 719,
    size = 16,
    elec = 126,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Monsoon Gate",
    tech = 16,
    bank = 17300,
    regen = 1150,
    size = 41,
    elec = 405,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Paxian Sovereign Explorer",
    tech = 16,
    bank = 34000,
    regen = 503,
    size = 61,
    elec = 29,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Reinforced Alien Cocoon",
    tech = 16,
    bank = 26300,
    regen = 579,
    size = 32,
    elec = 136,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Space Troll Shield",
    tech = 16,
    bank = 30500,
    regen = 1513,
    size = 124,
    elec = 534,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Tornado Gate",
    tech = 17,
    bank = 19300,
    regen = 1271,
    size = 45,
    elec = 423,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Undershirt",
    tech = 17,
    bank = 58600,
    regen = 447,
    size = 58,
    elec = 49,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Haven X",
    tech = 17,
    bank = 60500,
    regen = 671,
    size = 66,
    elec = 74,
    multipliers = new() {
        resistances = 0.08f,
    }
},

new Shield() {
    name = "Vazaha Protector X",
    tech = 17,
    bank = 51700,
    regen = 862,
    size = 37,
    elec = 95,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Sanctuary X",
    tech = 17,
    bank = 69300,
    regen = 529,
    size = 95,
    elec = 58,
    multipliers = new() {
        resistances = 0.1f,
    }
},

new Shield() {
    name = "Demented Undershirt",
    tech = 18,
    bank = 54300,
    regen = 410,
    size = 59,
    elec = 43,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Hurricane Gate",
    tech = 18,
    bank = 21500,
    regen = 1400,
    size = 50,
    elec = 442,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Jelly Skin",
    tech = 18,
    bank = 52000,
    regen = 1011,
    size = 79,
    elec = 159,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Juju Embada",
    tech = 18,
    bank = 52200,
    regen = 1014,
    size = 79,
    elec = 160,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Juju Hugga",
    tech = 18,
    bank = 58200,
    regen = 1131,
    size = 88,
    elec = 178,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Mako Skin",
    tech = 18,
    bank = 38000,
    regen = 819,
    size = 68,
    elec = 172,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Misdirection",
    tech = 18,
    bank = 51100,
    regen = 1102,
    size = 79,
    elec = 232,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Morgan's Fortifications",
    tech = 18,
    bank = 78600,
    regen = 862,
    size = 267,
    elec = 90,
    multipliers = new() {
        resistances = 0.2f,
    }
},

new Shield() {
    name = "Pumpkin Skin",
    tech = 18,
    bank = 63600,
    regen = 698,
    size = 67,
    elec = 73,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Stingray Skin",
    tech = 18,
    bank = 40300,
    regen = 664,
    size = 30,
    elec = 69,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Swordfish Skin",
    tech = 18,
    bank = 56500,
    regen = 932,
    size = 100,
    elec = 98,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Shield() {
    name = "Twilight Blockade",
    tech = 18,
    bank = 48300,
    regen = 699,
    size = 37,
    elec = 36,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vampyre Skin",
    tech = 18,
    bank = 48700,
    regen = 704,
    size = 114,
    elec = 37,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Aratta Krmikos'alasa",
    tech = 19,
    bank = 59200,
    regen = 442,
    size = 58,
    elec = 44,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Demented Misdirection",
    tech = 19,
    bank = 50900,
    regen = 1088,
    size = 86,
    elec = 217,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Give and Take",
    tech = 19,
    bank = 64700,
    regen = 1057,
    size = 94,
    elec = 105,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Jumbawa Jugga",
    tech = 19,
    bank = 69900,
    regen = 1142,
    size = 101,
    elec = 114,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Levasseur's Bulkhead",
    tech = 19,
    bank = 48500,
    regen = 694,
    size = 68,
    elec = 34,
    multipliers = new() {
        firingCooldownDivider = 0.15f,
    }
},

new Shield() {
    name = "Oversized Misdirection",
    tech = 19,
    bank = 65000,
    regen = 1390,
    size = 199,
    elec = 278,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Venusian Safeguard",
    tech = 19,
    bank = 59700,
    regen = 1148,
    size = 90,
    elec = 172,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Anaconda Protoarmor",
    tech = 20,
    bank = 61200,
    regen = 1166,
    size = 47,
    elec = 166,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Armored Alien Cocoon",
    tech = 20,
    bank = 43500,
    regen = 921,
    size = 52,
    elec = 175,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Brackish Poseidon Shield",
    tech = 20,
    bank = 54100,
    regen = 581,
    size = 75,
    elec = 55,
    multipliers = new() {
        energy = 0.15f,
    }
},

new Shield() {
    name = "Bunny Fur",
    tech = 20,
    bank = 59600,
    regen = 641,
    size = 83,
    elec = 61,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Crystalline Shield",
    tech = 20,
    bank = 64200,
    regen = 1358,
    size = 80,
    elec = 258,
    multipliers = new() {
        resistances = 0.05f,
    }
},

new Shield() {
    name = "Dark Curse Armor",
    tech = 20,
    bank = 91000,
    regen = 674,
    size = 60,
    elec = 64,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Dark Shielding",
    tech = 20,
    bank = 81200,
    regen = 1150,
    size = 172,
    elec = 54,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Defective LastLine",
    tech = 20,
    bank = 38300,
    regen = 1822,
    size = 83,
    elec = 520,
    multipliers = new() {
        energyRegen = 0.1f,
    }
},

new Shield() {
    name = "Demented Give and Take",
    tech = 20,
    bank = 64200,
    regen = 1039,
    size = 102,
    elec = 98,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Demented Jumbawa Jugga",
    tech = 20,
    bank = 59500,
    regen = 962,
    size = 95,
    elec = 91,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Demented Titan Shield+",
    tech = 20,
    bank = 80800,
    regen = 869,
    size = 108,
    elec = 82,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Dented Ares Shield",
    tech = 20,
    bank = 35900,
    regen = 508,
    size = 32,
    elec = 24,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Shield() {
    name = "Dented Hephaestus Shield",
    tech = 20,
    bank = 55300,
    regen = 895,
    size = 131,
    elec = 85,
    multipliers = new() {
        resistances = 0.06f,
    }
},

new Shield() {
    name = "Dented Hermes Shield",
    tech = 20,
    bank = 39900,
    regen = 564,
    size = 58,
    elec = 10,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Dissipated Zeus Shield",
    tech = 20,
    bank = 45600,
    regen = 868,
    size = 147,
    elec = 124,
    multipliers = new() {
        energyRegen = 0.1f,
    }
},

new Shield() {
    name = "Drake's Bastion",
    tech = 20,
    bank = 87800,
    regen = 650,
    size = 236,
    elec = 61,
    multipliers = new() {
        damage = 0.12f,
    }
},

new Shield() {
    name = "Drake's Fortified Bastion",
    tech = 20,
    bank = 96700,
    regen = 716,
    size = 282,
    elec = 68,
    multipliers = new() {
        damage = 0.15f,
    }
},

new Shield() {
    name = "Drake's Ruined Bastion",
    tech = 20,
    bank = 82800,
    regen = 613,
    size = 199,
    elec = 58,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Shield() {
    name = "Eclipse Blockade",
    tech = 20,
    bank = 55200,
    regen = 782,
    size = 22,
    elec = 37,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Giant Space Alien's Husk",
    tech = 20,
    bank = 81000,
    regen = 1147,
    size = 114,
    elec = 54,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gigantic Give and Take",
    tech = 20,
    bank = 85700,
    regen = 1386,
    size = 491,
    elec = 132,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gigantic Misdirection",
    tech = 20,
    bank = 74900,
    regen = 1584,
    size = 455,
    elec = 301,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Golagoay Vazaha Defense Unit",
    tech = 20,
    bank = 79500,
    regen = 1286,
    size = 83,
    elec = 122,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Lion Armor",
    tech = 20,
    bank = 65700,
    regen = 1062,
    size = 93,
    elec = 101,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Malfunctionning Qi'Uka",
    tech = 20,
    bank = 64600,
    regen = 1231,
    size = 102,
    elec = 175,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Mercurian Bulwark",
    tech = 20,
    bank = 71100,
    regen = 1354,
    size = 106,
    elec = 193,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Oversized Give and Take",
    tech = 20,
    bank = 82100,
    regen = 1328,
    size = 236,
    elec = 126,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Panther Skin",
    tech = 20,
    bank = 52900,
    regen = 1007,
    size = 42,
    elec = 143,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Primal Lion Armor",
    tech = 20,
    bank = 71400,
    regen = 1155,
    size = 106,
    elec = 110,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Shield() {
    name = "Primal Panther Skin",
    tech = 20,
    bank = 57500,
    regen = 1095,
    size = 45,
    elec = 156,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Primal Rhino Hide",
    tech = 20,
    bank = 86200,
    regen = 1395,
    size = 256,
    elec = 132,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Primal Zebra Hide",
    tech = 20,
    bank = 67500,
    regen = 1092,
    size = 50,
    elec = 104,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Protection of Tobal",
    tech = 20,
    bank = 69900,
    regen = 1131,
    size = 78,
    elec = 107,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Reaver Shield",
    tech = 20,
    bank = 52000,
    regen = 737,
    size = 80,
    elec = 35,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Rhino Hide",
    tech = 20,
    bank = 79300,
    regen = 1283,
    size = 228,
    elec = 122,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "The Emperor's Protector",
    tech = 20,
    bank = 79200,
    regen = 1123,
    size = 112,
    elec = 53,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Titan Shield",
    tech = 20,
    bank = 75100,
    regen = 807,
    size = 102,
    elec = 76,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Titan Shield+",
    tech = 20,
    bank = 82600,
    regen = 888,
    size = 101,
    elec = 84,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Unt Faranji Trekker",
    tech = 20,
    bank = 41100,
    regen = 870,
    size = 42,
    elec = 165,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Haven XX",
    tech = 20,
    bank = 82300,
    regen = 884,
    size = 88,
    elec = 84,
    multipliers = new() {
        resistances = 0.08f,
    }
},

new Shield() {
    name = "Vazaha Protector XX",
    tech = 20,
    bank = 70300,
    regen = 1137,
    size = 50,
    elec = 108,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Vazaha Sanctuary XX",
    tech = 20,
    bank = 94200,
    regen = 698,
    size = 129,
    elec = 66,
    multipliers = new() {
        resistances = 0.1f,
    }
},

new Shield() {
    name = "Zebra Hide",
    tech = 20,
    bank = 62100,
    regen = 1005,
    size = 46,
    elec = 95,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Ambivalence",
    tech = 21,
    bank = 99900,
    regen = 1064,
    size = 285,
    elec = 96,
    multipliers = new() {
        energy = -0.05f,
        energyRegen = 0.1f,
    }
},

new Shield() {
    name = "Bloodstained Ares Shield",
    tech = 21,
    bank = 70900,
    regen = 996,
    size = 64,
    elec = 45,
    multipliers = new() {
        damage = 0.12f,
    }
},

new Shield() {
    name = "Bloodstained Mars Shield",
    tech = 21,
    bank = 77700,
    regen = 1091,
    size = 74,
    elec = 49,
    multipliers = new() {
        damage = 0.15f,
    }
},

new Shield() {
    name = "Bole Shield",
    tech = 21,
    bank = 42300,
    regen = 592,
    size = 38,
    elec = 10,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Concentrated Jupiter Shield",
    tech = 21,
    bank = 72800,
    regen = 1019,
    size = 119,
    elec = 18,
    multipliers = new() {
        energyRegen = 0.2f,
    }
},

new Shield() {
    name = "Concentrated Zeus Shield",
    tech = 21,
    bank = 67800,
    regen = 949,
    size = 103,
    elec = 17,
    multipliers = new() {
        energyRegen = 0.1f,
    }
},

new Shield() {
    name = "Dark Doom Shield",
    tech = 21,
    bank = 89500,
    regen = 1256,
    size = 254,
    elec = 57,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Darkstream",
    tech = 21,
    bank = 34500,
    regen = 484,
    size = 17,
    elec = 22,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Distilled Neptune Shield",
    tech = 21,
    bank = 89000,
    regen = 948,
    size = 62,
    elec = 86,
    multipliers = new() {
        energy = 0.25f,
    }
},

new Shield() {
    name = "Distilled Poseidon Shield",
    tech = 21,
    bank = 82900,
    regen = 883,
    size = 58,
    elec = 80,
    multipliers = new() {
        energy = 0.15f,
    }
},

new Shield() {
    name = "Equivocation",
    tech = 21,
    bank = 79800,
    regen = 1507,
    size = 502,
    elec = 205,
    multipliers = new() {
        transferencePower = -0.05f,
        transferenceEfficiency = 0.1f,
    }
},

new Shield() {
    name = "Flaming Snow Guard",
    tech = 21,
    bank = 65600,
    regen = 1238,
    size = 82,
    elec = 168,
    multipliers = new() {
        resistances = 0.05f,
    }
},

new Shield() {
    name = "Heavy Ares Shield",
    tech = 21,
    bank = 72400,
    regen = 1016,
    size = 64,
    elec = 46,
    multipliers = new() {
        damage = 0.1f,
        resistances = 0.01f,
    }
},

new Shield() {
    name = "Heavy Bloodstained Ares Shield",
    tech = 21,
    bank = 80200,
    regen = 1127,
    size = 145,
    elec = 51,
    multipliers = new() {
        damage = 0.12f,
        resistances = 0.01f,
    }
},

new Shield() {
    name = "Heavy Bloodstained Mars Shield",
    tech = 21,
    bank = 89000,
    regen = 1250,
    size = 173,
    elec = 56,
    multipliers = new() {
        damage = 0.15f,
        resistances = 0.02f,
    }
},

new Shield() {
    name = "Heavy Hephaestus Coppersmith Shield",
    tech = 21,
    bank = 111000,
    regen = 1187,
    size = 356,
    elec = 107,
    multipliers = new() {
        resistances = 0.12f,
    }
},

new Shield() {
    name = "Heavy Hephaestus Shield",
    tech = 21,
    bank = 97400,
    regen = 1561,
    size = 305,
    elec = 141,
    multipliers = new() {
        resistances = 0.06f,
    }
},

new Shield() {
    name = "Heavy Mars Shield",
    tech = 21,
    bank = 84800,
    regen = 1190,
    size = 113,
    elec = 54,
    multipliers = new() {
        damage = 0.1f,
        resistances = 0.02f,
    }
},

new Shield() {
    name = "Heavy Vulcan Coppersmith Shield",
    tech = 21,
    bank = 120000,
    regen = 1274,
    size = 407,
    elec = 115,
    multipliers = new() {
        resistances = 0.16f,
    }
},

new Shield() {
    name = "Heavy Vulcan Shield",
    tech = 21,
    bank = 105000,
    regen = 1677,
    size = 339,
    elec = 152,
    multipliers = new() {
        resistances = 0.08f,
    }
},

new Shield() {
    name = "Hephaestus Buckler",
    tech = 21,
    bank = 78100,
    regen = 1252,
    size = 93,
    elec = 113,
    multipliers = new() {
        resistances = 0.06f,
    }
},

new Shield() {
    name = "Hephaestus Coppersmith Shield",
    tech = 21,
    bank = 104000,
    regen = 1110,
    size = 250,
    elec = 100,
    multipliers = new() {
        resistances = 0.12f,
    }
},

new Shield() {
    name = "Hephaestus Shield",
    tech = 21,
    bank = 84400,
    regen = 1353,
    size = 199,
    elec = 123,
    multipliers = new() {
        resistances = 0.06f,
    }
},

new Shield() {
    name = "Hermes Quicksilver Shield",
    tech = 21,
    bank = 62200,
    regen = 872,
    size = 139,
    elec = 15,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Hermes Shield",
    tech = 21,
    bank = 59800,
    regen = 837,
    size = 88,
    elec = 15,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Hydra Hide",
    tech = 21,
    bank = 40900,
    regen = 1927,
    size = 70,
    elec = 525,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Indecision",
    tech = 21,
    bank = 108000,
    regen = 1149,
    size = 332,
    elec = 104,
    multipliers = new() {
        energy = -0.05f,
        energyRegen = 0.1f,
        resistances = 0.05f,
    }
},

new Shield() {
    name = "Jupiter Olympios Shield",
    tech = 21,
    bank = 88700,
    regen = 1675,
    size = 328,
    elec = 228,
    multipliers = new() {
        energyRegen = 0.3f,
    }
},

new Shield() {
    name = "Kidd's Regenerative Shielding",
    tech = 21,
    bank = 89800,
    regen = 1695,
    size = 287,
    elec = 231,
    multipliers = new() {
        energyRegen = 0.1f,
    }
},

new Shield() {
    name = "Kidd's Resilient Shielding",
    tech = 21,
    bank = 117000,
    regen = 862,
    size = 286,
    elec = 78,
    multipliers = new() {
        firingCooldownDivider = 0.3f,
    }
},

new Shield() {
    name = "Lagrangian",
    tech = 21,
    bank = 95700,
    regen = 1534,
    size = 205,
    elec = 139,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
    }
},

new Shield() {
    name = "LastLine",
    tech = 21,
    bank = 46300,
    regen = 2185,
    size = 107,
    elec = 595,
    multipliers = new() {
        energyRegen = 0.2f,
    }
},

new Shield() {
    name = "LastLine+",
    tech = 21,
    bank = 53000,
    regen = 2500,
    size = 132,
    elec = 681,
    multipliers = new() {
        energyRegen = 0.2f,
        firingCooldownDivider = 0.1f,
    }
},

new Shield() {
    name = "Mercury Quicksilver Shield",
    tech = 21,
    bank = 70300,
    regen = 985,
    size = 161,
    elec = 17,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Nanite Ares Shield",
    tech = 21,
    bank = 51300,
    regen = 719,
    size = 23,
    elec = 13,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Shield() {
    name = "Nanite Mars Shield",
    tech = 21,
    bank = 60200,
    regen = 842,
    size = 27,
    elec = 15,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Shield() {
    name = "Neptune Hippios Shield",
    tech = 21,
    bank = 95700,
    regen = 1019,
    size = 135,
    elec = 92,
    multipliers = new() {
        energy = 0.45f,
    }
},

new Shield() {
    name = "Neptune, The Earthshaker Shield",
    tech = 21,
    bank = 100000,
    regen = 1070,
    size = 141,
    elec = 97,
    multipliers = new() {
        energy = 0.45f,
    }
},

new Shield() {
    name = "Overshirt",
    tech = 21,
    bank = 84200,
    regen = 897,
    size = 116,
    elec = 81,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Poseidon Hippios Shield",
    tech = 21,
    bank = 89100,
    regen = 949,
    size = 124,
    elec = 86,
    multipliers = new() {
        energy = 0.3f,
    }
},

new Shield() {
    name = "Poseidon Shield",
    tech = 21,
    bank = 82500,
    regen = 879,
    size = 113,
    elec = 79,
    multipliers = new() {
        energy = 0.15f,
    }
},

new Shield() {
    name = "Poseidon, The Earthshaker Shield",
    tech = 21,
    bank = 93600,
    regen = 997,
    size = 130,
    elec = 90,
    multipliers = new() {
        energy = 0.3f,
    }
},

new Shield() {
    name = "Pretender Ares Shield",
    tech = 21,
    bank = 59700,
    regen = 838,
    size = 52,
    elec = 38,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Shield() {
    name = "Prevarication",
    tech = 21,
    bank = 81700,
    regen = 1713,
    size = 527,
    elec = 311,
    multipliers = new() {
        transferencePower = -0.05f,
        transferenceEfficiency = 0.1f,
    }
},

new Shield() {
    name = "Qo'kushi's Koqui'uka",
    tech = 21,
    bank = 74700,
    regen = 1050,
    size = 106,
    elec = 47,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Scopic Hermes Quicksilver Shield",
    tech = 21,
    bank = 70800,
    regen = 992,
    size = 213,
    elec = 18,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Scopic Hermes Shield",
    tech = 21,
    bank = 72800,
    regen = 1020,
    size = 216,
    elec = 18,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Scopic Mercury Quicksilver Shield",
    tech = 21,
    bank = 72800,
    regen = 1019,
    size = 224,
    elec = 18,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Scopic Mercury Shield",
    tech = 21,
    bank = 77500,
    regen = 1086,
    size = 231,
    elec = 19,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Sedition",
    tech = 21,
    bank = 77800,
    regen = 1092,
    size = 109,
    elec = 49,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Solarian Rampart",
    tech = 21,
    bank = 72300,
    regen = 1365,
    size = 108,
    elec = 186,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Subversion",
    tech = 21,
    bank = 72000,
    regen = 1011,
    size = 101,
    elec = 45,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Surging Neptune Shield",
    tech = 21,
    bank = 110000,
    regen = 1172,
    size = 302,
    elec = 106,
    multipliers = new() {
        energy = 0.25f,
    }
},

new Shield() {
    name = "Surging Poseidon Shield",
    tech = 21,
    bank = 102000,
    regen = 1092,
    size = 278,
    elec = 99,
    multipliers = new() {
        energy = 0.15f,
    }
},

new Shield() {
    name = "Tapered Hermes Shield",
    tech = 21,
    bank = 61500,
    regen = 861,
    size = 68,
    elec = 15,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Tapered Mercury Shield",
    tech = 21,
    bank = 64200,
    regen = 899,
    size = 72,
    elec = 16,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Umber Shield",
    tech = 21,
    bank = 73600,
    regen = 1180,
    size = 113,
    elec = 107,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Voluminous Jupiter Olympios Shield",
    tech = 21,
    bank = 102000,
    regen = 1932,
    size = 1882,
    elec = 263,
    multipliers = new() {
        energyRegen = 0.3f,
    }
},

new Shield() {
    name = "Voluminous Jupiter Shield",
    tech = 21,
    bank = 94500,
    regen = 1784,
    size = 648,
    elec = 243,
    multipliers = new() {
        energyRegen = 0.2f,
    }
},

new Shield() {
    name = "Voluminous Zeus Olympios Shield",
    tech = 21,
    bank = 93400,
    regen = 1763,
    size = 1600,
    elec = 240,
    multipliers = new() {
        energyRegen = 0.2f,
    }
},

new Shield() {
    name = "Voluminous Zeus Shield",
    tech = 21,
    bank = 86200,
    regen = 1627,
    size = 549,
    elec = 221,
    multipliers = new() {
        energyRegen = 0.1f,
    }
},

new Shield() {
    name = "Vulcan Buckler",
    tech = 21,
    bank = 83900,
    regen = 1345,
    size = 103,
    elec = 122,
    multipliers = new() {
        resistances = 0.08f,
    }
},

new Shield() {
    name = "Vulcan Coppersmith Shield",
    tech = 21,
    bank = 112000,
    regen = 1192,
    size = 286,
    elec = 108,
    multipliers = new() {
        resistances = 0.16f,
    }
},

new Shield() {
    name = "Wenge Shield",
    tech = 21,
    bank = 81800,
    regen = 1311,
    size = 183,
    elec = 119,
    multipliers = new() {
        range = 0.1f,
    }
},

new Shield() {
    name = "Zeus Olympios Shield",
    tech = 21,
    bank = 82600,
    regen = 1560,
    size = 284,
    elec = 212,
    multipliers = new() {
        energyRegen = 0.2f,
    }
},

new Shield() {
    name = "Zeus Shield",
    tech = 21,
    bank = 76500,
    regen = 1444,
    size = 245,
    elec = 196,
    multipliers = new() {
        energyRegen = 0.1f,
    }
},

new Shield() {
    name = "Zombie Bunny Stop",
    tech = 21,
    bank = 117000,
    regen = 862,
    size = 303,
    elec = 78,
    multipliers = new() {
        damage = 0.15f,
    }
},

new Shield() {
    name = "Antu Varman",
    tech = 22,
    bank = 109000,
    regen = 1154,
    size = 317,
    elec = 100,
    multipliers = new() {
        energyRegen = 0.05f,
        resistances = 0.03f,
    }
},

new Shield() {
    name = "Antu Varmansamvita",
    tech = 22,
    bank = 118000,
    regen = 1247,
    size = 357,
    elec = 108,
    multipliers = new() {
        energyRegen = 0.07f,
        resistances = 0.04f,
    }
},

new Shield() {
    name = "Ayudhin Kavaca",
    tech = 22,
    bank = 76300,
    regen = 1060,
    size = 169,
    elec = 18,
    multipliers = new() {
        energyRegen = 0.05f,
    }
},

new Shield() {
    name = "Ayudhin Kavacakrura",
    tech = 22,
    bank = 82400,
    regen = 1144,
    size = 188,
    elec = 19,
    multipliers = new() {
        energyRegen = 0.07f,
        energyUseMultiplier = -0.04f,
    }
},

new Shield() {
    name = "Bhisaj Kavaca",
    tech = 22,
    bank = 95800,
    regen = 1793,
    size = 1267,
    elec = 233,
    multipliers = new() {
        hostility = -0.2f,
        transferencePower = 0.2f,
        transferenceEfficiency = 0.2f,
    }
},

new Shield() {
    name = "Cara Krmikos'ara",
    tech = 22,
    bank = 82300,
    regen = 1145,
    size = 102,
    elec = 49,
    multipliers = new() {
        energyRegen = 0.07f,
        firingCooldownDivider = 0.1f,
    }
},

new Shield() {
    name = "Cara Krmikosa",
    tech = 22,
    bank = 76200,
    regen = 1060,
    size = 86,
    elec = 46,
    multipliers = new() {
        energyRegen = 0.05f,
    }
},

new Shield() {
    name = "Corrupted Ducky",
    tech = 22,
    bank = 41800,
    regen = 1956,
    size = 32,
    elec = 510,
    multipliers = new() {
        damage = 0.2f,
    }
},

new Shield() {
    name = "Desolator's Matrix",
    tech = 22,
    bank = 57400,
    regen = 797,
    size = 76,
    elec = 13,
    multipliers = new() {
        firingCooldownDivider = 0.2f,
        resistances = -0.03f,
    }
},

new Shield() {
    name = "Dhatri Sicaya",
    tech = 22,
    bank = 95100,
    regen = 1004,
    size = 136,
    elec = 87,
    multipliers = new() {
        energyRegen = 0.05f,
    }
},

new Shield() {
    name = "Dhatri Sicayadeva",
    tech = 22,
    bank = 103000,
    regen = 1087,
    size = 154,
    elec = 94,
    multipliers = new() {
        energyRegen = 0.07f,
    }
},

new Shield() {
    name = "Enduring Bulwark",
    tech = 22,
    bank = 113000,
    regen = 1192,
    size = 357,
    elec = 103,
    multipliers = new() {
        energy = -0.05f,
        energyRegen = 0.25f,
    }
},

new Shield() {
    name = "Gargantuan Give and Take",
    tech = 22,
    bank = 112000,
    regen = 1773,
    size = 1593,
    elec = 154,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Gargantuan Misdirection",
    tech = 22,
    bank = 97600,
    regen = 2027,
    size = 1471,
    elec = 352,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Hyperbole Stream",
    tech = 22,
    bank = 43000,
    regen = 597,
    size = 44,
    elec = 10,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Lunarian Destructor Shield",
    tech = 22,
    bank = 95100,
    regen = 1004,
    size = 156,
    elec = 87,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Shield() {
    name = "Lunarian Energized Shield",
    tech = 22,
    bank = 104000,
    regen = 755,
    size = 155,
    elec = 65,
    multipliers = new() {
        energyRegen = 0.2f,
    }
},

new Shield() {
    name = "Lunarian Modulating Shield",
    tech = 22,
    bank = 104000,
    regen = 755,
    size = 139,
    elec = 65,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Shield() {
    name = "Lunarstream",
    tech = 22,
    bank = 36300,
    regen = 504,
    size = 34,
    elec = 8,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Lurker's Blind",
    tech = 22,
    bank = 87600,
    regen = 1219,
    size = 185,
    elec = 53,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Mini Moe Mail",
    tech = 22,
    bank = 77600,
    regen = 1232,
    size = 147,
    elec = 107,
    multipliers = new() {
        damage = 0.05f,
        firingCooldownDivider = 0.15f,
    }
},

new Shield() {
    name = "Moe Minion Mane",
    tech = 22,
    bank = 118000,
    regen = 205,
    size = 250,
    elec = 17,
    multipliers = new() {
        firingCooldownDivider = 0.15f,
    }
},

new Shield() {
    name = "Mythical Safeguard",
    tech = 22,
    bank = 95000,
    regen = 1777,
    size = 806,
    elec = 231,
    multipliers = new() {
        transferencePower = -0.05f,
        transferenceEfficiency = 0.35f,
    }
},

new Shield() {
    name = "Mythos Bulwark",
    tech = 22,
    bank = 90600,
    regen = 956,
    size = 96,
    elec = 83,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Shield() {
    name = "Sahvitra Krmikosa",
    tech = 22,
    bank = 61900,
    regen = 654,
    size = 63,
    elec = 56,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Selenestream",
    tech = 22,
    bank = 35900,
    regen = 497,
    size = 35,
    elec = 8,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Selenite Destructor Shield",
    tech = 22,
    bank = 129000,
    regen = 935,
    size = 319,
    elec = 81,
    multipliers = new() {
        damage = 0.1f,
        range = 0.15f,
    }
},

new Shield() {
    name = "Selenite Energized Shield",
    tech = 22,
    bank = 134000,
    regen = 233,
    size = 298,
    elec = 20,
    multipliers = new() {
        energyRegen = 0.3f,
    }
},

new Shield() {
    name = "Selenite Modulating Shield",
    tech = 22,
    bank = 134000,
    regen = 233,
    size = 255,
    elec = 20,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
        hostility = 0.35f,
    }
},

new Shield() {
    name = "Surgeon's Lattice",
    tech = 22,
    bank = 89600,
    regen = 1423,
    size = 228,
    elec = 123,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Shield() {
    name = "UrQa Qa'Uka Juju",
    tech = 22,
    bank = 118000,
    regen = 1244,
    size = 306,
    elec = 108,
    multipliers = new() {
        firingCooldownDivider = 0.3f,
    }
},

new Shield() {
    name = "Vaidaya Krmikosa",
    tech = 22,
    bank = 130000,
    regen = 226,
    size = 267,
    elec = 19,
    multipliers = new() {
        resistances = 0.11f,
    }
},

new Shield() {
    name = "Wanderer's Web",
    tech = 22,
    bank = 92700,
    regen = 1473,
    size = 295,
    elec = 128,
    multipliers = new() {
        range = 0.25f,
    }
},

new Shield() {
    name = "Aberrant Flow",
    tech = 23,
    bank = 114000,
    regen = 196,
    size = 815,
    elec = 16,
    multipliers = new() {
        energyRegen = 0.3f,
    }
},

new Shield() {
    name = "Aberrant Stream",
    tech = 23,
    bank = 109000,
    regen = 188,
    size = 730,
    elec = 15,
    multipliers = new() {
        energyRegen = 0.25f,
    }
},

new Shield() {
    name = "Celestial Equator Shield",
    tech = 23,
    bank = 92500,
    regen = 1904,
    size = 1082,
    elec = 317,
    multipliers = new() {
        hostility = 0.1f,
        resistances = 0.07f,
    }
},

new Shield() {
    name = "Celestial Haven",
    tech = 23,
    bank = 146000,
    regen = 1052,
    size = 455,
    elec = 87,
    multipliers = new() {
        energyRegen = 0.1f,
        damage = 0.1f,
    }
},

new Shield() {
    name = "Celestial Heavy Firestream",
    tech = 23,
    bank = 62900,
    regen = 1167,
    size = 251,
    elec = 145,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Celestial Matrix Shield",
    tech = 23,
    bank = 127000,
    regen = 2006,
    size = 2492,
    elec = 167,
    multipliers = new() {
        damage = 0.15f,
        range = 0.1f,
    }
},

new Shield() {
    name = "Celestial Nebula Protector",
    tech = 23,
    bank = 91100,
    regen = 1257,
    size = 147,
    elec = 52,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Celestial Sanctuary",
    tech = 23,
    bank = 136000,
    regen = 980,
    size = 292,
    elec = 81,
    multipliers = new() {
        energyRegen = 0.05f,
    }
},

new Shield() {
    name = "Empyreal Bastion",
    tech = 23,
    bank = 106000,
    regen = 1662,
    size = 227,
    elec = 138,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Empyreal Buckler",
    tech = 23,
    bank = 112000,
    regen = 1170,
    size = 228,
    elec = 97,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Empyreal Bulwark",
    tech = 23,
    bank = 116000,
    regen = 838,
    size = 150,
    elec = 69,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Empyreal Heater",
    tech = 23,
    bank = 121000,
    regen = 1263,
    size = 265,
    elec = 105,
    multipliers = new() {
        resistances = 0.05f,
    }
},

new Shield() {
    name = "Empyreal Pavise",
    tech = 23,
    bank = 121000,
    regen = 1263,
    size = 279,
    elec = 105,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
        range = 0.25f,
    }
},

new Shield() {
    name = "Haraka Aegis",
    tech = 23,
    bank = 118000,
    regen = 1630,
    size = 446,
    elec = 67,
    multipliers = new() {
        damage = 0.3f,
    }
},

new Shield() {
    name = "Imperiled Desolator's Matrix",
    tech = 23,
    bank = 67600,
    regen = 931,
    size = 89,
    elec = 15,
    multipliers = new() {
        firingCooldownDivider = 0.2f,
        resistances = -0.03f,
    }
},

new Shield() {
    name = "Imperiled Enduring Bulwark",
    tech = 23,
    bank = 133000,
    regen = 1393,
    size = 420,
    elec = 116,
    multipliers = new() {
        energy = -0.05f,
        energyRegen = 0.25f,
    }
},

new Shield() {
    name = "Imperiled Lurker's Blind",
    tech = 23,
    bank = 103000,
    regen = 1425,
    size = 217,
    elec = 59,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Imperiled Mythical Safeguard",
    tech = 23,
    bank = 112000,
    regen = 2076,
    size = 948,
    elec = 259,
    multipliers = new() {
        transferencePower = -0.05f,
        transferenceEfficiency = 0.35f,
    }
},

new Shield() {
    name = "Imperiled Surgeon's Lattice",
    tech = 23,
    bank = 106000,
    regen = 1662,
    size = 269,
    elec = 138,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Shield() {
    name = "Imperiled Wanderer's Web",
    tech = 23,
    bank = 109000,
    regen = 1720,
    size = 347,
    elec = 143,
    multipliers = new() {
        range = 0.25f,
    }
},

new Shield() {
    name = "Luminous Abated Impedance Shell",
    tech = 23,
    bank = 174000,
    regen = 1255,
    size = 1062,
    elec = 104,
    multipliers = new() {
        range = 0.4f,
    }
},

new Shield() {
    name = "Luminous Consecrated Crystalline Form",
    tech = 23,
    bank = 90000,
    regen = 4169,
    size = 2305,
    elec = 1042,
    multipliers = new() {
        energyUseMultiplier = -0.15f,
        resistances = 0.15f,
    }
},

new Shield() {
    name = "Lustrous Ensorcelled Amplified Abutment",
    tech = 23,
    bank = 130000,
    regen = 225,
    size = 208,
    elec = 18,
    multipliers = new() {
        energyRegen = 0.4f,
    }
},

new Shield() {
    name = "M51 Benefactor",
    tech = 23,
    bank = 104000,
    regen = 2141,
    size = 422,
    elec = 356,
    multipliers = new() {
        resistances = 0.2f,
    }
},

new Shield() {
    name = "Operative's Web",
    tech = 23,
    bank = 93100,
    regen = 1466,
    size = 272,
    elec = 122,
    multipliers = new() {
        damage = 0.4f,
        firingCooldownDivider = -0.05f,
    }
},

new Shield() {
    name = "Paradox Shield",
    tech = 23,
    bank = 135000,
    regen = 232,
    size = 165,
    elec = 19,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Shield() {
    name = "Psionic Aegis",
    tech = 23,
    bank = 104000,
    regen = 1927,
    size = 449,
    elec = 240,
    multipliers = new() {
        energyRegen = 0.2f,
        transferencePower = 0.15f,
        transferenceEfficiency = 0.15f,
    }
},

new Shield() {
    name = "Psionic Ward",
    tech = 23,
    bank = 96200,
    regen = 1784,
    size = 376,
    elec = 223,
    multipliers = new() {
        energyRegen = 0.15f,
        transferencePower = 0.1f,
        transferenceEfficiency = 0.1f,
    }
},

new Shield() {
    name = "Reconstructive Citadel",
    tech = 23,
    bank = 70400,
    regen = 3261,
    size = 268,
    elec = 815,
    multipliers = new() {
        energyUseMultiplier = 0.05f,
        firingCooldownDivider = 0.35f,
    }
},

new Shield() {
    name = "Redbeard's Bulwark",
    tech = 23,
    bank = 125000,
    regen = 1308,
    size = 570,
    elec = 109,
    multipliers = new() {
        energyRegen = 0.15f,
        damage = 0.4f,
        firingCooldownDivider = -0.1f,
    }
},

new Shield() {
    name = "Refuge in Defiance",
    tech = 23,
    bank = 100000,
    regen = 1581,
    size = 314,
    elec = 131,
    multipliers = new() {
        energyRegen = 0.1f,
        firingCooldownDivider = 0.3f,
    }
},

new Shield() {
    name = "The Wall",
    tech = 23,
    bank = 147000,
    regen = 253,
    size = 827,
    elec = 21,
    multipliers = new() {
        hostility = 0.15f,
        resistances = 0.12f,
    }
},

new Shield() {
    name = "Wondrous Fortified Discrete Matrix",
    tech = 23,
    bank = 101000,
    regen = 1593,
    size = 266,
    elec = 132,
    multipliers = new() {
        energyUseMultiplier = 0.1f,
        damage = 0.1f,
        firingCooldownDivider = 0.25f,
    }
},





        };
        public static List<Energy> energies = new()
        {
            new Energy() {
    name = "Arcadian Energy",
    tech = 0,
    size = 18,
    bank = 780,
    regen = 107.50f,
    multipliers = new() {
        damage = 0.2f,
    }
},

new Energy() {
    name = "Cadet Energybank",
    tech = 0,
    size = 10,
    bank = 1500,
    regen = 75.00f,
    multipliers = new() {
        shield = 0.1f,
        shieldRegen = 0.1f,
    }
},

new Energy() {
    name = "Core Power",
    tech = 0,
    size = 10,
    bank = 500,
    regen = 125.00f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Core Power+",
    tech = 0,
    size = 9,
    bank = 525,
    regen = 130.83f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Flux Capacitor",
    tech = 0,
    size = 6,
    bank = 610,
    regen = 83.33f,
    multipliers = new() {
        shield = 0.1f,
        shieldRegen = 0.1f,
    }
},

new Energy() {
    name = "Flux Capacitor+",
    tech = 0,
    size = 5,
    bank = 640,
    regen = 87.50f,
    multipliers = new() {
        shield = 0.1f,
        shieldRegen = 0.1f,
    }
},

new Energy() {
    name = "Gigantic Core Power",
    tech = 0,
    size = 40,
    bank = 625,
    regen = 155.83f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Micro Core Power",
    tech = 0,
    size = 5,
    bank = 450,
    regen = 112.50f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Nano Core Power",
    tech = 0,
    size = 3,
    bank = 425,
    regen = 105.83f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Oversized Core Power",
    tech = 0,
    size = 20,
    bank = 575,
    regen = 143.33f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Vazaha Flicker Array",
    tech = 0,
    size = 59,
    bank = 1200,
    regen = 192.50f,
    multipliers = new() {
        firingCooldownDivider = 0.3f,
    }
},

new Energy() {
    name = "Vazaha Flicker Cluster",
    tech = 0,
    size = 19,
    bank = 1100,
    regen = 154.16f,
    multipliers = new() {
        firingCooldownDivider = 0.4f,
    }
},

new Energy() {
    name = "Vazaha Flicker Pack",
    tech = 0,
    size = 10,
    bank = 980,
    regen = 134.16f,
    multipliers = new() {
        firingCooldownDivider = 0.2f,
    }
},

new Energy() {
    name = "ColdFusion",
    tech = 1,
    size = 7,
    bank = 630,
    regen = 128.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "ColdFusion+",
    tech = 1,
    size = 6,
    bank = 661,
    regen = 134.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Gigantic HotFusion",
    tech = 1,
    size = 36,
    bank = 1212,
    regen = 138.33f,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "HotFusion",
    tech = 1,
    size = 9,
    bank = 970,
    regen = 110.83f,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "HotFusion+",
    tech = 1,
    size = 8,
    bank = 1018,
    regen = 115.83f,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "LithiumIon Pack",
    tech = 1,
    size = 68,
    bank = 2800,
    regen = 76.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "LithiumIon Pack+",
    tech = 1,
    size = 61,
    bank = 2940,
    regen = 80.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Micro HotFusion",
    tech = 1,
    size = 5,
    bank = 873,
    regen = 99.16f,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Mzungu Clang",
    tech = 1,
    size = 34,
    bank = 3200,
    regen = 159.16f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Mzungu Clap",
    tech = 1,
    size = 20,
    bank = 2900,
    regen = 142.50f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.2f,
    }
},

new Energy() {
    name = "Mzungu Clash",
    tech = 1,
    size = 21,
    bank = 3000,
    regen = 145.83f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Nano HotFusion",
    tech = 1,
    size = 2,
    bank = 824,
    regen = 94.16f,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Oversized HotFusion",
    tech = 1,
    size = 18,
    bank = 1115,
    regen = 126.66f,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Bubble and Squeak",
    tech = 2,
    size = 25,
    bank = 1700,
    regen = 168.33f,
    multipliers = new() {
        shield = 0.3f,
        firingCooldownDivider = 0.3f,
    }
},

new Energy() {
    name = "Cadet Stamina",
    tech = 2,
    size = 23,
    bank = 1700,
    regen = 168.33f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Faranji Energy 1",
    tech = 2,
    size = 10,
    bank = 1200,
    regen = 203.33f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Force 1",
    tech = 2,
    size = 14,
    bank = 1300,
    regen = 230.00f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Power 1",
    tech = 2,
    size = 15,
    bank = 1300,
    regen = 256.66f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Freon Foundation",
    tech = 2,
    size = 19,
    bank = 1400,
    regen = 137.50f,
    multipliers = new() {
        range = 0.4f,
    }
},

new Energy() {
    name = "Freon Foundation+",
    tech = 2,
    size = 17,
    bank = 1470,
    regen = 144.16f,
    multipliers = new() {
        range = 0.4f,
    }
},

new Energy() {
    name = "Gigantic Freon Foundation",
    tech = 2,
    size = 76,
    bank = 1750,
    regen = 171.66f,
    multipliers = new() {
        range = 0.4f,
    }
},

new Energy() {
    name = "Jelly's Heart",
    tech = 2,
    size = 23,
    bank = 1400,
    regen = 246.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Micro Freon Foundation",
    tech = 2,
    size = 10,
    bank = 1260,
    regen = 123.33f,
    multipliers = new() {
        range = 0.4f,
    }
},

new Energy() {
    name = "Nano Freon Foundation",
    tech = 2,
    size = 5,
    bank = 1190,
    regen = 116.66f,
    multipliers = new() {
        range = 0.4f,
    }
},

new Energy() {
    name = "Oversized Freon Foundation",
    tech = 2,
    size = 38,
    bank = 1609,
    regen = 157.50f,
    multipliers = new() {
        range = 0.4f,
    }
},

new Energy() {
    name = "Volcom Dynamo",
    tech = 2,
    size = 10,
    bank = 1500,
    regen = 144.16f,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Energy() {
    name = "Bule BrightBank",
    tech = 3,
    size = 6,
    bank = 1300,
    regen = 200.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Faranji Energy 2",
    tech = 3,
    size = 16,
    bank = 1600,
    regen = 241.66f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Force 2",
    tech = 3,
    size = 17,
    bank = 1700,
    regen = 260.00f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Power 2",
    tech = 3,
    size = 19,
    bank = 1700,
    regen = 290.83f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Gigantic Ion Bank",
    tech = 3,
    size = 92,
    bank = 4125,
    regen = 151.66f,
    multipliers = new() {
        damage = 0.15f,
    }
},

new Energy() {
    name = "Ginmill",
    tech = 3,
    size = 30,
    bank = 2300,
    regen = 202.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Ion Bank",
    tech = 3,
    size = 23,
    bank = 3300,
    regen = 121.66f,
    multipliers = new() {
        damage = 0.15f,
    }
},

new Energy() {
    name = "Ion Bank+",
    tech = 3,
    size = 21,
    bank = 3465,
    regen = 127.50f,
    multipliers = new() {
        damage = 0.15f,
    }
},

new Energy() {
    name = "Micro Ion Bank",
    tech = 3,
    size = 12,
    bank = 2970,
    regen = 109.16f,
    multipliers = new() {
        damage = 0.15f,
    }
},

new Energy() {
    name = "Nano Ion Bank",
    tech = 3,
    size = 6,
    bank = 2805,
    regen = 103.33f,
    multipliers = new() {
        damage = 0.15f,
    }
},

new Energy() {
    name = "NiCad Pack",
    tech = 3,
    size = 58,
    bank = 5600,
    regen = 30.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "NiCad Pack+",
    tech = 3,
    size = 52,
    bank = 5880,
    regen = 31.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Oversized Ion Bank",
    tech = 3,
    size = 46,
    bank = 3794,
    regen = 139.16f,
    multipliers = new() {
        damage = 0.15f,
    }
},

new Energy() {
    name = "Paximinus Mythos",
    tech = 3,
    size = 35,
    bank = 1700,
    regen = 260.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Prototype Blue Energy",
    tech = 3,
    size = 14,
    bank = 1400,
    regen = 205.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Glint Array",
    tech = 3,
    size = 23,
    bank = 2600,
    regen = 242.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Glint Cluster",
    tech = 3,
    size = 20,
    bank = 2400,
    regen = 210.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Glint Pack",
    tech = 3,
    size = 20,
    bank = 2400,
    regen = 200.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vulcanite Core",
    tech = 3,
    size = 8,
    bank = 1100,
    regen = 163.33f,
    multipliers = new() {
        firingCooldownDivider = 0.05f,
    }
},

new Energy() {
    name = "Atoms and Bits",
    tech = 4,
    size = 27,
    bank = 1900,
    regen = 255.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Cyanotic Fission",
    tech = 4,
    size = 17,
    bank = 2100,
    regen = 155.83f,
    multipliers = new() {
        shield = 0.25f,
    }
},

new Energy() {
    name = "Cyanotic Fission+",
    tech = 4,
    size = 15,
    bank = 2205,
    regen = 163.33f,
    multipliers = new() {
        shield = 0.25f,
    }
},

new Energy() {
    name = "Gigantic Cyanotic Fission",
    tech = 4,
    size = 68,
    bank = 2625,
    regen = 194.16f,
    multipliers = new() {
        shield = 0.25f,
    }
},

new Energy() {
    name = "Gigantic Quantum Bank",
    tech = 4,
    size = 80,
    bank = 3125,
    regen = 235.00f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Oversized Cyanotic Fission",
    tech = 4,
    size = 34,
    bank = 2415,
    regen = 179.16f,
    multipliers = new() {
        shield = 0.25f,
    }
},

new Energy() {
    name = "Oversized Quantum Bank",
    tech = 4,
    size = 40,
    bank = 2875,
    regen = 215.83f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Quantum Bank",
    tech = 4,
    size = 20,
    bank = 2500,
    regen = 188.33f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Quantum Bank+",
    tech = 4,
    size = 18,
    bank = 2625,
    regen = 197.50f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Steam Power",
    tech = 4,
    size = 111,
    bank = 3400,
    regen = 260.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Blue Energy",
    tech = 5,
    size = 18,
    bank = 2100,
    regen = 252.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Faranji Energy 3",
    tech = 5,
    size = 16,
    bank = 2400,
    regen = 282.50f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Force 3",
    tech = 5,
    size = 17,
    bank = 2400,
    regen = 304.16f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Power 3",
    tech = 5,
    size = 18,
    bank = 2500,
    regen = 340.00f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Gigantic Synergy Pack",
    tech = 5,
    size = 284,
    bank = 11500,
    regen = 50.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Gigantic Tesslator",
    tech = 5,
    size = 116,
    bank = 2750,
    regen = 329.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Heated Vulcanite Core",
    tech = 5,
    size = 11,
    bank = 1700,
    regen = 200.83f,
    multipliers = new() {
        firingCooldownDivider = 0.06f,
    }
},

new Energy() {
    name = "Lapis Power",
    tech = 5,
    size = 40,
    bank = 3400,
    regen = 226.66f,
    multipliers = new() {
        shield = 0.1f,
        shieldRegen = 0.05f,
        energyUseMultiplier = -0.05f,
    }
},

new Energy() {
    name = "Micro Synergy Pack",
    tech = 5,
    size = 36,
    bank = 8280,
    regen = 35.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Micro Tesslator",
    tech = 5,
    size = 15,
    bank = 1980,
    regen = 236.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Mzungu Bang",
    tech = 5,
    size = 21,
    bank = 3700,
    regen = 242.50f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Mzungu Boom",
    tech = 5,
    size = 87,
    bank = 9000,
    regen = 294.16f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Mzungu Burst",
    tech = 5,
    size = 31,
    bank = 4000,
    regen = 263.33f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Nano Synergy Pack",
    tech = 5,
    size = 18,
    bank = 7820,
    regen = 33.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Nano Tesslator",
    tech = 5,
    size = 7,
    bank = 1870,
    regen = 223.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Oversized Synergy Pack",
    tech = 5,
    size = 142,
    bank = 10580,
    regen = 45.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Oversized Tesslator",
    tech = 5,
    size = 58,
    bank = 2530,
    regen = 302.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Prototype Berserker Core",
    tech = 5,
    size = 27,
    bank = 3400,
    regen = 225.00f,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Energy() {
    name = "Prototype Speed Demon Bank",
    tech = 5,
    size = 13,
    bank = 2000,
    regen = 236.66f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
    }
},

new Energy() {
    name = "Synergy Pack",
    tech = 5,
    size = 71,
    bank = 9200,
    regen = 40.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Synergy Pack+",
    tech = 5,
    size = 64,
    bank = 9660,
    regen = 41.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Tesslator",
    tech = 5,
    size = 29,
    bank = 2200,
    regen = 263.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Tesslator+",
    tech = 5,
    size = 26,
    bank = 2310,
    regen = 275.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Ares Energy",
    tech = 6,
    size = 28,
    bank = 3300,
    regen = 200.00f,
    multipliers = new() {
        shield = 0.2f,
        damage = 0.2f,
        range = 0.2f,
    }
},

new Energy() {
    name = "Ares Energy+",
    tech = 6,
    size = 25,
    bank = 3465,
    regen = 210.00f,
    multipliers = new() {
        shield = 0.2f,
        damage = 0.2f,
        range = 0.2f,
    }
},

new Energy() {
    name = "Bule LightBank",
    tech = 6,
    size = 10,
    bank = 2500,
    regen = 268.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Flapping Wings",
    tech = 6,
    size = 16,
    bank = 1900,
    regen = 207.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Gigantic Joie de Vivre",
    tech = 6,
    size = 64,
    bank = 2375,
    regen = 250.00f,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
    }
},

new Energy() {
    name = "Joie de Vivre",
    tech = 6,
    size = 16,
    bank = 1900,
    regen = 200.00f,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
    }
},

new Energy() {
    name = "Joie de Vivre+",
    tech = 6,
    size = 14,
    bank = 1995,
    regen = 210.00f,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
    }
},

new Energy() {
    name = "Micro Joie de Vivre",
    tech = 6,
    size = 8,
    bank = 1710,
    regen = 180.00f,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
    }
},

new Energy() {
    name = "Nano Joie de Vivre",
    tech = 6,
    size = 4,
    bank = 1615,
    regen = 170.00f,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
    }
},

new Energy() {
    name = "Oversized Joie de Vivre",
    tech = 6,
    size = 32,
    bank = 2185,
    regen = 230.00f,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
    }
},

new Energy() {
    name = "Swabbies Kitchen",
    tech = 6,
    size = 27,
    bank = 2800,
    regen = 318.33f,
    multipliers = new() {
        damage = 0.05f,
        firingCooldownDivider = 0.05f,
    }
},

new Energy() {
    name = "Vazaha Spark Array",
    tech = 6,
    size = 28,
    bank = 3100,
    regen = 377.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Spark Cluster",
    tech = 6,
    size = 26,
    bank = 3100,
    regen = 334.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Spark Pack",
    tech = 6,
    size = 25,
    bank = 2900,
    regen = 317.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Aratta Hrdayalaghu",
    tech = 7,
    size = 12,
    bank = 1600,
    regen = 240.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Berserker Core",
    tech = 7,
    size = 38,
    bank = 4900,
    regen = 266.66f,
    multipliers = new() {
        damage = 0.15f,
    }
},

new Energy() {
    name = "Emerald Energy",
    tech = 7,
    size = 34,
    bank = 4600,
    regen = 254.16f,
    multipliers = new() {
        shield = 0.1f,
        shieldRegen = 0.08f,
        energyUseMultiplier = -0.1f,
    }
},

new Energy() {
    name = "Enforcer Stamina",
    tech = 7,
    size = 26,
    bank = 3200,
    regen = 314.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Faranji Energy 4",
    tech = 7,
    size = 18,
    bank = 2400,
    regen = 355.83f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Force 4",
    tech = 7,
    size = 19,
    bank = 2500,
    regen = 383.33f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Power 4",
    tech = 7,
    size = 30,
    bank = 2700,
    regen = 450.83f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Gigantic Mobious Coil",
    tech = 7,
    size = 112,
    bank = 4625,
    regen = 254.16f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
        damage = 0.1f,
    }
},

new Energy() {
    name = "Interceptor Energy Coil",
    tech = 7,
    size = 24,
    bank = 3000,
    regen = 298.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Micro Mobious Coil",
    tech = 7,
    size = 14,
    bank = 3330,
    regen = 182.50f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
        damage = 0.1f,
    }
},

new Energy() {
    name = "Mobious Coil",
    tech = 7,
    size = 28,
    bank = 3700,
    regen = 203.33f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
        damage = 0.1f,
    }
},

new Energy() {
    name = "Mobious Coil+",
    tech = 7,
    size = 25,
    bank = 3885,
    regen = 213.33f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
        damage = 0.1f,
    }
},

new Energy() {
    name = "Molten Vulcanite Core",
    tech = 7,
    size = 13,
    bank = 1700,
    regen = 254.16f,
    multipliers = new() {
        firingCooldownDivider = 0.07f,
    }
},

new Energy() {
    name = "Nano Mobious Coil",
    tech = 7,
    size = 7,
    bank = 3145,
    regen = 172.50f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
        damage = 0.1f,
    }
},

new Energy() {
    name = "Neutrino Schism",
    tech = 7,
    size = 24,
    bank = 2900,
    regen = 285.83f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Neutrino Schism+",
    tech = 7,
    size = 22,
    bank = 3045,
    regen = 300.00f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Oversized Mobious Coil",
    tech = 7,
    size = 56,
    bank = 4255,
    regen = 233.33f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
        damage = 0.1f,
    }
},

new Energy() {
    name = "Speed Demon Bank",
    tech = 7,
    size = 17,
    bank = 2900,
    regen = 280.00f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Energy() {
    name = "Subspace Enforcer's Power Core",
    tech = 7,
    size = 21,
    bank = 3900,
    regen = 215.83f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Energy() {
    name = "Undead Squeaks",
    tech = 7,
    size = 22,
    bank = 2800,
    regen = 275.00f,
    multipliers = new() {
        shield = 0.03f,
        shieldRegen = -0.02f,
    }
},

new Energy() {
    name = "Buccaneer's Rum Keg",
    tech = 8,
    size = 52,
    bank = 6400,
    regen = 334.16f,
    multipliers = new() {
        damage = 0.1f,
        firingCooldownDivider = 0.1f,
    }
},

new Energy() {
    name = "Faraday Collapse",
    tech = 8,
    size = 25,
    bank = 2800,
    regen = 257.50f,
    multipliers = new() {
        damage = 0.2f,
        firingCooldownDivider = 0.2f,
    }
},

new Energy() {
    name = "Faranji Energy 5",
    tech = 8,
    size = 20,
    bank = 2800,
    regen = 383.33f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Force 5",
    tech = 8,
    size = 22,
    bank = 2900,
    regen = 412.50f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Power 5",
    tech = 8,
    size = 32,
    bank = 3100,
    regen = 470.00f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Gigantic Faraday Collapse",
    tech = 8,
    size = 100,
    bank = 3500,
    regen = 321.66f,
    multipliers = new() {
        damage = 0.2f,
        firingCooldownDivider = 0.2f,
    }
},

new Energy() {
    name = "Gigantic Uncoiler",
    tech = 8,
    size = 140,
    bank = 5625,
    regen = 281.66f,
    multipliers = new() {
        damage = 0.2f,
        range = 0.25f,
    }
},

new Energy() {
    name = "Hessonite Energy",
    tech = 8,
    size = 111,
    bank = 7700,
    regen = 402.50f,
    multipliers = new() {
        shield = 0.03f,
    }
},

new Energy() {
    name = "Infernal Battery",
    tech = 8,
    size = 175,
    bank = 14700,
    regen = 298.33f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Infernal Energy",
    tech = 8,
    size = 28,
    bank = 3500,
    regen = 316.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Micro Faraday Collapse",
    tech = 8,
    size = 13,
    bank = 2520,
    regen = 231.66f,
    multipliers = new() {
        damage = 0.2f,
        firingCooldownDivider = 0.2f,
    }
},

new Energy() {
    name = "Micro Uncoiler",
    tech = 8,
    size = 18,
    bank = 4050,
    regen = 202.50f,
    multipliers = new() {
        damage = 0.2f,
        range = 0.25f,
    }
},

new Energy() {
    name = "Nano Faraday Collapse",
    tech = 8,
    size = 6,
    bank = 2380,
    regen = 218.33f,
    multipliers = new() {
        damage = 0.2f,
        firingCooldownDivider = 0.2f,
    }
},

new Energy() {
    name = "Nano Uncoiler",
    tech = 8,
    size = 9,
    bank = 3825,
    regen = 191.66f,
    multipliers = new() {
        damage = 0.2f,
        range = 0.25f,
    }
},

new Energy() {
    name = "Oversized Faraday Collapse",
    tech = 8,
    size = 50,
    bank = 3219,
    regen = 295.83f,
    multipliers = new() {
        damage = 0.2f,
        firingCooldownDivider = 0.2f,
    }
},

new Energy() {
    name = "Oversized Uncoiler",
    tech = 8,
    size = 70,
    bank = 5175,
    regen = 259.16f,
    multipliers = new() {
        damage = 0.2f,
        range = 0.25f,
    }
},

new Energy() {
    name = "Paxian Mythos Forge",
    tech = 8,
    size = 34,
    bank = 4300,
    regen = 389.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Reanimated Alien Heart",
    tech = 8,
    size = 15,
    bank = 2200,
    regen = 296.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Uncoiler",
    tech = 8,
    size = 35,
    bank = 4500,
    regen = 225.83f,
    multipliers = new() {
        damage = 0.2f,
        range = 0.25f,
    }
},

new Energy() {
    name = "Uncoiler+",
    tech = 8,
    size = 32,
    bank = 4725,
    regen = 236.66f,
    multipliers = new() {
        damage = 0.2f,
        range = 0.25f,
    }
},

new Energy() {
    name = "Bule PhotonBank",
    tech = 9,
    size = 13,
    bank = 2900,
    regen = 357.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Burns Plant",
    tech = 9,
    size = 24,
    bank = 2500,
    regen = 309.16f,
    multipliers = new() {
        shieldRegen = 0.3f,
        damage = 0.1f,
    }
},

new Energy() {
    name = "Burns Plant+",
    tech = 9,
    size = 22,
    bank = 2625,
    regen = 324.16f,
    multipliers = new() {
        shieldRegen = 0.3f,
        damage = 0.1f,
    }
},

new Energy() {
    name = "Lux et Veritas",
    tech = 9,
    size = 40,
    bank = 5500,
    regen = 255.83f,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 0.3f,
    }
},

new Energy() {
    name = "Mzungu Bolt",
    tech = 9,
    size = 53,
    bank = 7200,
    regen = 336.66f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        damage = 0.1f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Mzungu Whack",
    tech = 9,
    size = 84,
    bank = 8000,
    regen = 374.16f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Mzungu Wham",
    tech = 9,
    size = 94,
    bank = 8600,
    regen = 450.83f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Simple Power",
    tech = 9,
    size = 30,
    bank = 3900,
    regen = 323.33f,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
    }
},

new Energy() {
    name = "Vazaha Flash Array",
    tech = 9,
    size = 25,
    bank = 3400,
    regen = 479.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Flash Cluster",
    tech = 9,
    size = 22,
    bank = 3300,
    regen = 410.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Flash Pack",
    tech = 9,
    size = 22,
    bank = 3200,
    regen = 402.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha PureSource",
    tech = 9,
    size = 18,
    bank = 2700,
    regen = 335.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Advanced Berserker Core",
    tech = 10,
    size = 56,
    bank = 7600,
    regen = 327.50f,
    multipliers = new() {
        damage = 0.2f,
    }
},

new Energy() {
    name = "Advanced Speed Demon Bank",
    tech = 10,
    size = 24,
    bank = 4400,
    regen = 344.16f,
    multipliers = new() {
        energyUseMultiplier = -0.15f,
    }
},

new Energy() {
    name = "Blue Power",
    tech = 10,
    size = 30,
    bank = 4100,
    regen = 320.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Condemned Cage",
    tech = 10,
    size = 23,
    bank = 3400,
    regen = 399.16f,
    multipliers = new() {
        firingCooldownDivider = 0.2f,
    }
},

new Energy() {
    name = "Constable Stamina",
    tech = 10,
    size = 37,
    bank = 5000,
    regen = 385.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Entropy Cascade",
    tech = 10,
    size = 69,
    bank = 6600,
    regen = 285.83f,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
    }
},

new Energy() {
    name = "Entropy Cascade+",
    tech = 10,
    size = 62,
    bank = 6930,
    regen = 300.00f,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
    }
},

new Energy() {
    name = "Gigantic Entropy Cascade",
    tech = 10,
    size = 276,
    bank = 8250,
    regen = 356.66f,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
    }
},

new Energy() {
    name = "Hot Goods",
    tech = 10,
    size = 6,
    bank = 2600,
    regen = 296.66f,
    multipliers = new() {
        damage = 0.2f,
        firingCooldownDivider = 0.2f,
        range = 0.25f,
    }
},

new Energy() {
    name = "Micro Entropy Cascade",
    tech = 10,
    size = 35,
    bank = 5940,
    regen = 256.66f,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
    }
},

new Energy() {
    name = "Multi Mythos Energizer",
    tech = 10,
    size = 85,
    bank = 5700,
    regen = 443.33f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
    }
},

new Energy() {
    name = "Mythos Energizer",
    tech = 10,
    size = 21,
    bank = 3200,
    regen = 368.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Nano Entropy Cascade",
    tech = 10,
    size = 17,
    bank = 5610,
    regen = 242.50f,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
    }
},

new Energy() {
    name = "Oversized Entropy Cascade",
    tech = 10,
    size = 138,
    bank = 7589,
    regen = 328.33f,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
    }
},

new Energy() {
    name = "Paxius Mythos",
    tech = 10,
    size = 31,
    bank = 3600,
    regen = 411.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Acolyte's Fusion Core",
    tech = 11,
    size = 25,
    bank = 4600,
    regen = 351.66f,
    multipliers = new() {
        shieldRegen = 0.05f,
    }
},

new Energy() {
    name = "Aratta Hrday'aguru",
    tech = 11,
    size = 18,
    bank = 2900,
    regen = 314.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Faranji Energy 6",
    tech = 11,
    size = 46,
    bank = 6300,
    regen = 456.66f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Force 6",
    tech = 11,
    size = 49,
    bank = 6500,
    regen = 491.66f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Power 6",
    tech = 11,
    size = 52,
    bank = 6700,
    regen = 550.00f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Infernal Supercollider",
    tech = 11,
    size = 96,
    bank = 6800,
    regen = 555.00f,
    multipliers = new() {
        damage = 0.5f,
    }
},

new Energy() {
    name = "Momma's Furnace",
    tech = 11,
    size = 39,
    bank = 5400,
    regen = 406.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Nuclear Steam Power",
    tech = 11,
    size = 38,
    bank = 4200,
    regen = 470.83f,
    multipliers = new() {
        shield = 0.5f,
    }
},

new Energy() {
    name = "Bear Strength",
    tech = 12,
    size = 137,
    bank = 10400,
    regen = 394.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Bule BrightPack",
    tech = 12,
    size = 14,
    bank = 2900,
    regen = 445.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Doomed Box",
    tech = 12,
    size = 51,
    bank = 6700,
    regen = 454.16f,
    multipliers = new() {
        damage = 0.1f,
        firingCooldownDivider = 0.2f,
    }
},

new Energy() {
    name = "Elephant Endurance",
    tech = 12,
    size = 90,
    bank = 6400,
    regen = 435.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Ka' Qur",
    tech = 12,
    size = 31,
    bank = 3800,
    regen = 384.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Leopard Will",
    tech = 12,
    size = 33,
    bank = 4000,
    regen = 404.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Monkey Heart",
    tech = 12,
    size = 58,
    bank = 4700,
    regen = 472.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Restored Alien Heart",
    tech = 12,
    size = 23,
    bank = 3700,
    regen = 380.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Simple Space Troll Technical Tummy",
    tech = 12,
    size = 80,
    bank = 4700,
    regen = 495.00f,
    multipliers = new() {
        shieldRegen = 0.1f,
    }
},

new Energy() {
    name = "Tiger Blood",
    tech = 12,
    size = 83,
    bank = 5000,
    regen = 505.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Sparkle Array",
    tech = 12,
    size = 77,
    bank = 5800,
    regen = 668.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Sparkle Cluster",
    tech = 12,
    size = 42,
    bank = 5100,
    regen = 515.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Sparkle Pack",
    tech = 12,
    size = 16,
    bank = 3300,
    regen = 499.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Faranji Energy 7",
    tech = 13,
    size = 33,
    bank = 5400,
    regen = 517.50f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Force 7",
    tech = 13,
    size = 35,
    bank = 5600,
    regen = 556.66f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Power 7",
    tech = 13,
    size = 38,
    bank = 5800,
    regen = 623.33f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Gigantic HeBr Pack",
    tech = 13,
    size = 672,
    bank = 25125,
    regen = 320.83f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Energy() {
    name = "HeBr Pack",
    tech = 13,
    size = 168,
    bank = 20100,
    regen = 256.66f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Energy() {
    name = "HeBr Pack+",
    tech = 13,
    size = 151,
    bank = 21105,
    regen = 269.16f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Energy() {
    name = "Micro HeBr Pack",
    tech = 13,
    size = 84,
    bank = 18090,
    regen = 230.83f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Energy() {
    name = "Nano HeBr Pack",
    tech = 13,
    size = 42,
    bank = 17085,
    regen = 217.50f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Energy() {
    name = "Oversized HeBr Pack",
    tech = 13,
    size = 336,
    bank = 23115,
    regen = 295.00f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Energy() {
    name = "Splitting Heavens",
    tech = 13,
    size = 36,
    bank = 4500,
    regen = 425.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Alien Steam Power",
    tech = 14,
    size = 99,
    bank = 9100,
    regen = 575.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Half Point Module",
    tech = 14,
    size = 26,
    bank = 4500,
    regen = 402.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Mzungu Lightning",
    tech = 14,
    size = 215,
    bank = 16600,
    regen = 558.33f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Mzungu Slam",
    tech = 14,
    size = 153,
    bank = 15700,
    regen = 528.33f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Mzungu Smash",
    tech = 14,
    size = 157,
    bank = 15700,
    regen = 596.66f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Paxian Mythos Fire",
    tech = 14,
    size = 51,
    bank = 6300,
    regen = 620.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Primal Bear Strength",
    tech = 14,
    size = 181,
    bank = 14100,
    regen = 475.00f,
    multipliers = new() {
        range = 0.04f,
    }
},

new Energy() {
    name = "Primal Elephant Endurance",
    tech = 14,
    size = 118,
    bank = 8700,
    regen = 525.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Primal Leopard Will",
    tech = 14,
    size = 42,
    bank = 5400,
    regen = 486.66f,
    multipliers = new() {
        shieldRegen = 0.03f,
    }
},

new Energy() {
    name = "Primal Monkey Heart",
    tech = 14,
    size = 75,
    bank = 6300,
    regen = 569.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Primal Tiger Blood",
    tech = 14,
    size = 106,
    bank = 6700,
    regen = 608.33f,
    multipliers = new() {
        shield = 0.05f,
    }
},

new Energy() {
    name = "Aratta Hrdayaguruka",
    tech = 15,
    size = 26,
    bank = 4500,
    regen = 385.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Basil's Energy",
    tech = 15,
    size = 34,
    bank = 4800,
    regen = 607.50f,
    multipliers = new() {
        range = 0.2f,
    }
},

new Energy() {
    name = "Bule LightPack",
    tech = 15,
    size = 22,
    bank = 5800,
    regen = 495.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "CeBo Pack",
    tech = 15,
    size = 154,
    bank = 18500,
    regen = 256.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "CeBo Pack+",
    tech = 15,
    size = 139,
    bank = 19425,
    regen = 269.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Face Hugger's Heart",
    tech = 15,
    size = 54,
    bank = 16100,
    regen = 512.50f,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
        damage = 0.1f,
    }
},

new Energy() {
    name = "Gigantic CeBo Pack",
    tech = 15,
    size = 616,
    bank = 23125,
    regen = 320.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Gigantic Ion Justice",
    tech = 15,
    size = 148,
    bank = 6125,
    regen = 520.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Ion Justice",
    tech = 15,
    size = 37,
    bank = 4900,
    regen = 416.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Micro CeBo Pack",
    tech = 15,
    size = 77,
    bank = 16650,
    regen = 230.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Micro Ion Justice",
    tech = 15,
    size = 19,
    bank = 4410,
    regen = 375.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Nano CeBo Pack",
    tech = 15,
    size = 39,
    bank = 15725,
    regen = 217.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Nano Ion Justice",
    tech = 15,
    size = 9,
    bank = 4165,
    regen = 354.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Oversized CeBo Pack",
    tech = 15,
    size = 308,
    bank = 21275,
    regen = 295.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Oversized Ion Justice",
    tech = 15,
    size = 74,
    bank = 5635,
    regen = 479.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Discharge Array",
    tech = 15,
    size = 70,
    bank = 10100,
    regen = 654.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Discharge Cluster",
    tech = 15,
    size = 46,
    bank = 9300,
    regen = 534.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Discharge Pack",
    tech = 15,
    size = 29,
    bank = 8900,
    regen = 511.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Faranji Energy 8",
    tech = 16,
    size = 23,
    bank = 5000,
    regen = 606.66f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Gigantic Halved Antimatter",
    tech = 16,
    size = 208,
    bank = 13375,
    regen = 405.00f,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Energy() {
    name = "Halved Antimatter",
    tech = 16,
    size = 52,
    bank = 10700,
    regen = 324.16f,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Energy() {
    name = "Halved Antimatter+",
    tech = 16,
    size = 47,
    bank = 11235,
    regen = 340.00f,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Energy() {
    name = "Micro Halved Antimatter",
    tech = 16,
    size = 26,
    bank = 9630,
    regen = 291.66f,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Energy() {
    name = "Mzungu Beteri",
    tech = 16,
    size = 72,
    bank = 11000,
    regen = 600.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Nano Halved Antimatter",
    tech = 16,
    size = 13,
    bank = 9095,
    regen = 275.00f,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Energy() {
    name = "Oversized Halved Antimatter",
    tech = 16,
    size = 104,
    bank = 12304,
    regen = 372.50f,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Energy() {
    name = "Reinvigorated Alien Heart",
    tech = 16,
    size = 32,
    bank = 5700,
    regen = 461.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Space Troll Technical Tummy",
    tech = 16,
    size = 115,
    bank = 7300,
    regen = 620.00f,
    multipliers = new() {
        shieldRegen = 0.2f,
    }
},

new Energy() {
    name = "Faranji Force 8",
    tech = 17,
    size = 26,
    bank = 5700,
    regen = 681.66f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Power 8",
    tech = 17,
    size = 43,
    bank = 6000,
    regen = 780.83f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Gigantic Obsidian Ionizer",
    tech = 17,
    size = 108,
    bank = 9125,
    regen = 704.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Gigantic Yallow",
    tech = 17,
    size = 216,
    bank = 9125,
    regen = 710.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Obsidian Ionizer",
    tech = 17,
    size = 27,
    bank = 7300,
    regen = 563.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Oversized Obsidian Ionizer",
    tech = 17,
    size = 54,
    bank = 8395,
    regen = 647.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Oversized Yallow",
    tech = 17,
    size = 108,
    bank = 8395,
    regen = 653.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "UrQa Broken Aku' Qa",
    tech = 17,
    size = 12,
    bank = 6500,
    regen = 505.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Yallow",
    tech = 17,
    size = 54,
    bank = 7300,
    regen = 568.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Bule PhotonPack",
    tech = 18,
    size = 27,
    bank = 7600,
    regen = 564.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Hot Little Candle",
    tech = 18,
    size = 69,
    bank = 10800,
    regen = 535.83f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Mzungu Rumble",
    tech = 18,
    size = 201,
    bank = 21000,
    regen = 655.00f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Mzungu Strike",
    tech = 18,
    size = 85,
    bank = 13300,
    regen = 658.33f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Mzungu Thunder",
    tech = 18,
    size = 59,
    bank = 12300,
    regen = 607.50f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Pirate's Whisky Generator",
    tech = 18,
    size = 307,
    bank = 10200,
    regen = 785.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Pirate's Whisky Reservoir",
    tech = 18,
    size = 273,
    bank = 32900,
    regen = 411.66f,
    multipliers = new() {
        energyUseMultiplier = -0.03f,
    }
},

new Energy() {
    name = "Vampyre Heart",
    tech = 18,
    size = 70,
    bank = 11000,
    regen = 544.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Voltage Array",
    tech = 18,
    size = 167,
    bank = 10900,
    regen = 913.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Voltage Cluster",
    tech = 18,
    size = 67,
    bank = 9200,
    regen = 680.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Vazaha Voltage Pack",
    tech = 18,
    size = 47,
    bank = 8600,
    regen = 635.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Warrior Energy",
    tech = 18,
    size = 103,
    bank = 37500,
    regen = 449.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Aratta Hrday'alasa",
    tech = 19,
    size = 34,
    bank = 6500,
    regen = 456.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Broodmother's Squeaks",
    tech = 19,
    size = 66,
    bank = 9200,
    regen = 651.66f,
    multipliers = new() {
        shield = 0.05f,
        shieldRegen = -0.03f,
    }
},

new Energy() {
    name = "Crystalline Pulsini",
    tech = 19,
    size = 51,
    bank = 9400,
    regen = 663.33f,
    multipliers = new() {
        shield = 0.05f,
        shieldRegen = 0.05f,
    }
},

new Energy() {
    name = "Faranji Energy 9",
    tech = 19,
    size = 28,
    bank = 6500,
    regen = 685.83f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Fire of the Gods",
    tech = 19,
    size = 46,
    bank = 8300,
    regen = 637.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Forge of the Gods",
    tech = 19,
    size = 173,
    bank = 11500,
    regen = 920.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Furnace of the Gods",
    tech = 19,
    size = 68,
    bank = 9300,
    regen = 712.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Petroleum Vitality",
    tech = 19,
    size = 64,
    bank = 8700,
    regen = 669.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Thanar's Astral Fire",
    tech = 19,
    size = 102,
    bank = 15800,
    regen = 814.16f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Energy() {
    name = "Venusian Vitality",
    tech = 19,
    size = 62,
    bank = 8700,
    regen = 615.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Aku' Qa",
    tech = 20,
    size = 82,
    bank = 11700,
    regen = 790.00f,
    multipliers = new() {
        energyUseMultiplier = -0.07f,
    }
},

new Energy() {
    name = "Brackish Poseidon Energy",
    tech = 20,
    size = 110,
    bank = 26600,
    regen = 291.66f,
    multipliers = new() {
        shieldRegen = 0.15f,
    }
},

new Energy() {
    name = "Capital Crystalline Reserve",
    tech = 20,
    size = 150,
    bank = 54600,
    regen = 493.33f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
        firingCooldownDivider = 0.05f,
    }
},

new Energy() {
    name = "Crystalline Pulsations",
    tech = 20,
    size = 74,
    bank = 10400,
    regen = 703.33f,
    multipliers = new() {
        shield = 0.05f,
        shieldRegen = 0.05f,
    }
},

new Energy() {
    name = "Crystalline Reserve",
    tech = 20,
    size = 114,
    bank = 42400,
    regen = 383.33f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
    }
},

new Energy() {
    name = "Damaged Hermes Energy",
    tech = 20,
    size = 46,
    bank = 9900,
    regen = 447.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Damaged Pretender Ares Energy",
    tech = 20,
    size = 35,
    bank = 6700,
    regen = 451.66f,
    multipliers = new() {
        damage = 0.03f,
    }
},

new Energy() {
    name = "Dark Infernal Battery",
    tech = 20,
    size = 130,
    bank = 12100,
    regen = 852.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Faranji Force 9",
    tech = 20,
    size = 31,
    bank = 7300,
    regen = 766.66f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Faranji Power 9",
    tech = 20,
    size = 73,
    bank = 8100,
    regen = 922.50f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Giant Space Alien Heart",
    tech = 20,
    size = 78,
    bank = 25800,
    regen = 649.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Golagoay Vazaha Atomic Pack",
    tech = 20,
    size = 232,
    bank = 18100,
    regen = 817.50f,
    multipliers = new() {
        shield = 0.15f,
        shieldRegen = 0.15f,
        energyUseMultiplier = -0.05f,
    }
},

new Energy() {
    name = "Kikale Mzungu Outburst",
    tech = 20,
    size = 169,
    bank = 18000,
    regen = 815.83f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Lion Heart",
    tech = 20,
    size = 100,
    bank = 9500,
    regen = 640.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Mercurian Zeal",
    tech = 20,
    size = 69,
    bank = 9800,
    regen = 659.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Myriad Crystalline Reserve",
    tech = 20,
    size = 135,
    bank = 49000,
    regen = 536.66f,
    multipliers = new() {
        energyUseMultiplier = -0.15f,
    }
},

new Energy() {
    name = "Panther Will",
    tech = 20,
    size = 30,
    bank = 8800,
    regen = 592.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Primal Lion Heart",
    tech = 20,
    size = 173,
    bank = 11800,
    regen = 870.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Primal Panther Will",
    tech = 20,
    size = 35,
    bank = 10100,
    regen = 680.00f,
    multipliers = new() {
        shield = 0.06f,
    }
},

new Energy() {
    name = "Primal Rhino Endurance",
    tech = 20,
    size = 134,
    bank = 22200,
    regen = 558.33f,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
    }
},

new Energy() {
    name = "Primal Zebra Life",
    tech = 20,
    size = 76,
    bank = 10800,
    regen = 730.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Privateer's Whisky Generator",
    tech = 20,
    size = 375,
    bank = 12600,
    regen = 891.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Privateer's Whisky Reservoir",
    tech = 20,
    size = 235,
    bank = 42800,
    regen = 489.16f,
    multipliers = new() {
        energyUseMultiplier = -0.07f,
    }
},

new Energy() {
    name = "Quantumum Zeal",
    tech = 20,
    size = 71,
    bank = 9800,
    regen = 716.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Rejuvinated Alien Heart",
    tech = 20,
    size = 42,
    bank = 8000,
    regen = 542.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Rhino Endurance",
    tech = 20,
    size = 123,
    bank = 20400,
    regen = 514.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Shorted Zeus Energy",
    tech = 20,
    size = 118,
    bank = 8100,
    regen = 593.33f,
    multipliers = new() {
        energyUseMultiplier = -0.06f,
    }
},

new Energy() {
    name = "Sivar's Purpose",
    tech = 20,
    size = 130,
    bank = 20400,
    regen = 515.00f,
    multipliers = new() {
        firingCooldownDivider = 0.2f,
        range = 0.2f,
    }
},

new Energy() {
    name = "Strontium Energy",
    tech = 20,
    size = 77,
    bank = 10600,
    regen = 715.00f,
    multipliers = new() {
        damage = 0.08f,
    }
},

new Energy() {
    name = "Titan Energy",
    tech = 20,
    size = 85,
    bank = 8100,
    regen = 545.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Titan Energy+",
    tech = 20,
    size = 77,
    bank = 8505,
    regen = 571.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Unt Faranji Energy X",
    tech = 20,
    size = 49,
    bank = 7700,
    regen = 776.66f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Vampyre Black Heart",
    tech = 20,
    size = 87,
    bank = 13700,
    regen = 671.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Zebra Life",
    tech = 20,
    size = 66,
    bank = 9400,
    regen = 636.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Advanced Eucration Flux",
    tech = 21,
    size = 49,
    bank = 15300,
    regen = 722.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Advanced Eucration Fusion",
    tech = 21,
    size = 238,
    bank = 18900,
    regen = 857.50f,
    multipliers = new() {
        range = -0.05f,
    }
},

new Energy() {
    name = "Amped Jupiter Energy",
    tech = 21,
    size = 441,
    bank = 15300,
    regen = 1080.83f,
    multipliers = new() {
        energyUseMultiplier = -0.08f,
    }
},

new Energy() {
    name = "Amped Zeus Energy",
    tech = 21,
    size = 374,
    bank = 13000,
    regen = 915.00f,
    multipliers = new() {
        energyUseMultiplier = -0.06f,
    }
},

new Energy() {
    name = "Bloodstained Ares Energy",
    tech = 21,
    size = 60,
    bank = 11200,
    regen = 725.83f,
    multipliers = new() {
        damage = 0.06f,
    }
},

new Energy() {
    name = "Bloodstained Mars Energy",
    tech = 21,
    size = 71,
    bank = 13200,
    regen = 858.33f,
    multipliers = new() {
        damage = 0.09f,
    }
},

new Energy() {
    name = "Dark Cage",
    tech = 21,
    size = 157,
    bank = 9700,
    regen = 934.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Dark Doom Battery",
    tech = 21,
    size = 148,
    bank = 24600,
    regen = 595.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Distilled Neptune Energy",
    tech = 21,
    size = 68,
    bank = 48700,
    regen = 511.66f,
    multipliers = new() {
        shieldRegen = 0.25f,
    }
},

new Energy() {
    name = "Distilled Poseidon Energy",
    tech = 21,
    size = 57,
    bank = 41200,
    regen = 433.33f,
    multipliers = new() {
        shieldRegen = 0.15f,
    }
},

new Energy() {
    name = "Energon Vigor",
    tech = 21,
    size = 82,
    bank = 11100,
    regen = 847.50f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Energy() {
    name = "Eridium Furnace",
    tech = 21,
    size = 69,
    bank = 15200,
    regen = 659.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Eucration Flux",
    tech = 21,
    size = 44,
    bank = 13700,
    regen = 648.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Eucration Fusion",
    tech = 21,
    size = 220,
    bank = 17500,
    regen = 794.16f,
    multipliers = new() {
        range = -0.05f,
    }
},

new Energy() {
    name = "Globular Energy",
    tech = 21,
    size = 62,
    bank = 7500,
    regen = 756.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Heavy Bloodstained Ares Energy",
    tech = 21,
    size = 85,
    bank = 12000,
    regen = 779.16f,
    multipliers = new() {
        damage = 0.06f,
    }
},

new Energy() {
    name = "Heavy Bloodstained Mars Energy",
    tech = 21,
    size = 103,
    bank = 14200,
    regen = 920.83f,
    multipliers = new() {
        damage = 0.09f,
    }
},

new Energy() {
    name = "Heavy Pretender Ares Energy",
    tech = 21,
    size = 83,
    bank = 11800,
    regen = 762.50f,
    multipliers = new() {
        damage = 0.03f,
    }
},

new Energy() {
    name = "Heavy Pretender Mars Energy",
    tech = 21,
    size = 99,
    bank = 13900,
    regen = 900.83f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Hermes Energy",
    tech = 21,
    size = 65,
    bank = 14100,
    regen = 610.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Hermes Quicksilver Reserve",
    tech = 21,
    size = 74,
    bank = 16000,
    regen = 695.83f,
    multipliers = new() {
        energyUseMultiplier = -0.03f,
    }
},

new Energy() {
    name = "Honey Comb Matrix",
    tech = 21,
    size = 126,
    bank = 21000,
    regen = 507.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Hydra Belly",
    tech = 21,
    size = 69,
    bank = 10000,
    regen = 649.16f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Jupiter Olympios Energy",
    tech = 21,
    size = 213,
    bank = 14700,
    regen = 1035.83f,
    multipliers = new() {
        energyUseMultiplier = -0.14f,
    }
},

new Energy() {
    name = "Kidd's Energy Grid",
    tech = 21,
    size = 69,
    bank = 52500,
    regen = 307.50f,
    multipliers = new() {
        energyUseMultiplier = -0.17f,
    }
},

new Energy() {
    name = "Mercury Quicksilver Reserve",
    tech = 21,
    size = 88,
    bank = 18900,
    regen = 822.50f,
    multipliers = new() {
        energyUseMultiplier = -0.03f,
    }
},

new Energy() {
    name = "Micro Xeno Energy",
    tech = 21,
    size = 126,
    bank = 11400,
    regen = 768.33f,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Energy() {
    name = "Nanite Pretender Ares Energy",
    tech = 21,
    size = 18,
    bank = 10700,
    regen = 693.33f,
    multipliers = new() {
        damage = 0.03f,
    }
},

new Energy() {
    name = "Nanite Pretender Mars Energy",
    tech = 21,
    size = 22,
    bank = 12600,
    regen = 819.16f,
    multipliers = new() {
        damage = 0.05f,
    }
},

new Energy() {
    name = "Neptune Hippios Energy",
    tech = 21,
    size = 230,
    bank = 53700,
    regen = 565.00f,
    multipliers = new() {
        shieldRegen = 0.4f,
    }
},

new Energy() {
    name = "Paxian Bloodstone",
    tech = 21,
    size = 252,
    bank = 27400,
    regen = 661.66f,
    multipliers = new() {
        energyUseMultiplier = -0.15f,
        firingCooldownDivider = 0.05f,
    }
},

new Energy() {
    name = "Paxian Bloodstone Reserve",
    tech = 21,
    size = 246,
    bank = 59800,
    regen = 518.33f,
    multipliers = new() {
        shield = 0.05f,
        energyUseMultiplier = -0.12f,
        firingCooldownDivider = 0.05f,
    }
},

new Energy() {
    name = "Poseidon Energy",
    tech = 21,
    size = 166,
    bank = 40000,
    regen = 420.00f,
    multipliers = new() {
        shieldRegen = 0.15f,
    }
},

new Energy() {
    name = "Poseidon Hippios Energy",
    tech = 21,
    size = 192,
    bank = 45500,
    regen = 477.50f,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Energy() {
    name = "Pretender Ares Energy",
    tech = 21,
    size = 35,
    bank = 10100,
    regen = 656.66f,
    multipliers = new() {
        damage = 0.03f,
    }
},

new Energy() {
    name = "Red Photon Power Matrix",
    tech = 21,
    size = 233,
    bank = 18400,
    regen = 903.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Scopic Hermes Energy",
    tech = 21,
    size = 98,
    bank = 15900,
    regen = 692.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Scopic Hermes Quicksilver Reserve",
    tech = 21,
    size = 174,
    bank = 18700,
    regen = 811.66f,
    multipliers = new() {
        energyUseMultiplier = -0.03f,
    }
},

new Energy() {
    name = "Scopic Mercury Energy",
    tech = 21,
    size = 117,
    bank = 18800,
    regen = 818.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Scopic Mercury Quicksilver Reserve",
    tech = 21,
    size = 207,
    bank = 22100,
    regen = 959.16f,
    multipliers = new() {
        energyUseMultiplier = -0.03f,
    }
},

new Energy() {
    name = "Singular Jupiter Energy",
    tech = 21,
    size = 65,
    bank = 12200,
    regen = 858.33f,
    multipliers = new() {
        energyUseMultiplier = -0.08f,
    }
},

new Energy() {
    name = "Singular Zeus Energy",
    tech = 21,
    size = 55,
    bank = 10300,
    regen = 725.83f,
    multipliers = new() {
        energyUseMultiplier = -0.06f,
    }
},

new Energy() {
    name = "Solarian Vigor",
    tech = 21,
    size = 77,
    bank = 11100,
    regen = 721.66f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Energy() {
    name = "Surging Neptune Energy",
    tech = 21,
    size = 691,
    bank = 61600,
    regen = 647.50f,
    multipliers = new() {
        shieldRegen = 0.25f,
    }
},

new Energy() {
    name = "Surging Neptune Hippios Energy",
    tech = 21,
    size = 740,
    bank = 64800,
    regen = 681.66f,
    multipliers = new() {
        shieldRegen = 0.4f,
    }
},

new Energy() {
    name = "Surging Poseidon Energy",
    tech = 21,
    size = 577,
    bank = 52100,
    regen = 548.33f,
    multipliers = new() {
        shieldRegen = 0.15f,
    }
},

new Energy() {
    name = "Surging Poseidon Hippios Energy",
    tech = 21,
    size = 619,
    bank = 54900,
    regen = 576.66f,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Energy() {
    name = "Tapered Hermes Energy",
    tech = 21,
    size = 42,
    bank = 13700,
    regen = 595.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Tapered Mercury Energy",
    tech = 21,
    size = 54,
    bank = 17500,
    regen = 760.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Undead Narwhal Energy",
    tech = 21,
    size = 178,
    bank = 12700,
    regen = 823.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Zeus Energy",
    tech = 21,
    size = 165,
    bank = 11500,
    regen = 811.66f,
    multipliers = new() {
        energyUseMultiplier = -0.06f,
    }
},

new Energy() {
    name = "Zeus Olympios Energy",
    tech = 21,
    size = 189,
    bank = 13100,
    regen = 923.33f,
    multipliers = new() {
        energyUseMultiplier = -0.12f,
    }
},

new Energy() {
    name = "Antu Vrkka",
    tech = 22,
    size = 81,
    bank = 11700,
    regen = 762.50f,
    multipliers = new() {
        shieldRegen = 0.05f,
    }
},

new Energy() {
    name = "Antu Vrkkasamvita",
    tech = 22,
    size = 91,
    bank = 12900,
    regen = 842.50f,
    multipliers = new() {
        shieldRegen = 0.07f,
        energyUseMultiplier = -0.06f,
    }
},

new Energy() {
    name = "Ayudhin Bala",
    tech = 22,
    size = 62,
    bank = 7600,
    regen = 730.83f,
    multipliers = new() {
        shieldRegen = 0.05f,
    }
},

new Energy() {
    name = "Ayudhin Balakrura",
    tech = 22,
    size = 124,
    bank = 9900,
    regen = 953.33f,
    multipliers = new() {
        shieldRegen = 0.07f,
        damage = 0.04f,
    }
},

new Energy() {
    name = "Bacteria Vat",
    tech = 22,
    size = 735,
    bank = 70000,
    regen = 428.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Cara Hrday'ara",
    tech = 22,
    size = 54,
    bank = 8600,
    regen = 835.83f,
    multipliers = new() {
        shieldRegen = 0.07f,
        firingCooldownDivider = 0.1f,
    }
},

new Energy() {
    name = "Cara Hrdaya",
    tech = 22,
    size = 40,
    bank = 6500,
    regen = 632.50f,
    multipliers = new() {
        shieldRegen = 0.05f,
    }
},

new Energy() {
    name = "Dark Ionizer",
    tech = 22,
    size = 42,
    bank = 10900,
    regen = 768.33f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
        damage = 0.1f,
        firingCooldownDivider = 0.1f,
    }
},

new Energy() {
    name = "Darkened Power",
    tech = 22,
    size = 17,
    bank = 8200,
    regen = 761.66f,
    multipliers = new() {
        damage = 0.08f,
        range = 0.18f,
    }
},

new Energy() {
    name = "Dhatri Jivika",
    tech = 22,
    size = 128,
    bank = 12200,
    regen = 795.83f,
    multipliers = new() {
        shieldRegen = 0.05f,
    }
},

new Energy() {
    name = "Dhatri Jivikadeva",
    tech = 22,
    size = 153,
    bank = 14400,
    regen = 935.83f,
    multipliers = new() {
        shieldRegen = 0.07f,
    }
},

new Energy() {
    name = "Essential Kalthi Power",
    tech = 22,
    size = 234,
    bank = 18900,
    regen = 856.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Fission Pack",
    tech = 22,
    size = 263,
    bank = 20800,
    regen = 980.00f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Energy() {
    name = "Flux Matrix",
    tech = 22,
    size = 52,
    bank = 16300,
    regen = 738.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Fusion Bank",
    tech = 22,
    size = 271,
    bank = 20800,
    regen = 905.00f,
    multipliers = new() {
        firingCooldownDivider = 0.25f,
        range = -0.05f,
    }
},

new Energy() {
    name = "Gargantuan Ion Justice",
    tech = 22,
    size = 801,
    bank = 10000,
    regen = 930.83f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Gargantuan Obsidian Ionizer",
    tech = 22,
    size = 989,
    bank = 14000,
    regen = 950.00f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Gargantuan Yallow",
    tech = 22,
    size = 804,
    bank = 9500,
    regen = 996.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Kalthi Power",
    tech = 22,
    size = 204,
    bank = 14900,
    regen = 928.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Lunarian Bank",
    tech = 22,
    size = 130,
    bank = 12600,
    regen = 786.66f,
    multipliers = new() {
        range = 0.1f,
    }
},

new Energy() {
    name = "Malfunctioning Kalthi Power",
    tech = 22,
    size = 165,
    bank = 13600,
    regen = 567.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Mythos Furnace",
    tech = 22,
    size = 75,
    bank = 10800,
    regen = 701.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Resilient Generator",
    tech = 22,
    size = 32,
    bank = 7900,
    regen = 731.66f,
    multipliers = new() {
        shield = 0.15f,
        shieldRegen = 0.2f,
    }
},

new Energy() {
    name = "Retributive Dynamo",
    tech = 22,
    size = 50,
    bank = 8100,
    regen = 749.16f,
    multipliers = new() {
        firingCooldownDivider = 0.15f,
    }
},

new Energy() {
    name = "Sahvika Vrkka",
    tech = 22,
    size = 236,
    bank = 59200,
    regen = 471.66f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Sahvitra Hrdaya",
    tech = 22,
    size = 87,
    bank = 14200,
    regen = 617.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Selenite Bank",
    tech = 22,
    size = 150,
    bank = 14400,
    regen = 896.66f,
    multipliers = new() {
        range = 0.15f,
    }
},

new Energy() {
    name = "Subhatta Hrdaya",
    tech = 22,
    size = 132,
    bank = 12200,
    regen = 795.83f,
    multipliers = new() {
        range = 0.4f,
    }
},

new Energy() {
    name = "Aberrant Power",
    tech = 23,
    size = 170,
    bank = 18400,
    regen = 739.16f,
    multipliers = new() {
        shieldRegen = 0.2f,
    }
},

new Energy() {
    name = "Aberrant Vigor",
    tech = 23,
    size = 186,
    bank = 19900,
    regen = 798.33f,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Energy() {
    name = "Celestial Bank",
    tech = 23,
    size = 494,
    bank = 37500,
    regen = 875.83f,
    multipliers = new() {
        shield = 0.25f,
        damage = 0.15f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Celestial Nova Core",
    tech = 23,
    size = 137,
    bank = 10800,
    regen = 1091.66f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Celestial Power Core",
    tech = 23,
    size = 248,
    bank = 20200,
    regen = 810.00f,
    multipliers = new() {
        shield = 0.2f,
        range = 0.1f,
    }
},

new Energy() {
    name = "Celestial Stellar Battery",
    tech = 23,
    size = 932,
    bank = 83000,
    regen = 489.16f,
    multipliers = new() {
        firingCooldownDivider = 0.35f,
    }
},

new Energy() {
    name = "Empyreal Blaze Furnace",
    tech = 23,
    size = 171,
    bank = 18400,
    regen = 803.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Empyreal Collider",
    tech = 23,
    size = 51,
    bank = 14800,
    regen = 595.00f,
    multipliers = new() {
        damage = 0.2f,
        firingCooldownDivider = 0.2f,
    }
},

new Energy() {
    name = "Empyreal Inferno Core",
    tech = 23,
    size = 192,
    bank = 19900,
    regen = 902.50f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Empyreal Radiance Reactor",
    tech = 23,
    size = 489,
    bank = 16700,
    regen = 1088.33f,
    multipliers = new() {
        resistances = 0.13f,
    }
},

new Energy() {
    name = "HBT-900 Energy",
    tech = 23,
    size = 71,
    bank = 12000,
    regen = 782.50f,
    multipliers = new() {
        shield = 0.2f,
        damage = 0.2f,
        range = 0.2f,
    }
},

new Energy() {
    name = "Imperiled Darkened Power",
    tech = 23,
    size = 18,
    bank = 9000,
    regen = 805.00f,
    multipliers = new() {
        damage = 0.08f,
        range = 0.18f,
    }
},

new Energy() {
    name = "Imperiled Fission Pack",
    tech = 23,
    size = 285,
    bank = 22800,
    regen = 1035.83f,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Energy() {
    name = "Imperiled Flux Matrix",
    tech = 23,
    size = 57,
    bank = 18100,
    regen = 788.33f,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Energy() {
    name = "Imperiled Fusion Bank",
    tech = 23,
    size = 295,
    bank = 22800,
    regen = 955.83f,
    multipliers = new() {
        firingCooldownDivider = 0.25f,
        range = -0.05f,
    }
},

new Energy() {
    name = "Imperiled Resilient Generator",
    tech = 23,
    size = 35,
    bank = 8700,
    regen = 780.00f,
    multipliers = new() {
        shield = 0.15f,
        shieldRegen = 0.2f,
    }
},

new Energy() {
    name = "Imperiled Retributive Dynamo",
    tech = 23,
    size = 54,
    bank = 9000,
    regen = 799.16f,
    multipliers = new() {
        firingCooldownDivider = 0.15f,
    }
},

new Energy() {
    name = "Insanity Agitator",
    tech = 23,
    size = 819,
    bank = 31700,
    regen = 770.00f,
    multipliers = new() {
        firingCooldownDivider = 0.25f,
        range = -0.2f,
    }
},

new Energy() {
    name = "Luminous Amplificative Gyrating Generator",
    tech = 23,
    size = 150,
    bank = 12200,
    regen = 1085.00f,
    multipliers = new() {
        range = 0.5f,
    }
},

new Energy() {
    name = "Operative's Power",
    tech = 23,
    size = 410,
    bank = 31800,
    regen = 710.00f,
    multipliers = new() {
        firingCooldownDivider = 0.25f,
        resistances = 0.1f,
    }
},

new Energy() {
    name = "QWV-3000 Energy",
    tech = 23,
    size = 309,
    bank = 57000,
    regen = 457.50f,
    multipliers = new() {
        energyUseMultiplier = -0.2f,
    }
},

new Energy() {
    name = "Redbeard's Bank",
    tech = 23,
    size = 315,
    bank = 23500,
    regen = 945.00f,
    multipliers = new() {
        shield = -0.05f,
        damage = 0.15f,
        firingCooldownDivider = 0.2f,
        hostility = 0.2f,
    }
},

new Energy() {
    name = "Uplifted Charge Cluster",
    tech = 23,
    size = 263,
    bank = 20600,
    regen = 825.83f,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Energy() {
    name = "Wondrous Shifting Scintillating Dynamo",
    tech = 23,
    size = 251,
    bank = 19700,
    regen = 789.16f,
    multipliers = new() {
        firingCooldownDivider = 0.2f,
    }
},

new Energy() {
    name = "ZYR-200 Energy",
    tech = 23,
    size = 260,
    bank = 27600,
    regen = 615.83f,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 0.3f,
    }
},

        };
        public static List<Engine> engines = new() {
            new Engine() {
    name = "Coalfurnace",
    tech = 0,
    size = 2,
    //thrust = 2600,
    //turn = 450,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Coalfurnace+",
    tech = 0,
    size = 2,
    //thrust = 2730,
    //turn = 472,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Eddison Furnace",
    tech = 0,
    size = 4,
    //thrust = 2300,
    //turn = 470,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Eddison Furnace+",
    tech = 0,
    size = 4,
    //thrust = 2415,
    //turn = 493,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gigantic Eddison Furnace",
    tech = 0,
    size = 16,
    //thrust = 2875,
    //turn = 587,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Micro Eddison Furnace",
    tech = 0,
    size = 2,
    //thrust = 2070,
    //turn = 423,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Oversized Eddison Furnace",
    tech = 0,
    size = 8,
    //thrust = 2645,
    //turn = 540,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Benz",
    tech = 1,
    size = 12,
    //thrust = 5200,
    //turn = 750,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Benz+",
    tech = 1,
    size = 11,
    //thrust = 5460,
    //turn = 787,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Pusher",
    tech = 1,
    size = 7,
    //thrust = 4900,
    //turn = 1440,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gigantic Benz",
    tech = 1,
    size = 48,
    //thrust = 6500,
    //turn = 937,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Micro Benz",
    tech = 1,
    size = 6,
    //thrust = 4680,
    //turn = 675,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Old Lady Furnace",
    tech = 1,
    size = 7,
    //thrust = 3800,
    //turn = 850,
    multipliers = new() {
        energyRegen = 0.05f,
    }
},

new Engine() {
    name = "Oversized Benz",
    tech = 1,
    size = 24,
    //thrust = 5980,
    //turn = 862,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "StarFeather",
    tech = 1,
    size = 2,
    //thrust = 2200,
    //turn = 470,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "StarFeather+",
    tech = 1,
    size = 2,
    //thrust = 2310,
    //turn = 493,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Propeller",
    tech = 2,
    size = 17,
    //thrust = 4900,
    //turn = 1100,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Cadet Zoomer",
    tech = 2,
    size = 11,
    //thrust = 4800,
    //turn = 1260,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Enzyme //thrust",
    tech = 2,
    size = 13,
    //thrust = 5500,
    //turn = 1210,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Enzyme //thrust+",
    tech = 2,
    size = 12,
    //thrust = 5775,
    //turn = 1270,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Ganglinite Push Alpha",
    tech = 2,
    size = 6,
    //thrust = 5100,
    //turn = 1100,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gigantic Enzyme //thrust",
    tech = 2,
    size = 52,
    //thrust = 6875,
    //turn = 1512,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Jelly's Tentacle",
    tech = 2,
    size = 13,
    //thrust = 5600,
    //turn = 1160,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Micro Enzyme //thrust",
    tech = 2,
    size = 7,
    //thrust = 4950,
    //turn = 1089,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Mzungu Pusher",
    tech = 2,
    size = 17,
    //thrust = 7600,
    //turn = 840,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Oversized Enzyme //thrust",
    tech = 2,
    size = 26,
    //thrust = 6324,
    //turn = 1391,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Slimebottle's Pusher",
    tech = 2,
    size = 6,
    //thrust = 5100,
    //turn = 1100,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Rusher",
    tech = 3,
    size = 25,
    //thrust = 5600,
    //turn = 1560,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Crippled Glissom",
    tech = 3,
    size = 6,
    //thrust = 3400,
    //turn = 920,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gigantic Glissom",
    tech = 3,
    size = 32,
    //thrust = 5750,
    //turn = 1537,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Glissom",
    tech = 3,
    size = 8,
    //thrust = 4600,
    //turn = 1230,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Glissom+",
    tech = 3,
    size = 7,
    //thrust = 4830,
    //turn = 1291,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Hermit Power",
    tech = 3,
    size = 16,
    //thrust = 7000,
    //turn = 1420,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Icy //thrust",
    tech = 3,
    size = 17,
    //thrust = 7300,
    //turn = 740,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Micro Glissom",
    tech = 3,
    size = 4,
    //thrust = 4140,
    //turn = 1107,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Mythos Power",
    tech = 3,
    size = 28,
    //thrust = 8200,
    //turn = 1570,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Nuclear //thruster",
    tech = 3,
    size = 217,
    //thrust = 30900,
    //turn = 3620,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Oversized Glissom",
    tech = 3,
    size = 16,
    //thrust = 5290,
    //turn = 1414,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Paired Drive",
    tech = 3,
    size = 109,
    //thrust = 15400,
    //turn = 7240,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Starburst Engine",
    tech = 3,
    size = 24,
    //thrust = 7100,
    //turn = 990,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Vazaha Blastoff",
    tech = 3,
    size = 7,
    //thrust = 12000,
    //turn = 580,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Aqua Advance",
    tech = 4,
    size = 38,
    //thrust = 8000,
    //turn = 1010,
    multipliers = new() {
        shield = 0.05f,
        energy = 0.05f,
    }
},

new Engine() {
    name = "Arrow Zest",
    tech = 4,
    size = 19,
    //thrust = 8200,
    //turn = 830,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Arrow Zest+",
    tech = 4,
    size = 17,
    //thrust = 8610,
    //turn = 871,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gigantic Arrow Zest",
    tech = 4,
    size = 76,
    //thrust = 10250,
    //turn = 1037,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Lunar Propeller",
    tech = 4,
    size = 21,
    //thrust = 9400,
    //turn = 850,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Micro Arrow Zest",
    tech = 4,
    size = 10,
    //thrust = 7380,
    //turn = 747,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Oversized Arrow Zest",
    tech = 4,
    size = 38,
    //thrust = 9430,
    //turn = 954,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Stealth Mobilizer",
    tech = 4,
    size = 7,
    //thrust = 3100,
    //turn = 530,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Stealth Mobilizer+",
    tech = 4,
    size = 6,
    //thrust = 3255,
    //turn = 556,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Straight //thrust",
    tech = 4,
    size = 12,
    //thrust = 20100,
    //turn = 480,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Vazaha Slipstream",
    tech = 4,
    size = 5,
    //thrust = 8300,
    //turn = 880,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Blue Engine",
    tech = 5,
    size = 13,
    //thrust = 5800,
    //turn = 2250,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Puller",
    tech = 5,
    size = 39,
    //thrust = 4400,
    //turn = 850,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Shover",
    tech = 5,
    size = 21,
    //thrust = 9200,
    //turn = 2220,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Combat Engine I",
    tech = 5,
    size = 21,
    //thrust = 6200,
    //turn = 2440,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Combat Engine I+",
    tech = 5,
    size = 19,
    //thrust = 6510,
    //turn = 2562,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Blue Engine",
    tech = 5,
    size = 57,
    //thrust = 6300,
    //turn = 2460,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gigantic Combat Engine I",
    tech = 5,
    size = 84,
    //thrust = 7750,
    //turn = 3050,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Glacial //thrust",
    tech = 5,
    size = 88,
    //thrust = 9900,
    //turn = 1250,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Micro Combat Engine I",
    tech = 5,
    size = 11,
    //thrust = 5580,
    //turn = 2196,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Oversized Combat Engine I",
    tech = 5,
    size = 42,
    //thrust = 7130,
    //turn = 2806,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "String Displacer",
    tech = 5,
    size = 18,
    //thrust = 8000,
    //turn = 1640,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "String Displacer+",
    tech = 5,
    size = 16,
    //thrust = 8400,
    //turn = 1722,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Trader's Propulsion",
    tech = 5,
    size = 58,
    //thrust = 13000,
    //turn = 4960,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Impulsor",
    tech = 6,
    size = 41,
    //thrust = 9100,
    //turn = 1990,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Combat Engine II",
    tech = 6,
    size = 23,
    //thrust = 6900,
    //turn = 2660,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Combat Engine II+",
    tech = 6,
    size = 21,
    //thrust = 7245,
    //turn = 2793,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Voltage //thruster",
    tech = 6,
    size = 48,
    //thrust = 8300,
    //turn = 1630,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gigantic Combat Engine II",
    tech = 6,
    size = 92,
    //thrust = 8625,
    //turn = 3325,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Micro Combat Engine II",
    tech = 6,
    size = 12,
    //thrust = 6210,
    //turn = 2394,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Oversized Combat Engine II",
    tech = 6,
    size = 46,
    //thrust = 7934,
    //turn = 3058,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Swabbies Oar",
    tech = 6,
    size = 58,
    //thrust = 8900,
    //turn = 2320,
    multipliers = new() {
        energyRegen = 0.05f,
    }
},

new Engine() {
    name = "Voltage //thruster",
    tech = 6,
    size = 4,
    //thrust = 6900,
    //turn = 1340,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Impetuor",
    tech = 7,
    size = 46,
    //thrust = 10400,
    //turn = 2580,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gigantic Particle Churn",
    tech = 7,
    size = 112,
    //thrust = 10500,
    //turn = 2212,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Micro Particle Churn",
    tech = 7,
    size = 14,
    //thrust = 7560,
    //turn = 1593,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Mzungu Mobilizer",
    tech = 7,
    size = 48,
    //thrust = 8100,
    //turn = 1500,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Oversized Particle Churn",
    tech = 7,
    size = 56,
    //thrust = 9660,
    //turn = 2035,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Particle Churn",
    tech = 7,
    size = 28,
    //thrust = 8400,
    //turn = 1770,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Particle Churn+",
    tech = 7,
    size = 25,
    //thrust = 8820,
    //turn = 1858,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Plasma Pusher",
    tech = 7,
    size = 325,
    //thrust = 46300,
    //turn = 5430,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Subspace Manuvering //thrusters",
    tech = 7,
    size = 15,
    //thrust = 11100,
    //turn = 1740,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Buccaneer's Topsail",
    tech = 8,
    size = 152,
    //thrust = 13700,
    //turn = 2740,
    multipliers = new() {
        energyRegen = 0.1f,
        energyUseMultiplier = -0.05f,
    }
},

new Engine() {
    name = "Fine Tuned Infernal //thruster",
    tech = 8,
    size = 195,
    //thrust = 16400,
    //turn = 1690,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gigantic Winsblatt",
    tech = 8,
    size = 132,
    //thrust = 12500,
    //turn = 2200,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Infernal //thruster",
    tech = 8,
    size = 149,
    //thrust = 14300,
    //turn = 1470,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Micro Winsblatt",
    tech = 8,
    size = 17,
    //thrust = 9000,
    //turn = 1584,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Mythic Power",
    tech = 8,
    size = 41,
    //thrust = 12300,
    //turn = 2360,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Oversized Winsblatt",
    tech = 8,
    size = 66,
    //thrust = 11499,
    //turn = 2023,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Strontium Starter Engine",
    tech = 8,
    size = 150,
    //thrust = 10200,
    //turn = 1600,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Engine() {
    name = "Twin Drive",
    tech = 8,
    size = 176,
    //thrust = 25100,
    //turn = 11770,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Winsblatt",
    tech = 8,
    size = 33,
    //thrust = 10000,
    //turn = 1760,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Winsblatt+",
    tech = 8,
    size = 30,
    //thrust = 10500,
    //turn = 1848,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bile Displacer",
    tech = 9,
    size = 34,
    //thrust = 10100,
    //turn = 1990,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Real Keeper",
    tech = 9,
    size = 34,
    //thrust = 15400,
    //turn = 2610,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Bile Displacer",
    tech = 9,
    size = 81,
    //thrust = 11600,
    //turn = 2290,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Blitzer",
    tech = 10,
    size = 143,
    //thrust = 14200,
    //turn = 2400,
    multipliers = new() {
        firingCooldownDivider = 0.2f,
    }
},

new Engine() {
    name = "Cloud Flow",
    tech = 10,
    size = 81,
    //thrust = 24400,
    //turn = 3810,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Cloud Flow+",
    tech = 10,
    size = 73,
    //thrust = 25620,
    //turn = 4000,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Condemned //thruster",
    tech = 10,
    size = 103,
    //thrust = 24200,
    //turn = 2500,
    multipliers = new() {
        shield = 0.2f,
    }
},

new Engine() {
    name = "Constable Mount",
    tech = 10,
    size = 47,
    //thrust = 14100,
    //turn = 2180,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Cute Drive",
    tech = 10,
    size = 12,
    //thrust = 10500,
    //turn = 2610,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Cute Drive",
    tech = 10,
    size = 71,
    //thrust = 11400,
    //turn = 2850,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gigantic Cloud Flow",
    tech = 10,
    size = 324,
    //thrust = 30500,
    //turn = 4762,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Micro Cloud Flow",
    tech = 10,
    size = 41,
    //thrust = 21960,
    //turn = 3429,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Nikqo Qa",
    tech = 10,
    size = 131,
    //thrust = 18700,
    //turn = 2340,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Oversized Cloud Flow",
    tech = 10,
    size = 162,
    //thrust = 28059,
    //turn = 4381,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Plasma //thruster",
    tech = 10,
    size = 406,
    //thrust = 57900,
    //turn = 6790,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Acolyte's //thruster",
    tech = 11,
    size = 20,
    //thrust = 14800,
    //turn = 2320,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Momentumer",
    tech = 11,
    size = 142,
    //thrust = 53900,
    //turn = 12060,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Nikqo Vazuk",
    tech = 11,
    size = 14,
    //thrust = 15400,
    //turn = 2510,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Vazaha Space Blue",
    tech = 11,
    size = 55,
    //thrust = 30900,
    //turn = 6840,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bear Force",
    tech = 12,
    size = 118,
    //thrust = 33600,
    //turn = 6300,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Doomed Engine",
    tech = 12,
    size = 228,
    //thrust = 31300,
    //turn = 2890,
    multipliers = new() {
        shield = 0.2f,
        energyRegen = 0.15f,
    }
},

new Engine() {
    name = "Elephant Charge",
    tech = 12,
    size = 66,
    //thrust = 18700,
    //turn = 3650,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Striped Emphasis+",
    tech = 12,
    size = 114,
    //thrust = 21200,
    //turn = 4280,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gigantic Striped Emphasis",
    tech = 12,
    size = 200,
    //thrust = 35250,
    //turn = 7037,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Leopard Prowl",
    tech = 12,
    size = 21,
    //thrust = 7100,
    //turn = 1740,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Micro Striped Emphasis",
    tech = 12,
    size = 25,
    //thrust = 25380,
    //turn = 5067,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Monkey Twirl",
    tech = 12,
    size = 33,
    //thrust = 9800,
    //turn = 2760,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Oversized Striped Emphasis",
    tech = 12,
    size = 100,
    //thrust = 32429,
    //turn = 6474,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Striped Emphasis",
    tech = 12,
    size = 50,
    //thrust = 28200,
    //turn = 5630,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Striped Emphasis+",
    tech = 12,
    size = 45,
    //thrust = 29610,
    //turn = 5911,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Tiger //thruster",
    tech = 12,
    size = 65,
    //thrust = 19600,
    //turn = 2150,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Archaic Knight Engine",
    tech = 13,
    size = 17,
    //thrust = 36700,
    //turn = 6900,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Stroller",
    tech = 13,
    size = 46,
    //thrust = 25900,
    //turn = 4030,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Doomed //thruster",
    tech = 13,
    size = 46,
    //thrust = 25900,
    //turn = 2840,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Doomed //thruster",
    tech = 13,
    size = 107,
    //thrust = 28200,
    //turn = 3090,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Quiet //thrust",
    tech = 13,
    size = 87,
    //thrust = 6600,
    //turn = 1220,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Quiet //thrust",
    tech = 13,
    size = 28,
    //thrust = 6200,
    //turn = 1140,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Booster",
    tech = 14,
    size = 68,
    //thrust = 25600,
    //turn = 3980,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Dime Motion",
    tech = 14,
    size = 27,
    //thrust = 10200,
    //turn = 6390,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Dime Motion+",
    tech = 14,
    size = 24,
    //thrust = 10710,
    //turn = 6709,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gigantic Dime Motion",
    tech = 14,
    size = 108,
    //thrust = 12750,
    //turn = 7987,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Micro Dime Motion",
    tech = 14,
    size = 14,
    //thrust = 9180,
    //turn = 5751,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Oversized Dime Motion",
    tech = 14,
    size = 54,
    //thrust = 11730,
    //turn = 7348,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Primal Bear Force",
    tech = 14,
    size = 145,
    //thrust = 36700,
    //turn = 7190,
    multipliers = new() {
        shield = 0.04f,
        energy = 0.04f,
    }
},

new Engine() {
    name = "Primal Elephant Charge",
    tech = 14,
    size = 94,
    //thrust = 20900,
    //turn = 4080,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Primal Leopard Prowl",
    tech = 14,
    size = 44,
    //thrust = 8000,
    //turn = 1940,
    multipliers = new() {
        shieldRegen = 0.04f,
    }
},

new Engine() {
    name = "Primal Monkey Twirl",
    tech = 14,
    size = 41,
    //thrust = 10900,
    //turn = 3090,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Primal Tiger //thruster",
    tech = 14,
    size = 85,
    //thrust = 21900,
    //turn = 2410,
    multipliers = new() {
        energyUseMultiplier = -0.02f,
    }
},

new Engine() {
    name = "Slimeberg Slimer",
    tech = 14,
    size = 95,
    //thrust = 36000,
    //turn = 5630,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Zombie Rat Tail",
    tech = 14,
    size = 27,
    //thrust = 20300,
    //turn = 4700,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Upshoter",
    tech = 15,
    size = 151,
    //thrust = 42800,
    //turn = 8830,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Chemical Reactant",
    tech = 15,
    size = 245,
    //thrust = 45400,
    //turn = 7110,
    multipliers = new() {
        shieldRegen = 0.1f,
        energyRegen = 0.1f,
    }
},

new Engine() {
    name = "Face Hugger Legs",
    tech = 15,
    size = 47,
    //thrust = 26800,
    //turn = 4770,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Purgatory //thrust",
    tech = 15,
    size = 134,
    //thrust = 9300,
    //turn = 1850,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Photon Radiation Emitter",
    tech = 15,
    size = 44,
    //thrust = 24900,
    //turn = 2920,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Prime Force Drive",
    tech = 15,
    size = 605,
    //thrust = 86300,
    //turn = 8100,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Purgatory //thrust",
    tech = 15,
    size = 57,
    //thrust = 8600,
    //turn = 1700,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Rear-Mounted Dihydrogenic Monoxide Stream",
    tech = 15,
    size = 426,
    //thrust = 60800,
    //turn = 5700,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Strontium Engine",
    tech = 15,
    size = 183,
    //thrust = 15700,
    //turn = 2470,
    multipliers = new() {
        transferencePower = 0.1f,
        transferenceEfficiency = 0.1f,
    }
},

new Engine() {
    name = "UrQa KoQuii Vazuk",
    tech = 15,
    size = 10,
    //thrust = 9000,
    //turn = 1640,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Wave Particle Emitter",
    tech = 15,
    size = 128,
    //thrust = 36300,
    //turn = 2840,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Archaic Knight Engine II",
    tech = 16,
    size = 19,
    //thrust = 42900,
    //turn = 8050,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Mzungu Flying Contrast",
    tech = 16,
    size = 61,
    //thrust = 34600,
    //turn = 4110,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Atomic //thrust",
    tech = 17,
    size = 40,
    //thrust = 22600,
    //turn = 3540,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Magnetoplasmadynamic //thruster",
    tech = 17,
    size = 57,
    //thrust = 32200,
    //turn = 4840,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Fission //thrust",
    tech = 17,
    size = 136,
    //thrust = 35900,
    //turn = 3280,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Moral Emphasis",
    tech = 17,
    size = 130,
    //thrust = 13100,
    //turn = 2300,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fission //thrust",
    tech = 17,
    size = 58,
    //thrust = 33100,
    //turn = 3020,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Flower Power",
    tech = 17,
    size = 59,
    //thrust = 22200,
    //turn = 2900,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fusion //thrust",
    tech = 17,
    size = 42,
    //thrust = 23700,
    //turn = 14850,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Moral Emphasis",
    tech = 17,
    size = 53,
    //thrust = 12000,
    //turn = 2120,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Nuclear //thrust",
    tech = 17,
    size = 605,
    //thrust = 86400,
    //turn = 13500,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Universal Expansion Engine",
    tech = 17,
    size = 727,
    //thrust = 52800,
    //turn = 8250,
    multipliers = new() {
        energyUseMultiplier = 0.2f,
        damage = 0.2f,
    }
},

new Engine() {
    name = "Vampyre Engine",
    tech = 17,
    size = 76,
    //thrust = 12100,
    //turn = 1900,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Archaic Knight Engine III",
    tech = 18,
    size = 21,
    //thrust = 47000,
    //turn = 8820,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Blackness",
    tech = 18,
    size = 56,
    //thrust = 19100,
    //turn = 3200,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Magnetoplasmadynamic Propulsion",
    tech = 18,
    size = 60,
    //thrust = 33700,
    //turn = 5060,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Damned //thruster",
    tech = 18,
    size = 114,
    //thrust = 32300,
    //turn = 4270,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Infinite Improbability Drive",
    tech = 18,
    size = 369,
    //thrust = 42200,
    //turn = 4250,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fishy Engine",
    tech = 18,
    size = 66,
    //thrust = 22300,
    //turn = 6740,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Foresail",
    tech = 18,
    size = 98,
    //thrust = 34200,
    //turn = 2670,
    multipliers = new() {
        range = 0.02f,
    }
},

new Engine() {
    name = "Herbal Power",
    tech = 18,
    size = 95,
    //thrust = 26900,
    //turn = 3670,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Infinite Improbability Drive",
    tech = 18,
    size = 274,
    //thrust = 39000,
    //turn = 3930,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Mizzensail",
    tech = 18,
    size = 132,
    //thrust = 17700,
    //turn = 5540,
    multipliers = new() {
        range = 0.02f,
    }
},

new Engine() {
    name = "Oversized Fission //thrust",
    tech = 18,
    size = 96,
    //thrust = 36400,
    //turn = 3320,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Oversized Moral Emphasis",
    tech = 18,
    size = 74,
    //thrust = 16700,
    //turn = 3060,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Terror",
    tech = 18,
    size = 38,
    //thrust = 17200,
    //turn = 2300,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Abadi Darkness",
    tech = 19,
    size = 73,
    //thrust = 12600,
    //turn = 2360,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Bule Magnetoplasmadynamic Force",
    tech = 19,
    size = 153,
    //thrust = 48800,
    //turn = 9750,
    multipliers = new() {
        energyUseMultiplier = -0.1f,
    }
},

new Engine() {
    name = "Fine Tuned Grape Influence",
    tech = 19,
    size = 95,
    //thrust = 25100,
    //turn = 4110,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Venusian Motor",
    tech = 19,
    size = 120,
    //thrust = 21200,
    //turn = 4230,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Flaming Snowplow",
    tech = 19,
    size = 57,
    //thrust = 32500,
    //turn = 4320,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fore Topsail",
    tech = 19,
    size = 132,
    //thrust = 44300,
    //turn = 2770,
    multipliers = new() {
        range = 0.04f,
    }
},

new Engine() {
    name = "Gigantic Fission //thrust",
    tech = 19,
    size = 239,
    //thrust = 68100,
    //turn = 5120,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gigantic Moral Emphasis",
    tech = 19,
    size = 179,
    //thrust = 20300,
    //turn = 4450,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Grape Influence",
    tech = 19,
    size = 21,
    //thrust = 23100,
    //turn = 3780,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gyroscopic //thrusters",
    tech = 19,
    size = 353,
    //thrust = 28800,
    //turn = 18000,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Main Topsail",
    tech = 19,
    size = 115,
    //thrust = 28500,
    //turn = 4460,
    multipliers = new() {
        range = 0.04f,
    }
},

new Engine() {
    name = "Particle Stream",
    tech = 19,
    size = 578,
    //thrust = 77100,
    //turn = 6030,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Plant Power",
    tech = 19,
    size = 251,
    //thrust = 35700,
    //turn = 3960,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Quantum Field Theory",
    tech = 19,
    size = 396,
    //thrust = 56500,
    //turn = 8840,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Vacuum //thruster",
    tech = 19,
    size = 353,
    //thrust = 28800,
    //turn = 4500,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Venusian Motor",
    tech = 19,
    size = 42,
    //thrust = 18900,
    //turn = 3760,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Blue Photon Capital Engine",
    tech = 20,
    size = 303,
    //thrust = 69100,
    //turn = 16210,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Brackish Poseidon Engine",
    tech = 20,
    size = 38,
    //thrust = 12700,
    //turn = 3980,
    multipliers = new() {
        energy = 0.15f,
    }
},

new Engine() {
    name = "Bunny Legs",
    tech = 20,
    size = 44,
    //thrust = 20000,
    //turn = 3130,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Capital Engine",
    tech = 20,
    size = 36,
    //thrust = 81100,
    //turn = 17110,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Cold Fusion //thrust",
    tech = 20,
    size = 368,
    //thrust = 30000,
    //turn = 18750,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Damaged Hermes Engine",
    tech = 20,
    size = 31,
    //thrust = 10500,
    //turn = 1650,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Dark //thruster",
    tech = 20,
    size = 84,
    //thrust = 32900,
    //turn = 9770,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Mercurian Ramjet",
    tech = 20,
    size = 149,
    //thrust = 34600,
    //turn = 5140,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Qua Vazuk",
    tech = 20,
    size = 123,
    //thrust = 15700,
    //turn = 2620,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fine Tuned Titan Engine+",
    tech = 20,
    size = 165,
    //thrust = 29100,
    //turn = 6760,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Fore Skysail",
    tech = 20,
    size = 201,
    //thrust = 64800,
    //turn = 3040,
    multipliers = new() {
        range = 0.08f,
    }
},

new Engine() {
    name = "Giant Space Alien Legs",
    tech = 20,
    size = 180,
    //thrust = 38100,
    //turn = 4470,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Knackered Ares War Horses",
    tech = 20,
    size = 49,
    //thrust = 17300,
    //turn = 2710,
    multipliers = new() {
        damage = 0.03f,
    }
},

new Engine() {
    name = "Lion //thruster",
    tech = 20,
    size = 109,
    //thrust = 41100,
    //turn = 8900,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Lorentz Force Accelerator",
    tech = 20,
    size = 127,
    //thrust = 36100,
    //turn = 5640,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Main Skysail",
    tech = 20,
    size = 157,
    //thrust = 36100,
    //turn = 5640,
    multipliers = new() {
        range = 0.08f,
    }
},

new Engine() {
    name = "Mercurian Ramjet",
    tech = 20,
    size = 57,
    //thrust = 32000,
    //turn = 4760,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Mizzen Skysail",
    tech = 20,
    size = 179,
    //thrust = 21200,
    //turn = 9960,
    multipliers = new() {
        range = 0.08f,
    }
},

new Engine() {
    name = "Nyan Power",
    tech = 20,
    size = 222,
    //thrust = 126300,
    //turn = 27260,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Panther Prowl",
    tech = 20,
    size = 20,
    //thrust = 13000,
    //turn = 3160,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Paxian //thruster",
    tech = 20,
    size = 111,
    //thrust = 81100,
    //turn = 17110,
    multipliers = new() {
        energyRegen = 0.1f,
    }
},

new Engine() {
    name = "Primal Lion //thruster",
    tech = 20,
    size = 140,
    //thrust = 47100,
    //turn = 9180,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Primal Panther Prowl",
    tech = 20,
    size = 34,
    //thrust = 14100,
    //turn = 3440,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Primal Rhino Charge",
    tech = 20,
    size = 420,
    //thrust = 83400,
    //turn = 18000,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Primal Zebra Muscles",
    tech = 20,
    size = 197,
    //thrust = 26400,
    //turn = 7740,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Pulsed Plasma //thruster",
    tech = 20,
    size = 46,
    //thrust = 25700,
    //turn = 4020,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Qua Vazuk",
    tech = 20,
    size = 32,
    //thrust = 14500,
    //turn = 2410,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Quantum Vacuum Hydro //thruster",
    tech = 20,
    size = 477,
    //thrust = 68000,
    //turn = 7970,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Rhino Charge",
    tech = 20,
    size = 257,
    //thrust = 73300,
    //turn = 17340,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Shorted Zeus Engine",
    tech = 20,
    size = 148,
    //thrust = 31400,
    //turn = 7370,
    multipliers = new() {
        energyRegen = 0.05f,
    }
},

new Engine() {
    name = "The Emperor's Propulsor",
    tech = 20,
    size = 108,
    //thrust = 28200,
    //turn = 7070,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "//thrust in Shadows",
    tech = 20,
    size = 74,
    //thrust = 33400,
    //turn = 8250,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Titan Engine",
    tech = 20,
    size = 59,
    //thrust = 22300,
    //turn = 5180,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Titan Engine+",
    tech = 20,
    size = 53,
    //thrust = 23415,
    //turn = 5439,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Unholy Lion //thruster",
    tech = 20,
    size = 154,
    //thrust = 44200,
    //turn = 9780,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "UrQa Qi Vazuk",
    tech = 20,
    size = 40,
    //thrust = 9000,
    //turn = 2820,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Zaphragi Capital Engine",
    tech = 20,
    size = 651,
    //thrust = 92900,
    //turn = 19600,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Zebra Muscles",
    tech = 20,
    size = 62,
    //thrust = 23400,
    //turn = 7390,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Amped Jupiter Olympios //thruster",
    tech = 21,
    size = 777,
    //thrust = 100100,
    //turn = 22700,
    multipliers = new() {
        energyRegen = 0.1f,
    }
},

new Engine() {
    name = "Amped Jupiter //thruster",
    tech = 21,
    size = 382,
    //thrust = 98200,
    //turn = 22260,
    multipliers = new() {
        energyRegen = 0.05f,
    }
},

new Engine() {
    name = "Amped Zeus Engine",
    tech = 21,
    size = 329,
    //thrust = 83100,
    //turn = 18840,
    multipliers = new() {
        energyRegen = 0.05f,
    }
},

new Engine() {
    name = "Amped Zeus Olympios Engine",
    tech = 21,
    size = 669,
    //thrust = 84700,
    //turn = 19210,
    multipliers = new() {
        energyRegen = 0.1f,
    }
},

new Engine() {
    name = "Ares Black Stallions",
    tech = 21,
    size = 148,
    //thrust = 26100,
    //turn = 4490,
    multipliers = new() {
        damage = 0.06f,
    }
},

new Engine() {
    name = "Ares War Horses",
    tech = 21,
    size = 58,
    //thrust = 25000,
    //turn = 3920,
    multipliers = new() {
        damage = 0.03f,
    }
},

new Engine() {
    name = "Ares War Ponies",
    tech = 21,
    size = 44,
    //thrust = 19100,
    //turn = 3290,
    multipliers = new() {
        damage = 0.03f,
    }
},

new Engine() {
    name = "Astro-Grinch's Humbug",
    tech = 21,
    size = 95,
    //thrust = 36000,
    //turn = 5080,
    multipliers = new() {
        range = 0.1f,
        hostility = 0.1f,
    }
},

new Engine() {
    name = "Boson Blower",
    tech = 21,
    size = 413,
    //thrust = 103600,
    //turn = 12960,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Charging Ares War Horses",
    tech = 21,
    size = 90,
    //thrust = 27000,
    //turn = 4230,
    multipliers = new() {
        damage = 0.06f,
    }
},

new Engine() {
    name = "Charging Mars War Marcher",
    tech = 21,
    size = 95,
    //thrust = 31900,
    //turn = 5000,
    multipliers = new() {
        damage = 0.06f,
    }
},

new Engine() {
    name = "Dark Doom Engine",
    tech = 21,
    size = 127,
    //thrust = 35100,
    //turn = 10970,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Distilled Neptune Engine",
    tech = 21,
    size = 32,
    //thrust = 15400,
    //turn = 6020,
    multipliers = new() {
        energy = 0.15f,
    }
},

new Engine() {
    name = "Distilled Poseidon Engine",
    tech = 21,
    size = 30,
    //thrust = 13000,
    //turn = 5090,
    multipliers = new() {
        energy = 0.15f,
    }
},

new Engine() {
    name = "Gigantic Wasp Wings",
    tech = 21,
    size = 156,
    //thrust = 88600,
    //turn = 18690,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Gluon //thruster",
    tech = 21,
    size = 299,
    //thrust = 85200,
    //turn = 18380,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Heavy Ares War Horses",
    tech = 21,
    size = 94,
    //thrust = 28800,
    //turn = 4280,
    multipliers = new() {
        damage = 0.03f,
    }
},

new Engine() {
    name = "Heavy Charging Ares War Horses",
    tech = 21,
    size = 195,
    //thrust = 30800,
    //turn = 4570,
    multipliers = new() {
        damage = 0.06f,
    }
},

new Engine() {
    name = "Heavy Charging Mars War Marcher",
    tech = 21,
    size = 220,
    //thrust = 36400,
    //turn = 5400,
    multipliers = new() {
        damage = 0.06f,
    }
},

new Engine() {
    name = "Heavy Mars War Marcher",
    tech = 21,
    size = 105,
    //thrust = 34000,
    //turn = 5050,
    multipliers = new() {
        damage = 0.03f,
    }
},

new Engine() {
    name = "Hermes Engine",
    tech = 21,
    size = 56,
    //thrust = 15200,
    //turn = 2380,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Hermes Sandals",
    tech = 21,
    size = 79,
    //thrust = 18700,
    //turn = 3520,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Higgs' Boson Emitter",
    tech = 21,
    size = 392,
    //thrust = 111900,
    //turn = 13990,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Hydra Tail",
    tech = 21,
    size = 133,
    //thrust = 14700,
    //turn = 4600,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Industrial Coalfurnace",
    tech = 21,
    size = 141,
    //thrust = 63300,
    //turn = 29680,
    multipliers = new() {
        energyRegen = 2.1f,
    }
},

new Engine() {
    name = "Jupiter Olympios //thruster",
    tech = 21,
    size = 278,
    //thrust = 57900,
    //turn = 13580,
    multipliers = new() {
        energyRegen = 0.1f,
    }
},

new Engine() {
    name = "Kidd's //thrusters",
    tech = 21,
    size = 132,
    //thrust = 30400,
    //turn = 6190,
    multipliers = new() {
        energyUseMultiplier = -0.04f,
    }
},

new Engine() {
    name = "Lepton Lurcher",
    tech = 21,
    size = 94,
    //thrust = 36300,
    //turn = 4540,
    multipliers = new() {
        shield = 0.1f,
    }
},

new Engine() {
    name = "Mars Battle Mover",
    tech = 21,
    size = 47,
    //thrust = 22500,
    //turn = 3880,
    multipliers = new() {
        damage = 0.03f,
    }
},

new Engine() {
    name = "Mars Black //thruster",
    tech = 21,
    size = 156,
    //thrust = 30800,
    //turn = 5300,
    multipliers = new() {
        damage = 0.06f,
    }
},

new Engine() {
    name = "Mercury Boosters",
    tech = 21,
    size = 86,
    //thrust = 22100,
    //turn = 4160,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Muon The Moon",
    tech = 21,
    size = 112,
    //thrust = 42600,
    //turn = 5000,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Neptune Hippios Engine",
    tech = 21,
    size = 76,
    //thrust = 26000,
    //turn = 8150,
    multipliers = new() {
        energy = 0.3f,
    }
},

new Engine() {
    name = "Neutron Pusher",
    tech = 21,
    size = 156,
    //thrust = 59100,
    //turn = 9240,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Poseidon Engine",
    tech = 21,
    size = 48,
    //thrust = 18300,
    //turn = 5750,
    multipliers = new() {
        energy = 0.15f,
    }
},

new Engine() {
    name = "Poseidon Hippios Engine",
    tech = 21,
    size = 69,
    //thrust = 22000,
    //turn = 6890,
    multipliers = new() {
        energy = 0.3f,
    }
},

new Engine() {
    name = "Proton Pusher",
    tech = 21,
    size = 112,
    //thrust = 58100,
    //turn = 7270,
    multipliers = new() {
        hostility = 0.1f,
    }
},

new Engine() {
    name = "Quark Controller",
    tech = 21,
    size = 91,
    //thrust = 34600,
    //turn = 4330,
    multipliers = new() {
        energyRegen = 0.1f,
    }
},

new Engine() {
    name = "Red Photon Capital Engine",
    tech = 21,
    size = 156,
    //thrust = 88600,
    //turn = 18690,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Scopic Hermes Engine",
    tech = 21,
    size = 72,
    //thrust = 16800,
    //turn = 2630,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Scopic Hermes Sandals",
    tech = 21,
    size = 127,
    //thrust = 20200,
    //turn = 3790,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Scopic Mercury Boosters",
    tech = 21,
    size = 143,
    //thrust = 23900,
    //turn = 4480,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Scopic Mercury Engine",
    tech = 21,
    size = 81,
    //thrust = 19900,
    //turn = 3110,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Singular Jupiter //thruster",
    tech = 21,
    size = 91,
    //thrust = 24400,
    //turn = 6100,
    multipliers = new() {
        energyRegen = 0.05f,
    }
},

new Engine() {
    name = "Singular Zeus Engine",
    tech = 21,
    size = 87,
    //thrust = 22100,
    //turn = 5550,
    multipliers = new() {
        energyRegen = 0.05f,
    }
},

new Engine() {
    name = "Solarian Flare",
    tech = 21,
    size = 59,
    //thrust = 33300,
    //turn = 4950,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Surging Neptune Engine",
    tech = 21,
    size = 99,
    //thrust = 31600,
    //turn = 9400,
    multipliers = new() {
        energy = 0.15f,
    }
},

new Engine() {
    name = "Surging Neptune Hippios Engine",
    tech = 21,
    size = 398,
    //thrust = 52500,
    //turn = 15590,
    multipliers = new() {
        energy = 0.3f,
    }
},

new Engine() {
    name = "Surging Poseidon Engine",
    tech = 21,
    size = 86,
    //thrust = 26800,
    //turn = 7960,
    multipliers = new() {
        energy = 0.15f,
    }
},

new Engine() {
    name = "Tapered Hermes Engine",
    tech = 21,
    size = 47,
    //thrust = 16200,
    //turn = 2540,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Tapered Mercury Engine",
    tech = 21,
    size = 51,
    //thrust = 19100,
    //turn = 3000,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Twisted Dual //thruster",
    tech = 21,
    size = 460,
    //thrust = 93000,
    //turn = 20360,
    multipliers = new() {
        shield = 0.02f,
    }
},

new Engine() {
    name = "Twisted //thruster",
    tech = 21,
    size = 241,
    //thrust = 30500,
    //turn = 7630,
    multipliers = new() {
        range = 0.1f,
        resistances = 0.1f,
    }
},

new Engine() {
    name = "Zeus Engine",
    tech = 21,
    size = 197,
    //thrust = 45400,
    //turn = 10650,
    multipliers = new() {
        energyRegen = 0.05f,
    }
},

new Engine() {
    name = "Zeus Olympios Engine",
    tech = 21,
    size = 247,
    //thrust = 49000,
    //turn = 11500,
    multipliers = new() {
        energyRegen = 0.1f,
    }
},

new Engine() {
    name = "Antu Zrgga",
    tech = 22,
    size = 350,
    //thrust = 121700,
    //turn = 11510,
    multipliers = new() {
        shieldRegen = 0.03f,
        energyRegen = 0.02f,
    }
},

new Engine() {
    name = "Antu Zrggasamvita",
    tech = 22,
    size = 438,
    //thrust = 131500,
    //turn = 12430,
    multipliers = new() {
        shieldRegen = 0.05f,
        energyRegen = 0.05f,
        resistances = 0.02f,
    }
},

new Engine() {
    name = "Ayudhin Puccha",
    tech = 22,
    size = 160,
    //thrust = 49200,
    //turn = 10240,
    multipliers = new() {
        shieldRegen = 0.03f,
        energyRegen = 0.02f,
    }
},

new Engine() {
    name = "Ayudhin Pucchakrura",
    tech = 22,
    size = 233,
    //thrust = 53200,
    //turn = 11060,
    multipliers = new() {
        shieldRegen = 0.05f,
        energyRegen = 0.05f,
        damage = 0.03f,
    }
},

new Engine() {
    name = "BFE",
    tech = 22,
    size = 711,
    //thrust = 136100,
    //turn = 10640,
    multipliers = new() {
        energyRegen = 2.5f,
    }
},

new Engine() {
    name = "Broken Kalthi Advance",
    tech = 22,
    size = 76,
    //thrust = 28500,
    //turn = 3570,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Cara Sur'ara",
    tech = 22,
    size = 111,
    //thrust = 28600,
    //turn = 6720,
    multipliers = new() {
        shieldRegen = 0.05f,
        energyRegen = 0.05f,
    }
},

new Engine() {
    name = "Cara Sura",
    tech = 22,
    size = 54,
    //thrust = 26500,
    //turn = 6230,
    multipliers = new() {
        shieldRegen = 0.03f,
        energyRegen = 0.02f,
    }
},

new Engine() {
    name = "Dhatri Yantra",
    tech = 22,
    size = 182,
    //thrust = 86400,
    //turn = 14650,
    multipliers = new() {
        shieldRegen = 0.03f,
        energyRegen = 0.02f,
    }
},

new Engine() {
    name = "Dhatri Yantradeva",
    tech = 22,
    size = 259,
    //thrust = 93300,
    //turn = 15820,
    multipliers = new() {
        shieldRegen = 0.05f,
        energyRegen = 0.05f,
        range = 0.05f,
    }
},

new Engine() {
    name = "Gargantuan Fission //thrust",
    tech = 22,
    size = 584,
    //thrust = 83300,
    //turn = 6510,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Invigorated Propulsor",
    tech = 22,
    size = 124,
    //thrust = 23100,
    //turn = 3620,
    multipliers = new() {
        energyRegen = 0.25f,
    }
},

new Engine() {
    name = "Janella Propella",
    tech = 22,
    size = 37,
    //thrust = 11800,
    //turn = 1390,
    multipliers = new() {
        energyRegen = 0.25f,
    }
},

new Engine() {
    name = "Janella Propella+",
    tech = 22,
    size = 33,
    //thrust = 12390,
    //turn = 1459,
    multipliers = new() {
        energyRegen = 0.25f,
    }
},

new Engine() {
    name = "Kalthi Advance",
    tech = 22,
    size = 171,
    //thrust = 42800,
    //turn = 5360,
    multipliers = new() {
        energyRegen = 0.05f,
        hostility = 0.2f,
    }
},

new Engine() {
    name = "Lunarian //thruster",
    tech = 22,
    size = 133,
    //thrust = 60300,
    //turn = 7550,
    multipliers = new() {
        energyUseMultiplier = -0.02f,
        resistances = 0.01f,
    }
},

new Engine() {
    name = "Miniaturized Nuclear //thruster",
    tech = 22,
    size = 82,
    //thrust = 46200,
    //turn = 5430,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Mythos Pusher",
    tech = 22,
    size = 145,
    //thrust = 82800,
    //turn = 5500,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Phased Delver",
    tech = 22,
    size = 114,
    //thrust = 19800,
    //turn = 3090,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Engine() {
    name = "SPIRE Drive",
    tech = 22,
    size = 268,
    //thrust = 31200,
    //turn = 4880,
    multipliers = new() {
        energyUseMultiplier = -0.07f,
        hostility = 0.2f,
    }
},

new Engine() {
    name = "Selenite //thruster",
    tech = 22,
    size = 176,
    //thrust = 65200,
    //turn = 8150,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        resistances = 0.02f,
    }
},

new Engine() {
    name = "Triple Destroyer Ion Engine Frame",
    tech = 22,
    size = 903,
    //thrust = 134600,
    //turn = 15780,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Twisted Quadruple //thruster",
    tech = 22,
    size = 361,
    //thrust = 90300,
    //turn = 19770,
    multipliers = new() {
        shield = 0.05f,
    }
},

new Engine() {
    name = "Wave Splitter",
    tech = 22,
    size = 340,
    //thrust = 39700,
    //turn = 6210,
    multipliers = new() {
        damage = 0.05f,
        resistances = 0.05f,
    }
},

new Engine() {
    name = "Zero Point Energized",
    tech = 22,
    size = 232,
    //thrust = 61300,
    //turn = 9590,
    multipliers = new() {
        energy = 0.4f,
        energyRegen = 0.2f,
        energyUseMultiplier = 0.2f,
    }
},

new Engine() {
    name = "BWV-3000 Engine",
    tech = 23,
    size = 766,
    //thrust = 253600,
    //turn = 5950,
    multipliers = new() {
        damage = 0.05f,
        transferencePower = 0.15f,
    }
},

new Engine() {
    name = "CXY-4000 Engine",
    tech = 23,
    size = 329,
    //thrust = 112000,
    //turn = 4380,
    multipliers = new() {
        shieldRegen = 0.07f,
        energyRegen = 0.07f,
        energyUseMultiplier = -0.07f,
    }
},

new Engine() {
    name = "Carrier Force",
    tech = 23,
    size = 326,
    //thrust = 143100,
    //turn = 9510,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Celestial Drive",
    tech = 23,
    size = 388,
    //thrust = 105100,
    //turn = 3280,
    multipliers = new() {
        damage = 0.08f,
        firingCooldownDivider = 0.08f,
    }
},

new Engine() {
    name = "Celestial //thruster",
    tech = 23,
    size = 266,
    //thrust = 88900,
    //turn = 2780,
    multipliers = new() {
        firingCooldownDivider = 0.08f,
    }
},

new Engine() {
    name = "Empyreal Churn",
    tech = 23,
    size = 287,
    //thrust = 82900,
    //turn = 2980,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
    }
},

new Engine() {
    name = "Empyreal Displacer",
    tech = 23,
    size = 417,
    //thrust = 168000,
    //turn = 9450,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Engine() {
    name = "Empyreal Glider",
    tech = 23,
    size = 191,
    //thrust = 57000,
    //turn = 2940,
    multipliers = new() {
        energyUseMultiplier = -0.03f,
    }
},

new Engine() {
    name = "Fallen Propulsor",
    tech = 23,
    size = 348,
    //thrust = 50700,
    //turn = 9520,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Engine() {
    name = "Glorious Resolve",
    tech = 23,
    size = 190,
    //thrust = 83800,
    //turn = 5570,
    multipliers = new() {
        energyUseMultiplier = -0.07f,
        damage = 0.1f,
    }
},

new Engine() {
    name = "HBT-900 Engine",
    tech = 23,
    size = 303,
    //thrust = 69400,
    //turn = 21710,
    multipliers = new() {
        firingCooldownDivider = 0.15f,
    }
},

new Engine() {
    name = "Imperiled Invigorated Propulsor",
    tech = 23,
    size = 129,
    //thrust = 32400,
    //turn = 5070,
    multipliers = new() {
        energyRegen = 0.25f,
    }
},

new Engine() {
    name = "Imperiled Phased Delver",
    tech = 23,
    size = 121,
    //thrust = 22100,
    //turn = 3470,
    multipliers = new() {
        shield = 0.15f,
    }
},

new Engine() {
    name = "Imperiled SPIRE Drive",
    tech = 23,
    size = 281,
    //thrust = 35000,
    //turn = 5470,
    multipliers = new() {
        energyUseMultiplier = -0.07f,
        hostility = 0.2f,
    }
},

new Engine() {
    name = "Imperiled Wave Splitter",
    tech = 23,
    size = 356,
    //thrust = 44400,
    //turn = 6950,
    multipliers = new() {
        damage = 0.05f,
        resistances = 0.05f,
    }
},

new Engine() {
    name = "Luminous Diametrical Harmonization Shunt",
    tech = 23,
    size = 584,
    //thrust = 115700,
    //turn = 18080,
    multipliers = new() {
        range = -0.1f,
        resistances = 0.15f,
        energyRegen = 3.0f,
    }
},

new Engine() {
    name = "Luminous Orthogonal Parallel Ionizer",
    tech = 23,
    size = 287,
    //thrust = 60200,
    //turn = 12510,
    multipliers = new() {
        energyUseMultiplier = -0.15f,
        resistances = 0.05f,
    }
},

new Engine() {
    name = "Matriarchal Drive",
    tech = 23,
    size = 349,
    //thrust = 398200,
    //turn = 12450,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Mercenary Drive",
    tech = 23,
    size = 233,
    //thrust = 85900,
    //turn = 5700,
    multipliers = new() {
        energyRegen = 0.08f,
    }
},

new Engine() {
    name = "RDX-7000 Engine",
    tech = 23,
    size = 397,
    //thrust = 70600,
    //turn = 22060,
    multipliers = new() {
        damage = -0.07f,
        resistances = 0.15f,
    }
},

new Engine() {
    name = "Redbeard's Impeller",
    tech = 23,
    size = 205,
    //thrust = 104000,
    //turn = 6340,
    multipliers = new() {
        energyRegen = -0.1f,
        energyUseMultiplier = -0.15f,
    }
},

new Engine() {
    name = "VZN-1000 Engine",
    tech = 23,
    size = 269,
    //thrust = 97400,
    //turn = 5030,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "Wondrous Propulsive Retroactive Dimunizer",
    tech = 23,
    size = 133,
    //thrust = 39500,
    //turn = 3090,
    multipliers = new() {
        damage = 0.2f,
        resistances = -0.1f,
    }
},

new Engine() {
    name = "XJQ-5000 Engine",
    tech = 23,
    size = 247,
    //thrust = 60900,
    //turn = 3140,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Engine() {
    name = "ZYR-200 Engine",
    tech = 23,
    size = 230,
    //thrust = 59900,
    //turn = 9360,
    multipliers = new() {
        energy = 0.2f,
    }
},
        };
        public static List<Capacitor> capacitors = new() {
            new Capacitor() {
    name = "Luxurious Liberty Shield Capacitor",
    tech = 1,
    size = 14,
    //shieldBonus = 8200,
    //energyBonus = 0,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Luxurious Liberty Shield Capacitor II",
    tech = 4,
    size = 26,
    //shieldBonus = 13000,
    //energyBonus = 0,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Infernus Plating",
    tech = 7,
    size = 45,
    //shieldBonus = 24400,
    //energyBonus = 0,
    multipliers = new() {
        shield = 0.03f,
    }
},

new Capacitor() {
    name = "Juj'uka Qo",
    tech = 8,
    size = 45,
    //shieldBonus = 26600,
    //energyBonus = 0,
    multipliers = new() {
        damage = 0.03f,
    }
},

new Capacitor() {
    name = "Luxurious Liberty Shield Capacitor III",
    tech = 8,
    size = 42,
    //shieldBonus = 24400,
    //energyBonus = 0,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Oscillating Planck Skein Attractor",
    tech = 11,
    size = 90,
    //shieldBonus = 39400,
    //energyBonus = 0,
    multipliers = new() {
        //speed = -0.01f,
        //intertialDampening = -0.15f,
    }
},

new Capacitor() {
    name = "Luxurious Liberty Shield Capacitor IV",
    tech = 12,
    size = 58,
    //shieldBonus = 43200,
    //energyBonus = 0,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Point Planck Skein Attractor",
    tech = 14,
    size = 110,
    //shieldBonus = 54400,
    //energyBonus = 0,
    multipliers = new() {
        //speed = -0.02f,
        //intertialDampening = -0.2f,
    }
},

new Capacitor() {
    name = "Luxurious Liberty Shield Capacitor V",
    tech = 16,
    size = 74,
    //shieldBonus = 70200,
    //energyBonus = 0,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Luxurious Oversized Liberty Shield Capacitor",
    tech = 17,
    size = 312,
    //shieldBonus = 158000,
    //energyBonus = 0,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Capacitor() {
    name = "Periodic Planck Skein Attractor",
    tech = 18,
    size = 130,
    //shieldBonus = 78000,
    //energyBonus = 0,
    multipliers = new() {
        //speed = -0.03f,
        //intertialDampening = -0.25f,
    }
},

new Capacitor() {
    name = "Luxurious Liberty Shield Capacitor VI",
    tech = 20,
    size = 90,
    //shieldBonus = 106600,
    //energyBonus = 0,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Strange Planck Skein Attractor",
    tech = 20,
    size = 150,
    //shieldBonus = 91400,
    //energyBonus = 0,
    multipliers = new() {
        //speed = -0.04f,
        //intertialDampening = -0.3f,
    }
},

new Capacitor() {
    name = "Gigantic Shield Capacitor",
    tech = 21,
    size = 500,
    //shieldBonus = 299800,
    //energyBonus = 0,
    multipliers = new() {
    }
},


new Capacitor() {
    name = "Twisted Planck Skein Attractor",
    tech = 21,
    size = 75,
    //shieldBonus = 67000,
    //energyBonus = 0,
    multipliers = new() {
        //speed = -0.05f,
        //intertialDampening = -0.35f,
    }
},

new Capacitor() {
    name = "Antu Kostha",
    tech = 22,
    size = 85,
    //shieldBonus = 135200,
    //energyBonus = 0,
    multipliers = new() {
        hostility = 0.05f,
    }
},

new Capacitor() {
    name = "ZYR-200 Capacitor",
    tech = 23,
    size = 443,
    //shieldBonus = 263000,
    //energyBonus = 0,
    multipliers = new() {
        energyRegen = 0.1f,
    }
},
new Capacitor() {
    name = "Luxurious Ono Energy Capacitor",
    tech = 2,
    size = 18,
    //shieldBonus = 0,
    //energyBonus = 1400,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Luxurious Ono Energy Capacitor II",
    tech = 6,
    size = 34,
    //shieldBonus = 0,
    //energyBonus = 2800,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Vulcanox Plating",
    tech = 7,
    size = 35,
    //shieldBonus = 0,
    //energyBonus = 3600,
    multipliers = new() {
        energy = 0.03f,
    }
},

new Capacitor() {
    name = "Luxurious Ono Energy Capacitor III",
    tech = 10,
    size = 50,
    //shieldBonus = 0,
    //energyBonus = 5400,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Oscillating Planck Gravity Transmuter",
    tech = 11,
    size = 90,
    //shieldBonus = 0,
    //energyBonus = 6400,
    multipliers = new() {
        //speed = -0.01f,
        //intertialDampening = -0.15f,
    }
},

new Capacitor() {
    name = "Monkey Capacitor",
    tech = 12,
    size = 15,
    //shieldBonus = 0,
    //energyBonus = 4400,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Capacitor() {
    name = "Luxurious Ono Energy Capacitor IV",
    tech = 14,
    size = 66,
    //shieldBonus = 0,
    //energyBonus = 9200,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Point Planck Gravity Transmuter",
    tech = 14,
    size = 110,
    //shieldBonus = 0,
    //energyBonus = 9000,
    multipliers = new() {
        //speed = -0.02f,
        //intertialDampening = -0.2f,
    }
},

new Capacitor() {
    name = "Luxurious Oversized Ono Energy Capacitor",
    tech = 15,
    size = 280,
    //shieldBonus = 0,
    //energyBonus = 20800,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Capacitor() {
    name = "Luxurious Ono Energy Capacitor V",
    tech = 18,
    size = 82,
    //shieldBonus = 0,
    //energyBonus = 14400,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Periodic Planck Gravity Transmuter",
    tech = 18,
    size = 130,
    //shieldBonus = 0,
    //energyBonus = 13000,
    multipliers = new() {
        //speed = -0.03f,
        //intertialDampening = -0.25f,
    }
},

new Capacitor() {
    name = "Strange Planck Gravity Transmuter",
    tech = 20,
    size = 150,
    //shieldBonus = 0,
    //energyBonus = 15200,
    multipliers = new() {
        //speed = -0.04f,
        //intertialDampening = -0.3f,
    }
},

new Capacitor() {
    name = "Dark Kobaldstein's Circuit",
    tech = 21,
    size = 150,
    //shieldBonus = 0,
    //energyBonus = 28600,
    multipliers = new() {
        energy = 0.2f,
    }
},

new Capacitor() {
    name = "Twisted Planck Gravity Transmuter",
    tech = 21,
    size = 75,
    //shieldBonus = 0,
    //energyBonus = 11000,
    multipliers = new() {
        //speed = -0.05f,
        //intertialDampening = -0.35f,
    }
},

new Capacitor() {
    name = "Watt Capacitor",
    tech = 21,
    size = 25,
    //shieldBonus = 0,
    //energyBonus = 18800,
    multipliers = new() {
        energy = 0.1f,
    }
},

new Capacitor() {
    name = "Zebucapacitor",
    tech = 21,
    size = 200,
    //shieldBonus = 0,
    //energyBonus = 29400,
    multipliers = new() {
        energy = 0.1f,
    }
},

new Capacitor() {
    name = "Aku Qui'Oj",
    tech = 22,
    size = 105,
    //shieldBonus = 0,
    //energyBonus = 25800,
    multipliers = new() {
        energyRegen = 0.05f,
        energyUseMultiplier = -0.05f,
    }
},

new Capacitor() {
    name = "Janayitri Kostha",
    tech = 22,
    size = 85,
    //shieldBonus = 0,
    //energyBonus = 21800,
    multipliers = new() {
        firingCooldownDivider = 0.05f,
    }
},

new Capacitor() {
    name = "Empyreal Reserve Capacitor",
    tech = 23,
    size = 470,
    //shieldBonus = 0,
    //energyBonus = 50000,
    multipliers = new() {
        damage = 0.1f,
    }
},

new Capacitor() {
    name = "XJQ-5000 Capacitor",
    tech = 23,
    size = 353,
    //shieldBonus = 0,
    //energyBonus = 39200,
    multipliers = new() {
        shieldRegen = 0.15f,
    }
},
new Capacitor() {
    name = "Magmarar Plating",
    tech = 4,
    size = 25,
    //shieldBonus = 8600,
    //energyBonus = 1250,
    multipliers = new() {
        //tracking = 0.1f,
    }
},

new Capacitor() {
    name = "Luxurious Combined Capacitor I",
    tech = 5,
    size = 30,
    //shieldBonus = 10000,
    //energyBonus = 1650,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Luxurious Oversized Combined Capacitor I",
    tech = 6,
    size = 136,
    //shieldBonus = 20600,
    //energyBonus = 3250,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Capacitor() {
    name = "Luxurious Combined Capacitor II",
    tech = 7,
    size = 38,
    //shieldBonus = 14000,
    //energyBonus = 2250,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Luxurious Oversized Combined Capacitor II",
    tech = 8,
    size = 168,
    //shieldBonus = 29800,
    //energyBonus = 4850,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Capacitor() {
    name = "Luxurious Combined Capacitor III",
    tech = 9,
    size = 46,
    //shieldBonus = 19000,
    //energyBonus = 3050,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Luxurious Oversized Combined Capacitor III",
    tech = 10,
    size = 200,
    //shieldBonus = 41600,
    //energyBonus = 6650,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Capacitor() {
    name = "Luxurious Combined Capacitor IV",
    tech = 11,
    size = 54,
    //shieldBonus = 25200,
    //energyBonus = 4050,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Luxurious Oversized Combined Capacitor IV",
    tech = 12,
    size = 232,
    //shieldBonus = 56200,
    //energyBonus = 9050,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Capacitor() {
    name = "Luxurious Combined Capacitor V",
    tech = 13,
    size = 62,
    //shieldBonus = 32800,
    //energyBonus = 5250,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Luxurious Oversized Combined Capacitor V",
    tech = 14,
    size = 264,
    //shieldBonus = 73600,
    //energyBonus = 11850,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Capacitor() {
    name = "Luxurious Combined Capacitor VI",
    tech = 15,
    size = 70,
    //shieldBonus = 41800,
    //energyBonus = 6650,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Luxurious Oversized Combined Capacitor VI",
    tech = 16,
    size = 296,
    //shieldBonus = 94000,
    //energyBonus = 15250,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Capacitor() {
    name = "Luxurious Combined Capacitor VII",
    tech = 17,
    size = 78,
    //shieldBonus = 52200,
    //energyBonus = 8450,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Luxurious Oversized Combined Capacitor VII",
    tech = 18,
    size = 328,
    //shieldBonus = 117600,
    //energyBonus = 19050,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Capacitor() {
    name = "Luxurious Combined Capacitor VIII",
    tech = 19,
    size = 86,
    //shieldBonus = 64400,
    //energyBonus = 10450,
    multipliers = new() {
        resistances = 0.02f,
    }
},

new Capacitor() {
    name = "Luxurious Oversized Combined Capacitor VIII",
    tech = 20,
    size = 360,
    //shieldBonus = 144600,
    //energyBonus = 23450,
    multipliers = new() {
        resistances = 0.03f,
    }
},

new Capacitor() {
    name = "Hydra Awesomeness",
    tech = 21,
    size = 15,
    //shieldBonus = 34400,
    //energyBonus = 5450,
    multipliers = new() {
        firingCooldownDivider = 0.04f,
    }
},

new Capacitor() {
    name = "CXY-4000 Capacitor",
    tech = 23,
    size = 75,
    //shieldBonus = 86500,
    //energyBonus = 8650,
    multipliers = new() {
        range = 0.15f,
    }
},

new Capacitor() {
    name = "VZN-1000 Capacitor",
    tech = 23,
    size = 200,
    //shieldBonus = 127000,
    //energyBonus = 20450,
    multipliers = new() {
        firingCooldownDivider = 0.1f,
    }
},
        };
        public static List<ShieldCharger> shieldchargers = new() {
            new ShieldCharger() {
                name = "Cadet Charger",
                tech = 1,
                size = 2,
                regen = 417,
                elec = 1,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Gigantic Quartz Charger",
                tech = 1,
                size = 19,
                regen = 457,
                elec = 1,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Oversized Quartz Charger",
                tech = 1,
                size = 6,
                regen = 403,
                elec = 1,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Quartz Charger",
                tech = 1,
                size = 2,
                regen = 344,
                elec = 0,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Gigantic Quartz Charger X",
                tech = 2,
                size = 23,
                regen = 562,
                elec = 2,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Nexus Charger",
                tech = 2,
                size = 3,
                regen = 442,
                elec = 1,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Oversized Quartz Charger X",
                tech = 2,
                size = 8,
                regen = 518,
                elec = 2,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Quartz Charger X",
                tech = 2,
                size = 3,
                regen = 442,
                elec = 1,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Paximinus Charger",
                tech = 3,
                size = 3,
                regen = 506,
                elec = 0,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Vazaha Fusion Charger",
                tech = 3,
                size = 4,
                regen = 644,
                elec = 3,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Alien Regenerative Carapace",
                tech = 4,
                size = 3,
                regen = 566,
                elec = 2,
                multipliers = new() {
                    shieldRegen = 0.05f,
                    energyUseMultiplier = 0.04f,
                }
            },

            new ShieldCharger() {
                name = "Celestica Charger",
                tech = 4,
                size = 4,
                regen = 643,
                elec = 3,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Enhanced Quartz Charger",
                tech = 4,
                size = 4,
                regen = 626,
                elec = 3,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Entropy Quartz Charger",
                tech = 4,
                size = 4,
                regen = 621,
                elec = 3,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Gigantic Enhanced Quartz Charger",
                tech = 4,
                size = 32,
                regen = 787,
                elec = 5,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Hybrid Regenerative Carapace",
                tech = 4,
                size = 4,
                regen = 604,
                elec = 2,
                multipliers = new() {
                    shieldRegen = 0.07f,
                    energyUseMultiplier = 0.04f,
                }
            },

            new ShieldCharger() {
                name = "Oversized Enhanced Quartz Charger",
                tech = 4,
                size = 11,
                regen = 720,
                elec = 4,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Super Quartz Charger",
                tech = 6,
                size = 4,
                regen = 792,
                elec = 5,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Alien Regenerative Plating",
                tech = 7,
                size = 5,
                regen = 888,
                elec = 6,
                multipliers = new() {
                    shieldRegen = 0.05f,
                    energyUseMultiplier = 0.04f,
                }
            },

            new ShieldCharger() {
                name = "Hybrid Regenerative Plating",
                tech = 7,
                size = 5,
                regen = 948,
                elec = 7,
                multipliers = new() {
                    shieldRegen = 0.07f,
                    energyUseMultiplier = 0.04f,
                }
            },

            new ShieldCharger() {
                name = "Mini Mad Charger",
                tech = 7,
                size = 10,
                regen = 989,
                elec = 2,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Oversized Super Quartz Charger",
                tech = 7,
                size = 15,
                regen = 993,
                elec = 7,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Gigantic Super Quartz Charger",
                tech = 8,
                size = 49,
                regen = 1221,
                elec = 10,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Zirconium Charger",
                tech = 9,
                size = 6,
                regen = 1181,
                elec = 15,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Mythic Celestica Charger",
                tech = 10,
                size = 15,
                regen = 1542,
                elec = 24,
                multipliers = new() {
                    //speed = 0.02f,
                }
            },

            new ShieldCharger() {
                name = "Oversized Zirconium Charger",
                tech = 10,
                size = 21,
                regen = 1455,
                elec = 22,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Sponge Charger",
                tech = 10,
                size = 25,
                regen = 1709,
                elec = 44,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Sponge Charger Udu",
                tech = 10,
                size = 25,
                regen = 1743,
                elec = 46,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Alien Regenerative Armor",
                tech = 11,
                size = 7,
                regen = 1289,
                elec = 15,
                multipliers = new() {
                    shieldRegen = 0.05f,
                    energyUseMultiplier = 0.04f,
                }
            },

            new ShieldCharger() {
                name = "Gigantic Zirconium Charger",
                tech = 11,
                size = 66,
                regen = 1639,
                elec = 20,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Hybrid Regenerative Armor",
                tech = 11,
                size = 7,
                regen = 1376,
                elec = 17,
                multipliers = new() {
                    shieldRegen = 0.07f,
                    energyUseMultiplier = 0.04f,
                }
            },

            new ShieldCharger() {
                name = "Oversized Sponge Charger",
                tech = 11,
                size = 28,
                regen = 1923,
                elec = 67,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Argonium Charger",
                tech = 12,
                size = 15,
                regen = 1539,
                elec = 26,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Gigantic Sponge Charger",
                tech = 12,
                size = 85,
                regen = 2105,
                elec = 73,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Jungle Charger",
                tech = 12,
                size = 8,
                regen = 1579,
                elec = 30,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Oversized Argonium Charger",
                tech = 13,
                size = 28,
                regen = 1923,
                elec = 42,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Charged Ectoplasm",
                tech = 14,
                size = 10,
                regen = 1848,
                elec = 39,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Gigantic Argonium Charger",
                tech = 14,
                size = 88,
                regen = 2191,
                elec = 50,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Alien Regenerative Shield",
                tech = 15,
                size = 9,
                regen = 1783,
                elec = 31,
                multipliers = new() {
                    shieldRegen = 0.05f,
                    energyUseMultiplier = 0.04f,
                }
            },

            new ShieldCharger() {
                name = "Cowboy Charger",
                tech = 15,
                size = 11,
                regen = 2038,
                elec = 51,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Hybrid Regenerative Shield",
                tech = 15,
                size = 10,
                regen = 1903,
                elec = 35,
                multipliers = new() {
                    shieldRegen = 0.07f,
                    energyUseMultiplier = 0.04f,
                }
            },

            new ShieldCharger() {
                name = "Oversized Cowboy Charger",
                tech = 16,
                size = 34,
                regen = 2387,
                elec = 62,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Spectral Charger",
                tech = 16,
                size = 12,
                regen = 2301,
                elec = 60,
                multipliers = new() {
                    //tracking = 0.07f,
                }
            },

            new ShieldCharger() {
                name = "Gigantic Cowboy Charger",
                tech = 17,
                size = 106,
                regen = 2648,
                elec = 59,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Selenologica Charger",
                tech = 17,
                size = 17,
                regen = 1814,
                elec = 4,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Madman Charger",
                tech = 18,
                size = 13,
                regen = 2542,
                elec = 64,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Alien Regenerative Bulwark",
                tech = 19,
                size = 12,
                regen = 2286,
                elec = 52,
                multipliers = new() {
                    shieldRegen = 0.05f,
                    energyUseMultiplier = 0.04f,
                }
            },

            new ShieldCharger() {
                name = "Calypso Charger",
                tech = 19,
                size = 18,
                regen = 1880,
                elec = 4,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Hybrid Regenerative Bulwark",
                tech = 19,
                size = 12,
                regen = 2324,
                elec = 46,
                multipliers = new() {
                    shieldRegen = 0.07f,
                    energyUseMultiplier = 0.04f,
                }
            },

            new ShieldCharger() {
                name = "Astronomica Charger",
                tech = 20,
                size = 20,
                regen = 2077,
                elec = 7,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Panther Charger",
                tech = 20,
                size = 4,
                regen = 2402,
                elec = 48,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Primal Zebra Charger",
                tech = 20,
                size = 13,
                regen = 2577,
                elec = 53,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Rhino Charger",
                tech = 20,
                size = 43,
                regen = 3008,
                elec = 73,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Zebra Charger",
                tech = 20,
                size = 13,
                regen = 2595,
                elec = 61,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Ares Charger",
                tech = 21,
                size = 9,
                regen = 2242,
                elec = 54,
                multipliers = new() {
                    //tracking = 0.2f,
                }
            },

            new ShieldCharger() {
                name = "Hephaestus Charger",
                tech = 21,
                size = 47,
                regen = 3224,
                elec = 91,
                multipliers = new() {
                    //speed = 0.07f,
                }
            },

            new ShieldCharger() {
                name = "Hermes Charger",
                tech = 21,
                size = 9,
                regen = 2199,
                elec = 48,
                multipliers = new() {
                    critDamage = 0.1f,
                }
            },

            new ShieldCharger() {
                name = "Poseidon Charger",
                tech = 21,
                size = 29,
                regen = 3053,
                elec = 82,
                multipliers = new() {
                    shield = 0.03f,
                    hostility = -0.2f,
                }
            },

            new ShieldCharger() {
                name = "Zeus Charger",
                tech = 21,
                size = 47,
                regen = 3204,
                elec = 102,
                multipliers = new() {
                    resistances = 0.04f,
                }
            },

            new ShieldCharger() {
                name = "Alien Regenerative Aegis",
                tech = 22,
                size = 11,
                regen = 2727,
                elec = 73,
                multipliers = new() {
                    shieldRegen = 0.05f,
                    energyUseMultiplier = 0.04f,
                }
            },

            new ShieldCharger() {
                name = "Bhisaj Panaka",
                tech = 22,
                size = 142,
                regen = 3499,
                elec = 85,
                multipliers = new() {
                    shieldRegen = 0.05f,
                }
            },

            new ShieldCharger() {
                name = "Hybrid Regenerative Aegis",
                tech = 22,
                size = 14,
                regen = 2724,
                elec = 64,
                multipliers = new() {
                    shieldRegen = 0.07f,
                    energyUseMultiplier = 0.04f,
                }
            },

            new ShieldCharger() {
                name = "Mechanical Microcharger",
                tech = 22,
                size = 3,
                regen = 2348,
                elec = 42,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Mechanical Supercharger",
                tech = 22,
                size = 13,
                regen = 2491,
                elec = 43,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Re-Materializer",
                tech = 22,
                size = 141,
                regen = 3502,
                elec = 99,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new ShieldCharger() {
                name = "Empyreal Regaled Charger",
                tech = 23,
                size = 65,
                regen = 4443,
                elec = 367,
                multipliers = new() {
                    //tracking = -0.1f,
                    critChance = 0.03f,
                    critDamage = 0.15f,
                }
            },

            new ShieldCharger() {
                name = "Glamorous Deification Inversion Converter",
                tech = 23,
                size = 12,
                regen = 2217,
                elec = 18,
                multipliers = new() {
                    firingCooldownDivider = 0.05f,
                    critChance = 0.05f,
                }
            },

            new ShieldCharger() {
                name = "Luminous Deification Inversion Converter",
                tech = 23,
                size = 165,
                regen = 3716,
                elec = 154,
                multipliers = new() {
                    damage = 0.1f,
                    firingCooldownDivider = 0.1f,
                    critChance = 0.1f,
                }
            },

            new ShieldCharger() {
                name = "Luminous Entangled Divestment Shunt",
                tech = 23,
                size = 378,
                regen = 3479,
                elec = 180,
                multipliers = new() {
                    energyUseMultiplier = -0.15f,
                    resistances = 0.15f,
                }
            },

            new ShieldCharger() {
                name = "Lustrous Deification Inversion Converter",
                tech = 23,
                size = 31,
                regen = 3105,
                elec = 71,
                multipliers = new() {
                    damage = 0.05f,
                    firingCooldownDivider = 0.07f,
                    critChance = 0.07f,
                }
            }, 
        };
        public static List<Radar> radars = new() {
            new Radar() {
                name = "Ande Radar",
                tech = 0,
                size = 10,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Ande Radar+",
                tech = 0,
                size = 10,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Gigantic Ande Radar",
                tech = 0,
                size = 45,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Micro Ande Radar",
                tech = 0,
                size = 8,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Ande Radar",
                tech = 0,
                size = 5,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Ande Radar",
                tech = 0,
                size = 24,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Volcom Radar",
                tech = 0,
                size = 6,
                multipliers = new() {
                    range = 0.05f,
                    //tracking = 0.05f,
                }
            },

            new Radar() {
                name = "Arat Radar",
                tech = 1,
                size = 13,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Arat Radar+",
                tech = 1,
                size = 15,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Arcadian Radar",
                tech = 1,
                size = 28,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Fine Tuned Tibsi Radar",
                tech = 1,
                size = 9,
                multipliers = new() {
                    energyRegen = 0.05f,
                    //tracking = 0.06f,
                }
            },

            new Radar() {
                name = "Gigantic Arat Radar",
                tech = 1,
                size = 55,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Micro Arat Radar",
                tech = 1,
                size = 9,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Arat Radar",
                tech = 1,
                size = 6,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Arat Radar",
                tech = 1,
                size = 28,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Tibsi Radar",
                tech = 1,
                size = 9,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Jelly's Eye",
                tech = 2,
                size = 8,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Gigantic Sost Radar",
                tech = 3,
                size = 37,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Micro Sost Radar",
                tech = 3,
                size = 11,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Sost Radar",
                tech = 3,
                size = 7,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Sost Radar",
                tech = 3,
                size = 28,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Sost Radar",
                tech = 3,
                size = 13,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Sost Radar+",
                tech = 3,
                size = 15,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Vazaha Locator",
                tech = 3,
                size = 16,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Enforcer Radar",
                tech = 5,
                size = 22,
                multipliers = new() {
                    damage = 0.05f,
                }
            },

            new Radar() {
                name = "Gigantic Revealer",
                tech = 5,
                size = 87,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Micro Revealer",
                tech = 5,
                size = 11,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Revealer",
                tech = 5,
                size = 7,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Revealer",
                tech = 5,
                size = 34,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Revealer",
                tech = 5,
                size = 14,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Revealer+",
                tech = 5,
                size = 13,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Ares Radar",
                tech = 6,
                size = 20,
                multipliers = new() {
                    damage = 0.01f,
                }
            },

            new Radar() {
                name = "Ares Radar+",
                tech = 6,
                size = 22,
                multipliers = new() {
                    damage = 0.01f,
                }
            },

            new Radar() {
                name = "Swabbies Radar",
                tech = 6,
                size = 24,
                multipliers = new() {
                    //speed = 0.03f,
                }
            },

            new Radar() {
                name = "Enforcer's Subspace Scanners",
                tech = 7,
                size = 25,
                multipliers = new() {
                    firingCooldownDivider = 0.05f,
                    //tracking = 0.15f,
                }
            },

            new Radar() {
                name = "Fine Tuned Zigine Radar",
                tech = 7,
                size = 14,
                multipliers = new() {
                    energyRegen = 0.07f,
                    //tracking = 0.12f,
                }
            },

            new Radar() {
                name = "Flarite Radar",
                tech = 7,
                size = 82,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Gigantic Sebat Radar",
                tech = 7,
                size = 52,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Jade Eyes",
                tech = 7,
                size = 25,
                multipliers = new() {
                    range = 0.05f,
                    //tracking = 0.1f,
                    hostility = 0.05f,
                    resistances = 0.03f,
                }
            },

            new Radar() {
                name = "Micro Sebat Radar",
                tech = 7,
                size = 13,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Sebat Radar",
                tech = 7,
                size = 9,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Sebat Radar",
                tech = 7,
                size = 37,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Sebat Radar",
                tech = 7,
                size = 17,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Sebat Radar+",
                tech = 7,
                size = 19,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Supresto Radar",
                tech = 7,
                size = 25,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Zigine Radar",
                tech = 7,
                size = 14,
                multipliers = new() {
                    energyRegen = 0.07f,
                }
            },

            new Radar() {
                name = "Buccaneer's Radar",
                tech = 8,
                size = 28,
                multipliers = new() {
                    //speed = 0.05f,
                }
            },

            new Radar() {
                name = "Mzungu Pinger",
                tech = 8,
                size = 27,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Sergeant's Radar",
                tech = 8,
                size = 15,
                multipliers = new() {
                    damage = 0.05f,
                }
            },

            new Radar() {
                name = "Axum Radar",
                tech = 9,
                size = 20,
                multipliers = new() {
                    energyRegen = 0.1f,
                }
            },

            new Radar() {
                name = "Crystal Ball Radar",
                tech = 9,
                size = 18,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Crystal Ball Radar+",
                tech = 9,
                size = 20,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Fine Tuned Axum Radar",
                tech = 9,
                size = 21,
                multipliers = new() {
                    energyRegen = 0.1f,
                    //tracking = 0.14f,
                }
            },

            new Radar() {
                name = "Gigantic Crystal Ball Radar",
                tech = 9,
                size = 86,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Micro Crystal Ball Radar",
                tech = 9,
                size = 12,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Crystal Ball Radar",
                tech = 9,
                size = 11,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Crystal Ball Radar",
                tech = 9,
                size = 39,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Beautiful Eyes",
                tech = 10,
                size = 17,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Condemned Radar",
                tech = 10,
                size = 32,
                multipliers = new() {
                    damage = 0.02f,
                    firingCooldownDivider = 0.02f,
                }
            },

            new Radar() {
                name = "Constable Radar",
                tech = 10,
                size = 30,
                multipliers = new() {
                    damage = 0.05f,
                }
            },

            new Radar() {
                name = "Fine Tuned Beautiful Eyes",
                tech = 10,
                size = 16,
                multipliers = new() {
                    //tracking = 0.15f,
                }
            },

            new Radar() {
                name = "Scarecrow Radar",
                tech = 10,
                size = 10,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Spyrite Radar",
                tech = 10,
                size = 82,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Eyerite Radar",
                tech = 11,
                size = 113,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Bear Gaze",
                tech = 12,
                size = 55,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Doomed Radar",
                tech = 12,
                size = 38,
                multipliers = new() {
                    damage = 0.03f,
                    firingCooldownDivider = 0.03f,
                }
            },

            new Radar() {
                name = "Elephant Ear",
                tech = 12,
                size = 63,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Enseek Radar",
                tech = 12,
                size = 46,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Enseek Radar+",
                tech = 12,
                size = 52,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Fine Tuned Enseek Radar+",
                tech = 12,
                size = 57,
                multipliers = new() {
                    //tracking = 0.17f,
                }
            },

            new Radar() {
                name = "Gigantic Enseek Radar",
                tech = 12,
                size = 135,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Leopard Instinct",
                tech = 12,
                size = 16,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Micro Enseek Radar",
                tech = 12,
                size = 24,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Enseek Radar",
                tech = 12,
                size = 18,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Enseek Radar",
                tech = 12,
                size = 68,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Tiger Eye",
                tech = 12,
                size = 26,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Watchrite Radar",
                tech = 12,
                size = 233,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Fine Tuned Inverto Radar",
                tech = 14,
                size = 13,
                multipliers = new() {
                    //tracking = 0.19f,
                }
            },

            new Radar() {
                name = "Inverto Radar",
                tech = 14,
                size = 13,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Primal Bear Gaze",
                tech = 14,
                size = 64,
                multipliers = new() {
                    shield = 0.03f,
                    energy = 0.03f,
                }
            },

            new Radar() {
                name = "Primal Elephant Ear",
                tech = 14,
                size = 75,
                multipliers = new() {
                    range = 0.03f,
                }
            },

            new Radar() {
                name = "Primal Tiger Eye",
                tech = 14,
                size = 30,
                multipliers = new() {
                    energyUseMultiplier = -0.02f,
                }
            },

            new Radar() {
                name = "Back of the Head",
                tech = 15,
                size = 43,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Face Hugger Antenna",
                tech = 15,
                size = 15,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Fine Tuned Back of the Head",
                tech = 15,
                size = 39,
                multipliers = new() {
                    //tracking = 0.2f,
                }
            },

            new Radar() {
                name = "Herbal Vision",
                tech = 15,
                size = 38,
                multipliers = new() {
                    range = 0.1f,
                }
            },

            new Radar() {
                name = "Troll Nose",
                tech = 15,
                size = 24,
                multipliers = new() {
                    shieldRegen = 0.1f,
                    //tracking = 0.1f,
                }
            },

            new Radar() {
                name = "Bule ESP box",
                tech = 16,
                size = 31,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Fine Tuned Madman's Eyes",
                tech = 17,
                size = 20,
                multipliers = new() {
                    //tracking = 0.22f,
                }
            },

            new Radar() {
                name = "Fine Tuned Sonic Radar+",
                tech = 17,
                size = 49,
                multipliers = new() {
                    //tracking = 0.22f,
                }
            },

            new Radar() {
                name = "Gigantic Sonic Radar",
                tech = 17,
                size = 216,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Madman's Eyes",
                tech = 17,
                size = 22,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Micro Sonic Radar",
                tech = 17,
                size = 24,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Sonic Radar",
                tech = 17,
                size = 14,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Sonic Radar",
                tech = 17,
                size = 105,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Pumpkin Ears",
                tech = 17,
                size = 47,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Red Nose Reindar",
                tech = 17,
                size = 32,
                multipliers = new() {
                    energyRegen = 0.1f,
                }
            },

            new Radar() {
                name = "Sonic Radar",
                tech = 17,
                size = 47,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Sonic Radar+",
                tech = 17,
                size = 50,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Fine Tuned Tunnel Vision",
                tech = 18,
                size = 39,
                multipliers = new() {
                    //tracking = 0.23f,
                }
            },

            new Radar() {
                name = "Tunnel Vision",
                tech = 18,
                size = 44,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Fine Tuned Venusian Seeker",
                tech = 19,
                size = 32,
                multipliers = new() {
                    shieldRegen = 0.07f,
                    //tracking = 0.24f,
                }
            },

            new Radar() {
                name = "Oversized Tunnel Vision",
                tech = 19,
                size = 96,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Venusian Seeker",
                tech = 19,
                size = 33,
                multipliers = new() {
                    shieldRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Brackish Poseidon Radar",
                tech = 20,
                size = 34,
                multipliers = new() {
                    energy = 0.15f,
                }
            },

            new Radar() {
                name = "Broodmother's Eyes",
                tech = 20,
                size = 23,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Bunny Ears",
                tech = 20,
                size = 53,
                multipliers = new() {
                    range = 0.05f,
                }
            },

            new Radar() {
                name = "Fine Tuned Mercurian Pharos",
                tech = 20,
                size = 20,
                multipliers = new() {
                    shield = 0.15f,
                    //tracking = 0.25f,
                }
            },

            new Radar() {
                name = "Fine Tuned Titan Radar+",
                tech = 20,
                size = 97,
                multipliers = new() {
                    //tracking = 0.25f,
                }
            },

            new Radar() {
                name = "Giant Bulbous Eye",
                tech = 20,
                size = 47,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Gigantic Tunnel Vision",
                tech = 20,
                size = 211,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Lion Flair",
                tech = 20,
                size = 48,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Mercurian Pharos",
                tech = 20,
                size = 16,
                multipliers = new() {
                    shield = 0.1f,
                }
            },

            new Radar() {
                name = "Primal Lion Flair",
                tech = 20,
                size = 46,
                multipliers = new() {
                    //tracking = 0.06f,
                }
            },

            new Radar() {
                name = "Primal Rhino Radar",
                tech = 20,
                size = 92,
                multipliers = new() {
                    range = 0.05f,
                }
            },

            new Radar() {
                name = "Primal Zebra Heightened Senses",
                tech = 20,
                size = 34,
                multipliers = new() {
                    //tracking = 0.06f,
                }
            },

            new Radar() {
                name = "Rhino Radar",
                tech = 20,
                size = 101,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Shorted Zeus Radar",
                tech = 20,
                size = 84,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "The Emperor's Eyes",
                tech = 20,
                size = 104,
                multipliers = new() {
                    range = 0.22f,
                }
            },

            new Radar() {
                name = "Titan Radar",
                tech = 20,
                size = 91,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Titan Radar+",
                tech = 20,
                size = 98,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Zebra Heightened Senses",
                tech = 20,
                size = 35,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Amped Jupiter Olympios Radar",
                tech = 21,
                size = 696,
                multipliers = new() {
                    energyRegen = 0.1f,
                }
            },

            new Radar() {
                name = "Amped Jupiter Radar",
                tech = 21,
                size = 293,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Amped Zeus Olympios Radar",
                tech = 21,
                size = 593,
                multipliers = new() {
                    energyRegen = 0.1f,
                }
            },

            new Radar() {
                name = "Amped Zeus Radar",
                tech = 21,
                size = 250,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Distilled Neptune Radar",
                tech = 21,
                size = 20,
                multipliers = new() {
                    energy = 0.15f,
                }
            },

            new Radar() {
                name = "Distilled Poseidon Radar",
                tech = 21,
                size = 17,
                multipliers = new() {
                    energy = 0.15f,
                }
            },

            new Radar() {
                name = "Jupiter Olympios Radar",
                tech = 21,
                size = 143,
                multipliers = new() {
                    energyRegen = 0.1f,
                }
            },

            new Radar() {
                name = "Neptune Hippios Radar",
                tech = 21,
                size = 58,
                multipliers = new() {
                    energy = 0.3f,
                }
            },

            new Radar() {
                name = "Poseidon Hippios Radar",
                tech = 21,
                size = 50,
                multipliers = new() {
                    energy = 0.3f,
                }
            },

            new Radar() {
                name = "Poseidon Radar",
                tech = 21,
                size = 44,
                multipliers = new() {
                    energy = 0.15f,
                }
            },

            new Radar() {
                name = "Singular Jupiter Radar",
                tech = 21,
                size = 51,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Singular Zeus Radar",
                tech = 21,
                size = 44,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Solarian Scanner",
                tech = 21,
                size = 69,
                multipliers = new() {
                    resistances = 0.05f,
                }
            },

            new Radar() {
                name = "Surging Neptune Hippios Radar",
                tech = 21,
                size = 245,
                multipliers = new() {
                    energy = 0.3f,
                }
            },

            new Radar() {
                name = "Surging Neptune Radar",
                tech = 21,
                size = 124,
                multipliers = new() {
                    energy = 0.15f,
                }
            },

            new Radar() {
                name = "Surging Poseidon Hippios Radar",
                tech = 21,
                size = 210,
                multipliers = new() {
                    energy = 0.3f,
                }
            },

            new Radar() {
                name = "Surging Poseidon Radar",
                tech = 21,
                size = 106,
                multipliers = new() {
                    energy = 0.15f,
                }
            },

            new Radar() {
                name = "Twisted Blaster Eye",
                tech = 21,
                size = 34,
                multipliers = new() {
                    energyRegen = 0.02f,
                }
            },

            new Radar() {
                name = "Twisted Eyeballs",
                tech = 21,
                size = 92,
                multipliers = new() {
                    shield = 0.05f,
                    range = 0.25f,
                    hostility = 0.1f,
                }
            },

            new Radar() {
                name = "Twisted Obliteration Eye",
                tech = 21,
                size = 27,
                multipliers = new() {
                    //speed = 0.01f,
                }
            },

            new Radar() {
                name = "Zeus Olympios Radar",
                tech = 21,
                size = 122,
                multipliers = new() {
                    energyRegen = 0.1f,
                }
            },

            new Radar() {
                name = "Zeus Radar",
                tech = 21,
                size = 108,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Antu Locana",
                tech = 22,
                size = 60,
                multipliers = new() {
                    shieldRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Antu Samvitalocana",
                tech = 22,
                size = 65,
                multipliers = new() {
                    shieldRegen = 0.07f,
                    energyUseMultiplier = -0.1f,
                }
            },

            new Radar() {
                name = "Ayudhin Drsti",
                tech = 22,
                size = 57,
                multipliers = new() {
                    shieldRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Ayudhin Kruradrsti",
                tech = 22,
                size = 59,
                multipliers = new() {
                    shieldRegen = 0.07f,
                    energyRegen = 0.05f,
                    damage = 0.02f,
                }
            },

            new Radar() {
                name = "Dhatri Devaniza",
                tech = 22,
                size = 60,
                multipliers = new() {
                    shieldRegen = 0.07f,
                }
            },

            new Radar() {
                name = "Dhatri Niza",
                tech = 22,
                size = 58,
                multipliers = new() {
                    shieldRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Fragmented Kalthi Wareyes",
                tech = 22,
                size = 96,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Kalthi Wareyes",
                tech = 22,
                size = 100,
                multipliers = new() {
                    damage = 0.03f,
                    firingCooldownDivider = 0.03f,
                }
            },

            new Radar() {
                name = "Lightbringer",
                tech = 22,
                size = 259,
                multipliers = new() {
                    firingCooldownDivider = 0.15f,
                }
            },

            new Radar() {
                name = "Lunarian Detector",
                tech = 22,
                size = 45,
                multipliers = new() {
                    energy = -0.05f,
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Mythos Scanners",
                tech = 22,
                size = 48,
                multipliers = new() {
                    energyUseMultiplier = -0.03f,
                    resistances = 0.03f,
                }
            },

            new Radar() {
                name = "Selenite Detector",
                tech = 22,
                size = 48,
                multipliers = new() {
                    energy = -0.1f,
                    energyRegen = 0.1f,
                }
            },

            new Radar() {
                name = "Torchbearer",
                tech = 22,
                size = 18,
                multipliers = new() {
                    shield = 0.15f,
                }
            },

            new Radar() {
                name = "Twisted Dragon Eyeball",
                tech = 22,
                size = 94,
                multipliers = new() {
                    shield = 0.1f,
                    range = 0.28f,
                    hostility = 0.18f,
                }
            },

            new Radar() {
                name = "Twisted Eradicator Eye",
                tech = 22,
                size = 28,
                multipliers = new() {
                    //speed = 0.02f,
                }
            },

            new Radar() {
                name = "Twisted Mechanical Eye",
                tech = 22,
                size = 46,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Unobfuscator",
                tech = 22,
                size = 80,
                multipliers = new() {
                    range = 0.15f,
                    //tracking = 0.15f,
                }
            },

            new Radar() {
                name = "Vazi Locana",
                tech = 22,
                size = 116,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Brazen Gossamer",
                tech = 23,
                size = 79,
                multipliers = new() {
                    damage = -0.1f,
                    hostility = 0.2f,
                    resistances = 0.1f,
                }
            },

            new Radar() {
                name = "Explorer's Vision",
                tech = 23,
                size = 50,
                multipliers = new() {
                    //speed = 0.1f,
                }
            },

            new Radar() {
                name = "Grand Tower",
                tech = 23,
                size = 126,
                multipliers = new() {
                    range = 0.15f,
                }
            },

            new Radar() {
                name = "Imperiled Lightbringer",
                tech = 23,
                size = 257,
                multipliers = new() {
                    firingCooldownDivider = 0.15f,
                }
            },

            new Radar() {
                name = "Imperiled Torchbearer",
                tech = 23,
                size = 18,
                multipliers = new() {
                    shield = 0.15f,
                }
            },

            new Radar() {
                name = "Imperiled Unobfuscator",
                tech = 23,
                size = 79,
                multipliers = new() {
                    range = 0.15f,
                    //tracking = 0.15f,
                }
            },

            new Radar() {
                name = "Luminous Decanted Visionary Triangulator",
                tech = 23,
                size = 162,
                multipliers = new() {
                    energyUseMultiplier = -0.1f,
                    damage = 0.1f,
                    resistances = 0.1f,
                }
            },

            new Radar() {
                name = "Lustrous Decanted Visionary Protocol",
                tech = 23,
                size = 74,
                multipliers = new() {
                    energyUseMultiplier = -0.05f,
                    damage = 0.05f,
                    resistances = 0.05f,
                }
            },

            new Radar() {
                name = "Ocean Gauge",
                tech = 23,
                size = 18,
                multipliers = new() {
                    resistances = 0.04f,
                }
            },

            new Radar() {
                name = "Operative's Scanners",
                tech = 23,
                size = 83,
                multipliers = new() {
                    //tracking = 0.1f,
                    resistances = 0.04f,
                        }

            },
                        new Radar() {
                name = "Hulett Radar",
                tech = 0,
                size = 4,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Hulett Radar+",
                tech = 0,
                size = 4,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Bule Searcher",
                tech = 2,
                size = 9,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Gigantic Hulett Radar II",
                tech = 2,
                size = 25,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Hulett Radar II",
                tech = 2,
                size = 8,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Micro Hulett Radar II",
                tech = 2,
                size = 6,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Hulett Radar II",
                tech = 2,
                size = 5,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Hulett Radar II",
                tech = 2,
                size = 14,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Lunar Radar",
                tech = 3,
                size = 10,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Amest Radar",
                tech = 4,
                size = 13,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Amest Radar+",
                tech = 4,
                size = 13,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Faranji Pinger",
                tech = 4,
                size = 10,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Gigantic Amest Radar",
                tech = 4,
                size = 68,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Micro Amest Radar",
                tech = 4,
                size = 8,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Amest Radar",
                tech = 4,
                size = 7,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Amest Radar",
                tech = 4,
                size = 29,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Vazaha Searcher",
                tech = 5,
                size = 10,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Gigantic Sedest Radar",
                tech = 6,
                size = 76,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Micro Sedest Radar",
                tech = 6,
                size = 9,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Sedest Radar",
                tech = 6,
                size = 7,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Sedest Radar",
                tech = 6,
                size = 32,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Sedest Radar",
                tech = 6,
                size = 13,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Sedest Radar+",
                tech = 6,
                size = 14,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Suqqa KoQuii Qok",
                tech = 7,
                size = 8,
                multipliers = new() {
                    //speed = 0.02f,
                }
            },

            new Radar() {
                name = "Gigantic Sement Radar",
                tech = 8,
                size = 21,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Micro Sement Radar",
                tech = 8,
                size = 7,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Sement Radar",
                tech = 8,
                size = 6,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Sement Radar",
                tech = 8,
                size = 16,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Sement Radar",
                tech = 8,
                size = 8,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Sement Radar+",
                tech = 8,
                size = 8,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Onyx Eyes",
                tech = 9,
                size = 12,
                multipliers = new() {
                    range = 0.05f,
                    //speed = 0.05f,
                    hostility = -0.1f,
                }
            },

            new Radar() {
                name = "Gigantic Zeteny Radar",
                tech = 10,
                size = 89,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Micro Zeteny Radar",
                tech = 10,
                size = 17,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Zeteny Radar",
                tech = 10,
                size = 10,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Zeteny Radar",
                tech = 10,
                size = 89,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Zeteny Radar",
                tech = 10,
                size = 34,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Zeteny Radar+",
                tech = 10,
                size = 37,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Efluvian Radar",
                tech = 11,
                size = 21,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Efluvian Radar+",
                tech = 11,
                size = 23,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Faranji Searcher",
                tech = 11,
                size = 13,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Gigantic Efluvian Radar",
                tech = 11,
                size = 93,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Micro Efluvian Radar",
                tech = 11,
                size = 13,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Efluvian Radar",
                tech = 11,
                size = 9,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Efluvian Radar",
                tech = 11,
                size = 39,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Angelic Vision",
                tech = 13,
                size = 24,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Fine Tuned Angelic Vision",
                tech = 13,
                size = 24,
                multipliers = new() {
                    //tracking = 0.18f,
                }
            },

            new Radar() {
                name = "Primal Leopard Instinct",
                tech = 14,
                size = 11,
                multipliers = new() {
                    damage = 0.02f,
                }
            },

            new Radar() {
                name = "Herbal Sensor",
                tech = 15,
                size = 25,
                multipliers = new() {
                    range = 0.1f,
                    //tracking = 0.1f,
                }
            },

            new Radar() {
                name = "UrQa Ukuk Qok",
                tech = 15,
                size = 10,
                multipliers = new() {
                    //speed = 0.05f,
                }
            },

            new Radar() {
                name = "Fine Tuned Hawkeye Radar+",
                tech = 19,
                size = 30,
                multipliers = new() {
                    //tracking = 0.24f,
                }
            },

            new Radar() {
                name = "Gigantic Hawkeye Radar",
                tech = 19,
                size = 117,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Hawkeye Radar",
                tech = 19,
                size = 47,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Hawkeye Radar+",
                tech = 19,
                size = 52,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Micro Hawkeye Radar",
                tech = 19,
                size = 22,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Nano Hawkeye Radar",
                tech = 19,
                size = 14,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Oversized Hawkeye Radar",
                tech = 19,
                size = 109,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Bent Pretender Ares Radar",
                tech = 20,
                size = 9,
                multipliers = new() {
                    damage = 0.03f,
                }
            },

            new Radar() {
                name = "Damaged Hermes Radar",
                tech = 20,
                size = 9,
                multipliers = new() {
                    //speed = 0.01f,
                }
            },

            new Radar() {
                name = "Eyes of the Christmas Ghosts",
                tech = 20,
                size = 20,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Fine Tuned Iiuqok",
                tech = 20,
                size = 23,
                multipliers = new() {
                    //tracking = 0.25f,
                    //speed = 0.02f,
                }
            },

            new Radar() {
                name = "Iiuqok",
                tech = 20,
                size = 23,
                multipliers = new() {
                    //speed = 0.02f,
                }
            },

            new Radar() {
                name = "Panther Instinct",
                tech = 20,
                size = 12,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Primal Panther Instinct",
                tech = 20,
                size = 11,
                multipliers = new() {
                    damage = 0.05f,
                }
            },

            new Radar() {
                name = "UrQa Quiii Qok",
                tech = 20,
                size = 11,
                multipliers = new() {
                    //speed = 0.05f,
                }
            },

            new Radar() {
                name = "Bloodstained Ares Radar",
                tech = 21,
                size = 12,
                multipliers = new() {
                    damage = 0.06f,
                }
            },

            new Radar() {
                name = "Bloodstained Mars Radar",
                tech = 21,
                size = 13,
                multipliers = new() {
                    damage = 0.06f,
                }
            },

            new Radar() {
                name = "Heavy Bloodstained Ares Radar",
                tech = 21,
                size = 31,
                multipliers = new() {
                    damage = 0.06f,
                }
            },

            new Radar() {
                name = "Heavy Bloodstained Mars Radar",
                tech = 21,
                size = 35,
                multipliers = new() {
                    damage = 0.06f,
                }
            },

            new Radar() {
                name = "Heavy Pretender Ares Radar",
                tech = 21,
                size = 31,
                multipliers = new() {
                    damage = 0.03f,
                }
            },

            new Radar() {
                name = "Heavy Pretender Mars Radar",
                tech = 21,
                size = 35,
                multipliers = new() {
                    damage = 0.03f,
                }
            },

            new Radar() {
                name = "Hermes Quicksilver Radar",
                tech = 21,
                size = 12,
                multipliers = new() {
                    //speed = 0.02f,
                }
            },

            new Radar() {
                name = "Hermes Radar",
                tech = 21,
                size = 11,
                multipliers = new() {
                    //speed = 0.02f,
                }
            },

            new Radar() {
                name = "Hydra Eyes",
                tech = 21,
                size = 17,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Mercury Quicksilver Radar",
                tech = 21,
                size = 14,
                multipliers = new() {
                    //speed = 0.02f,
                }
            },

            new Radar() {
                name = "Nanite Pretender Ares Radar",
                tech = 21,
                size = 9,
                multipliers = new() {
                    damage = 0.03f,
                }
            },

            new Radar() {
                name = "Nanite Pretender Mars Radar",
                tech = 21,
                size = 10,
                multipliers = new() {
                    damage = 0.03f,
                }
            },

            new Radar() {
                name = "Pretender Ares Radar",
                tech = 21,
                size = 11,
                multipliers = new() {
                    damage = 0.03f,
                }
            },

            new Radar() {
                name = "Scopic Hermes Quicksilver Radar",
                tech = 21,
                size = 18,
                multipliers = new() {
                    //speed = 0.04f,
                }
            },

            new Radar() {
                name = "Scopic Hermes Radar",
                tech = 21,
                size = 15,
                multipliers = new() {
                    //speed = 0.04f,
                }
            },

            new Radar() {
                name = "Scopic Mercury Quicksilver Radar",
                tech = 21,
                size = 20,
                multipliers = new() {
                    //speed = 0.04f,
                }
            },

            new Radar() {
                name = "Scopic Mercury Radar",
                tech = 21,
                size = 16,
                multipliers = new() {
                    //speed = 0.04f,
                }
            },

            new Radar() {
                name = "Tapered Hermes Radar",
                tech = 21,
                size = 10,
                multipliers = new() {
                    //speed = 0.02f,
                }
            },

            new Radar() {
                name = "Tapered Mercury Radar",
                tech = 21,
                size = 11,
                multipliers = new() {
                    //speed = 0.02f,
                }
            },

            new Radar() {
                name = "Astral Sight",
                tech = 22,
                size = 150,
                multipliers = new() {
                    hostility = -0.12f,
                }
            },

            new Radar() {
                name = "Cara Aracaksan",
                tech = 22,
                size = 17,
                multipliers = new() {
                    shieldRegen = 0.07f,
                    //speed = 0.07f,
                }
            },

            new Radar() {
                name = "Cara Caksan",
                tech = 22,
                size = 16,
                multipliers = new() {
                    shieldRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Hidden Eyes",
                tech = 22,
                size = 33,
                multipliers = new() {
                    //speed = 0.1f,
                }
            },

            new Radar() {
                name = "Lunarian Locator",
                tech = 22,
                size = 24,
                multipliers = new() {
                    damage = 0.01f,
                }
            },

            new Radar() {
                name = "Sahvitra Caksan",
                tech = 22,
                size = 16,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Selenite Locator",
                tech = 22,
                size = 25,
                multipliers = new() {
                    damage = 0.02f,
                }
            },

            new Radar() {
                name = "Unseen Glare",
                tech = 22,
                size = 59,
                multipliers = new() {
                    damage = 0.07f,
                }
            },

            new Radar() {
                name = "Imperiled Astral Sight",
                tech = 23,
                size = 149,
                multipliers = new() {
                    hostility = -0.12f,
                }
            },

            new Radar() {
                name = "Imperiled Hidden Eyes",
                tech = 23,
                size = 32,
                multipliers = new() {
                    //speed = 0.1f,
                }
            },

            new Radar() {
                name = "Imperiled Unseen Glare",
                tech = 23,
                size = 57,
                multipliers = new() {
                    damage = 0.07f,
                }
            },
        };        
        public static List<Cloak> cloaks = new() {
            new Cloak() {
    name = "Minicoat",
    tech = 0,
    size = 3,
    elec = 8,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Overcoat",
    tech = 0,
    size = 8,
    elec = 11,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Overcoat+",
    tech = 0,
    size = 8,
    elec = 10,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "DaggerCloak",
    tech = 1,
    size = 14,
    elec = 14,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "DaggerCloak+",
    tech = 1,
    size = 14,
    elec = 12,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Little Cloak",
    tech = 1,
    size = 4,
    elec = 9,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Cloaklet",
    tech = 2,
    size = 6,
    elec = 12,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "UnCirculator",
    tech = 2,
    size = 25,
    elec = 25,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "UnCirculator+",
    tech = 2,
    size = 27,
    elec = 23,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Shadowmutt",
    tech = 3,
    size = 32,
    elec = 19,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Shadowmutt+",
    tech = 3,
    size = 34,
    elec = 17,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Mythos Cloak",
    tech = 4,
    size = 19,
    elec = 16,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Vazaha Adumbration",
    tech = 4,
    size = 22,
    elec = 35,
    multipliers = new() {
        //speed = 0.04f,
    }
},

new Cloak() {
    name = "Whisper",
    tech = 5,
    size = 56,
    elec = 25,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Whisper+",
    tech = 5,
    size = 58,
    elec = 22,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Onyx Overcoat",
    tech = 6,
    size = 26,
    elec = 53,
    multipliers = new() {
        //speed = 0.05f,
        //radar = 0.2f,
    }
},

new Cloak() {
    name = "Vazaha Cover",
    tech = 6,
    size = 61,
    elec = 49,
    multipliers = new() {
        //speed = 0.06f,
    }
},

new Cloak() {
    name = "Faranji Cloak",
    tech = 7,
    size = 72,
    elec = 36,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Essence",
    tech = 8,
    size = 73,
    elec = 33,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Essence+",
    tech = 8,
    size = 76,
    elec = 30,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "KoQuii qii",
    tech = 8,
    size = 35,
    elec = 72,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Opal Overcoat",
    tech = 8,
    size = 49,
    elec = 84,
    multipliers = new() {
        //speed = 0.07f,
        //radar = 0.25f,
    }
},

new Cloak() {
    name = "Paxian Coat",
    tech = 8,
    size = 23,
    elec = 21,
    multipliers = new() {
        //radar = 0.3f,
    }
},

new Cloak() {
    name = "Bule Cloak",
    tech = 9,
    size = 86,
    elec = 72,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Cloaking Amplifier",
    tech = 9,
    size = 2,
    elec = 1,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Shrouding Channeler",
    tech = 9,
    size = 41,
    elec = 81,
    multipliers = new() {
        shield = 0.05f,
    }
},

new Cloak() {
    name = "Dimension Collapse",
    tech = 10,
    size = 95,
    elec = 98,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Dimension Collapse+",
    tech = 10,
    size = 96,
    elec = 86,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Santa's Elven Cloak",
    tech = 10,
    size = 87,
    elec = 50,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Shade's Cloak",
    tech = 10,
    size = 53,
    elec = 47,
    multipliers = new() {
        //visibility = -0.05f,
    }
},

new Cloak() {
    name = "Sliver",
    tech = 10,
    size = 76,
    elec = 35,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Sliver+",
    tech = 10,
    size = 78,
    elec = 31,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "UrQa KoQuii",
    tech = 10,
    size = 39,
    elec = 82,
    multipliers = new() {
        damage = 0.02f,
    }
},

new Cloak() {
    name = "Faranji Dark",
    tech = 11,
    size = 73,
    elec = 63,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Leopard Sheath",
    tech = 12,
    size = 34,
    elec = 53,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Mzungu Cloak",
    tech = 12,
    size = 150,
    elec = 92,
    multipliers = new() {
        critChance = 0.1f,
    }
},

new Cloak() {
    name = "Paxian Cloak",
    tech = 12,
    size = 29,
    elec = 29,
    multipliers = new() {
        //radar = 0.4f,
    }
},

new Cloak() {
    name = "Vazaha Gloom",
    tech = 13,
    size = 113,
    elec = 95,
    multipliers = new() {
        //speed = 0.08f,
    }
},

new Cloak() {
    name = "Faranji Dimness 1",
    tech = 14,
    size = 23,
    elec = 12,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Ghostback",
    tech = 15,
    size = 121,
    elec = 74,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Ghostback+",
    tech = 15,
    size = 119,
    elec = 63,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Faranji Dimness 2",
    tech = 16,
    size = 52,
    elec = 28,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Paxian Cape",
    tech = 16,
    size = 10,
    elec = 28,
    multipliers = new() {
        //radar = 0.5f,
    }
},

new Cloak() {
    name = "Serious Shrouding Channeler",
    tech = 16,
    size = 67,
    elec = 130,
    multipliers = new() {
        shield = 0.1f,
    }
},

new Cloak() {
    name = "Bule Obscuration 1",
    tech = 17,
    size = 203,
    elec = 176,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Bule Obscuration 2",
    tech = 18,
    size = 283,
    elec = 246,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Bule Abadi Cloak",
    tech = 19,
    size = 72,
    elec = 66,
    multipliers = new() {
        //visibility = -0.1f,
    }
},

new Cloak() {
    name = "Bule Obscuration 3",
    tech = 19,
    size = 369,
    elec = 322,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "KoQuii Qua",
    tech = 19,
    size = 59,
    elec = 193,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Levasseur's Eyepatch",
    tech = 19,
    size = 18,
    elec = 116,
    multipliers = new() {
        firingCooldownDivider = 0.03f,
        //speed = 0.05f,
        //radar = -0.33f,
    }
},

new Cloak() {
    name = "Absent",
    tech = 20,
    size = 82,
    elec = 100,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Hermes Tattered Cape",
    tech = 20,
    size = 42,
    elec = 139,
    multipliers = new() {
        //speed = 0.02f,
        ////weight = -0.05f,
    }
},

new Cloak() {
    name = "Panther Darkness",
    tech = 20,
    size = 30,
    elec = 67,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Primal Panther Darkness",
    tech = 20,
    size = 32,
    elec = 77,
    multipliers = new() {
        hostility = -0.15f,
    }
},

new Cloak() {
    name = "Regenerative Cloak",
    tech = 20,
    size = 168,
    elec = 171,
    multipliers = new() {
        shieldRegen = 0.25f,
    }
},

new Cloak() {
    name = "Titan Cloak",
    tech = 20,
    size = 217,
    elec = 134,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Titan Cloak+",
    tech = 20,
    size = 224,
    elec = 120,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Unholy Darkness",
    tech = 20,
    size = 21,
    elec = 102,
    multipliers = new() {
        hostility = -0.2f,
    }
},

new Cloak() {
    name = "UrQa KoQuii Qa",
    tech = 20,
    size = 66,
    elec = 103,
    multipliers = new() {
        damage = 0.04f,
    }
},

new Cloak() {
    name = "Dark Phase Shift Cloak",
    tech = 21,
    size = 35,
    elec = 285,
    multipliers = new() {
        shieldRegen = -0.1f,
        //speed = 0.02f,
        resistances = 0.15f,
    }
},

new Cloak() {
    name = "Hermes Black Cape",
    tech = 21,
    size = 55,
    elec = 155,
    multipliers = new() {
        //speed = 0.04f,
        ////weight = -0.1f,
    }
},

new Cloak() {
    name = "Hermes Black Cloak",
    tech = 21,
    size = 142,
    elec = 171,
    multipliers = new() {
        //speed = 0.04f,
        ////weight = -0.2f,
    }
},

new Cloak() {
    name = "Hermes Quicksilver Black Cape",
    tech = 21,
    size = 69,
    elec = 180,
    multipliers = new() {
        //speed = 0.08f,
        ////weight = -0.1f,
    }
},

new Cloak() {
    name = "Hermes Quicksilver Black Cloak",
    tech = 21,
    size = 161,
    elec = 196,
    multipliers = new() {
        //speed = 0.08f,
        ////weight = -0.2f,
    }
},

new Cloak() {
    name = "Hermes Tapered Black Cape",
    tech = 21,
    size = 27,
    elec = 134,
    multipliers = new() {
        //speed = 0.04f,
        ////weight = -0.1f,
    }
},

new Cloak() {
    name = "Mercury Quicksilver Ebony Cape",
    tech = 21,
    size = 75,
    elec = 180,
    multipliers = new() {
        //speed = 0.08f,
        ////weight = -0.1f,
    }
},

new Cloak() {
    name = "Mercury Quicksilver Ebony Cloak",
    tech = 21,
    size = 177,
    elec = 196,
    multipliers = new() {
        //speed = 0.08f,
        ////weight = -0.2f,
    }
},

new Cloak() {
    name = "Mercury Tapered Ebony Cape",
    tech = 21,
    size = 30,
    elec = 134,
    multipliers = new() {
        //speed = 0.04f,
        ////weight = -0.1f,
    }
},

new Cloak() {
    name = "Quantum Identity Refractor",
    tech = 21,
    size = 102,
    elec = 167,
    multipliers = new() {
        damage = 0.1f,
        //speed = 0.02f,
        critChance = 0.02f,
    }
},

new Cloak() {
    name = "Twisted Blaster Cloak",
    tech = 21,
    size = 80,
    elec = 118,
    multipliers = new() {
        shieldRegen = 0.1f,
        energyUseMultiplier = -0.01f,
    }
},

new Cloak() {
    name = "Twisted Obliteration Cloak",
    tech = 21,
    size = 40,
    elec = 132,
    multipliers = new() {
        damage = 0.02f,
        //speed = 0.1f,
    }
},

new Cloak() {
    name = "Delquadrikamdon's Disguise",
    tech = 22,
    size = 184,
    elec = 525,
    multipliers = new() {
        damage = 0.15f,
        firingCooldownDivider = -0.05f,
        range = 0.1f,
    }
},

new Cloak() {
    name = "Paxian Concealer",
    tech = 22,
    size = 131,
    elec = 135,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new Cloak() {
    name = "Perilous Concealing",
    tech = 22,
    size = 66,
    elec = 176,
    multipliers = new() {
        damage = 0.05f,
        //radar = 0.25f,
    }
},

new Cloak() {
    name = "Perilous Shrouding",
    tech = 22,
    size = 21,
    elec = 144,
    multipliers = new() {
        damage = 0.05f,
        firingCooldownDivider = 0.05f,
        resistances = 0.05f,
    }
},

new Cloak() {
    name = "Rajanicara Misa",
    tech = 22,
    size = 94,
    elec = 156,
    multipliers = new() {
        critDamage = 0.1f,
    }
},

new Cloak() {
    name = "Rajanicaragupta Misa",
    tech = 22,
    size = 101,
    elec = 196,
    multipliers = new() {
        damage = 0.05f,
        critDamage = 0.15f,
    }
},

new Cloak() {
    name = "Twisted Eradicator Cloak",
    tech = 22,
    size = 48,
    elec = 153,
    multipliers = new() {
        damage = 0.05f,
        //speed = 0.1f,
    }
},

new Cloak() {
    name = "Twisted Mechanical Cloak",
    tech = 22,
    size = 97,
    elec = 136,
    multipliers = new() {
        shieldRegen = 0.15f,
        energyUseMultiplier = -0.01f,
    }
},

new Cloak() {
    name = "UrQa KoQuii Qa'ik",
    tech = 22,
    size = 16,
    elec = 141,
    multipliers = new() {
        resistances = 0.05f,
        critChance = 0.05f,
    }
},

new Cloak() {
    name = "BZP-3000 Cloak",
    tech = 23,
    size = 150,
    elec = 252,
    multipliers = new() {
        energyUseMultiplier = 0.05f,
        critChance = 0.15f,
    }
},

new Cloak() {
    name = "Incorporeal Sheath",
    tech = 23,
    size = 340,
    elec = 414,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new Cloak() {
    name = "LMD-800 Cloak",
    tech = 23,
    size = 49,
    elec = 143,
    multipliers = new() {
        range = -0.1f,
        //tracking = 0.35f,
    }
},

new Cloak() {
    name = "Masala's Mantle",
    tech = 23,
    size = 113,
    elec = 187,
    multipliers = new() {
        //speed = 0.08f,
        critChance = 0.12f,
    }
},

new Cloak() {
    name = "Masala's Robe",
    tech = 23,
    size = 113,
    elec = 191,
    multipliers = new() {
        range = 0.25f,
        critChance = 0.07f,
    }
},

new Cloak() {
    name = "Partisan's Sheath",
    tech = 23,
    size = 113,
    elec = 187,
    multipliers = new() {
        shieldRegen = 0.25f,
        energyUseMultiplier = -0.05f,
    }
},

new Cloak() {
    name = "Partisan's Veil",
    tech = 23,
    size = 113,
    elec = 198,
    multipliers = new() {
        resistances = 0.05f,
        //tractorPower = 0.15f,
    }
},

new Cloak() {
    name = "Total Eclipse Obscurer",
    tech = 23,
    size = 310,
    elec = 377,
    multipliers = new() {
        //tracking = -0.1f,
        critChance = 0.07f,
        critDamage = 0.15f,
    }
}
        };
        public static List<Overloader> overloaders = new() {
            new Overloader() {
                name = "Damaged Volcom Mod",
                tech = 0,
                size = 6,
                elec = 0,
                multipliers = new() {
                    damage = 0.05f,
                    firingCooldownDivider = -0.05f,
                    range = -0.02f,
                }
            },

            new Overloader() {
                name = "Outlaw's Volcom Mods",
                tech = 0,
                size = 6,
                elec = 0,
                multipliers = new() {
                    damage = 0.03f,
                }
            },

            new Overloader() {
                name = "Overloader Basic",
                tech = 0,
                size = 6,
                elec = 25,
                multipliers = new() {
                    damage = 0.12f,
                }
            },

            new Overloader() {
                name = "Overloader Stable 1",
                tech = 0,
                size = 6,
                elec = 0,
                multipliers = new() {
                    damage = 0.04f,
                    firingCooldownDivider = -0.04f,
                }
            },

            new Overloader() {
                name = "Prismatica's Mod",
                tech = 0,
                size = 6,
                elec = 0,
                multipliers = new() {
                    damage = 0.1f,
                    firingCooldownDivider = -0.15f,
                }
            },

            new Overloader() {
                name = "Nexus Scope",
                tech = 1,
                size = 8,
                elec = 0,
                multipliers = new() {
                    range = 0.08f,
                }
            },

            new Overloader() {
                name = "Nexus Fast Trigger",
                tech = 2,
                size = 10,
                elec = 0,
                multipliers = new() {
                    damage = 0.01f,
                    firingCooldownDivider = 0.1f,
                }
            },

            new Overloader() {
                name = "Overloader Projection",
                tech = 2,
                size = 10,
                elec = 10,
                multipliers = new() {
                    damage = -0.03f,
                    range = 0.3f,
                }
            },

            new Overloader() {
                name = "Frost Overloader",
                tech = 3,
                size = 12,
                elec = 0,
                multipliers = new() {
                    damage = 0.01f,
                    firingCooldownDivider = 0.05f,
                    //tracking = 0.15f,
                }
            },

            new Overloader() {
                name = "Nexus Power Cells",
                tech = 3,
                size = 12,
                elec = 0,
                multipliers = new() {
                    damage = 0.06f,
                }
            },

            new Overloader() {
                name = "Nexus Wonder all in One",
                tech = 3,
                size = 12,
                elec = 0,
                multipliers = new() {
                    damage = 0.03f,
                    firingCooldownDivider = 0.04f,
                    range = 0.04f,
                }
            },

            new Overloader() {
                name = "Blue Overloader Alpha",
                tech = 4,
                size = 14,
                elec = 0,
                multipliers = new() {
                    damage = 0.06f,
                }
            },

            new Overloader() {
                name = "Celestica's Mod",
                tech = 4,
                size = 14,
                elec = 0,
                multipliers = new() {
                    damage = 0.12f,
                    firingCooldownDivider = -0.1f,
                }
            },

            new Overloader() {
                name = "Crusher's Special Modifications",
                tech = 4,
                size = 14,
                elec = 0,
                multipliers = new() {
                    damage = 0.02f,
                    range = 0.1f,
                    critChance = 0.03f,
                }
            },

            new Overloader() {
                name = "Rime Overloader",
                tech = 4,
                size = 14,
                elec = 0,
                multipliers = new() {
                    damage = 0.08f,
                }
            },

            new Overloader() {
                name = "Berserker Way",
                tech = 5,
                size = 16,
                elec = 0,
                multipliers = new() {
                    damage = 0.23f,
                    range = -0.3f,
                }
            },

            new Overloader() {
                name = "Crazy Option",
                tech = 5,
                size = 16,
                elec = 0,
                multipliers = new() {
                    damage = 0.08f,
                    firingCooldownDivider = 0.02f,
                }
            },

            new Overloader() {
                name = "Neutralizing Focuser",
                tech = 5,
                size = 16,
                elec = 0,
                multipliers = new() {
                    firingCooldownDivider = 0.23f,
                }
            },

            new Overloader() {
                name = "Offensive Drone Ops Tinkerer",
                tech = 5,
                size = 16,
                elec = 0,
                multipliers = new() {
                    damage = 0.08f,
                    range = 0.03f,
                }
            },

            new Overloader() {
                name = "Overloader Rapid",
                tech = 5,
                size = 16,
                elec = 17,
                multipliers = new() {
                    damage = -0.02f,
                    firingCooldownDivider = 0.4f,
                }
            },

            new Overloader() {
                name = "Overloader Stable 2",
                tech = 5,
                size = 16,
                elec = 0,
                multipliers = new() {
                    damage = 0.08f,
                    firingCooldownDivider = -0.05f,
                    range = 0.08f,
                }
            },

            new Overloader() {
                name = "Precision Attenuator",
                tech = 5,
                size = 16,
                elec = 0,
                multipliers = new() {
                    damage = 0.05f,
                    critChance = 0.01f,
                    critDamage = 0.1f,
                }
            },

            new Overloader() {
                name = "Sniper Stabilitron",
                tech = 5,
                size = 16,
                elec = 0,
                multipliers = new() {
                    damage = 0.03f,
                    range = 0.15f,
                }
            },

            new Overloader() {
                name = "Targeting Focuser",
                tech = 5,
                size = 16,
                elec = 0,
                multipliers = new() {
                    firingCooldownDivider = 0.08f,
                    range = 0.1f,
                    //tracking = 0.1f,
                }
            },

            new Overloader() {
                name = "Transference Economizer",
                tech = 5,
                size = 16,
                elec = 0,
                multipliers = new() {
                    damage = 0.03f,
                    range = 0.05f,
                    transferenceEfficiency = 0.05f,
                }
            },

            new Overloader() {
                name = "Transference Targeter",
                tech = 5,
                size = 16,
                elec = 0,
                multipliers = new() {
                    damage = -0.08f,
                    firingCooldownDivider = 0.02f,
                    range = 0.06f,
                    transferencePower = 0.4f,
                }
            },

            new Overloader() {
                name = "Cannon Mod",
                tech = 6,
                size = 19,
                elec = 0,
                multipliers = new() {
                    damage = -0.09f,
                    firingCooldownDivider = 0.25f,
                    range = 0.25f,
                }
            },

            new Overloader() {
                name = "Heated Overloader",
                tech = 6,
                size = 19,
                elec = 0,
                multipliers = new() {
                    damage = 0.11f,
                    firingCooldownDivider = -0.1f,
                    range = 0.1f,
                }
            },

            new Overloader() {
                name = "Engineer Drone Controller",
                tech = 7,
                size = 21,
                elec = 0,
                multipliers = new() {
                    damage = 0.01f,
                    range = 0.3f,
                }
            },

            new Overloader() {
                name = "Vulcanite Fire",
                tech = 7,
                size = 21,
                elec = 0,
                multipliers = new() {
                    damage = 0.25f,
                    range = -0.25f,
                }
            },

            new Overloader() {
                name = "Banu Urk'qi'qii",
                tech = 8,
                size = 24,
                elec = 0,
                multipliers = new() {
                    damage = 0.14f,
                }
            },

            new Overloader() {
                name = "Overloader Smooth",
                tech = 8,
                size = 24,
                elec = 10,
                multipliers = new() {
                    damage = 0.09f,
                    firingCooldownDivider = 0.07f,
                    range = 0.07f,
                }
            },

            new Overloader() {
                name = "Berserker Method",
                tech = 10,
                size = 30,
                elec = 0,
                multipliers = new() {
                    damage = 0.37f,
                    range = -0.4f,
                }
            },

            new Overloader() {
                name = "Crazy Controls",
                tech = 10,
                size = 30,
                elec = 0,
                multipliers = new() {
                    damage = 0.13f,
                    firingCooldownDivider = 0.04f,
                }
            },

            new Overloader() {
                name = "Neutralizing Focusator",
                tech = 10,
                size = 30,
                elec = 0,
                multipliers = new() {
                    firingCooldownDivider = 0.38f,
                }
            },

            new Overloader() {
                name = "Offensive Drone Ops Manager",
                tech = 10,
                size = 30,
                elec = 0,
                multipliers = new() {
                    damage = 0.12f,
                    range = 0.09f,
                }
            },

            new Overloader() {
                name = "Overloader Stable 3",
                tech = 10,
                size = 30,
                elec = 0,
                multipliers = new() {
                    damage = -0.03f,
                    firingCooldownDivider = 0.45f,
                }
            },

            new Overloader() {
                name = "Precision Precizor",
                tech = 10,
                size = 30,
                elec = 0,
                multipliers = new() {
                    damage = 0.08f,
                    critChance = 0.03f,
                    critDamage = 0.15f,
                }
            },

            new Overloader() {
                name = "Sniper Stabilizator",
                tech = 10,
                size = 30,
                elec = 0,
                multipliers = new() {
                    damage = 0.06f,
                    range = 0.25f,
                }
            },

            new Overloader() {
                name = "Targeting Scanners",
                tech = 10,
                size = 30,
                elec = 0,
                multipliers = new() {
                    firingCooldownDivider = 0.15f,
                    range = 0.15f,
                    //tracking = 0.15f,
                }
            },

            new Overloader() {
                name = "Transference Concentrator",
                tech = 10,
                size = 30,
                elec = 0,
                multipliers = new() {
                    damage = -0.07f,
                    firingCooldownDivider = 0.04f,
                    range = 0.1f,
                    transferencePower = 0.5f,
                }
            },

            new Overloader() {
                name = "Transference Qualitator",
                tech = 10,
                size = 30,
                elec = 0,
                multipliers = new() {
                    damage = 0.03f,
                    range = 0.1f,
                    transferenceEfficiency = 0.1f,
                }
            },

            new Overloader() {
                name = "Mythic Celestica's Mod",
                tech = 11,
                size = 33,
                elec = 0,
                multipliers = new() {
                    damage = 0.21f,
                }
            },

            new Overloader() {
                name = "Overloader Dastardly",
                tech = 11,
                size = 33,
                elec = 35,
                multipliers = new() {
                    damage = 0.39f,
                    firingCooldownDivider = -0.05f,
                    range = -0.2f,
                }
            },

            new Overloader() {
                name = "Elephant Modifications",
                tech = 13,
                size = 39,
                elec = 0,
                multipliers = new() {
                    damage = -0.03f,
                    range = 0.2f,
                    transferenceEfficiency = 0.2f,
                }
            },

            new Overloader() {
                name = "Emergency Core Cooling System",
                tech = 13,
                size = 39,
                elec = 35,
                multipliers = new() {
                    damage = 0.4f,
                    firingCooldownDivider = -0.1f,
                }
            },

            new Overloader() {
                name = "Overloader Stable 4",
                tech = 13,
                size = 39,
                elec = 0,
                multipliers = new() {
                    damage = 0.09f,
                    firingCooldownDivider = -0.12f,
                    range = 0.4f,
                }
            },

            new Overloader() {
                name = "Tiger Modifications",
                tech = 13,
                size = 39,
                elec = 0,
                multipliers = new() {
                    damage = 0.25f,
                    firingCooldownDivider = -0.1f,
                    range = -0.05f,
                }
            },

            new Overloader() {
                name = "Overloader Subtle",
                tech = 14,
                size = 42,
                elec = 5,
                multipliers = new() {
                    damage = 0.1f,
                    firingCooldownDivider = 0.1f,
                    range = 0.1f,
                }
            },

            new Overloader() {
                name = "Turtle's Shell",
                tech = 14,
                size = 42,
                elec = 0,
                multipliers = new() {
                    damage = -0.21f,
                    transferencePower = 0.5f,
                    transferenceEfficiency = 0.2f,
                }
            },

            new Overloader() {
                name = "Crazy Settings",
                tech = 15,
                size = 45,
                elec = 0,
                multipliers = new() {
                    damage = 0.19f,
                    firingCooldownDivider = 0.05f,
                }
            },

            new Overloader() {
                name = "Emergency Shield Reconstructor",
                tech = 15,
                size = 45,
                elec = 25,
                multipliers = new() {
                    damage = -0.33f,
                    firingCooldownDivider = 0.45f,
                    transferencePower = 1.4f,
                }
            },

            new Overloader() {
                name = "Neutralizing Focalizator",
                tech = 15,
                size = 45,
                elec = 0,
                multipliers = new() {
                    damage = -0.01f,
                    firingCooldownDivider = 0.53f,
                }
            },

            new Overloader() {
                name = "Offensive Drone Ops Configurator",
                tech = 15,
                size = 45,
                elec = 0,
                multipliers = new() {
                    damage = 0.16f,
                    range = 0.13f,
                }
            },

            new Overloader() {
                name = "Precision Accurator",
                tech = 15,
                size = 45,
                elec = 0,
                multipliers = new() {
                    damage = 0.11f,
                    critChance = 0.05f,
                    critDamage = 0.2f,
                }
            },

            new Overloader() {
                name = "Sniper Stabilizer",
                tech = 15,
                size = 45,
                elec = 0,
                multipliers = new() {
                    damage = 0.08f,
                    range = 0.35f,
                }
            },

            new Overloader() {
                name = "Targeting Computer",
                tech = 15,
                size = 45,
                elec = 0,
                multipliers = new() {
                    damage = 0.01f,
                    firingCooldownDivider = 0.22f,
                    range = 0.2f,
                    //tracking = 0.2f,
                }
            },

            new Overloader() {
                name = "Transference Efficienator",
                tech = 15,
                size = 45,
                elec = 0,
                multipliers = new() {
                    damage = 0.04f,
                    range = 0.15f,
                    transferenceEfficiency = 0.15f,
                }
            },

            new Overloader() {
                name = "Transference Focusor",
                tech = 15,
                size = 45,
                elec = 0,
                multipliers = new() {
                    damage = -0.06f,
                    firingCooldownDivider = 0.07f,
                    range = 0.13f,
                    transferencePower = 0.6f,
                }
            },

            new Overloader() {
                name = "Latis Recta's Modifications",
                tech = 16,
                size = 49,
                elec = 0,
                multipliers = new() {
                    damage = 0.09f,
                    firingCooldownDivider = 0.25f,
                    range = 0.1f,
                    critChance = 0.05f,
                }
            },

            new Overloader() {
                name = "Orca's Teeth",
                tech = 16,
                size = 49,
                elec = 0,
                multipliers = new() {
                    damage = 0.24f,
                    range = 0.15f,
                }
            },

            new Overloader() {
                name = "Overloader Stable 5",
                tech = 16,
                size = 49,
                elec = 0,
                multipliers = new() {
                    damage = 0.39f,
                    firingCooldownDivider = -0.25f,
                    range = -0.08f,
                }
            },

            new Overloader() {
                name = "Reaver's Rage",
                tech = 16,
                size = 49,
                elec = 0,
                multipliers = new() {
                    damage = 0.3f,
                    firingCooldownDivider = -0.22f,
                    range = 0.12f,
                }
            },

            new Overloader() {
                name = "Judicators Overloader",
                tech = 17,
                size = 52,
                elec = 25,
                multipliers = new() {
                    damage = 0.33f,
                    firingCooldownDivider = -0.2f,
                    range = 0.2f,
                    hostility = -0.25f,
                }
            },

            new Overloader() {
                name = "Overloader King",
                tech = 17,
                size = 52,
                elec = 17,
                multipliers = new() {
                    damage = 0.19f,
                    range = 0.2f,
                }
            },

            new Overloader() {
                name = "Levasseur's Overloader",
                tech = 19,
                size = 59,
                elec = 64,
                multipliers = new() {
                    damage = 0.6f,
                    firingCooldownDivider = 0.6f,
                    range = -0.33f,
                    //tracking = -0.33f,
                }
            },

            new Overloader() {
                name = "Overloader Stable 6",
                tech = 19,
                size = 59,
                elec = 0,
                multipliers = new() {
                    damage = -0.01f,
                    firingCooldownDivider = 0.5f,
                    range = 0.2f,
                }
            },

            new Overloader() {
                name = "Particle Acceleration Overloader",
                tech = 19,
                size = 59,
                elec = 25,
                multipliers = new() {
                    damage = -0.04f,
                    firingCooldownDivider = 0.5f,
                    range = 0.55f,
                }
            },

            new Overloader() {
                name = "Testudo's Shell",
                tech = 19,
                size = 59,
                elec = 0,
                multipliers = new() {
                    damage = -0.06f,
                    transferencePower = 0.3f,
                    transferenceEfficiency = 0.2f,
                }
            },

            new Overloader() {
                name = "Anaconda's Venom Injector",
                tech = 20,
                size = 63,
                elec = 25,
                multipliers = new() {
                    damage = 0.26f,
                    firingCooldownDivider = 0.1f,
                    critChance = 0.01f,
                    critDamage = 0.2f,
                }
            },

            new Overloader() {
                name = "Bart's Blasting Agent",
                tech = 20,
                size = 63,
                elec = 55,
                multipliers = new() {
                    damage = 0.71f,
                    firingCooldownDivider = -0.5f,
                    range = 0.5f,
                }
            },

            new Overloader() {
                name = "Bedevere's Blessing",
                tech = 20,
                size = 63,
                elec = 42,
                multipliers = new() {
                    damage = 0.03f,
                    range = 0.3f,
                    //tracking = -0.31f,
                    transferencePower = 0.8f,
                    transferenceEfficiency = 0.16f,
                }
            },

            new Overloader() {
                name = "Brutal Overloader",
                tech = 20,
                size = 63,
                elec = 0,
                multipliers = new() {
                    firingCooldownDivider = 0.4f,
                    critChance = 0.1f,
                }
            },

            new Overloader() {
                name = "Death Warmed Overloader",
                tech = 20,
                size = 63,
                elec = 25,
                multipliers = new() {
                    damage = -0.05f,
                    firingCooldownDivider = 0.6f,
                    range = 0.3f,
                    //tracking = 0.2f,
                    hostility = 0.3f,
                }
            },

            new Overloader() {
                name = "Golagoay Vazaha Monkey Overloader",
                tech = 20,
                size = 63,
                elec = 0,
                multipliers = new() {
                    firingCooldownDivider = -0.2f,
                    range = 0.27f,
                    transferencePower = 0.9f,
                }
            },

            new Overloader() {
                name = "Hephaestus Forged Overloader",
                tech = 20,
                size = 63,
                elec = 25,
                multipliers = new() {
                    damage = 0.87f,
                    firingCooldownDivider = -0.25f,
                }
            },

            new Overloader() {
                name = "Marco's Cooler",
                tech = 20,
                size = 63,
                elec = 25,
                multipliers = new() {
                    damage = 0.36f,
                    range = 0.08f,
                    //tracking = 0.1f,
                }
            },

            new Overloader() {
                name = "Mercurian Modifier",
                tech = 20,
                size = 63,
                elec = 30,
                multipliers = new() {
                    damage = 0.72f,
                    firingCooldownDivider = 0.14f,
                    range = -0.5f,
                }
            },

            new Overloader() {
                name = "Overloader Titan",
                tech = 20,
                size = 63,
                elec = 25,
                multipliers = new() {
                    damage = 0.25f,
                    firingCooldownDivider = -0.1f,
                    range = 0.3f,
                }
            },

            new Overloader() {
                name = "Panther Weapon Overloader",
                tech = 20,
                size = 63,
                elec = 0,
                multipliers = new() {
                    damage = 0.23f,
                    firingCooldownDivider = 0.2f,
                    range = -0.02f,
                }
            },

            new Overloader() {
                name = "Rhino Weapon Overloader",
                tech = 20,
                size = 63,
                elec = 0,
                multipliers = new() {
                    damage = 0.15f,
                    range = 0.15f,
                    transferencePower = 0.3f,
                }
            },

            new Overloader() {
                name = "Silent Death",
                tech = 20,
                size = 63,
                elec = 0,
                multipliers = new() {
                    damage = 0.53f,
                    range = -0.35f,
                }
            },

            new Overloader() {
                name = "Sputty's Eye",
                tech = 20,
                size = 63,
                elec = 25,
                multipliers = new() {
                    damage = 0.28f,
                    firingCooldownDivider = 0.1f,
                    //tracking = 0.3f,
                }
            },

            new Overloader() {
                name = "Swingarm's Hook",
                tech = 20,
                size = 63,
                elec = 35,
                multipliers = new() {
                    damage = 0.62f,
                    firingCooldownDivider = -0.25f,
                    range = -0.25f,
                    //tracking = 0.25f,
                }
            },

            new Overloader() {
                name = "Vigilante's Vice",
                tech = 20,
                size = 63,
                elec = 25,
                multipliers = new() {
                    damage = 0.2f,
                    firingCooldownDivider = 0.1f,
                    range = 0.35f,
                }
            },

            new Overloader() {
                name = "Zebra Weapon Overloader",
                tech = 20,
                size = 63,
                elec = 0,
                multipliers = new() {
                    damage = 0.31f,
                    firingCooldownDivider = -0.06f,
                    range = 0.05f,
                }
            },

            new Overloader() {
                name = "Buzzing Oscillator",
                tech = 21,
                size = 67,
                elec = 0,
                multipliers = new() {
                    damage = 0.39f,
                    firingCooldownDivider = -0.25f,
                    range = 0.1f,
                }
            },

            new Overloader() {
                name = "Dark Overloader",
                tech = 21,
                size = 67,
                elec = 0,
                multipliers = new() {
                    damage = 0.32f,
                    firingCooldownDivider = -0.1f,
                    range = 0.1f,
                }
            },

            new Overloader() {
                name = "Glass Overloader",
                tech = 21,
                size = 67,
                elec = 35,
                multipliers = new() {
                    damage = 0.55f,
                    firingCooldownDivider = 0.5f,
                    range = -0.15f,
                    hostility = 0.3f,
                }
            },

            new Overloader() {
                name = "Green Battleship Overloader",
                tech = 21,
                size = 67,
                elec = 25,
                multipliers = new() {
                    damage = 0.35f,
                    firingCooldownDivider = -0.25f,
                    range = 0.5f,
                    hostility = 0.1f,
                }
            },

            new Overloader() {
                name = "Hermes Delirium Tremens",
                tech = 21,
                size = 67,
                elec = 17,
                multipliers = new() {
                    damage = 0.05f,
                    firingCooldownDivider = 0.65f,
                    range = 0.1f,
                }
            },

            new Overloader() {
                name = "Hermes Power Punch",
                tech = 21,
                size = 67,
                elec = 30,
                multipliers = new() {
                    damage = 0.47f,
                    firingCooldownDivider = -0.2f,
                    range = 0.1f,
                }
            },

            new Overloader() {
                name = "Jury Rigging of Hephaestus",
                tech = 21,
                size = 67,
                elec = 25,
                multipliers = new() {
                    damage = -0.25f,
                    firingCooldownDivider = 1.0f,
                    range = 1.0f,
                }
            },

            new Overloader() {
                name = "Kidd's Volatile Wrath",
                tech = 21,
                size = 67,
                elec = 35,
                multipliers = new() {
                    damage = 0.43f,
                    firingCooldownDivider = -0.15f,
                    range = 0.1f,
                }
            },

            new Overloader() {
                name = "Kidd's Wrath",
                tech = 21,
                size = 67,
                elec = 0,
                multipliers = new() {
                    damage = 0.37f,
                    firingCooldownDivider = -0.2f,
                    range = 0.05f,
                }
            },

            new Overloader() {
                name = "Lady Marvin's Fractured Amplifier",
                tech = 21,
                size = 1,
                elec = 0,
                multipliers = new() {
                    damage = 0.5f,
                    firingCooldownDivider = 2.25f,
                    range = -0.5f,
                    hostility = -0.42f,
                }
            },

            new Overloader() {
                name = "Lady Melvin's Shattered Aegis",
                tech = 21,
                size = 1,
                elec = 0,
                multipliers = new() {
                    damage = 0.85f,
                    firingCooldownDivider = -0.25f,
                    range = 0.5f,
                    hostility = 6.66f,
                }
            },

            new Overloader() {
                name = "Ocelli Modification",
                tech = 21,
                size = 67,
                elec = 0,
                multipliers = new() {
                    damage = 0.19f,
                    firingCooldownDivider = -0.15f,
                    range = 0.5f,
                    //tracking = 0.15f,
                }
            },

            new Overloader() {
                name = "Rage of Ares",
                tech = 21,
                size = 67,
                elec = 42,
                multipliers = new() {
                    damage = 0.31f,
                    firingCooldownDivider = 0.5f,
                    range = 0.5f,
                    //tracking = -0.25f,
                }
            },

            new Overloader() {
                name = "Strength of Poseidon",
                tech = 21,
                size = 67,
                elec = 25,
                multipliers = new() {
                    damage = 0.62f,
                    critChance = -0.1f,
                }
            },

            new Overloader() {
                name = "Telendo Overloader",
                tech = 21,
                size = 67,
                elec = 25,
                multipliers = new() {
                    damage = 0.01f,
                    firingCooldownDivider = 0.6f,
                    range = 0.2f,
                    //tracking = 0.3f,
                }
            },

            new Overloader() {
                name = "Twisted Death Overloader",
                tech = 21,
                size = 67,
                elec = 0,
                multipliers = new() {
                    damage = 0.31f,
                    range = -0.1f,
                }
            },

            new Overloader() {
                name = "Undead Narwhal's Pointy Horn",
                tech = 21,
                size = 67,
                elec = 0,
                multipliers = new() {
                    damage = 0.29f,
                    range = 0.05f,
                }
            },

            new Overloader() {
                name = "Wrath of Zeus",
                tech = 21,
                size = 67,
                elec = 42,
                multipliers = new() {
                    damage = 0.43f,
                    range = 0.7f,
                    //tracking = -0.25f,
                }
            },

            new Overloader() {
                name = "Crazy Specifications",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = 0.29f,
                    firingCooldownDivider = 0.3f,
                    range = 0.15f,
                }
            },

            new Overloader() {
                name = "Divine Overloader",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = 0.21f,
                    firingCooldownDivider = 0.25f,
                }
            },

            new Overloader() {
                name = "Frenzied Presence",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = 0.71f,
                    range = -0.55f,
                }
            },

            new Overloader() {
                name = "Isvasa Kostha",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = 0.03f,
                    range = 0.25f,
                    critDamage = 0.5f,
                }
            },

            new Overloader() {
                name = "Lockdown Protocol",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = 0.15f,
                    range = 0.2f,
                }
            },

            new Overloader() {
                name = "Neutralizing Scanner",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = -0.03f,
                    firingCooldownDivider = 0.75f,
                    range = -0.03f,
                }
            },

            new Overloader() {
                name = "Perilous Offensive Modifier",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = 0.11f,
                    firingCooldownDivider = 0.35f,
                    range = 0.1f,
                }
            },

            new Overloader() {
                name = "Perilous Offensive Overloader",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = 0.1f,
                    firingCooldownDivider = 0.3f,
                    range = 0.1f,
                }
            },

            new Overloader() {
                name = "Perilous Quickened Modifier",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = 0.02f,
                    firingCooldownDivider = 0.7f,
                    range = 0.2f,
                    critChance = -0.05f,
                }
            },

            new Overloader() {
                name = "Perilous Quickened Overloader",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = 0.06f,
                    firingCooldownDivider = 0.6f,
                    range = 0.1f,
                    critChance = -0.05f,
                }
            },

            new Overloader() {
                name = "Perilous Rejigging Modifier",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = -0.14f,
                    range = 0.1f,
                    transferenceEfficiency = 0.5f,
                }
            },

            new Overloader() {
                name = "Perilous Rejigging Overloader",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = -0.14f,
                    range = 0.1f,
                    transferenceEfficiency = 0.45f,
                }
            },

            new Overloader() {
                name = "Perilous Supportive Modifier",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = -0.1f,
                    firingCooldownDivider = 0.4f,
                    transferencePower = 0.8f,
                }
            },

            new Overloader() {
                name = "Perilous Supportive Overloader",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = -0.1f,
                    firingCooldownDivider = 0.35f,
                    transferencePower = 0.7f,
                }
            },

            new Overloader() {
                name = "Precision Pinpointer",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = 0.27f,
                    firingCooldownDivider = -0.2f,
                    critChance = 0.05f,
                    critDamage = 0.3f,
                }
            },

            new Overloader() {
                name = "Stabilizing Coil",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = 0.32f,
                    firingCooldownDivider = -0.2f,
                    range = 0.4f,
                    //tracking = -0.25f,
                }
            },

            new Overloader() {
                name = "Strontium Overloader",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = -0.01f,
                    firingCooldownDivider = 0.5f,
                    range = 0.2f,
                    //tracking = 0.25f,
                }
            },

            new Overloader() {
                name = "Targeting Mainframe",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = -0.11f,
                    firingCooldownDivider = 0.42f,
                    range = 0.42f,
                    //tracking = 0.42f,
                }
            },

            new Overloader() {
                name = "Transference Optimizer",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = -0.06f,
                    firingCooldownDivider = -0.2f,
                    range = 0.15f,
                    transferenceEfficiency = 0.5f,
                }
            },

            new Overloader() {
                name = "Unstable Offensive Overloader",
                tech = 22,
                size = 71,
                elec = 55,
                multipliers = new() {
                    damage = 0.19f,
                    firingCooldownDivider = 0.45f,
                    range = 0.1f,
                }
            },

            new Overloader() {
                name = "Unstable Quickened Overloader",
                tech = 22,
                size = 71,
                elec = 55,
                multipliers = new() {
                    damage = -0.09f,
                    firingCooldownDivider = 0.9f,
                    range = 0.3f,
                    critChance = 0.1f,
                }
            },

            new Overloader() {
                name = "Unstable Supportive Overloader",
                tech = 22,
                size = 71,
                elec = 55,
                multipliers = new() {
                    firingCooldownDivider = 0.5f,
                    range = 0.1f,
                    transferencePower = 0.6f,
                }
            },

            new Overloader() {
                name = "UrQa Ukuk'qa",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = -0.04f,
                    firingCooldownDivider = 0.33f,
                    range = 0.58f,
                    critChance = 0.03f,
                }
            },

            new Overloader() {
                name = "Zarkara Kostha",
                tech = 22,
                size = 71,
                elec = 0,
                multipliers = new() {
                    damage = 0.07f,
                    firingCooldownDivider = 0.4f,
                    range = 0.15f,
                }
            },

            new Overloader() {
                name = "Aberrant Defocusizing Overloader",
                tech = 23,
                size = 75,
                elec = 0,
                multipliers = new() {
                    damage = 1.06f,
                    firingCooldownDivider = 0.5f,
                    //tracking = -0.67f,
                    critChance = -0.35f,
                    critDamage = -0.35f,
                }
            },

            new Overloader() {
                name = "Fallen Designator",
                tech = 23,
                size = 75,
                elec = 25,
                multipliers = new() {
                    damage = 0.3f,
                    firingCooldownDivider = -0.1f,
                    range = 0.2f,
                    critChance = 0.1f,
                }
            },

            new Overloader() {
                name = "Glamorous Rejuvenating Curative Troche",
                tech = 23,
                size = 75,
                elec = 55,
                multipliers = new() {
                    damage = 0.08f,
                    range = 0.2f,
                    //tracking = 0.35f,
                    transferencePower = 1.0f,
                }
            },

            new Overloader() {
                name = "Luminous Vexating Potentiation Analyzer",
                tech = 23,
                size = 75,
                elec = 55,
                multipliers = new() {
                    damage = 0.88f,
                    firingCooldownDivider = 0.7f,
                    range = -0.33f,
                    //tracking = -0.33f,
                }
            },

            new Overloader() {
                name = "Lustrous Corporeal Projection Mechanism",
                tech = 23,
                size = 75,
                elec = 25,
                multipliers = new() {
                    damage = 0.15f,
                    range = 0.45f,
                    //tracking = 0.65f,
                }
            },

            new Overloader() {
                name = "Redbeard's Tricks",
                tech = 23,
                size = 75,
                elec = 25,
                multipliers = new() {
                    damage = 0.25f,
                    firingCooldownDivider = 0.25f,
                    hostility = 0.1f,
                    critChance = 0.15f,
                    critDamage = 0.3f,
                }
            },

            new Overloader() {
                name = "XJQ-5000 Overloader",
                tech = 23,
                size = 75,
                elec = 20,
                multipliers = new() {
                    firingCooldownDivider = 1.0f,
                }
            },

            new Overloader() {
                name = "ZYR-200 Overloader",
                tech = 23,
                size = 75,
                elec = 46,
                multipliers = new() {
                    damage = 0.5f,
                }
            },
        };
        public static List<Augmenter> augmenters = new()
        {
            new() {
    name = "Adv. Minor Defensive Augmenter",
    tech = 1,
    multipliers = new() {
        shield = 0.45f,
        shieldRegen = 0.38f,
    }
},

new() {
    name = "Adv. Minor Invigorating Augmenter",
    tech = 1,
    multipliers = new() {
        energy = 1.2f,
        energyRegen = 0.27f,
    }
},

new() {
    name = "Adv. Minor Marksman Augmenter",
    tech = 1,
    multipliers = new() {
        range = 0.52f,
        //tracking = 0.65f,
    }
},

new() {
    name = "Adv. Minor Monkey Augmenter",
    tech = 1,
    multipliers = new() {
        //thrust = 6.2f,
        //turning = 0.8f,
    }
},

new() {
    name = "Adv. Minor Patrol Augmenter",
    tech = 1,
    multipliers = new() {
        //radar = 2.1f,
        //visibility = -0.63f,
    }
},

new() {
    name = "Adv. Minor Racer Augmenter",
    tech = 1,
    multipliers = new() {
        //speed = 0.2f,
        //docking//speed = 4.0f,
        //thrust = 0.9f,
        //turning = 0.28f,
    }
},

new() {
    name = "Adv. Minor Rage Augmenter",
    tech = 1,
    multipliers = new() {
        damage = 0.18f,
        firingCooldownDivider = 0.36f,
    }
},

new() {
    name = "Adv. Minor Sardine Augmenter",
    tech = 1,
    multipliers = new() {
        //weight = -0.18f,
        //capacity = 0.4f,
    }
},

new() {
    name = "Minor Artillery Augmenter",
    tech = 1,
    multipliers = new() {
        damage = 0.3f,
        firingCooldownDivider = -0.35f,
        range = 0.29f,
        //tracking = 0.2f,
    }
},

new() {
    name = "Minor Assassin Augmenter",
    tech = 1,
    multipliers = new() {
        damage = 0.12f,
        //speed = 0.06f,
        //radar = 0.5f,
        //visibility = -0.33f,
        critDamage = 0.25f,
    }
},

new() {
    name = "Minor Barrage Augmenter",
    tech = 1,
    multipliers = new() {
        energy = 1.3f,
        firingCooldownDivider = 0.3f,
        range = 0.3f,
        //tracking = -0.2f,
    }
},

new() {
    name = "Minor Defender Augmenter",
    tech = 1,
    multipliers = new() {
        shield = 0.4f,
        energyRegen = 0.1f,
        firingCooldownDivider = 0.05f,
        //turning = 0.1f,
        hostility = 0.2f,
        resistances = 0.06f,
    }
},

new() {
    name = "Minor Defensive Augmenter",
    tech = 1,
    multipliers = new() {
        shield = 0.43f,
        shieldRegen = 0.34f,
    }
},

new() {
    name = "Minor Frenzy Augmenter",
    tech = 1,
    multipliers = new() {
        shield = -0.18f,
        shieldRegen = -0.18f,
        energy = 0.6f,
        damage = 0.25f,
        firingCooldownDivider = 0.15f,
        range = -0.1f,
        //speed = 0.1f,
    }
},

new() {
    name = "Minor Harrier Augmenter",
    tech = 1,
    multipliers = new() {
        damage = 0.13f,
        firingCooldownDivider = 0.2f,
        range = 0.2f,
        //speed = 0.12f,
        //thrust = 1.6f,
        //turning = -0.33f,
        //visibility = 1.0f,
    }
},

new() {
    name = "Minor Hauling Augmenter",
    tech = 1,
    multipliers = new() {
        energy = 1.0f,
        //thrust = 2.0f,
        //turning = 0.6f,
        //capacity = 0.3f,
        //intertialDampening = 1.0f,
        //tractorPower = 0.22f,
    }
},

new() {
    name = "Minor Holding Augmenter",
    tech = 1,
    multipliers = new() {
        energyRegen = 0.1f,
        //weight = -0.1f,
        //capacity = 0.34f,
    }
},

new() {
    name = "Minor Insanity Augmenter",
    tech = 1,
    multipliers = new() {
        shield = -0.18f,
        energyRegen = 0.2f,
        damage = 0.1f,
        firingCooldownDivider = 0.28f,
        //weight = -0.1f,
    }
},

new() {
    name = "Minor Interceptor Augmenter",
    tech = 1,
    multipliers = new() {
        energy = 0.3f,
        damage = 0.1f,
        //tracking = 0.3f,
        //speed = 0.08f,
        //thrust = 1.0f,
        //turning = 0.4f,
    }
},

new() {
    name = "Minor Invigorating Augmenter",
    tech = 1,
    multipliers = new() {
        energy = 1.0f,
        energyRegen = 0.27f,
    }
},

new() {
    name = "Minor Madness Augmenter",
    tech = 1,
    multipliers = new() {
        shield = -0.1f,
        energyUseMultiplier = -0.1f,
        firingCooldownDivider = 0.6f,
        //speed = 0.06f,
        //thrust = 0.6f,
        //turning = 0.6f,
        //visibility = 2.0f,
    }
},

new() {
    name = "Minor Marauder Augmenter",
    tech = 1,
    multipliers = new() {
        damage = 0.25f,
        //speed = 0.1f,
        //thrust = 0.6f,
        //turning = 0.5f,
        //capacity = 0.05f,
        //visibility = -0.33f,
        resistances = -0.18f,
    }
},

new() {
    name = "Minor Marksman Augmenter",
    tech = 1,
    multipliers = new() {
        range = 0.48f,
        //tracking = 0.6f,
    }
},

new() {
    name = "Minor Messenger Augmenter",
    tech = 1,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.15f,
        //speed = 0.3f,
        //docking//speed = 0.5f,
        //thrust = 0.2f,
        //turning = 0.1f,
        //weight = -0.07f,
    }
},

new() {
    name = "Minor Monkey Augmenter",
    tech = 1,
    multipliers = new() {
        //thrust = 5.9f,
        //turning = 0.7f,
    }
},

new() {
    name = "Minor Obliteration Augmenter",
    tech = 1,
    multipliers = new() {
        damage = 0.1f,
        firingCooldownDivider = 0.1f,
        range = 0.25f,
        critDamage = 0.3f,
    }
},

new() {
    name = "Minor Patrol Augmenter",
    tech = 1,
    multipliers = new() {
        //radar = 2.1f,
        //visibility = -0.59f,
    }
},

new() {
    name = "Minor Racer Augmenter",
    tech = 1,
    multipliers = new() {
        //speed = 0.19f,
        //docking//speed = 4.0f,
        //thrust = 0.8f,
        //turning = 0.18f,
    }
},

new() {
    name = "Minor Rage Augmenter",
    tech = 1,
    multipliers = new() {
        damage = 0.17f,
        firingCooldownDivider = 0.34f,
    }
},

new() {
    name = "Minor Rejuvenating Augmenter",
    tech = 1,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.15f,
        energyRegen = 0.15f,
        resistances = 0.02f,
        transferencePower = 0.19f,
    }
},

new() {
    name = "Minor Reviving Augmenter",
    tech = 1,
    multipliers = new() {
        shield = 0.25f,
        shieldRegen = 0.2f,
        firingCooldownDivider = 0.25f,
        transferencePower = 0.2f,
    }
},

new() {
    name = "Minor Sardine Augmenter",
    tech = 1,
    multipliers = new() {
        //weight = -0.15f,
        //capacity = 0.38f,
    }
},

new() {
    name = "Minor Scoundrel Augmenter",
    tech = 1,
    multipliers = new() {
        shield = 0.2f,
        damage = 0.2f,
        firingCooldownDivider = 0.2f,
        range = -0.25f,
        //visibility = -0.12f,
        resistances = 0.02f,
        critChance = 0.03f,
    }
},

new() {
    name = "Minor Smuggling Augmenter",
    tech = 1,
    multipliers = new() {
        shield = 0.4f,
        //thrust = 0.5f,
        //turning = 0.4f,
        //capacity = 0.19f,
    }
},

new() {
    name = "Minor Stimulating Augmenter",
    tech = 1,
    multipliers = new() {
        shield = 0.1f,
        shieldRegen = 0.1f,
        energy = 0.2f,
        energyRegen = 0.1f,
        damage = 0.03f,
        range = 0.1f,
        //tracking = 0.2f,
        //capacity = 0.04f,
        transferencePower = 0.08f,
    }
},

new() {
    name = "Minor Vanguard Augmenter",
    tech = 1,
    multipliers = new() {
        shield = 0.2f,
        energyRegen = 0.1f,
        damage = 0.07f,
        //speed = 0.05f,
        //thrust = 0.2f,
        hostility = 0.3f,
        resistances = 0.04f,
    }
},

new() {
    name = "Minor Warrior Augmenter",
    tech = 1,
    multipliers = new() {
        shield = 0.2f,
        energyUseMultiplier = -0.08f,
        damage = 0.16f,
        hostility = 0.2f,
        resistances = 0.03f,
    }
},

new() {
    name = "Adv. Basic Defensive Augmenter",
    tech = 6,
    multipliers = new() {
        shield = 1.1f,
        shieldRegen = 0.53f,
    }
},

new() {
    name = "Adv. Basic Invigorating Augmenter",
    tech = 6,
    multipliers = new() {
        energy = 1.95f,
        energyRegen = 0.53f,
    }
},

new() {
    name = "Adv. Basic Marksman Augmenter",
    tech = 6,
    multipliers = new() {
        range = 1.15f,
        //tracking = 0.8f,
    }
},

new() {
    name = "Adv. Basic Monkey Augmenter",
    tech = 6,
    multipliers = new() {
        //thrust = 9.4f,
        //turning = 1.9f,
    }
},

new() {
    name = "Adv. Basic Patrol Augmenter",
    tech = 6,
    multipliers = new() {
        //radar = 3.7f,
        //visibility = -0.76f,
    }
},

new() {
    name = "Adv. Basic Racer Augmenter",
    tech = 6,
    multipliers = new() {
        //speed = 0.51f,
        //docking//speed = 5.0f,
        //thrust = 1.1f,
        //turning = 0.32f,
    }
},

new() {
    name = "Adv. Basic Rage Augmenter",
    tech = 6,
    multipliers = new() {
        damage = 0.33f,
        firingCooldownDivider = 0.66f,
    }
},

new() {
    name = "Adv. Basic Sardine Augmenter",
    tech = 6,
    multipliers = new() {
        //weight = -0.26f,
        //capacity = 0.74f,
    }
},

new() {
    name = "Basic Artillery Augmenter",
    tech = 6,
    multipliers = new() {
        damage = 0.5f,
        firingCooldownDivider = -0.32f,
        range = 0.35f,
        //tracking = 0.4f,
        critChance = 0.01f,
    }
},

new() {
    name = "Basic Assassin Augmenter",
    tech = 6,
    multipliers = new() {
        damage = 0.18f,
        //speed = 0.2f,
        //radar = 1.0f,
        //visibility = -0.33f,
        critDamage = 0.5f,
    }
},

new() {
    name = "Basic Barrage Augmenter",
    tech = 6,
    multipliers = new() {
        energy = 1.5f,
        damage = 0.1f,
        firingCooldownDivider = 0.6f,
        range = 0.4f,
        //tracking = -0.2f,
    }
},

new() {
    name = "Basic Defender Augmenter",
    tech = 6,
    multipliers = new() {
        shield = 0.5f,
        energyRegen = 0.2f,
        firingCooldownDivider = 0.13f,
        //turning = 0.2f,
        hostility = 0.3f,
        resistances = 0.14f,
    }
},

new() {
    name = "Basic Defensive Augmenter",
    tech = 6,
    multipliers = new() {
        shield = 1.05f,
        shieldRegen = 0.47f,
    }
},

new() {
    name = "Basic Frenzy Augmenter",
    tech = 6,
    multipliers = new() {
        shield = -0.18f,
        shieldRegen = -0.18f,
        energy = 0.6f,
        damage = 0.4f,
        firingCooldownDivider = 0.25f,
        range = -0.18f,
        //speed = 0.26f,
    }
},

new() {
    name = "Basic Harrier Augmenter",
    tech = 6,
    multipliers = new() {
        damage = 0.2f,
        firingCooldownDivider = 0.3f,
        range = 0.5f,
        //speed = 0.2f,
        //thrust = 1.6f,
        //turning = -0.33f,
        //visibility = 1.0f,
    }
},

new() {
    name = "Basic Hauling Augmenter",
    tech = 6,
    multipliers = new() {
        energy = 1.0f,
        //thrust = 2.0f,
        //turning = 0.6f,
        //capacity = 0.4f,
        //intertialDampening = 0.4f,
        //tractorPower = 0.35f,
    }
},

new() {
    name = "Basic Holding Augmenter",
    tech = 6,
    multipliers = new() {
        energyRegen = 0.3f,
        //weight = -0.18f,
        //capacity = 0.5f,
    }
},

new() {
    name = "Basic Insanity Augmenter",
    tech = 6,
    multipliers = new() {
        shield = -0.18f,
        energyRegen = 0.2f,
        damage = 0.2f,
        firingCooldownDivider = 0.7f,
        //weight = -0.18f,
    }
},

new() {
    name = "Basic Interceptor Augmenter",
    tech = 6,
    multipliers = new() {
        energy = 0.6f,
        damage = 0.25f,
        //tracking = 0.4f,
        //speed = 0.1f,
        //thrust = 2.0f,
        //turning = 0.6f,
    }
},

new() {
    name = "Basic Invigorating Augmenter",
    tech = 6,
    multipliers = new() {
        energy = 1.5f,
        energyRegen = 0.53f,
    }
},

new() {
    name = "Basic Madness Augmenter",
    tech = 6,
    multipliers = new() {
        shield = -0.1f,
        energyUseMultiplier = -0.13f,
        firingCooldownDivider = 1.15f,
        //speed = 0.1f,
        //thrust = 0.6f,
        //turning = 0.6f,
        //visibility = 2.0f,
    }
},

new() {
    name = "Basic Marauder Augmenter",
    tech = 6,
    multipliers = new() {
        damage = 0.41f,
        //speed = 0.16f,
        //thrust = 0.75f,
        //turning = 0.75f,
        //capacity = 0.1f,
        //visibility = -0.33f,
        resistances = -0.18f,
    }
},

new() {
    name = "Basic Marksman Augmenter",
    tech = 6,
    multipliers = new() {
        range = 1.06f,
        //tracking = 0.75f,
    }
},

new() {
    name = "Basic Messenger Augmenter",
    tech = 6,
    multipliers = new() {
        shield = 0.4f,
        energy = 0.4f,
        //speed = 0.36f,
        //docking//speed = 2.0f,
        //thrust = 1.0f,
        //turning = 0.6f,
        //weight = -0.18f,
    }
},

new() {
    name = "Basic Monkey Augmenter",
    tech = 6,
    multipliers = new() {
        //thrust = 8.5f,
        //turning = 1.8f,
    }
},

new() {
    name = "Basic Obliteration Augmenter",
    tech = 6,
    multipliers = new() {
        damage = 0.2f,
        firingCooldownDivider = 0.2f,
        range = 0.45f,
        critDamage = 0.5f,
    }
},

new() {
    name = "Basic Patrol Augmenter",
    tech = 6,
    multipliers = new() {
        //radar = 3.7f,
        //visibility = -0.73f,
    }
},

new() {
    name = "Basic Racer Augmenter",
    tech = 6,
    multipliers = new() {
        //speed = 0.48f,
        //docking//speed = 5.0f,
        //thrust = 1.0f,
        //turning = 0.2f,
    }
},

new() {
    name = "Basic Rage Augmenter",
    tech = 6,
    multipliers = new() {
        damage = 0.31f,
        firingCooldownDivider = 0.62f,
    }
},

new() {
    name = "Basic Rejuvenating Augmenter",
    tech = 6,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 0.3f,
        energyRegen = 0.3f,
        resistances = 0.03f,
        transferencePower = 0.35f,
    }
},

new() {
    name = "Basic Reviving Augmenter",
    tech = 6,
    multipliers = new() {
        shield = 0.25f,
        shieldRegen = 0.45f,
        firingCooldownDivider = 0.5f,
        //speed = 0.05f,
        hostility = -0.18f,
        transferencePower = 0.2f,
    }
},

new() {
    name = "Basic Sardine Augmenter",
    tech = 6,
    multipliers = new() {
        //weight = -0.23f,
        //capacity = 0.69f,
    }
},

new() {
    name = "Basic Scoundrel Augmenter",
    tech = 6,
    multipliers = new() {
        shield = 0.25f,
        damage = 0.32f,
        firingCooldownDivider = 0.32f,
        range = -0.25f,
        //visibility = -0.25f,
        resistances = 0.07f,
        critChance = 0.04f,
    }
},

new() {
    name = "Basic Smuggling Augmenter",
    tech = 6,
    multipliers = new() {
        shield = 0.4f,
        //speed = 0.17f,
        //thrust = 1.0f,
        //turning = 0.8f,
        //capacity = 0.3f,
    }
},

new() {
    name = "Basic Stimulating Augmenter",
    tech = 6,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.3f,
        energy = 0.4f,
        energyRegen = 0.2f,
        damage = 0.04f,
        range = 0.2f,
        //tracking = 0.2f,
        //capacity = 0.05f,
        transferencePower = 0.09f,
    }
},

new() {
    name = "Basic Vanguard Augmenter",
    tech = 6,
    multipliers = new() {
        shield = 0.3f,
        energyRegen = 0.2f,
        damage = 0.16f,
        //speed = 0.05f,
        //thrust = 0.2f,
        hostility = 0.3f,
        resistances = 0.1f,
    }
},

new() {
    name = "Basic Warrior Augmenter",
    tech = 6,
    multipliers = new() {
        shield = 0.3f,
        energyUseMultiplier = -0.1f,
        damage = 0.37f,
        hostility = 0.2f,
        resistances = 0.05f,
    }
},

new() {
    name = "Adv. Std. Defensive Augmenter",
    tech = 11,
    multipliers = new() {
        shield = 1.78f,
        shieldRegen = 0.66f,
    }
},

new() {
    name = "Adv. Std. Invigorating Augmenter",
    tech = 11,
    multipliers = new() {
        energy = 3.2f,
        energyRegen = 0.73f,
    }
},

new() {
    name = "Adv. Std. Marksman Augmenter",
    tech = 11,
    multipliers = new() {
        range = 1.8f,
        //tracking = 0.95f,
    }
},

new() {
    name = "Adv. Std. Monkey Augmenter",
    tech = 11,
    multipliers = new() {
        //thrust = 14.5f,
        //turning = 2.55f,
    }
},

new() {
    name = "Adv. Std. Patrol Augmenter",
    tech = 11,
    multipliers = new() {
        //radar = 5.8f,
        //visibility = -0.81f,
    }
},

new() {
    name = "Adv. Std. Racer Augmenter",
    tech = 11,
    multipliers = new() {
        //speed = 0.83f,
        //docking//speed = 6.0f,
        //thrust = 1.3f,
        //turning = 0.34f,
    }
},

new() {
    name = "Adv. Std. Rage Augmenter",
    tech = 11,
    multipliers = new() {
        damage = 0.48f,
        firingCooldownDivider = 0.96f,
    }
},

new() {
    name = "Adv. Std. Sardine Augmenter",
    tech = 11,
    multipliers = new() {
        //weight = -0.33f,
        //capacity = 1.1f,
    }
},

new() {
    name = "Std. Artillery Augmenter",
    tech = 11,
    multipliers = new() {
        damage = 0.6f,
        firingCooldownDivider = -0.31f,
        range = 0.7f,
        //tracking = 0.6f,
        critChance = 0.03f,
    }
},

new() {
    name = "Std. Assassin Augmenter",
    tech = 11,
    multipliers = new() {
        damage = 0.23f,
        //speed = 0.25f,
        //radar = 1.0f,
        //visibility = -0.4f,
        critDamage = 1.0f,
    }
},

new() {
    name = "Std. Barrage Augmenter",
    tech = 11,
    multipliers = new() {
        energy = 1.8f,
        damage = 0.2f,
        firingCooldownDivider = 0.8f,
        range = 0.65f,
        //tracking = -0.2f,
    }
},

new() {
    name = "Std. Defender Augmenter",
    tech = 11,
    multipliers = new() {
        shield = 0.8f,
        energyRegen = 0.3f,
        firingCooldownDivider = 0.22f,
        //turning = 0.3f,
        hostility = 0.4f,
        resistances = 0.18f,
    }
},

new() {
    name = "Std. Defensive Augmenter",
    tech = 11,
    multipliers = new() {
        shield = 1.73f,
        shieldRegen = 0.57f,
    }
},

new() {
    name = "Std. Frenzy Augmenter",
    tech = 11,
    multipliers = new() {
        shield = -0.18f,
        shieldRegen = -0.18f,
        energy = 0.6f,
        damage = 0.55f,
        firingCooldownDivider = 0.55f,
        range = -0.26f,
        //speed = 0.3f,
    }
},

new() {
    name = "Std. Harrier Augmenter",
    tech = 11,
    multipliers = new() {
        damage = 0.39f,
        firingCooldownDivider = 0.35f,
        range = 0.5f,
        //speed = 0.3f,
        //thrust = 1.6f,
        //turning = -0.33f,
        //visibility = 1.0f,
    }
},

new() {
    name = "Std. Hauling Augmenter",
    tech = 11,
    multipliers = new() {
        energy = 1.0f,
        //thrust = 2.0f,
        //turning = 0.6f,
        //capacity = 0.6f,
        //intertialDampening = 0.4f,
        //tractorPower = 0.6f,
    }
},

new() {
    name = "Std. Holding Augmenter",
    tech = 11,
    multipliers = new() {
        energyRegen = 0.55f,
        //weight = -0.33f,
        //capacity = 0.6f,
    }
},

new() {
    name = "Std. Insanity Augmenter",
    tech = 11,
    multipliers = new() {
        shield = -0.18f,
        energyRegen = 0.4f,
        damage = 0.2f,
        firingCooldownDivider = 1.05f,
        //weight = -0.18f,
    }
},

new() {
    name = "Std. Interceptor Augmenter",
    tech = 11,
    multipliers = new() {
        energy = 0.6f,
        damage = 0.34f,
        //tracking = 0.5f,
        //speed = 0.3f,
        //thrust = 2.0f,
        //turning = 0.6f,
        critChance = 0.05f,
    }
},

new() {
    name = "Std. Invigorating Augmenter",
    tech = 11,
    multipliers = new() {
        energy = 2.5f,
        energyRegen = 0.73f,
    }
},

new() {
    name = "Std. Madness Augmenter",
    tech = 11,
    multipliers = new() {
        shield = -0.1f,
        energyUseMultiplier = -0.17f,
        damage = 0.05f,
        firingCooldownDivider = 1.4f,
        //speed = 0.24f,
        //thrust = 0.6f,
        //turning = 0.6f,
        //visibility = 2.0f,
    }
},

new() {
    name = "Std. Marauder Augmenter",
    tech = 11,
    multipliers = new() {
        damage = 0.57f,
        //speed = 0.22f,
        //thrust = 1.0f,
        //turning = 1.0f,
        //capacity = 0.14f,
        //visibility = -0.33f,
        resistances = -0.18f,
    }
},

new() {
    name = "Std. Marksman Augmenter",
    tech = 11,
    multipliers = new() {
        range = 1.66f,
        //tracking = 0.9f,
    }
},

new() {
    name = "Std. Messenger Augmenter",
    tech = 11,
    multipliers = new() {
        shield = 0.6f,
        energy = 0.6f,
        //speed = 0.6f,
        //docking//speed = 2.6f,
        //thrust = 1.0f,
        //turning = 0.6f,
        //weight = -0.26f,
    }
},

new() {
    name = "Std. Monkey Augmenter",
    tech = 11,
    multipliers = new() {
        //thrust = 13.0f,
        //turning = 2.45f,
    }
},

new() {
    name = "Std. Obliteration Augmenter",
    tech = 11,
    multipliers = new() {
        damage = 0.35f,
        firingCooldownDivider = 0.35f,
        range = 0.55f,
        critDamage = 0.6f,
    }
},

new() {
    name = "Std. Patrol Augmenter",
    tech = 11,
    multipliers = new() {
        //radar = 5.8f,
        //visibility = -0.79f,
    }
},

new() {
    name = "Std. Racer Augmenter",
    tech = 11,
    multipliers = new() {
        //speed = 0.77f,
        //docking//speed = 6.0f,
        //thrust = 1.2f,
        //turning = 0.22f,
    }
},

new() {
    name = "Std. Rage Augmenter",
    tech = 11,
    multipliers = new() {
        damage = 0.45f,
        firingCooldownDivider = 0.89f,
    }
},

new() {
    name = "Std. Rejuvenating Augmenter",
    tech = 11,
    multipliers = new() {
        shield = 0.4f,
        shieldRegen = 0.4f,
        energyRegen = 0.4f,
        resistances = 0.06f,
        transferencePower = 0.6f,
    }
},

new() {
    name = "Std. Reviving Augmenter",
    tech = 11,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 0.7f,
        firingCooldownDivider = 0.6f,
        //speed = 0.1f,
        hostility = -0.33f,
        transferencePower = 0.3f,
    }
},

new() {
    name = "Std. Sardine Augmenter",
    tech = 11,
    multipliers = new() {
        //weight = -0.31f,
        //capacity = 1.0f,
    }
},

new() {
    name = "Std. Scoundrel Augmenter",
    tech = 11,
    multipliers = new() {
        shield = 0.25f,
        damage = 0.44f,
        firingCooldownDivider = 0.44f,
        range = -0.25f,
        //visibility = -0.26f,
        resistances = 0.14f,
        critChance = 0.06f,
    }
},

new() {
    name = "Std. Smuggling Augmenter",
    tech = 11,
    multipliers = new() {
        shield = 0.4f,
        //speed = 0.44f,
        //thrust = 1.0f,
        //turning = 0.8f,
        //capacity = 0.4f,
    }
},

new() {
    name = "Std. Stimulating Augmenter",
    tech = 11,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 0.4f,
        energy = 0.6f,
        energyRegen = 0.3f,
        damage = 0.1f,
        range = 0.2f,
        //tracking = 0.2f,
        //capacity = 0.09f,
        transferencePower = 0.15f,
    }
},

new() {
    name = "Std. Vanguard Augmenter",
    tech = 11,
    multipliers = new() {
        shield = 0.3f,
        energyRegen = 0.3f,
        damage = 0.24f,
        //speed = 0.1f,
        //thrust = 0.2f,
        hostility = 0.3f,
        resistances = 0.16f,
    }
},

new() {
    name = "Std. Warrior Augmenter",
    tech = 11,
    multipliers = new() {
        shield = 0.45f,
        energyUseMultiplier = -0.12f,
        damage = 0.57f,
        hostility = 0.2f,
        resistances = 0.07f,
    }
},

new() {
    name = "Adv. Good Defensive Augmenter",
    tech = 14,
    multipliers = new() {
        shield = 2.2f,
        shieldRegen = 0.73f,
    }
},

new() {
    name = "Adv. Good Invigorating Augmenter",
    tech = 14,
    multipliers = new() {
        energy = 4.4f,
        energyRegen = 0.78f,
    }
},

new() {
    name = "Adv. Good Marksman Augmenter",
    tech = 14,
    multipliers = new() {
        range = 2.18f,
        //tracking = 1.05f,
    }
},

new() {
    name = "Adv. Good Monkey Augmenter",
    tech = 14,
    multipliers = new() {
        //thrust = 18.0f,
        //turning = 2.9f,
    }
},

new() {
    name = "Adv. Good Patrol Augmenter",
    tech = 14,
    multipliers = new() {
        //radar = 6.9f,
        //visibility = -0.84f,
    }
},

new() {
    name = "Adv. Good Racer Augmenter",
    tech = 14,
    multipliers = new() {
        //speed = 0.99f,
        //docking//speed = 7.0f,
        //thrust = 1.5f,
        //turning = 0.36f,
    }
},

new() {
    name = "Adv. Good Rage Augmenter",
    tech = 14,
    multipliers = new() {
        damage = 0.57f,
        firingCooldownDivider = 1.14f,
    }
},

new() {
    name = "Adv. Good Sardine Augmenter",
    tech = 14,
    multipliers = new() {
        //weight = -0.4f,
        //capacity = 1.28f,
    }
},

new() {
    name = "Good Artillery Augmenter",
    tech = 14,
    multipliers = new() {
        damage = 0.7f,
        firingCooldownDivider = -0.3f,
        range = 0.8f,
        //tracking = 0.6f,
        critChance = 0.07f,
    }
},

new() {
    name = "Good Assassin Augmenter",
    tech = 14,
    multipliers = new() {
        damage = 0.3f,
        //speed = 0.28f,
        //radar = 2.0f,
        //visibility = -0.4f,
        critDamage = 1.0f,
    }
},

new() {
    name = "Good Barrage Augmenter",
    tech = 14,
    multipliers = new() {
        energy = 2.0f,
        damage = 0.3f,
        firingCooldownDivider = 0.95f,
        range = 0.65f,
        //tracking = -0.33f,
    }
},

new() {
    name = "Good Defender Augmenter",
    tech = 14,
    multipliers = new() {
        shield = 0.8f,
        energyRegen = 0.3f,
        firingCooldownDivider = 0.35f,
        //turning = 0.4f,
        hostility = 0.8f,
        resistances = 0.22f,
    }
},

new() {
    name = "Good Defensive Augmenter",
    tech = 14,
    multipliers = new() {
        shield = 2.13f,
        shieldRegen = 0.63f,
    }
},

new() {
    name = "Good Frenzy Augmenter",
    tech = 14,
    multipliers = new() {
        shield = -0.18f,
        shieldRegen = -0.18f,
        energy = 0.6f,
        damage = 0.65f,
        firingCooldownDivider = 0.7f,
        range = -0.26f,
        //speed = 0.32f,
    }
},

new() {
    name = "Good Harrier Augmenter",
    tech = 14,
    multipliers = new() {
        damage = 0.46f,
        firingCooldownDivider = 0.4f,
        range = 0.5f,
        //speed = 0.4f,
        //thrust = 1.6f,
        //turning = -0.33f,
        //visibility = 1.0f,
    }
},

new() {
    name = "Good Hauling Augmenter",
    tech = 14,
    multipliers = new() {
        energy = 1.0f,
        //thrust = 2.0f,
        //turning = 0.6f,
        //capacity = 0.7f,
        //intertialDampening = 0.4f,
        //tractorPower = 0.8f,
    }
},

new() {
    name = "Good Holding Augmenter",
    tech = 14,
    multipliers = new() {
        energyRegen = 0.57f,
        //weight = -0.33f,
        //capacity = 0.8f,
    }
},

new() {
    name = "Good Insanity Augmenter",
    tech = 14,
    multipliers = new() {
        shield = -0.18f,
        energyRegen = 0.45f,
        damage = 0.25f,
        firingCooldownDivider = 1.25f,
        //weight = -0.18f,
    }
},

new() {
    name = "Good Interceptor Augmenter",
    tech = 14,
    multipliers = new() {
        energy = 0.6f,
        damage = 0.4f,
        //tracking = 0.6f,
        //speed = 0.38f,
        //thrust = 2.0f,
        //turning = 0.6f,
        critChance = 0.08f,
    }
},

new() {
    name = "Good Invigorating Augmenter",
    tech = 14,
    multipliers = new() {
        energy = 3.65f,
        energyRegen = 0.78f,
    }
},

new() {
    name = "Good Madness Augmenter",
    tech = 14,
    multipliers = new() {
        shield = -0.1f,
        energyUseMultiplier = -0.2f,
        damage = 0.05f,
        firingCooldownDivider = 1.7f,
        //speed = 0.28f,
        //thrust = 0.6f,
        //turning = 0.6f,
        //visibility = 2.0f,
    }
},

new() {
    name = "Good Marauder Augmenter",
    tech = 14,
    multipliers = new() {
        damage = 0.7f,
        //speed = 0.26f,
        //thrust = 1.0f,
        //turning = 1.0f,
        //capacity = 0.16f,
        //visibility = -0.33f,
        resistances = -0.18f,
    }
},

new() {
    name = "Good Marksman Augmenter",
    tech = 14,
    multipliers = new() {
        range = 2.0f,
        //tracking = 1.0f,
    }
},

new() {
    name = "Good Messenger Augmenter",
    tech = 14,
    multipliers = new() {
        shield = 0.6f,
        energy = 0.6f,
        //speed = 0.8f,
        //docking//speed = 3.0f,
        //thrust = 1.0f,
        //turning = 0.6f,
        //weight = -0.26f,
    }
},

new() {
    name = "Good Monkey Augmenter",
    tech = 14,
    multipliers = new() {
        //thrust = 16.0f,
        //turning = 2.8f,
    }
},

new() {
    name = "Good Obliteration Augmenter",
    tech = 14,
    multipliers = new() {
        damage = 0.4f,
        firingCooldownDivider = 0.4f,
        range = 0.72f,
        critDamage = 0.7f,
    }
},

new() {
    name = "Good Patrol Augmenter",
    tech = 14,
    multipliers = new() {
        //radar = 6.9f,
        //visibility = -0.81f,
    }
},

new() {
    name = "Good Racer Augmenter",
    tech = 14,
    multipliers = new() {
        //speed = 0.92f,
        //docking//speed = 7.0f,
        //thrust = 1.4f,
        //turning = 0.24f,
    }
},

new() {
    name = "Good Rage Augmenter",
    tech = 14,
    multipliers = new() {
        damage = 0.53f,
        firingCooldownDivider = 1.06f,
    }
},

new() {
    name = "Good Rejuvenating Augmenter",
    tech = 14,
    multipliers = new() {
        shield = 0.5f,
        shieldRegen = 0.6f,
        energyRegen = 0.4f,
        resistances = 0.07f,
        transferencePower = 0.68f,
    }
},

new() {
    name = "Good Reviving Augmenter",
    tech = 14,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 0.85f,
        firingCooldownDivider = 0.7f,
        //speed = 0.13f,
        hostility = -0.33f,
        transferencePower = 0.4f,
    }
},

new() {
    name = "Good Sardine Augmenter",
    tech = 14,
    multipliers = new() {
        //weight = -0.37f,
        //capacity = 1.2f,
    }
},

new() {
    name = "Good Scoundrel Augmenter",
    tech = 14,
    multipliers = new() {
        shield = 0.25f,
        damage = 0.54f,
        firingCooldownDivider = 0.54f,
        range = -0.25f,
        //visibility = -0.29f,
        resistances = 0.15f,
        critChance = 0.08f,
    }
},

new() {
    name = "Good Smuggling Augmenter",
    tech = 14,
    multipliers = new() {
        shield = 0.4f,
        //speed = 0.57f,
        //thrust = 1.0f,
        //turning = 0.8f,
        //capacity = 0.5f,
    }
},

new() {
    name = "Good Stimulating Augmenter",
    tech = 14,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 0.6f,
        energy = 0.6f,
        energyRegen = 0.3f,
        damage = 0.15f,
        range = 0.2f,
        //tracking = 0.2f,
        //capacity = 0.11f,
        transferencePower = 0.18f,
    }
},

new() {
    name = "Good Vanguard Augmenter",
    tech = 14,
    multipliers = new() {
        shield = 0.4f,
        energyRegen = 0.3f,
        damage = 0.34f,
        //speed = 0.14f,
        //thrust = 0.4f,
        hostility = 0.3f,
        resistances = 0.16f,
    }
},

new() {
    name = "Good Warrior Augmenter",
    tech = 14,
    multipliers = new() {
        shield = 0.55f,
        energyUseMultiplier = -0.14f,
        damage = 0.62f,
        hostility = 0.4f,
        resistances = 0.1f,
    }
},

new() {
    name = "Adv. Exc. Defensive Augmenter",
    tech = 17,
    multipliers = new() {
        shield = 2.6f,
        shieldRegen = 0.82f,
    }
},

new() {
    name = "Adv. Exc. Invigorating Augmenter",
    tech = 17,
    multipliers = new() {
        energy = 5.6f,
        energyRegen = 0.83f,
    }
},

new() {
    name = "Adv. Exc. Marksman Augmenter",
    tech = 17,
    multipliers = new() {
        range = 2.54f,
        //tracking = 1.2f,
    }
},

new() {
    name = "Adv. Exc. Monkey Augmenter",
    tech = 17,
    multipliers = new() {
        //thrust = 21.0f,
        //turning = 3.3f,
    }
},

new() {
    name = "Adv. Exc. Patrol Augmenter",
    tech = 17,
    multipliers = new() {
        //radar = 8.0f,
        //visibility = -0.86f,
    }
},

new() {
    name = "Adv. Exc. Racer Augmenter",
    tech = 17,
    multipliers = new() {
        //speed = 1.1f,
        //docking//speed = 10.0f,
        //thrust = 1.7f,
        //turning = 0.38f,
    }
},

new() {
    name = "Adv. Exc. Rage Augmenter",
    tech = 17,
    multipliers = new() {
        damage = 0.66f,
        firingCooldownDivider = 1.32f,
    }
},

new() {
    name = "Adv. Exc. Sardine Augmenter",
    tech = 17,
    multipliers = new() {
        //weight = -0.46f,
        //capacity = 1.47f,
    }
},

new() {
    name = "Exc. Artillery Augmenter",
    tech = 17,
    multipliers = new() {
        damage = 0.75f,
        firingCooldownDivider = -0.29f,
        range = 0.95f,
        //tracking = 0.8f,
        critChance = 0.1f,
    }
},

new() {
    name = "Exc. Assassin Augmenter",
    tech = 17,
    multipliers = new() {
        damage = 0.4f,
        //speed = 0.29f,
        //radar = 2.0f,
        //visibility = -0.57f,
        critDamage = 1.0f,
    }
},

new() {
    name = "Exc. Barrage Augmenter",
    tech = 17,
    multipliers = new() {
        energy = 2.2f,
        damage = 0.4f,
        firingCooldownDivider = 1.1f,
        range = 0.65f,
        //tracking = -0.33f,
    }
},

new() {
    name = "Exc. Defender Augmenter",
    tech = 17,
    multipliers = new() {
        shield = 1.0f,
        energyRegen = 0.3f,
        firingCooldownDivider = 0.47f,
        //turning = 0.4f,
        hostility = 0.8f,
        resistances = 0.26f,
    }
},

new() {
    name = "Exc. Defensive Augmenter",
    tech = 17,
    multipliers = new() {
        shield = 2.5f,
        shieldRegen = 0.7f,
    }
},

new() {
    name = "Exc. Frenzy Augmenter",
    tech = 17,
    multipliers = new() {
        shield = -0.18f,
        shieldRegen = -0.18f,
        energy = 0.6f,
        damage = 0.75f,
        firingCooldownDivider = 0.85f,
        range = -0.33f,
        //speed = 0.36f,
    }
},

new() {
    name = "Exc. Harrier Augmenter",
    tech = 17,
    multipliers = new() {
        damage = 0.6f,
        firingCooldownDivider = 0.5f,
        range = 0.5f,
        //speed = 0.4f,
        //thrust = 1.6f,
        //turning = -0.33f,
        //visibility = 1.0f,
    }
},

new() {
    name = "Exc. Hauling Augmenter",
    tech = 17,
    multipliers = new() {
        energy = 1.0f,
        //thrust = 2.0f,
        //turning = 0.6f,
        //capacity = 0.8f,
        //intertialDampening = 0.4f,
        //tractorPower = 1.0f,
    }
},

new() {
    name = "Exc. Holding Augmenter",
    tech = 17,
    multipliers = new() {
        energyRegen = 0.63f,
        //weight = -0.4f,
        //capacity = 0.9f,
        //intertialDampening = -0.18f,
    }
},

new() {
    name = "Exc. Insanity Augmenter",
    tech = 17,
    multipliers = new() {
        shield = -0.18f,
        energyRegen = 0.5f,
        damage = 0.3f,
        firingCooldownDivider = 1.45f,
        //weight = -0.18f,
    }
},

new() {
    name = "Exc. Interceptor Augmenter",
    tech = 17,
    multipliers = new() {
        energy = 0.6f,
        damage = 0.4f,
        //tracking = 0.7f,
        //speed = 0.6f,
        //thrust = 2.0f,
        //turning = 0.6f,
        critChance = 0.1f,
    }
},

new() {
    name = "Exc. Invigorating Augmenter",
    tech = 17,
    multipliers = new() {
        energy = 4.8f,
        energyRegen = 0.83f,
    }
},

new() {
    name = "Exc. Madness Augmenter",
    tech = 17,
    multipliers = new() {
        shield = -0.15f,
        energyUseMultiplier = -0.23f,
        damage = 0.1f,
        firingCooldownDivider = 1.85f,
        //speed = 0.32f,
        //thrust = 0.6f,
        //turning = 0.6f,
        //visibility = 2.0f,
    }
},

new() {
    name = "Exc. Marauder Augmenter",
    tech = 17,
    multipliers = new() {
        damage = 0.8f,
        //speed = 0.3f,
        //thrust = 1.0f,
        //turning = 1.0f,
        //capacity = 0.2f,
        //visibility = -0.33f,
        resistances = -0.18f,
    }
},

new() {
    name = "Exc. Marksman Augmenter",
    tech = 17,
    multipliers = new() {
        range = 2.33f,
        //tracking = 1.15f,
    }
},

new() {
    name = "Exc. Messenger Augmenter",
    tech = 17,
    multipliers = new() {
        shield = 0.8f,
        energy = 0.6f,
        //speed = 0.9f,
        //docking//speed = 3.6f,
        //thrust = 1.0f,
        //turning = 0.6f,
        //weight = -0.33f,
    }
},

new() {
    name = "Exc. Monkey Augmenter",
    tech = 17,
    multipliers = new() {
        //thrust = 18.8f,
        //turning = 3.2f,
    }
},

new() {
    name = "Exc. Obliteration Augmenter",
    tech = 17,
    multipliers = new() {
        damage = 0.45f,
        firingCooldownDivider = 0.45f,
        range = 0.9f,
        critDamage = 0.8f,
    }
},

new() {
    name = "Exc. Patrol Augmenter",
    tech = 17,
    multipliers = new() {
        //radar = 8.0f,
        //visibility = -0.83f,
    }
},

new() {
    name = "Exc. Racer Augmenter",
    tech = 17,
    multipliers = new() {
        //speed = 1.01f,
        //docking//speed = 10.0f,
        //thrust = 1.6f,
        //turning = 0.26f,
    }
},

new() {
    name = "Exc. Rage Augmenter",
    tech = 17,
    multipliers = new() {
        damage = 0.61f,
        firingCooldownDivider = 1.22f,
    }
},

new() {
    name = "Exc. Rejuvenating Augmenter",
    tech = 17,
    multipliers = new() {
        shield = 0.6f,
        shieldRegen = 0.6f,
        energyRegen = 0.5f,
        resistances = 0.09f,
        transferencePower = 0.79f,
    }
},

new() {
    name = "Exc. Reviving Augmenter",
    tech = 17,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 0.9f,
        firingCooldownDivider = 0.8f,
        //speed = 0.18f,
        hostility = -0.33f,
        transferencePower = 0.6f,
    }
},

new() {
    name = "Exc. Sardine Augmenter",
    tech = 17,
    multipliers = new() {
        //weight = -0.44f,
        //capacity = 1.36f,
    }
},

new() {
    name = "Exc. Scoundrel Augmenter",
    tech = 17,
    multipliers = new() {
        shield = 0.25f,
        damage = 0.62f,
        firingCooldownDivider = 0.62f,
        range = -0.25f,
        //visibility = -0.32f,
        resistances = 0.17f,
        critChance = 0.1f,
    }
},

new() {
    name = "Exc. Smuggling Augmenter",
    tech = 17,
    multipliers = new() {
        shield = 0.4f,
        //speed = 0.6f,
        //thrust = 1.0f,
        //turning = 0.8f,
        //capacity = 0.5f,
        resistances = 0.1f,
    }
},

new() {
    name = "Exc. Stimulating Augmenter",
    tech = 17,
    multipliers = new() {
        shield = 0.4f,
        shieldRegen = 0.6f,
        energy = 0.6f,
        energyRegen = 0.4f,
        damage = 0.17f,
        range = 0.2f,
        //tracking = 0.2f,
        //capacity = 0.15f,
        transferencePower = 0.2f,
    }
},

new() {
    name = "Exc. Vanguard Augmenter",
    tech = 17,
    multipliers = new() {
        shield = 0.45f,
        energyRegen = 0.3f,
        damage = 0.38f,
        //speed = 0.2f,
        //thrust = 0.5f,
        hostility = 0.4f,
        resistances = 0.2f,
    }
},

new() {
    name = "Exc. Warrior Augmenter",
    tech = 17,
    multipliers = new() {
        shield = 0.6f,
        energyUseMultiplier = -0.16f,
        damage = 0.71f,
        hostility = 0.6f,
        resistances = 0.12f,
    }
},

new() {
    name = "Adamanturized Defensive Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 2.9f,
        shieldRegen = 0.8f,
        resistances = 0.05f,
        transferencePower = 0.3f,
    }
},

new() {
    name = "Adamanturized Invigorating Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 5.9f,
        energyRegen = 0.88f,
        energyUseMultiplier = -0.05f,
        transferencePower = 0.5f,
    }
},

new() {
    name = "Adamanturized Marksman Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.46f,
        range = 2.0f,
        //tracking = 1.0f,
        //radar = 0.5f,
    }
},

new() {
    name = "Adamanturized Monkey Augmenter",
    tech = 20,
    multipliers = new() {
        //speed = 0.4f,
        //docking//speed = 4.0f,
        //thrust = 18.0f,
        //turning = 2.9f,
    }
},

new() {
    name = "Adamanturized Patrol Augmenter",
    tech = 20,
    multipliers = new() {
        //radar = 4.0f,
        //visibility = -0.87f,
        //tractorPower = 0.95f,
    }
},

new() {
    name = "Adamanturized Racer Augmenter",
    tech = 20,
    multipliers = new() {
        //speed = 1.42f,
        //docking//speed = 11.0f,
        //thrust = 1.9f,
        //turning = 0.3f,
    }
},

new() {
    name = "Adamanturized Rage Augmenter",
    tech = 20,
    multipliers = new() {
        energyUseMultiplier = -0.15f,
        damage = 0.75f,
        firingCooldownDivider = 1.5f,
    }
},

new() {
    name = "Adamanturized Sardine Augmenter",
    tech = 20,
    multipliers = new() {
        //weight = -0.55f,
        //capacity = 1.78f,
    }
},

new() {
    name = "Adv. Sup. Defensive Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 3.0f,
        shieldRegen = 0.9f,
    }
},

new() {
    name = "Adv. Sup. Invigorating Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 6.9f,
        energyRegen = 0.88f,
    }
},

new() {
    name = "Adv. Sup. Marksman Augmenter",
    tech = 20,
    multipliers = new() {
        range = 2.89f,
        //tracking = 1.35f,
    }
},

new() {
    name = "Adv. Sup. Monkey Augmenter",
    tech = 20,
    multipliers = new() {
        //thrust = 24.5f,
        //turning = 3.6f,
    }
},

new() {
    name = "Adv. Sup. Patrol Augmenter",
    tech = 20,
    multipliers = new() {
        //radar = 9.0f,
        //visibility = -0.87f,
    }
},

new() {
    name = "Adv. Sup. Racer Augmenter",
    tech = 20,
    multipliers = new() {
        //speed = 1.27f,
        //docking//speed = 11.0f,
        //thrust = 1.9f,
        //turning = 0.4f,
    }
},

new() {
    name = "Adv. Sup. Rage Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.75f,
        firingCooldownDivider = 1.5f,
    }
},

new() {
    name = "Adv. Sup. Sardine Augmenter",
    tech = 20,
    multipliers = new() {
        //weight = -0.52f,
        //capacity = 1.65f,
    }
},

new() {
    name = "Demented Defensive Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 2.85f,
        shieldRegen = 0.78f,
        transferencePower = 0.3f,
    }
},

new() {
    name = "Demented Invigorating Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 5.9f,
        energyRegen = 0.88f,
        transferencePower = 0.32f,
    }
},

new() {
    name = "Demented Marksman Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.36f,
        range = 2.0f,
        //tracking = 1.0f,
        //radar = 0.5f,
    }
},

new() {
    name = "Demented Monkey Augmenter",
    tech = 20,
    multipliers = new() {
        //speed = 0.3f,
        //docking//speed = 3.0f,
        //thrust = 18.0f,
        //turning = 2.9f,
    }
},

new() {
    name = "Demented Patrol Augmenter",
    tech = 20,
    multipliers = new() {
        //radar = 4.0f,
        //visibility = -0.87f,
        //tractorPower = 0.75f,
    }
},

new() {
    name = "Demented Racer Augmenter",
    tech = 20,
    multipliers = new() {
        //speed = 1.29f,
        //docking//speed = 11.0f,
        //thrust = 1.9f,
        //turning = 0.3f,
    }
},

new() {
    name = "Demented Rage Augmenter",
    tech = 20,
    multipliers = new() {
        energyUseMultiplier = -0.15f,
        damage = 0.69f,
        firingCooldownDivider = 1.38f,
    }
},

new() {
    name = "Demented Sardine Augmenter",
    tech = 20,
    multipliers = new() {
        //weight = -0.55f,
        //capacity = 1.65f,
    }
},

new() {
    name = "Sup. Artillery Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.8f,
        firingCooldownDivider = -0.25f,
        range = 1.1f,
        //tracking = 1.0f,
        critChance = 0.13f,
    }
},

new() {
    name = "Sup. Assassin Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.45f,
        //speed = 0.3f,
        //radar = 2.0f,
        //visibility = -0.71f,
        critDamage = 1.0f,
    }
},

new() {
    name = "Sup. Barrage Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 2.5f,
        damage = 0.5f,
        firingCooldownDivider = 1.2f,
        range = 0.65f,
        //tracking = -0.33f,
    }
},

new() {
    name = "Sup. Defender Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 1.0f,
        energyRegen = 0.36f,
        firingCooldownDivider = 0.6f,
        //turning = 0.4f,
        hostility = 1.0f,
        resistances = 0.3f,
    }
},

new() {
    name = "Sup. Defensive Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 2.85f,
        shieldRegen = 0.78f,
    }
},

new() {
    name = "Sup. Frenzy Augmenter",
    tech = 20,
    multipliers = new() {
        shield = -0.18f,
        shieldRegen = -0.18f,
        energy = 1.0f,
        damage = 0.85f,
        firingCooldownDivider = 0.9f,
        range = -0.33f,
        //speed = 0.38f,
    }
},

new() {
    name = "Sup. Harrier Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.67f,
        firingCooldownDivider = 0.55f,
        range = 0.5f,
        //speed = 0.5f,
        //thrust = 1.6f,
        //turning = -0.33f,
        //visibility = 1.0f,
    }
},

new() {
    name = "Sup. Hauling Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 1.0f,
        //thrust = 2.0f,
        //turning = 0.6f,
        //capacity = 0.9f,
        //intertialDampening = 0.4f,
        //tractorPower = 1.15f,
    }
},

new() {
    name = "Sup. Holding Augmenter",
    tech = 20,
    multipliers = new() {
        energyRegen = 0.65f,
        //weight = -0.46f,
        //capacity = 1.1f,
        //intertialDampening = -0.18f,
    }
},

new() {
    name = "Sup. Insanity Augmenter",
    tech = 20,
    multipliers = new() {
        shield = -0.26f,
        energyRegen = 0.55f,
        damage = 0.35f,
        firingCooldownDivider = 1.7f,
        //weight = -0.18f,
    }
},

new() {
    name = "Sup. Interceptor Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 0.6f,
        damage = 0.4f,
        //tracking = 0.8f,
        //speed = 0.7f,
        //thrust = 2.0f,
        //turning = 0.6f,
        critChance = 0.2f,
    }
},

new() {
    name = "Sup. Invigorating Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 5.9f,
        energyRegen = 0.88f,
    }
},

new() {
    name = "Sup. Madness Augmenter",
    tech = 20,
    multipliers = new() {
        shield = -0.2f,
        energyUseMultiplier = -0.26f,
        damage = 0.15f,
        firingCooldownDivider = 2.0f,
        //speed = 0.36f,
        //thrust = 0.6f,
        //turning = 0.6f,
        //visibility = 2.0f,
    }
},

new() {
    name = "Sup. Marauder Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.9f,
        //speed = 0.4f,
        //thrust = 1.0f,
        //turning = 1.0f,
        //capacity = 0.2f,
        //visibility = -0.33f,
        resistances = -0.18f,
    }
},

new() {
    name = "Sup. Marksman Augmenter",
    tech = 20,
    multipliers = new() {
        range = 2.65f,
        //tracking = 1.3f,
    }
},

new() {
    name = "Sup. Messenger Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.8f,
        energy = 0.6f,
        //speed = 1.1f,
        //docking//speed = 4.0f,
        //thrust = 1.0f,
        //turning = 0.6f,
        //weight = -0.33f,
    }
},

new() {
    name = "Sup. Monkey Augmenter",
    tech = 20,
    multipliers = new() {
        //thrust = 22.0f,
        //turning = 3.5f,
    }
},

new() {
    name = "Sup. Obliteration Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.5f,
        firingCooldownDivider = 0.5f,
        range = 1.07f,
        critDamage = 0.9f,
    }
},

new() {
    name = "Sup. Patrol Augmenter",
    tech = 20,
    multipliers = new() {
        //radar = 9.0f,
        //visibility = -0.85f,
    }
},

new() {
    name = "Sup. Racer Augmenter",
    tech = 20,
    multipliers = new() {
        //speed = 1.17f,
        //docking//speed = 11.0f,
        //thrust = 1.8f,
        //turning = 0.28f,
    }
},

new() {
    name = "Sup. Rage Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.7f,
        firingCooldownDivider = 1.39f,
    }
},

new() {
    name = "Sup. Rejuvenating Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.7f,
        shieldRegen = 0.7f,
        energyRegen = 0.5f,
        resistances = 0.13f,
        transferencePower = 0.88f,
    }
},

new() {
    name = "Sup. Reviving Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.35f,
        shieldRegen = 0.9f,
        firingCooldownDivider = 0.9f,
        //speed = 0.2f,
        hostility = -0.33f,
        transferencePower = 0.9f,
    }
},

new() {
    name = "Sup. Sardine Augmenter",
    tech = 20,
    multipliers = new() {
        //weight = -0.5f,
        //capacity = 1.54f,
    }
},

new() {
    name = "Sup. Scoundrel Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.25f,
        damage = 0.7f,
        firingCooldownDivider = 0.7f,
        range = -0.25f,
        //visibility = -0.35f,
        resistances = 0.21f,
        critChance = 0.1f,
    }
},

new() {
    name = "Sup. Smuggling Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.4f,
        //speed = 0.78f,
        //thrust = 1.0f,
        //turning = 0.8f,
        //capacity = 0.55f,
        resistances = 0.1f,
    }
},

new() {
    name = "Sup. Stimulating Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.5f,
        shieldRegen = 0.6f,
        energy = 0.6f,
        energyRegen = 0.5f,
        damage = 0.18f,
        range = 0.3f,
        //tracking = 0.3f,
        //capacity = 0.15f,
        transferencePower = 0.2f,
    }
},

new() {
    name = "Sup. Vanguard Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.5f,
        energyRegen = 0.36f,
        damage = 0.48f,
        //speed = 0.2f,
        //thrust = 0.6f,
        hostility = 0.5f,
        resistances = 0.2f,
    }
},

new() {
    name = "Sup. Warrior Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.7f,
        energyUseMultiplier = -0.18f,
        damage = 0.8f,
        hostility = 0.7f,
        resistances = 0.14f,
    }
},

new() {
    name = "Ult. Artillery Augmenter",
    tech = 22,
    multipliers = new() {
        damage = 0.9f,
        firingCooldownDivider = -0.25f,
        range = 1.1f,
        //tracking = 1.0f,
        critChance = 0.15f,
    }
},

new() {
    name = "Ult. Assassin Augmenter",
    tech = 22,
    multipliers = new() {
        damage = 0.5f,
        //speed = 0.31f,
        //radar = 2.0f,
        //visibility = -0.75f,
        critDamage = 1.0f,
    }
},

new() {
    name = "Ult. Barrage Augmenter",
    tech = 22,
    multipliers = new() {
        energy = 2.5f,
        damage = 0.6f,
        firingCooldownDivider = 1.2f,
        range = 0.65f,
        //tracking = -0.25f,
    }
},

new() {
    name = "Ult. Defender Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 1.0f,
        energyRegen = 0.4f,
        firingCooldownDivider = 0.6f,
        //turning = 0.4f,
        hostility = 1.2f,
        resistances = 0.34f,
    }
},

new() {
    name = "Ult. Frenzy Augmenter",
    tech = 22,
    multipliers = new() {
        shield = -0.26f,
        shieldRegen = -0.26f,
        energy = 1.0f,
        damage = 1.0f,
        firingCooldownDivider = 1.0f,
        range = -0.4f,
        //speed = 0.4f,
    }
},

new() {
    name = "Ult. Harrier Augmenter",
    tech = 22,
    multipliers = new() {
        damage = 0.69f,
        firingCooldownDivider = 0.6f,
        range = 0.5f,
        //speed = 0.6f,
        //thrust = 1.6f,
        //turning = -0.33f,
        //visibility = 1.0f,
    }
},

new() {
    name = "Ult. Hauling Augmenter",
    tech = 22,
    multipliers = new() {
        energy = 1.0f,
        //thrust = 2.0f,
        //turning = 0.6f,
        //capacity = 1.0f,
        //intertialDampening = 0.4f,
        //tractorPower = 1.25f,
    }
},

new() {
    name = "Ult. Holding Augmenter",
    tech = 22,
    multipliers = new() {
        energyRegen = 0.65f,
        //weight = -0.46f,
        //capacity = 1.2f,
        //intertialDampening = -0.33f,
    }
},

new() {
    name = "Ult. Insanity Augmenter",
    tech = 22,
    multipliers = new() {
        shield = -0.33f,
        energyRegen = 0.6f,
        damage = 0.5f,
        firingCooldownDivider = 1.7f,
        //weight = -0.18f,
        resistances = -0.05f,
    }
},

new() {
    name = "Ult. Interceptor Augmenter",
    tech = 22,
    multipliers = new() {
        energy = 1.0f,
        damage = 0.45f,
        //tracking = 1.0f,
        //speed = 0.7f,
        //thrust = 2.0f,
        //turning = 0.6f,
        critChance = 0.2f,
    }
},

new() {
    name = "Ult. Madness Augmenter",
    tech = 22,
    multipliers = new() {
        shield = -0.33f,
        energyUseMultiplier = -0.33f,
        damage = 0.2f,
        firingCooldownDivider = 2.0f,
        //speed = 0.4f,
        //thrust = 0.6f,
        //turning = 0.6f,
        //visibility = 2.0f,
    }
},

new() {
    name = "Ult. Marauder Augmenter",
    tech = 22,
    multipliers = new() {
        damage = 1.0f,
        //speed = 0.42f,
        //thrust = 1.0f,
        //turning = 1.0f,
        //capacity = 0.2f,
        //visibility = -0.33f,
        resistances = -0.18f,
    }
},

new() {
    name = "Ult. Messenger Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.8f,
        energy = 0.8f,
        //speed = 1.15f,
        //docking//speed = 6.0f,
        //thrust = 1.0f,
        //turning = 0.6f,
        //weight = -0.46f,
    }
},

new() {
    name = "Ult. Obliteration Augmenter",
    tech = 22,
    multipliers = new() {
        damage = 0.55f,
        firingCooldownDivider = 0.55f,
        range = 1.1f,
        critDamage = 1.0f,
    }
},

new() {
    name = "Ult. Rejuvenating Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.8f,
        shieldRegen = 0.8f,
        energyRegen = 0.5f,
        resistances = 0.15f,
        transferencePower = 0.89f,
    }
},

new() {
    name = "Ult. Reviving Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.35f,
        shieldRegen = 1.0f,
        firingCooldownDivider = 1.0f,
        //speed = 0.2f,
        hostility = -0.33f,
        transferencePower = 1.0f,
    }
},

new() {
    name = "Ult. Scoundrel Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.25f,
        damage = 0.74f,
        firingCooldownDivider = 0.74f,
        range = -0.25f,
        //visibility = -0.4f,
        resistances = 0.24f,
        critChance = 0.1f,
    }
},

new() {
    name = "Ult. Smuggling Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.4f,
        //speed = 0.87f,
        //thrust = 1.0f,
        //turning = 0.8f,
        //capacity = 0.6f,
        resistances = 0.1f,
    }
},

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
        //tracking = 0.3f,
        //capacity = 0.15f,
        transferencePower = 0.25f,
    }
},

new() {
    name = "Ult. Vanguard Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.6f,
        energyRegen = 0.4f,
        damage = 0.49f,
        //speed = 0.2f,
        //thrust = 0.6f,
        hostility = 0.6f,
        resistances = 0.22f,
    }
},

new() {
    name = "Ult. Warrior Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.8f,
        energyUseMultiplier = -0.2f,
        damage = 0.82f,
        hostility = 0.8f,
        resistances = 0.16f,
    }
},

new() {
    name = "Augmenter Plug",
    tech = 0,
    multipliers = new() {
        energy = 0.6f,
    }
},

new() {
    name = "Blue Interceptor Augmenter",
    tech = 0,
    multipliers = new() {
        damage = 0.2f,
        //thrust = 0.4f,
        //turning = 0.15f,
    }
},

new() {
    name = "Enforcer Scout Augmenter",
    tech = 0,
    multipliers = new() {
        shieldRegen = 0.17f,
        energyRegen = 0.17f,
        //thrust = 0.2f,
        //turning = 0.2f,
    }
},

new() {
    name = "Flylet Broodship Augmenter",
    tech = 0,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.28f,
        firingCooldownDivider = 0.15f,
        range = 0.15f,
        //speed = 0.1f,
        //visibility = 1.0f,
    }
},

new() {
    name = "Oilheart's Augmenter",
    tech = 0,
    multipliers = new() {
        shield = 0.38f,
        energyRegen = 0.18f,
    }
},

new() {
    name = "Volcom Modifications",
    tech = 0,
    multipliers = new() {
        energy = 0.5f,
        firingCooldownDivider = 0.18f,
        //speed = 0.09f,
        critChance = 0.1f,
    }
},

new() {
    name = "Flyboy Augmenter",
    tech = 1,
    multipliers = new() {
        shieldRegen = 0.1f,
        energy = 0.1f,
        damage = 0.24f,
    }
},

new() {
    name = "Nexus Augmenter",
    tech = 1,
    multipliers = new() {
        //docking//speed = 1.0f,
        //capacity = 0.37f,
    }
},

new() {
    name = "Rattie Moe Augmenter",
    tech = 1,
    multipliers = new() {
        firingCooldownDivider = 0.3f,
        range = 0.26f,
        //speed = 0.04f,
        //capacity = 0.1f,
    }
},

new() {
    name = "The Maggot Augmenter",
    tech = 1,
    multipliers = new() {
        shield = 0.33f,
        damage = 0.2f,
    }
},

new() {
    name = "Cadet Sniper Badge",
    tech = 2,
    multipliers = new() {
        damage = 0.12f,
        firingCooldownDivider = -0.17f,
        range = 0.4f,
        //tracking = 0.6f,
    }
},

new() {
    name = "Creaky's Oil Can",
    tech = 2,
    multipliers = new() {
        damage = 0.15f,
        firingCooldownDivider = 0.15f,
        //speed = 0.15f,
        //turning = 0.15f,
        //radar = 0.15f,
    }
},

new() {
    name = "Cadet Augmenter",
    tech = 3,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyRegen = 0.2f,
        firingCooldownDivider = 0.16f,
        resistances = 0.03f,
        //weaponHold = 0.4f,
    }
},

new() {
    name = "Frost Augmenter",
    tech = 3,
    multipliers = new() {
        energy = 0.55f,
        energyRegen = 0.35f,
        //visibility = 0.3f,
        //weaponHold = 1.0f,
    }
},

new() {
    name = "Jujo'qii Augmenter",
    tech = 3,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.4f,
        damage = 0.17f,
        firingCooldownDivider = 0.15f,
        //capacity = 0.05f,
        hostility = 0.2f,
        resistances = 0.03f,
    }
},

new() {
    name = "Lyceum Initiate Augmenter",
    tech = 3,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyRegen = 0.2f,
        damage = 0.04f,
        firingCooldownDivider = 0.2f,
        //turning = 0.2f,
    }
},

new() {
    name = "Nexus Scion Augmenter",
    tech = 3,
    multipliers = new() {
        shieldRegen = 0.65f,
        //speed = 0.1f,
    }
},

new() {
    name = "Piman's Augmenter",
    tech = 3,
    multipliers = new() {
        //capacity = 0.53f,
    }
},

new() {
    name = "Pyrite Augmenter",
    tech = 3,
    multipliers = new() {
        energyUseMultiplier = -0.41f,
        //visibility = 2.0f,
        critChance = 0.1f,
    }
},

new() {
    name = "Slimebottle's Augmenter",
    tech = 3,
    multipliers = new() {
        shield = 0.16f,
        energyRegen = 0.4f,
        //turning = 0.35f,
    }
},

new() {
    name = "Solo's Special Modifications",
    tech = 3,
    multipliers = new() {
        shield = 0.3f,
        //speed = 0.1f,
        //thrust = 0.4f,
        //capacity = 0.3f,
    }
},

new() {
    name = "Unger's Energy Augmenter",
    tech = 3,
    multipliers = new() {
        energy = 1.5f,
        energyRegen = 0.2f,
        energyUseMultiplier = -0.03f,
        //speed = 0.11f,
    }
},

new() {
    name = "Zobitan Augmenter",
    tech = 3,
    multipliers = new() {
        shield = 0.7f,
        shieldRegen = 0.38f,
    }
},

new() {
    name = "Rime Augmenter",
    tech = 4,
    multipliers = new() {
        shield = 0.2f,
        damage = 0.1f,
        //capacity = 0.2f,
        critChance = 0.07f,
        transferencePower = 0.3f,
    }
},

new() {
    name = "Tear Augmenter",
    tech = 4,
    multipliers = new() {
        energy = 1.4f,
        damage = 0.35f,
        firingCooldownDivider = -0.27f,
    }
},

new() {
    name = "Barbe Bleu's Mods Augmenter",
    tech = 5,
    multipliers = new() {
        shield = 0.45f,
        energyRegen = 0.3f,
        firingCooldownDivider = 0.35f,
    }
},

new() {
    name = "Glacial Augmenter",
    tech = 5,
    multipliers = new() {
        energyUseMultiplier = -0.26f,
        firingCooldownDivider = 0.2f,
        //visibility = 0.3f,
        resistances = 0.15f,
    }
},

new() {
    name = "Inferno Augmenter",
    tech = 5,
    multipliers = new() {
        shield = -0.33f,
        shieldRegen = -0.18f,
        damage = 0.4f,
        range = 0.33f,
        //tracking = 0.33f,
    }
},

new() {
    name = "Magmarar Augmenter",
    tech = 5,
    multipliers = new() {
        energy = 1.1f,
        firingCooldownDivider = 0.4f,
        //tracking = 0.6f,
        //speed = 0.15f,
    }
},

new() {
    name = "Prefect Augmenter",
    tech = 5,
    multipliers = new() {
        shieldRegen = 0.15f,
        energyRegen = 0.15f,
        firingCooldownDivider = 0.25f,
        range = 0.2f,
        //tracking = 0.2f,
        //speed = 0.05f,
        hostility = -0.1f,
        resistances = 0.05f,
    }
},

new() {
    name = "Tinted Augmenter",
    tech = 5,
    multipliers = new() {
        damage = 0.22f,
        //radar = -0.67f,
        //visibility = -0.76f,
    }
},

new() {
    name = "Golden Augmenter",
    tech = 6,
    multipliers = new() {
        shield = 0.4f,
        energyUseMultiplier = -0.39f,
        //radar = 0.4f,
        //visibility = 3.0f,
        critChance = 0.2f,
    }
},

new() {
    name = "Ismail Augmenter",
    tech = 6,
    multipliers = new() {
        //docking//speed = 4.38f,
        //thrust = 0.6f,
        //turning = 0.4f,
        //capacity = 0.48f,
    }
},

new() {
    name = "Lavrite Augmenter",
    tech = 6,
    multipliers = new() {
        energy = 0.6f,
        energyRegen = 0.26f,
        energyUseMultiplier = -0.1f,
        firingCooldownDivider = 0.2f,
        //tracking = 0.13f,
        //thrust = 0.28f,
        //capacity = 0.15f,
    }
},

new() {
    name = "Opaque Augmenter",
    tech = 6,
    multipliers = new() {
        damage = 0.31f,
        //radar = -0.67f,
        //visibility = -0.76f,
    }
},

new() {
    name = "Vulcanox Augmenter",
    tech = 6,
    multipliers = new() {
        energy = 0.7f,
        //capacity = 0.28f,
        //visibility = 0.1f,
        resistances = 0.19f,
    }
},

new() {
    name = "Calcite Augmenter",
    tech = 7,
    multipliers = new() {
        shield = 0.4f,
        energy = 0.4f,
        //capacity = 0.4f,
        //visibility = 1.0f,
        resistances = 0.13f,
    }
},

new() {
    name = "Hue Augmenter",
    tech = 7,
    multipliers = new() {
        energy = 0.4f,
        energyRegen = 0.35f,
        //visibility = 1.0f,
        resistances = 0.2f,
    }
},

new() {
    name = "Infernal Augmenter",
    tech = 7,
    multipliers = new() {
        shield = -0.43f,
        shieldRegen = -0.33f,
        damage = 0.55f,
        range = 0.5f,
        //tracking = 0.5f,
    }
},

new() {
    name = "Infernus Augmenter",
    tech = 7,
    multipliers = new() {
        energyRegen = 0.4f,
        firingCooldownDivider = 0.5f,
        range = 0.3f,
    }
},

new() {
    name = "Sapphire Augmenter",
    tech = 7,
    multipliers = new() {
        shield = 1.1f,
        energyUseMultiplier = -0.25f,
        //thrust = 0.6f,
    }
},

new() {
    name = "Suqqa KoQuii Akk'oj",
    tech = 7,
    multipliers = new() {
        damage = 0.15f,
        //speed = 0.06f,
        //visibility = -0.67f,
        critChance = 0.05f,
        critDamage = 0.4f,
    }
},

new() {
    name = "ZetaAug",
    tech = 7,
    multipliers = new() {
        //speed = 0.3f,
        //docking//speed = 2.0f,
        //capacity = 0.3f,
        //radar = 1.3f,
    }
},

new() {
    name = "Zombie Rat Queen's Augmenter",
    tech = 7,
    multipliers = new() {
        energy = 1.0f,
        energyRegen = 0.6f,
        range = 0.3f,
        //visibility = 0.3f,
    }
},

new() {
    name = "Banu Qo Akk'oj",
    tech = 8,
    multipliers = new() {
        shield = 0.38f,
        energy = 1.0f,
        energyRegen = 0.1f,
        damage = 0.16f,
        firingCooldownDivider = 0.28f,
        range = 0.37f,
    }
},

new() {
    name = "Goblin Augmenter",
    tech = 8,
    multipliers = new() {
        damage = 0.4f,
        firingCooldownDivider = -0.19f,
        range = 0.65f,
        //turning = -0.2f,
        hostility = 0.2f,
    }
},

new() {
    name = "Sergeant's Enforcer Augmenter",
    tech = 8,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.45f,
        energyRegen = 0.45f,
        hostility = 0.3f,
    }
},

new() {
    name = "KoQuii Ukuk Akk'oj",
    tech = 9,
    multipliers = new() {
        energyUseMultiplier = -0.09f,
        damage = 0.25f,
        range = 0.4f,
        //visibility = -0.67f,
    }
},

new() {
    name = "Rock Augmenter",
    tech = 9,
    multipliers = new() {
        shield = 0.4f,
        damage = 0.37f,
        range = 0.4f,
        //tracking = 0.25f,
        //weight = 0.2f,
    }
},

new() {
    name = "Ruby Augmenter",
    tech = 9,
    multipliers = new() {
        shieldRegen = 0.8f,
        energy = 1.0f,
        //radar = 1.9f,
    }
},

new() {
    name = "Volt Augmenter",
    tech = 9,
    multipliers = new() {
        energy = 1.95f,
        energyRegen = 0.6f,
    }
},

new() {
    name = "Blue Beta Augmenter",
    tech = 10,
    multipliers = new() {
        energy = 2.0f,
        damage = 0.25f,
        //radar = 0.6f,
        //visibility = -0.66f,
    }
},

new() {
    name = "Dark Augmenter",
    tech = 10,
    multipliers = new() {
        shieldRegen = 0.1f,
        energy = 0.25f,
        //turning = 0.3f,
        //capacity = 0.1f,
        //visibility = -0.75f,
        resistances = 0.05f,
        critChance = 0.2f,
    }
},

new() {
    name = "Solid Rock Augmenter",
    tech = 10,
    multipliers = new() {
        shield = 0.4f,
        damage = 0.43f,
        range = 0.45f,
        //tracking = 0.3f,
        //weight = 0.3f,
        resistances = 0.02f,
    }
},

new() {
    name = "Angel Augmenter",
    tech = 11,
    multipliers = new() {
        shieldRegen = 0.5f,
        energyRegen = 0.2f,
        hostility = -0.7f,
        transferencePower = 0.3f,
    }
},

new() {
    name = "Emerald Augmenter",
    tech = 11,
    multipliers = new() {
        damage = 0.43f,
        //turning = 1.05f,
        //capacity = 0.2f,
    }
},

new() {
    name = "Pirate's Mark",
    tech = 11,
    multipliers = new() {
        shield = 0.6f,
        damage = 0.25f,
        firingCooldownDivider = 0.25f,
        //capacity = 0.2f,
        //visibility = -0.36f,
        hostility = 0.7f,
        critChance = 0.05f,
    }
},

new() {
    name = "Gonzales Augmenter",
    tech = 12,
    multipliers = new() {
        range = 0.44f,
        //tracking = 0.6f,
        //speed = 0.83f,
        //docking//speed = 4.0f,
        //thrust = -0.5f,
        //turning = -0.5f,
    }
},

new() {
    name = "Serenity Augmenter",
    tech = 12,
    multipliers = new() {
        shield = 1.15f,
        shieldRegen = 0.5f,
        //speed = -0.23f,
        resistances = 0.2f,
    }
},

new() {
    name = "Aku KoQuii Augmenter",
    tech = 13,
    multipliers = new() {
        shield = 0.25f,
        energyRegen = 0.6f,
        //capacity = 0.06f,
        //visibility = -0.67f,
        resistances = 0.05f,
    }
},

new() {
    name = "Bellarmine Augmenter",
    tech = 13,
    multipliers = new() {
        energy = 2.2f,
        energyRegen = 0.7f,
        range = 0.24f,
        //thrust = 2.0f,
    }
},

new() {
    name = "Diamond Augmenter",
    tech = 13,
    multipliers = new() {
        range = 0.7f,
        resistances = 0.32f,
        //intertialDampening = -0.4f,
    }
},

new() {
    name = "KoQuii' Vazuk Augmenter",
    tech = 13,
    multipliers = new() {
        shield = 0.4f,
        shieldRegen = 0.25f,
        firingCooldownDivider = 0.85f,
        //visibility = -0.67f,
        critChance = 0.1f,
    }
},

new() {
    name = "Parsley Augmenter",
    tech = 13,
    multipliers = new() {
        energyRegen = 0.5f,
        //speed = 0.16f,
        critChance = 0.2f,
        critDamage = 0.6f,
    }
},

new() {
    name = "Thorn Augmenter",
    tech = 14,
    multipliers = new() {
        energyRegen = 0.45f,
        damage = 0.2f,
        //thrust = 0.4f,
        //turning = 0.8f,
        //tractorPower = 0.4f,
    }
},

new() {
    name = "Blue Gamma Augmenter",
    tech = 15,
    multipliers = new() {
        shield = 0.6f,
        energy = 1.0f,
        damage = 0.6f,
        firingCooldownDivider = -0.6f,
        //thrust = 0.4f,
        //turning = 0.4f,
        //radar = 1.0f,
        //visibility = -0.66f,
    }
},

new() {
    name = "Bouquet Augmenter",
    tech = 15,
    multipliers = new() {
        energy = 1.5f,
        energyRegen = 0.8f,
        damage = -0.32f,
        //speed = 0.35f,
        //docking//speed = 1.5f,
        //thrust = 0.8f,
        hostility = -0.45f,
    }
},

new() {
    name = "Grinch's Special Augmenter",
    tech = 16,
    multipliers = new() {
        shield = 1.1f,
        energy = 1.2f,
        damage = 0.5f,
        hostility = 1.0f,
    }
},

new() {
    name = "Ishi Augmenter",
    tech = 16,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.45f,
        //tracking = 0.45f,
        //speed = 0.3f,
        //thrust = 0.9f,
        //turning = 0.9f,
        //visibility = -0.67f,
    }
},

new() {
    name = "Qokuji Augmenter",
    tech = 16,
    multipliers = new() {
        shield = 0.75f,
        energy = 0.4f,
        damage = 0.35f,
        range = 0.25f,
        //speed = 0.07f,
        //visibility = -0.67f,
    }
},

new() {
    name = "Slumber Augmenter",
    tech = 16,
    multipliers = new() {
        shield = 0.9f,
        energy = 1.4f,
        //thrust = -0.1f,
        //turning = -0.33f,
        //capacity = 0.4f,
        critChance = 0.15f,
        critDamage = 0.6f,
    }
},

new() {
    name = "Wyrm Augmenter",
    tech = 16,
    multipliers = new() {
        shieldRegen = 0.7f,
        energy = 1.0f,
        energyRegen = 0.3f,
        damage = 0.14f,
        firingCooldownDivider = 0.4f,
        //tracking = 0.4f,
    }
},

new() {
    name = "Hibernation Augmenter",
    tech = 17,
    multipliers = new() {
        shield = 0.9f,
        energy = 1.4f,
        //thrust = -0.3f,
        //turning = -0.46f,
        //capacity = 0.5f,
        critChance = 0.2f,
        critDamage = 0.75f,
    }
},

new() {
    name = "Arson Augmenter",
    tech = 18,
    multipliers = new() {
        energyRegen = 0.6f,
        energyUseMultiplier = -0.19f,
        firingCooldownDivider = 0.3f,
        range = 0.35f,
        //tracking = 0.95f,
        //speed = 0.18f,
        hostility = 0.2f,
        critChance = 0.2f,
    }
},

new() {
    name = "Bunny Augmenter",
    tech = 18,
    multipliers = new() {
        shieldRegen = 0.34f,
        energyRegen = 0.34f,
        damage = 0.34f,
        //thrust = 0.34f,
        //turning = 0.34f,
        resistances = 0.34f,
    }
},

new() {
    name = "Metis Augmenter",
    tech = 18,
    multipliers = new() {
        shield = 1.0f,
        damage = 0.7f,
        firingCooldownDivider = 0.25f,
        //turning = 0.1f,
        //capacity = -0.1f,
        //radar = 3.0f,
    }
},

new() {
    name = "One Dozen Roses Augmenter",
    tech = 18,
    multipliers = new() {
        shield = -0.33f,
        energyUseMultiplier = -0.16f,
        damage = 0.9f,
        //tracking = -0.26f,
        //speed = 0.03f,
        //docking//speed = -0.67f,
        hostility = 1.0f,
        resistances = 0.1f,
    }
},

new() {
    name = "Rose Augmenter",
    tech = 18,
    multipliers = new() {
        shield = -0.33f,
        energyUseMultiplier = -0.1f,
        damage = 0.9f,
        //tracking = -0.26f,
        //speed = 0.03f,
        //docking//speed = -0.67f,
        hostility = 1.0f,
        resistances = 0.07f,
    }
},

new() {
    name = "Subnavigator's Augmenter",
    tech = 18,
    multipliers = new() {
        shield = 0.4f,
        shieldRegen = 0.4f,
        damage = 0.35f,
        firingCooldownDivider = 0.25f,
        resistances = 0.25f,
    }
},

new() {
    name = "Two Dozen Roses Augmenter",
    tech = 18,
    multipliers = new() {
        shield = -0.33f,
        energyUseMultiplier = -0.22f,
        damage = 0.9f,
        //tracking = -0.26f,
        //speed = 0.03f,
        //docking//speed = -0.67f,
        hostility = 1.0f,
        resistances = 0.12f,
    }
},

new() {
    name = "Vesta Augmenter",
    tech = 18,
    multipliers = new() {
        shield = 0.6f,
        shieldRegen = 0.8f,
        energy = 1.0f,
        damage = 0.4f,
        range = 0.4f,
        resistances = 0.05f,
    }
},

new() {
    name = "Calypso Augmenter",
    tech = 19,
    multipliers = new() {
        //docking//speed = 9.5f,
        //thrust = 0.6f,
        //turning = 0.34f,
        //weight = -0.46f,
        //capacity = 1.08f,
    }
},

new() {
    name = "Calypso+ Augmenter",
    tech = 19,
    multipliers = new() {
        //docking//speed = 10.0f,
        //thrust = 0.66f,
        //turning = 0.34f,
        //weight = -0.54f,
        //capacity = 1.14f,
    }
},

new() {
    name = "Green Augmenter",
    tech = 19,
    multipliers = new() {
        energy = 2.4f,
        damage = 0.27f,
        firingCooldownDivider = 0.8f,
        range = 0.5f,
        //radar = 1.1f,
    }
},

new() {
    name = "La Buse Augmenter",
    tech = 19,
    multipliers = new() {
        firingCooldownDivider = 1.25f,
        //speed = 0.35f,
        //capacity = 0.2f,
        hostility = 1.2f,
        critDamage = 0.6f,
        //weaponsSlots = 3.0f,
    }
},

new() {
    name = "Reaver Augmenter",
    tech = 19,
    multipliers = new() {
        damage = 0.6f,
        range = 0.3f,
        //speed = 0.3f,
        //thrust = 0.55f,
        //capacity = 0.19f,
        hostility = 0.8f,
        resistances = -0.1f,
        critChance = 0.2f,
        critDamage = 0.4f,
    }
},

new() {
    name = "Sup. Augmenter Plug",
    tech = 19,
    multipliers = new() {
        energy = 2.84f,
    }
},

new() {
    name = "Wattage Augmenter",
    tech = 19,
    multipliers = new() {
        shield = 0.4f,
        energy = 0.2f,
        energyRegen = 0.2f,
        energyUseMultiplier = -0.38f,
        damage = 0.4f,
        range = 0.5f,
        //visibility = 1.0f,
    }
},

new() {
    name = "Albatross Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.9f,
        energyRegen = 0.8f,
        firingCooldownDivider = 0.8f,
        range = 0.4f,
        //tracking = 0.6f,
        //visibility = 0.8f,
    }
},

new() {
    name = "Arsonist's Augmenter",
    tech = 20,
    multipliers = new() {
        energyRegen = 0.6f,
        energyUseMultiplier = -0.33f,
        //tracking = 0.6f,
        //speed = 0.2f,
        hostility = 0.4f,
        critChance = 0.15f,
        critDamage = 0.3f,
    }
},

new() {
    name = "Astralogica Augmenter",
    tech = 20,
    multipliers = new() {
        //speed = 0.58f,
        //capacity = 0.6f,
        //visibility = 2.0f,
        hostility = -0.4f,
        resistances = 0.2f,
    }
},

new() {
    name = "Astranomologica Augmenter",
    tech = 20,
    multipliers = new() {
        //speed = 0.44f,
        //capacity = 0.66f,
        //visibility = 2.4f,
        hostility = -0.52f,
        resistances = 0.3f,
    }
},

new() {
    name = "Conclusion Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 1.7f,
        energyUseMultiplier = -0.3f,
        //tracking = 1.0f,
        critChance = 0.22f,
        critDamage = 0.44f,
    }
},

new() {
    name = "Dark Gyre Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.6f,
        energy = 0.8f,
        damage = 0.8f,
        range = 0.1f,
        //turning = 0.4f,
        //capacity = 0.2f,
        hostility = 0.4f,
    }
},

new() {
    name = "Dark Inferno Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.7f,
        range = 0.55f,
        //tracking = 0.6f,
        //speed = 0.15f,
        //radar = 1.2f,
        resistances = 0.08f,
    }
},

new() {
    name = "El Draque Augmenter",
    tech = 20,
    multipliers = new() {
        energyRegen = 0.67f,
        firingCooldownDivider = 1.0f,
        //thrust = 2.0f,
        //visibility = 1.0f,
        critDamage = 0.95f,
        //weaponsSlots = 4.0f,
    }
},

new() {
    name = "Equalaugmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.22f,
        shieldRegen = 0.22f,
        energy = 0.22f,
        energyRegen = 0.22f,
        energyUseMultiplier = -0.2f,
        range = 0.22f,
        //speed = 0.22f,
        //thrust = 0.22f,
        //turning = 0.22f,
        //visibility = -0.2f,
        resistances = 0.22f,
    }
},

new() {
    name = "Forgone Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 1.55f,
        energyUseMultiplier = -0.3f,
        //tracking = 0.85f,
        critChance = 0.2f,
        critDamage = 0.4f,
    }
},

new() {
    name = "Greener Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 2.5f,
        damage = 0.32f,
        firingCooldownDivider = 0.88f,
        range = 0.55f,
        //radar = 1.6f,
    }
},

new() {
    name = "Mad Scientist Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 0.7f,
        energyRegen = 0.7f,
        firingCooldownDivider = 0.85f,
        //speed = 0.4f,
        //docking//speed = 1.5f,
        //capacity = 0.1f,
    }
},

new() {
    name = "Mattock Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.44f,
        firingCooldownDivider = 0.66f,
        //tracking = -0.25f,
        //thrust = 1.1f,
        //turning = 0.66f,
        resistances = 0.3f,
    }
},

new() {
    name = "Navigator's Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.45f,
        shieldRegen = 0.45f,
        damage = 0.4f,
        firingCooldownDivider = 0.3f,
        resistances = 0.25f,
    }
},

new() {
    name = "Pick Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.45f,
        firingCooldownDivider = 0.6f,
        //tracking = -0.2f,
        //thrust = 1.0f,
        //turning = 0.6f,
        resistances = 0.24f,
    }
},

new() {
    name = "Poseidon, the Earthshaker",
    tech = 20,
    multipliers = new() {
        shield = 1.35f,
        shieldRegen = 0.6f,
        energyRegen = 0.6f,
        damage = 0.2f,
    }
},

new() {
    name = "Qa Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.7f,
        energyRegen = 0.45f,
        damage = 0.45f,
        //visibility = -0.67f,
        resistances = 0.1f,
    }
},

new() {
    name = "Qokujiii Qa'ik Akk'oj",
    tech = 20,
    multipliers = new() {
        shield = 0.5f,
        energy = 2.0f,
        energyRegen = 0.5f,
        damage = 0.49f,
        firingCooldownDivider = 0.5f,
    }
},

new() {
    name = "Sivar's Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 2.0f,
        energyUseMultiplier = -0.25f,
        damage = 0.4f,
        firingCooldownDivider = 0.8f,
        //speed = 0.2f,
        //thrust = 1.0f,
        //turning = 0.5f,
        critChance = -0.1f,
    }
},

new() {
    name = "Vulture Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.5f,
        energy = 0.8f,
        damage = 0.5f,
        firingCooldownDivider = 0.65f,
        range = -0.2f,
        //speed = 0.35f,
        //visibility = 1.0f,
        hostility = 0.4f,
        resistances = 0.1f,
    }
},

new() {
    name = "Zombie Rat Broodmother's Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 1.0f,
        energyRegen = 0.75f,
        damage = 0.3f,
        range = 0.4f,
        //tracking = 0.4f,
        //visibility = 1.0f,
        resistances = 0.14f,
    }
},

new() {
    name = "Artemis Patrol Augmenter",
    tech = 21,
    multipliers = new() {
        range = 0.6f,
        //tracking = 0.9f,
        //radar = 8.0f,
        //visibility = -0.75f,
    }
},

new() {
    name = "Capital Defensive Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 0.7f,
        shieldRegen = 0.35f,
        //speed = 0.11f,
        //capacity = 0.45f,
        //radar = 1.5f,
        resistances = 0.37f,
    }
},

new() {
    name = "Capital Offensive Augmenter",
    tech = 21,
    multipliers = new() {
        energyRegen = 0.6f,
        energyUseMultiplier = -0.2f,
        damage = 0.48f,
        firingCooldownDivider = 0.7f,
        range = 0.3f,
    }
},

new() {
    name = "Cerberus Augmenter",
    tech = 21,
    multipliers = new() {
        range = -0.4f,
        //tracking = 1.0f,
        //speed = -0.1f,
        //radar = 4.0f,
        //visibility = 1.0f,
        hostility = 0.4f,
        critChance = -0.18f,
        //weaponHold = 0.5f,
        //multifiring = 200.0f,
    }
},

new() {
    name = "Dark Thorn Augmenter",
    tech = 21,
    multipliers = new() {
        energyRegen = 0.8f,
        damage = 0.35f,
        //thrust = 0.6f,
        //turning = 0.7f,
        //tractorPower = 0.65f,
    }
},

new() {
    name = "Divine Wattage Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 0.4f,
        energy = 0.2f,
        energyRegen = 0.3f,
        energyUseMultiplier = -0.43f,
        damage = 0.55f,
        range = 0.5f,
        //visibility = 3.0f,
    }
},

new() {
    name = "Hawk Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 0.7f,
        energyUseMultiplier = -0.12f,
        damage = 0.8f,
        //tracking = 0.3f,
        //speed = 0.14f,
        //thrust = 0.6f,
        //turning = 0.3f,
        //radar = 1.0f,
        //visibility = 1.0f,
        critChance = 0.1f,
    }
},

new() {
    name = "Hermes Patrol Augmenter",
    tech = 21,
    multipliers = new() {
        shieldRegen = 0.3f,
        //speed = 0.4f,
        //docking//speed = 2.4f,
        //thrust = 1.1f,
        //radar = 8.0f,
        //visibility = -0.61f,
    }
},

new() {
    name = "Invigorating Aphrodite Augmenter",
    tech = 21,
    multipliers = new() {
        energy = 1.9f,
        energyRegen = 0.7f,
        damage = 0.4f,
        //docking//speed = 3.0f,
        //thrust = 0.6f,
        //turning = 0.6f,
    }
},

new() {
    name = "Invigorating Dionysis Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 1.0f,
        energy = 2.0f,
        energyRegen = 0.7f,
        damage = 0.24f,
        //docking//speed = 2.0f,
        //thrust = -0.26f,
        //turning = -0.1f,
    }
},

new() {
    name = "Kidd's Modification",
    tech = 21,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 0.5f,
        firingCooldownDivider = 0.8f,
        range = 0.4f,
        //turning = 0.4f,
        resistances = 0.36f,
    }
},

new() {
    name = "Markswoman Artemis Augmenter",
    tech = 21,
    multipliers = new() {
        damage = 0.2f,
        firingCooldownDivider = 0.2f,
        range = 1.5f,
        //tracking = 2.0f,
        //visibility = -0.34f,
    }
},

new() {
    name = "Nightfury's Anger",
    tech = 21,
    multipliers = new() {
        shield = 1.4f,
        energy = 1.0f,
        energyUseMultiplier = 0.24f,
        damage = 0.7f,
        firingCooldownDivider = 0.9f,
        range = 0.5f,
        //speed = 0.15f,
        //thrust = -0.18f,
        //turning = -0.33f,
        //capacity = -0.1f,
        //radar = -0.26f,
        //visibility = 2.0f,
    }
},

new() {
    name = "Nightfury's Patience",
    tech = 21,
    multipliers = new() {
        shieldRegen = 1.0f,
        energyUseMultiplier = 0.24f,
        damage = 0.4f,
        firingCooldownDivider = 0.8f,
        range = 0.3f,
        //tracking = 0.4f,
        //thrust = -0.18f,
        //turning = -0.33f,
        //capacity = -0.1f,
        //visibility = 2.0f,
        resistances = 0.3f,
    }
},

new() {
    name = "Racing Hermes Augmenter",
    tech = 21,
    multipliers = new() {
        shieldRegen = 0.5f,
        //speed = 0.6f,
        //docking//speed = 12.0f,
        //thrust = 2.6f,
        //turning = 0.38f,
        //visibility = -0.61f,
    }
},

new() {
    name = "Raging Aphrodite Augmenter",
    tech = 21,
    multipliers = new() {
        damage = 0.8f,
        firingCooldownDivider = 0.8f,
        //docking//speed = 3.0f,
        //thrust = 0.6f,
        //turning = 0.6f,
    }
},

new() {
    name = "Raging Dionysis Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 1.0f,
        damage = 0.65f,
        firingCooldownDivider = 0.8f,
        //docking//speed = 2.0f,
        //thrust = -0.26f,
        //turning = -0.1f,
    }
},

new() {
    name = "Tarkin's Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 1.0f,
        energy = 0.4f,
        energyRegen = 0.4f,
        energyUseMultiplier = -0.18f,
        damage = -0.18f,
        firingCooldownDivider = 0.2f,
        range = 0.4f,
        //thrust = 0.4f,
        //turning = 0.4f,
        //visibility = 1.0f,
        hostility = 1.6f,
        resistances = 0.2f,
        critChance = 0.05f,
    }
},

new() {
    name = "Zebucaugmenter",
    tech = 21,
    multipliers = new() {
        energyUseMultiplier = 0.3f,
        damage = 1.35f,
        firingCooldownDivider = -0.25f,
        //tracking = 0.95f,
        //docking//speed = 0.6f,
        //turning = 0.4f,
        //weaponsSlots = 1.0f,
    }
},

new() {
    name = "Chronos Augmenter",
    tech = 22,
    multipliers = new() {
        energy = 0.58f,
        damage = 0.58f,
        //capacity = 0.58f,
        //tractorPower = 0.58f,
    }
},

new() {
    name = "Chronos+ Augmenter",
    tech = 22,
    multipliers = new() {
        energy = 0.62f,
        damage = 0.62f,
        //capacity = 0.62f,
        //tractorPower = 0.62f,
    }
},

new() {
    name = "Cygnus Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 1.0f,
        shieldRegen = 0.3f,
        energyRegen = 0.4f,
        damage = 0.6f,
        firingCooldownDivider = 0.1f,
        //docking//speed = 1.0f,
        //thrust = -0.18f,
        //turning = 0.4f,
    }
},

new() {
    name = "Delquadrikamdon Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.5f,
        energyRegen = 0.3f,
        damage = 0.65f,
        range = 0.25f,
        resistances = 0.3f,
    }
},

new() {
    name = "Divine Augmenter",
    tech = 22,
    multipliers = new() {
        //docking//speed = 12.5f,
        //thrust = 0.72f,
        //turning = 0.4f,
        //weight = -0.61f,
        //capacity = 1.2f,
    }
},

new() {
    name = "Adamantiumized Delquadrikamdon Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.7f,
        energyRegen = 0.5f,
        damage = 0.7f,
        range = 0.5f,
        //projectileVelocity = 0.5f,
    }
},

new() {
    name = "Faded Delquadrikamdon Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.45f,
        energyRegen = 0.5f,
        damage = 0.95f,
        range = 0.3f,
        //visibility = -0.5f,
    }
},

new() {
    name = "Grand Moff Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 1.75f,
        energy = 0.4f,
        damage = -0.08f,
        range = 0.5f,
        //thrust = 1.5f,
        hostility = 2.0f,
        resistances = 0.4f,
    }
},

new() {
    name = "Grand Navigator's Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.45f,
        shieldRegen = 0.45f,
        damage = 0.45f,
        firingCooldownDivider = 0.4f,
        resistances = 0.25f,
    }
},

new() {
    name = "Grand Navigator's Defensive Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.7f,
        shieldRegen = 0.4f,
        energyRegen = 0.45f,
        //capacity = 0.4f,
        resistances = 0.32f,
    }
},

new() {
    name = "Grand Navigator's Offensive Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.65f,
        energy = 1.0f,
        energyUseMultiplier = -0.16f,
        damage = 0.58f,
        firingCooldownDivider = 0.7f,
        range = 0.3f,
        resistances = 0.1f,
    }
},

new() {
    name = "Lunarian Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.65f,
        energyRegen = 0.5f,
        energyUseMultiplier = -0.12f,
        damage = 0.6f,
        firingCooldownDivider = 0.8f,
    }
},

new() {
    name = "Ohm Augmenter",
    tech = 22,
    multipliers = new() {
        energy = 0.6f,
        energyRegen = 0.6f,
        energyUseMultiplier = -0.4f,
        range = -0.2f,
        //visibility = 4.0f,
        resistances = 0.4f,
        //intertialDampening = -0.53f,
        //weaponHold = 0.5f,
    }
},

new() {
    name = "Perilous Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 1.3f,
        energyRegen = 0.45f,
        firingCooldownDivider = 0.7f,
        range = 0.4f,
        resistances = 0.27f,
    }
},

new() {
    name = "Qa'ik Banu Akk'oj",
    tech = 22,
    multipliers = new() {
        shield = 0.6f,
        shieldRegen = 0.6f,
        energyRegen = 0.3f,
        damage = 0.35f,
        firingCooldownDivider = 0.35f,
        range = 1.0f,
        //capacity = 0.09f,
        transferencePower = 0.1f,
    }
},

new() {
    name = "Qa'ik Urk'qii Akk'oj",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.55f,
        damage = 0.55f,
        resistances = 0.35f,
        critChance = 0.2f,
        critDamage = 0.6f,
    }
},

new() {
    name = "Qa'ik Vazuk Akk'oj",
    tech = 22,
    multipliers = new() {
        shield = 1.5f,
        energyUseMultiplier = 0.2f,
        damage = 0.7f,
        firingCooldownDivider = 1.3f,
        //intertialDampening = -0.33f,
    }
},

new() {
    name = "Rhea Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.64f,
        energyUseMultiplier = -0.48f,
        //speed = 0.64f,
        //turning = 0.64f,
        //radar = 0.64f,
    }
},

new() {
    name = "Rhea+ Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.74f,
        energyUseMultiplier = -0.48f,
        //speed = 0.74f,
        //turning = 0.74f,
        //radar = 0.74f,
    }
},

new() {
    name = "Selenite Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 1.0f,
        energyUseMultiplier = -0.38f,
        firingCooldownDivider = 1.3f,
        range = 0.7f,
        //tracking = 0.6f,
    }
},

new() {
    name = "Badger Charisma Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.69f,
        shieldRegen = 0.69f,
        energyUseMultiplier = 0.69f,
        //thrust = 0.69f,
        //weight = -0.69f,
        //capacity = 0.69f,
        //visibility = 0.69f,
        hostility = 0.69f,
        resistances = 0.28f,
        //weaponsSlots = -1.0f,
    }
},

new() {
    name = "Apollo Augmenter",
    tech = 0,
    multipliers = new() {
        shieldRegen = 0.15f,
        energyRegen = 0.15f,
        //turning = 0.4f,
    }
},

new() {
    name = "Apollo+ Augmenter",
    tech = 0,
    multipliers = new() {
        shieldRegen = 0.17f,
        energyRegen = 0.17f,
        //turning = 0.4f,
    }
},

new() {
    name = "Hestia Augmenter",
    tech = 0,
    multipliers = new() {
        shield = 0.7f,
        energy = 0.9f,
        //visibility = 1.0f,
    }
},

new() {
    name = "Hestia+ Augmenter",
    tech = 0,
    multipliers = new() {
        shield = 0.75f,
        energy = 1.0f,
        //visibility = 1.1f,
    }
},

new() {
    name = "Aphrodite Augmenter",
    tech = 5,
    multipliers = new() {
        damage = 0.36f,
        //docking//speed = 2.0f,
        //thrust = 0.5f,
        //turning = 0.5f,
    }
},

new() {
    name = "Aphrodite+ Augmenter",
    tech = 5,
    multipliers = new() {
        damage = 0.4f,
        //docking//speed = 2.0f,
        //thrust = 0.5f,
        //turning = 0.5f,
    }
},

new() {
    name = "Artemis Augmenter",
    tech = 5,
    multipliers = new() {
        range = 0.79f,
        //tracking = 0.77f,
        //visibility = -0.33f,
    }
},

new() {
    name = "Artemis+ Augmenter",
    tech = 5,
    multipliers = new() {
        range = 0.88f,
        //tracking = 0.8f,
        //visibility = -0.33f,
    }
},

new() {
    name = "Dionysis Augmenter",
    tech = 10,
    multipliers = new() {
        shield = 1.0f,
        damage = 0.42f,
        //docking//speed = 2.0f,
        //thrust = -0.26f,
        //turning = -0.1f,
    }
},

new() {
    name = "Dionysis+ Augmenter",
    tech = 10,
    multipliers = new() {
        shield = 1.0f,
        damage = 0.48f,
        //docking//speed = 2.0f,
        //thrust = -0.26f,
        //turning = -0.1f,
    }
},

new() {
    name = "Hermes Augmenter",
    tech = 10,
    multipliers = new() {
        shieldRegen = 0.4f,
        //speed = 0.36f,
        //docking//speed = 2.0f,
        //thrust = 1.0f,
        //visibility = -0.67f,
    }
},

new() {
    name = "Hermes+ Augmenter",
    tech = 10,
    multipliers = new() {
        shieldRegen = 0.4f,
        //speed = 0.39f,
        //docking//speed = 2.0f,
        //thrust = 1.0f,
        //visibility = -0.7f,
    }
},

new() {
    name = "Hephaestus Augmenter",
    tech = 13,
    multipliers = new() {
        energy = 1.6f,
        damage = 0.2f,
        firingCooldownDivider = -0.33f,
        //tracking = 0.6f,
        //speed = -0.26f,
        //capacity = 0.87f,
    }
},

new() {
    name = "Hephaestus+ Augmenter",
    tech = 13,
    multipliers = new() {
        energy = 1.6f,
        damage = 0.22f,
        firingCooldownDivider = -0.33f,
        //tracking = 0.65f,
        //speed = -0.26f,
        //capacity = 0.92f,
    }
},

new() {
    name = "Poseidon Augmenter",
    tech = 13,
    multipliers = new() {
        shield = 1.0f,
        shieldRegen = 0.7f,
        damage = 0.28f,
        range = -0.15f,
    }
},

new() {
    name = "Poseidon+ Augmenter",
    tech = 13,
    multipliers = new() {
        shield = 1.0f,
        shieldRegen = 0.8f,
        damage = 0.3f,
        range = -0.11f,
    }
},

new() {
    name = "Ares Augmenter",
    tech = 16,
    multipliers = new() {
        shieldRegen = 0.5f,
        energyRegen = 0.5f,
        firingCooldownDivider = 0.9f,
        //turning = 0.4f,
    }
},

new() {
    name = "Ares+ Augmenter",
    tech = 16,
    multipliers = new() {
        shieldRegen = 0.5f,
        energyRegen = 0.5f,
        firingCooldownDivider = 1.1f,
        //turning = 0.45f,
    }
},

new() {
    name = "Athena Augmenter",
    tech = 16,
    multipliers = new() {
        shield = 1.0f,
        damage = 0.45f,
        //radar = 4.0f,
    }
},

new() {
    name = "Athena+ Augmenter",
    tech = 16,
    multipliers = new() {
        shield = 1.0f,
        damage = 0.53f,
        //radar = 4.0f,
    }
},

new() {
    name = "Zeus- Augmenter",
    tech = 18,
    multipliers = new() {
        energyRegen = 0.67f,
        energyUseMultiplier = -0.1f,
        damage = 0.6f,
        range = 0.1f,
    }
},

new() {
    name = "Hera Augmenter",
    tech = 19,
    multipliers = new() {
        energy = 1.0f,
        //tracking = 0.9f,
        //speed = 0.8f,
        //thrust = 1.0f,
        //turning = 0.6f,
        //capacity = 0.3f,
        //radar = -0.4f,
    }
},

new() {
    name = "Hera+ Augmenter",
    tech = 19,
    multipliers = new() {
        energy = 1.2f,
        //tracking = 1.0f,
        //speed = 0.8f,
        //thrust = 1.0f,
        //turning = 0.7f,
        //capacity = 0.35f,
        //radar = -0.35f,
    }
},

new() {
    name = "Zeus Augmenter",
    tech = 19,
    multipliers = new() {
        energyRegen = 0.75f,
        damage = 0.6f,
        range = 0.1f,
    }
},

new() {
    name = "Zeus+ Augmenter",
    tech = 19,
    multipliers = new() {
        energyRegen = 0.75f,
        damage = 0.6f,
        range = 0.35f,
    }
},

new() {
    name = "Demeter Augmenter",
    tech = 0,
    multipliers = new() {
        shieldRegen = 0.25f,
        damage = 0.09f,
        range = 0.15f,
    }
},

new() {
    name = "Persephone Augmenter",
    tech = 5,
    multipliers = new() {
        energy = 0.5f,
        firingCooldownDivider = 0.22f,
        //speed = 0.1f,
        //thrust = 1.0f,
        //turning = 0.5f,
        //capacity = 0.1f,
        //radar = 0.5f,
        critChance = 0.18f,
    }
},

new() {
    name = "Hebe Augmenter",
    tech = 10,
    multipliers = new() {
        shieldRegen = 0.24f,
        energy = 2.0f,
        firingCooldownDivider = 0.7f,
        //speed = 0.24f,
        //thrust = 0.2f,
        //turning = 0.2f,
    }
},

new() {
    name = "Helios Augmenter",
    tech = 13,
    multipliers = new() {
        energyRegen = 0.7f,
        damage = 0.41f,
        //weaponHold = 0.4f,
    }
},

new() {
    name = "Heracles Augmenter",
    tech = 16,
    multipliers = new() {
        energyUseMultiplier = -0.14f,
        damage = 0.6f,
        firingCooldownDivider = 0.5f,
        range = 0.46f,
        hostility = 0.66f,
    }
},

new() {
    name = "Hades Augmenter",
    tech = 19,
    multipliers = new() {
        shield = -0.1f,
        shieldRegen = 0.6f,
        damage = 0.48f,
        //visibility = -0.4f,
        critChance = 0.1f,
        critDamage = 0.9f,
    }
},

new() {
    name = "Minor Combined Augmenter",
    tech = 0,
    multipliers = new() {
        shield = 0.3f,
        energy = 0.4f,
        firingCooldownDivider = 0.15f,
        //thrust = 0.35f,
        //capacity = 0.05f,
        //visibility = -0.1f,
    }
},

new() {
    name = "Spacy Minor Combined Augmenter",
    tech = 1,
    multipliers = new() {
        shield = 0.3f,
        energy = 0.4f,
        firingCooldownDivider = 0.15f,
        //thrust = 0.35f,
        //capacity = 0.1f,
        //visibility = -0.1f,
    }
},

new() {
    name = "//speedy Minor Combined Augmenter",
    tech = 1,
    multipliers = new() {
        shield = 0.3f,
        energy = 0.4f,
        firingCooldownDivider = 0.15f,
        //speed = 0.05f,
        //thrust = 0.35f,
        //capacity = 0.05f,
        //visibility = -0.1f,
    }
},

new() {
    name = "Basic Combined Augmenter",
    tech = 5,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.3f,
        damage = 0.1f,
        firingCooldownDivider = 0.15f,
        range = 0.3f,
        //tracking = 0.3f,
        //docking//speed = 1.0f,
        //thrust = 0.5f,
        //turning = 0.25f,
    }
},

new() {
    name = "Spacy Basic Combined Augmenter",
    tech = 6,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.3f,
        damage = 0.1f,
        firingCooldownDivider = 0.15f,
        range = 0.3f,
        //tracking = 0.3f,
        //docking//speed = 1.0f,
        //thrust = 0.5f,
        //turning = 0.25f,
        //capacity = 0.1f,
    }
},

new() {
    name = "//speedy Basic Combined Augmenter",
    tech = 6,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.3f,
        damage = 0.1f,
        firingCooldownDivider = 0.15f,
        range = 0.3f,
        //tracking = 0.3f,
        //speed = 0.1f,
        //docking//speed = 1.0f,
        //thrust = 0.5f,
        //turning = 0.25f,
    }
},

new() {
    name = "Std. Combined Augmenter",
    tech = 10,
    multipliers = new() {
        shield = 0.64f,
        energy = 0.6f,
        damage = 0.2f,
        firingCooldownDivider = 0.25f,
        //speed = 0.15f,
        //docking//speed = 1.0f,
        //thrust = 0.4f,
        //visibility = -0.33f,
    }
},

new() {
    name = "Spacy Std. Combined Augmenter",
    tech = 11,
    multipliers = new() {
        shield = 0.64f,
        energy = 0.6f,
        damage = 0.2f,
        firingCooldownDivider = 0.25f,
        //speed = 0.15f,
        //docking//speed = 1.0f,
        //thrust = 0.4f,
        //capacity = 0.15f,
        //visibility = -0.33f,
    }
},

new() {
    name = "//speedy Std. Combined Augmenter",
    tech = 11,
    multipliers = new() {
        shield = 0.64f,
        energy = 0.6f,
        damage = 0.2f,
        firingCooldownDivider = 0.25f,
        //speed = 0.3f,
        //docking//speed = 1.0f,
        //thrust = 0.4f,
        //visibility = -0.33f,
    }
},

new() {
    name = "Good Combined Augmenter",
    tech = 13,
    multipliers = new() {
        shield = 0.8f,
        shieldRegen = 0.4f,
        energy = 0.55f,
        damage = 0.3f,
        firingCooldownDivider = 0.25f,
        range = -0.25f,
        //speed = -0.1f,
        //capacity = 0.15f,
    }
},

new() {
    name = "Spacy Good Combined Augmenter",
    tech = 14,
    multipliers = new() {
        shield = 0.8f,
        shieldRegen = 0.4f,
        energy = 0.55f,
        damage = 0.3f,
        firingCooldownDivider = 0.25f,
        range = -0.25f,
        //speed = -0.1f,
        //capacity = 0.33f,
    }
},

new() {
    name = "//speedy Good Combined Augmenter",
    tech = 14,
    multipliers = new() {
        shield = 0.8f,
        shieldRegen = 0.4f,
        energy = 0.55f,
        damage = 0.3f,
        firingCooldownDivider = 0.25f,
        range = -0.25f,
        //speed = 0.08f,
        //capacity = 0.15f,
    }
},

new() {
    name = "Exc. Combined Augmenter",
    tech = 16,
    multipliers = new() {
        shield = 0.5f,
        shieldRegen = 0.3f,
        energy = 0.3f,
        energyRegen = 0.4f,
        damage = 0.1f,
        firingCooldownDivider = 0.55f,
        //docking//speed = 0.5f,
        //turning = 0.3f,
        //radar = 0.5f,
    }
},

new() {
    name = "Spacy Exc. Combined Augmenter",
    tech = 17,
    multipliers = new() {
        shield = 0.5f,
        shieldRegen = 0.3f,
        energy = 0.3f,
        energyRegen = 0.4f,
        damage = 0.1f,
        firingCooldownDivider = 0.55f,
        //docking//speed = 0.5f,
        //turning = 0.3f,
        //capacity = 0.21f,
        //radar = 0.5f,
    }
},

new() {
    name = "//speedy Exc. Combined Augmenter",
    tech = 17,
    multipliers = new() {
        shield = 0.5f,
        shieldRegen = 0.3f,
        energy = 0.3f,
        energyRegen = 0.4f,
        damage = 0.1f,
        firingCooldownDivider = 0.55f,
        //speed = 0.21f,
        //docking//speed = 0.5f,
        //turning = 0.3f,
        //radar = 0.5f,
    }
},

new() {
    name = "Sup. Combined Augmenter",
    tech = 19,
    multipliers = new() {
        shield = 0.4f,
        energy = 0.35f,
        energyRegen = 0.3f,
        damage = 0.5f,
        //tracking = 0.25f,
        //speed = 0.16f,
        //thrust = 0.2f,
        //turning = 0.2f,
        //capacity = 0.2f,
        //radar = -0.5f,
    }
},

new() {
    name = "Spacy Sup. Combined Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.4f,
        energy = 0.35f,
        energyRegen = 0.3f,
        damage = 0.5f,
        //tracking = 0.25f,
        //speed = 0.16f,
        //thrust = 0.2f,
        //turning = 0.2f,
        //capacity = 0.44f,
        //radar = -0.5f,
    }
},

new() {
    name = "//speedy Sup. Combined Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.4f,
        energy = 0.35f,
        energyRegen = 0.3f,
        damage = 0.5f,
        //tracking = 0.25f,
        //speed = 0.4f,
        //thrust = 0.2f,
        //turning = 0.2f,
        //capacity = 0.2f,
        //radar = -0.5f,
    }
},

new() {
    name = "Ult. Combined Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.4f,
        energy = 0.4f,
        energyUseMultiplier = -0.05f,
        damage = 0.4f,
        //speed = 0.4f,
        //turning = 0.4f,
        //capacity = 0.4f,
        //radar = 0.4f,
        //tractorPower = 0.4f,
    }
},

new() {
    name = "Berserker Proficiency Augmenter",
    tech = 5,
    multipliers = new() {
        shield = 0.3f,
        energy = 0.4f,
        energyUseMultiplier = -0.1f,
        damage = 0.19f,
        //thrust = 0.2f,
        hostility = 0.25f,
        resistances = 0.04f,
        //weaponHold = 0.5f,
    }
},

new() {
    name = "Defensive Ops Proficiency Augmenter",
    tech = 5,
    multipliers = new() {
        shield = 0.42f,
        shieldRegen = 0.45f,
        //radar = 0.2f,
        resistances = 0.05f,
        transferencePower = 0.25f,
    }
},

new() {
    name = "Engineer Proficiency Augmenter",
    tech = 5,
    multipliers = new() {
        shield = 0.1f,
        shieldRegen = 0.2f,
        energy = 0.2f,
        energyRegen = 0.15f,
        damage = 0.15f,
        range = 0.2f,
        //capacity = 0.05f,
    }
},

new() {
    name = "Everlasting Ops Proficiency Augmenter",
    tech = 5,
    multipliers = new() {
        energy = 0.95f,
        energyRegen = 0.3f,
        energyUseMultiplier = -0.03f,
        range = 0.5f,
    }
},

new() {
    name = "Fleet Commander Proficiency Augmenter",
    tech = 5,
    multipliers = new() {
        shield = 0.4f,
        shieldRegen = 0.1f,
        energy = 0.6f,
        energyRegen = 0.2f,
        //speed = 0.04f,
        //capacity = 0.1f,
        //visibility = 0.4f,
        resistances = 0.04f,
    }
},

new() {
    name = "General Ops Proficiency Augmenter",
    tech = 5,
    multipliers = new() {
        shield = 0.7f,
        shieldRegen = 0.12f,
        energy = 0.6f,
        energyRegen = 0.1f,
        //speed = 0.11f,
        //capacity = 0.05f,
    }
},

new() {
    name = "Gunner Proficiency Augmenter",
    tech = 5,
    multipliers = new() {
        energyRegen = 0.1f,
        energyUseMultiplier = -0.05f,
        damage = 0.2f,
        range = 0.2f,
        //capacity = 0.1f,
        hostility = 0.2f,
        //weaponHold = 0.5f,
    }
},

new() {
    name = "Offensive Ops Proficiency Augmenter",
    tech = 5,
    multipliers = new() {
        energy = 1.0f,
        damage = 0.19f,
        firingCooldownDivider = 0.33f,
        //tracking = 0.1f,
        //speed = 0.09f,
        //turning = 0.1f,
    }
},

new() {
    name = "Seer Proficiency Augmenter",
    tech = 5,
    multipliers = new() {
        damage = 0.2f,
        range = 0.1f,
        //radar = 0.8f,
        //visibility = -0.46f,
        critChance = 0.06f,
        critDamage = 0.3f,
    }
},

new() {
    name = "Shield Monkey Proficiency Augmenter",
    tech = 5,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.3f,
        energyRegen = 0.1f,
        damage = 0.16f,
        hostility = -0.1f,
        transferencePower = 0.2f,
    }
},

new() {
    name = "Sniper Proficiency Augmenter",
    tech = 5,
    multipliers = new() {
        energyRegen = 0.1f,
        damage = 0.31f,
        range = 0.2f,
        //radar = 0.2f,
        //visibility = -0.33f,
    }
},

new() {
    name = "//speed Demon Proficiency Augmenter",
    tech = 5,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.4f,
        energyRegen = 0.1f,
        energyUseMultiplier = -0.06f,
        damage = 0.16f,
        firingCooldownDivider = 0.15f,
        //tracking = 0.15f,
        //speed = 0.08f,
    }
},

new() {
    name = "Berserker Aptitude Augmenter",
    tech = 10,
    multipliers = new() {
        shield = 0.55f,
        energy = 0.6f,
        energyUseMultiplier = -0.18f,
        damage = 0.24f,
        //thrust = 0.3f,
        hostility = 0.4f,
        resistances = 0.06f,
        //weaponHold = 0.5f,
    }
},

new() {
    name = "Defensive Ops Aptitude Augmenter",
    tech = 10,
    multipliers = new() {
        shield = 0.7f,
        shieldRegen = 0.65f,
        //radar = 0.4f,
        resistances = 0.08f,
        transferencePower = 0.3f,
    }
},

new() {
    name = "Engineer Aptitude Augmenter",
    tech = 10,
    multipliers = new() {
        shield = 0.15f,
        shieldRegen = 0.3f,
        energy = 0.5f,
        energyRegen = 0.25f,
        damage = 0.2f,
        range = 0.25f,
        //capacity = 0.08f,
    }
},

new() {
    name = "Everlasting Ops Aptitude Augmenter",
    tech = 10,
    multipliers = new() {
        energy = 1.0f,
        energyRegen = 0.45f,
        energyUseMultiplier = -0.08f,
        range = 0.8f,
    }
},

new() {
    name = "Fleet Commander Aptitude Augmenter",
    tech = 10,
    multipliers = new() {
        shield = 0.6f,
        shieldRegen = 0.2f,
        energy = 0.6f,
        energyRegen = 0.2f,
        //speed = 0.1f,
        //capacity = 0.2f,
        //visibility = 0.4f,
        resistances = 0.06f,
    }
},

new() {
    name = "General Ops Aptitude Augmenter",
    tech = 10,
    multipliers = new() {
        shield = 0.9f,
        shieldRegen = 0.24f,
        energy = 0.75f,
        energyRegen = 0.2f,
        //speed = 0.13f,
        //capacity = 0.1f,
    }
},

new() {
    name = "Gunner Aptitude Augmenter",
    tech = 10,
    multipliers = new() {
        energyRegen = 0.16f,
        energyUseMultiplier = -0.13f,
        damage = 0.3f,
        range = 0.2f,
        //speed = 0.02f,
        //capacity = 0.16f,
        hostility = 0.2f,
        //weaponHold = 0.5f,
    }
},

new() {
    name = "Offensive Ops Aptitude Augmenter",
    tech = 10,
    multipliers = new() {
        energy = 1.3f,
        damage = 0.26f,
        firingCooldownDivider = 0.52f,
        //tracking = 0.12f,
        //speed = 0.2f,
        //turning = 0.12f,
    }
},

new() {
    name = "Seer Aptitude Augmenter",
    tech = 10,
    multipliers = new() {
        damage = 0.34f,
        range = 0.1f,
        //radar = 1.0f,
        //visibility = -0.57f,
        critChance = 0.1f,
        critDamage = 0.4f,
    }
},

new() {
    name = "Shield Monkey Aptitude Augmenter",
    tech = 10,
    multipliers = new() {
        shield = 0.6f,
        shieldRegen = 0.3f,
        energyRegen = 0.1f,
        damage = 0.21f,
        //capacity = 0.1f,
        hostility = -0.1f,
        transferencePower = 0.25f,
    }
},

new() {
    name = "Sniper Aptitude Augmenter",
    tech = 10,
    multipliers = new() {
        energyRegen = 0.2f,
        damage = 0.41f,
        range = 0.3f,
        //radar = 0.4f,
        //visibility = -0.46f,
    }
},

new() {
    name = "//speed Demon Aptitude Augmenter",
    tech = 10,
    multipliers = new() {
        shield = 0.2f,
        energy = 0.5f,
        energyRegen = 0.2f,
        energyUseMultiplier = -0.1f,
        damage = 0.2f,
        firingCooldownDivider = 0.3f,
        //tracking = 0.2f,
        //speed = 0.14f,
    }
},

new() {
    name = "Berserker Prowess Augmenter",
    tech = 15,
    multipliers = new() {
        shield = 0.75f,
        energy = 0.8f,
        energyUseMultiplier = -0.25f,
        damage = 0.3f,
        //thrust = 0.4f,
        hostility = 0.5f,
        resistances = 0.08f,
        //weaponHold = 0.6f,
    }
},

new() {
    name = "Defensive Ops Prowess Augmenter",
    tech = 15,
    multipliers = new() {
        shield = 0.8f,
        shieldRegen = 0.9f,
        //radar = 0.6f,
        resistances = 0.12f,
        transferencePower = 0.39f,
    }
},

new() {
    name = "Engineer Prowess Augmenter",
    tech = 15,
    multipliers = new() {
        shield = 0.2f,
        shieldRegen = 0.3f,
        energy = 0.5f,
        energyRegen = 0.4f,
        damage = 0.25f,
        range = 0.25f,
        //speed = 0.05f,
        //capacity = 0.15f,
    }
},

new() {
    name = "Everlasting Ops Prowess Augmenter",
    tech = 15,
    multipliers = new() {
        energy = 1.3f,
        energyRegen = 0.55f,
        energyUseMultiplier = -0.14f,
        range = 1.1f,
    }
},

new() {
    name = "Fleet Commander Prowess Augmenter",
    tech = 15,
    multipliers = new() {
        shield = 0.75f,
        shieldRegen = 0.3f,
        energy = 0.7f,
        energyRegen = 0.4f,
        //capacity = 0.2f,
        //visibility = 0.4f,
        resistances = 0.12f,
    }
},

new() {
    name = "General Ops Prowess Augmenter",
    tech = 15,
    multipliers = new() {
        shield = 1.0f,
        shieldRegen = 0.3f,
        energy = 0.8f,
        energyRegen = 0.3f,
        damage = 0.05f,
        firingCooldownDivider = 0.05f,
        //speed = 0.15f,
        //capacity = 0.15f,
    }
},

new() {
    name = "Gunner Prowess Augmenter",
    tech = 15,
    multipliers = new() {
        energyRegen = 0.2f,
        energyUseMultiplier = -0.18f,
        damage = 0.4f,
        range = 0.3f,
        //speed = 0.05f,
        //capacity = 0.18f,
        hostility = 0.3f,
        //weaponHold = 0.5f,
    }
},

new() {
    name = "Offensive Ops Prowess Augmenter",
    tech = 15,
    multipliers = new() {
        energy = 1.5f,
        damage = 0.39f,
        firingCooldownDivider = 0.66f,
        //tracking = 0.15f,
        //speed = 0.25f,
        //turning = 0.17f,
    }
},

new() {
    name = "Seer Prowess Augmenter",
    tech = 15,
    multipliers = new() {
        damage = 0.45f,
        range = 0.2f,
        //radar = 1.2f,
        //visibility = -0.67f,
        critChance = 0.1f,
        critDamage = 0.5f,
    }
},

new() {
    name = "Shield Monkey Prowess Augmenter",
    tech = 15,
    multipliers = new() {
        shield = 1.0f,
        shieldRegen = 0.3f,
        energyRegen = 0.15f,
        damage = 0.23f,
        //capacity = 0.15f,
        hostility = -0.1f,
        transferencePower = 0.4f,
    }
},

new() {
    name = "Sniper Prowess Augmenter",
    tech = 15,
    multipliers = new() {
        energyRegen = 0.3f,
        damage = 0.54f,
        range = 0.4f,
        //radar = 0.4f,
        //visibility = -0.52f,
    }
},

new() {
    name = "//speed Demon Prowess Augmenter",
    tech = 15,
    multipliers = new() {
        shield = 0.3f,
        energy = 0.7f,
        energyRegen = 0.2f,
        energyUseMultiplier = -0.13f,
        damage = 0.3f,
        firingCooldownDivider = 0.4f,
        //tracking = 0.2f,
        //speed = 0.2f,
    }
},

new() {
    name = "Berserker Mastery Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.95f,
        energy = 1.0f,
        energyUseMultiplier = -0.33f,
        damage = 0.35f,
        //thrust = 0.5f,
        hostility = 0.6f,
        resistances = 0.1f,
        //weaponHold = 0.6f,
    }
},

new() {
    name = "Defensive Ops Mastery Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 1.0f,
        shieldRegen = 1.2f,
        //radar = 0.7f,
        resistances = 0.15f,
        transferencePower = 0.42f,
    }
},

new() {
    name = "Engineer Mastery Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.25f,
        shieldRegen = 0.4f,
        energy = 0.5f,
        energyRegen = 0.5f,
        damage = 0.3f,
        range = 0.25f,
        //speed = 0.1f,
        //capacity = 0.2f,
    }
},

new() {
    name = "Everlasting Ops Mastery Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 1.6f,
        energyRegen = 0.66f,
        energyUseMultiplier = -0.18f,
        range = 1.4f,
    }
},

new() {
    name = "Fleet Commander Mastery Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.85f,
        shieldRegen = 0.4f,
        energy = 0.8f,
        energyRegen = 0.5f,
        //capacity = 0.2f,
        //visibility = 0.4f,
        resistances = 0.18f,
    }
},

new() {
    name = "General Ops Mastery Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 1.0f,
        shieldRegen = 0.4f,
        energy = 0.9f,
        energyRegen = 0.4f,
        damage = 0.1f,
        firingCooldownDivider = 0.1f,
        //speed = 0.2f,
        //capacity = 0.17f,
    }
},

new() {
    name = "Gunner Mastery Augmenter",
    tech = 20,
    multipliers = new() {
        energyRegen = 0.2f,
        energyUseMultiplier = -0.23f,
        damage = 0.5f,
        range = 0.4f,
        //speed = 0.08f,
        //capacity = 0.22f,
        hostility = 0.4f,
        //weaponHold = 0.66f,
    }
},

new() {
    name = "Offensive Ops Mastery Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 2.0f,
        damage = 0.5f,
        firingCooldownDivider = 0.8f,
        //tracking = 0.2f,
        //speed = 0.3f,
        //turning = 0.2f,
    }
},

new() {
    name = "Seer Mastery Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.51f,
        range = 0.3f,
        //radar = 1.3f,
        //visibility = -0.75f,
        critChance = 0.14f,
        critDamage = 0.6f,
    }
},

new() {
    name = "Shield Monkey Mastery Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 1.4f,
        shieldRegen = 0.3f,
        energyRegen = 0.2f,
        damage = 0.26f,
        //capacity = 0.18f,
        hostility = -0.1f,
        transferencePower = 0.55f,
    }
},

new() {
    name = "Sniper Mastery Augmenter",
    tech = 20,
    multipliers = new() {
        energyRegen = 0.4f,
        damage = 0.7f,
        range = 0.4f,
        //radar = 0.4f,
        //visibility = -0.57f,
    }
},

new() {
    name = "//speed Demon Mastery Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.4f,
        energy = 1.0f,
        energyRegen = 0.3f,
        energyUseMultiplier = -0.17f,
        damage = 0.3f,
        firingCooldownDivider = 0.4f,
        //tracking = 0.3f,
        //speed = 0.3f,
    }
},

new() {
    name = "The Art of Commanding Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.9f,
        energy = 1.0f,
        energyRegen = 0.6f,
        //thrust = 0.4f,
        //capacity = 0.3f,
        //radar = 0.6f,
        resistances = 0.21f,
    }
},

new() {
    name = "The Art of Destruction Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.9f,
        energy = 0.8f,
        energyUseMultiplier = -0.35f,
        damage = 0.3f,
        firingCooldownDivider = 0.2f,
        hostility = 1.0f,
        resistances = 0.14f,
        //weaponHold = 0.6f,
    }
},

new() {
    name = "The Art of Engineering Augmenter",
    tech = 20,
    multipliers = new() {
        shieldRegen = 0.4f,
        energy = 0.5f,
        energyRegen = 0.5f,
        energyUseMultiplier = -0.05f,
        damage = 0.3f,
        firingCooldownDivider = 0.05f,
        range = 0.25f,
        //speed = 0.1f,
        //capacity = 0.1f,
        resistances = 0.1f,
        //tractorRange = 0.1f,
    }
},

new() {
    name = "The Art of Fast Killing Augmenter",
    tech = 20,
    multipliers = new() {
        energyRegen = 0.5f,
        energyUseMultiplier = -0.11f,
        damage = 0.4f,
        firingCooldownDivider = 0.4f,
        //speed = 0.4f,
        critChance = 0.06f,
        critDamage = 0.2f,
    }
},

new() {
    name = "The Art of Gunnery Augmenter",
    tech = 20,
    multipliers = new() {
        energyRegen = 0.3f,
        energyUseMultiplier = -0.2f,
        damage = 0.75f,
        range = 0.6f,
        //capacity = 0.09f,
    }
},

new() {
    name = "The Art of Healing Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.7f,
        shieldRegen = 0.75f,
        energyRegen = 0.4f,
        firingCooldownDivider = 0.4f,
        range = 0.15f,
        resistances = 0.1f,
        transferencePower = 0.5f,
    }
},

new() {
    name = "The Art of Sharpshooting Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.8f,
        firingCooldownDivider = 0.2f,
        range = 0.8f,
        //tracking = 0.5f,
        //radar = 0.8f,
        //visibility = -0.33f,
        hostility = -0.05f,
        critChance = 0.05f,
    }
},

new() {
    name = "The Art of Stealth Augmenter",
    tech = 20,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        damage = 0.75f,
        //speed = 0.05f,
        //radar = 1.0f,
        //visibility = -0.62f,
        critChance = 0.14f,
        critDamage = 0.8f,
    }
},

new() {
    name = "Ultimate Art of Commanding Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 1.0f,
        energy = 1.2f,
        energyRegen = 0.7f,
        //thrust = 0.6f,
        //capacity = 0.4f,
        //radar = 0.8f,
        resistances = 0.21f,
    }
},

new() {
    name = "Ultimate Art of Destruction Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.9f,
        energy = 0.8f,
        energyUseMultiplier = -0.35f,
        damage = 0.45f,
        firingCooldownDivider = 0.3f,
        hostility = 1.1f,
        resistances = 0.16f,
        //weaponHold = 0.5f,
    }
},

new() {
    name = "Ultimate Art of Engineering Augmenter",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.5f,
        energy = 0.7f,
        energyRegen = 0.5f,
        energyUseMultiplier = -0.05f,
        damage = 0.35f,
        firingCooldownDivider = 0.1f,
        range = 0.35f,
        //speed = 0.1f,
        //capacity = 0.1f,
        resistances = 0.1f,
        //tractorRange = 0.2f,
    }
},

new() {
    name = "Ultimate Art of Fast Killing Augmenter",
    tech = 22,
    multipliers = new() {
        energyRegen = 0.5f,
        energyUseMultiplier = -0.15f,
        damage = 0.5f,
        firingCooldownDivider = 0.4f,
        //speed = 0.4f,
        critChance = 0.1f,
        critDamage = 0.4f,
    }
},

new() {
    name = "Ultimate Art of Gunnery Augmenter",
    tech = 22,
    multipliers = new() {
        energyRegen = 0.3f,
        energyUseMultiplier = -0.24f,
        damage = 0.9f,
        range = 0.7f,
        //capacity = 0.1f,
    }
},

new() {
    name = "Ultimate Art of Healing Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.7f,
        shieldRegen = 0.9f,
        energyRegen = 0.4f,
        firingCooldownDivider = 0.4f,
        range = 0.25f,
        resistances = 0.15f,
        transferencePower = 0.6f,
    }
},

new() {
    name = "Ultimate Art of Sharpshooting Augmenter",
    tech = 22,
    multipliers = new() {
        damage = 0.9f,
        firingCooldownDivider = 0.2f,
        range = 0.9f,
        //tracking = 0.5f,
        //radar = 0.8f,
        //visibility = -0.5f,
        hostility = -0.1f,
        critChance = 0.1f,
    }
},

new() {
    name = "Ultimate Art of Stealth Augmenter",
    tech = 22,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        damage = 0.8f,
        //speed = 0.09f,
        //radar = 1.0f,
        //visibility = -0.67f,
        critChance = 0.2f,
        critDamage = 1.0f,
    }
},

new() {
    name = "Aspect of the Bear",
    tech = 12,
    multipliers = new() {
        shield = 0.44f,
        energyRegen = 0.33f,
        damage = 0.2f,
        resistances = 0.21f,
    }
},

new() {
    name = "Aspect of the Elephant",
    tech = 12,
    multipliers = new() {
        shield = 0.4f,
        energyRegen = 0.3f,
        damage = 0.2f,
        firingCooldownDivider = 0.7f,
        transferencePower = 0.2f,
    }
},

new() {
    name = "Aspect of the Leopard",
    tech = 12,
    multipliers = new() {
        shield = 0.4f,
        energyRegen = 0.3f,
        damage = 0.18f,
        firingCooldownDivider = 0.6f,
        //speed = 0.1f,
        hostility = -0.33f,
    }
},

new() {
    name = "Aspect of the Monkey",
    tech = 12,
    multipliers = new() {
        shield = 0.4f,
        energyRegen = 0.3f,
        energyUseMultiplier = -0.1f,
        damage = 0.4f,
        firingCooldownDivider = 0.2f,
    }
},

new() {
    name = "Aspect of the Tiger",
    tech = 12,
    multipliers = new() {
        shield = 0.4f,
        energyRegen = 0.3f,
        energyUseMultiplier = -0.05f,
        damage = 0.4f,
        firingCooldownDivider = 0.1f,
        resistances = 0.05f,
    }
},

new() {
    name = "Aspect of the Jungle",
    tech = 14,
    multipliers = new() {
        shield = 0.5f,
        shieldRegen = 0.4f,
        energyRegen = 0.2f,
        //capacity = 0.3f,
        resistances = 0.2f,
    }
},

new() {
    name = "Aspect of the Lion",
    tech = 20,
    multipliers = new() {
        damage = 1.0f,
    }
},

new() {
    name = "Aspect of the Mastodon",
    tech = 20,
    multipliers = new() {
        energy = 7.0f,
        //capacity = 0.5f,
    }
},

new() {
    name = "Aspect of the Panther",
    tech = 20,
    multipliers = new() {
        firingCooldownDivider = 2.5f,
    }
},

new() {
    name = "Aspect of the Rhino",
    tech = 20,
    multipliers = new() {
        shield = 3.0f,
        transferencePower = 1.25f,
    }
},

new() {
    name = "Aspect of the Zebra",
    tech = 20,
    multipliers = new() {
        energyRegen = 1.4f,
    }
},

new() {
    name = "Combined Aspect of the Lion",
    tech = 20,
    multipliers = new() {
        shield = 0.88f,
        energyRegen = 0.44f,
        energyUseMultiplier = -0.05f,
        damage = 0.41f,
        firingCooldownDivider = 0.66f,
        resistances = 0.08f,
    }
},

new() {
    name = "Combined Aspect of the Mastodon",
    tech = 20,
    multipliers = new() {
        shield = 0.88f,
        energy = 1.06f,
        energyRegen = 0.44f,
        damage = 0.31f,
        firingCooldownDivider = 0.66f,
        range = 0.4f,
    }
},

new() {
    name = "Combined Aspect of the Panther",
    tech = 20,
    multipliers = new() {
        shield = 0.88f,
        energyRegen = 0.44f,
        damage = 0.31f,
        firingCooldownDivider = 0.95f,
        //speed = 0.12f,
        hostility = -0.33f,
    }
},

new() {
    name = "Combined Aspect of the Rhino",
    tech = 20,
    multipliers = new() {
        shield = 0.93f,
        energyRegen = 0.44f,
        damage = 0.46f,
        firingCooldownDivider = 0.66f,
        transferencePower = 0.25f,
    }
},

new() {
    name = "Combined Aspect of the Zebra",
    tech = 20,
    multipliers = new() {
        shield = 0.88f,
        energyRegen = 0.64f,
        energyUseMultiplier = -0.1f,
        damage = 0.31f,
        firingCooldownDivider = 0.66f,
        hostility = 0.4f,
    }
},

new() {
    name = "The Emperor's Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.5f,
        energy = 0.45f,
        energyRegen = 0.25f,
        energyUseMultiplier = -0.26f,
        damage = 0.3f,
        firingCooldownDivider = 0.6f,
        range = 0.5f,
        resistances = 0.05f,
        critChance = 0.1f,
    }
},

new() {
    name = "Ares Offensive Mode Augmenter",
    tech = 21,
    multipliers = new() {
        energy = 2.0f,
        damage = 0.51f,
        firingCooldownDivider = 0.87f,
        //tracking = 0.24f,
        //speed = 0.35f,
        //turning = 0.22f,
        critChance = 0.08f,
        critDamage = 0.4f,
    }
},

new() {
    name = "Ares' Rage Augmenter",
    tech = 21,
    multipliers = new() {
        damage = 1.2f,
    }
},

new() {
    name = "Cunning of Hermes Augmenter",
    tech = 21,
    multipliers = new() {
        damage = 0.4f,
        //speed = 0.2f,
        //radar = 2.0f,
        //visibility = -0.56f,
        critChance = -0.16f,
        critDamage = 1.5f,
    }
},

new() {
    name = "Cunning of Hermes+ Augmenter",
    tech = 21,
    multipliers = new() {
        damage = 0.45f,
        //speed = 0.2f,
        //radar = 2.0f,
        //visibility = -0.56f,
        critChance = -0.11f,
        critDamage = 1.6f,
    }
},

new() {
    name = "Cyclops Augmenter",
    tech = 21,
    multipliers = new() {
        energy = 0.5f,
        damage = 0.44f,
        //tracking = -0.3f,
        //capacity = 0.5f,
        resistances = 0.32f,
    }
},

new() {
    name = "Deimos Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 1.0f,
        firingCooldownDivider = 1.3f,
        range = 0.6f,
        //visibility = -0.72f,
    }
},

new() {
    name = "Hephaestus General Mode Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 1.0f,
        shieldRegen = 0.4f,
        energy = 1.0f,
        energyRegen = 0.4f,
        damage = 0.14f,
        firingCooldownDivider = 0.15f,
        range = 0.5f,
        //speed = 0.2f,
        //capacity = 0.2f,
    }
},

new() {
    name = "Hephaestus' Skin Augmenter",
    tech = 21,
    multipliers = new() {
        //capacity = 0.2f,
        resistances = 0.7f,
    }
},

new() {
    name = "Hermes Swiftness Augmenter",
    tech = 21,
    multipliers = new() {
        //speed = 1.5f,
        //visibility = -0.4f,
    }
},

new() {
    name = "Jovian Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 0.5f,
        shieldRegen = 0.5f,
        energy = 0.5f,
        //visibility = -0.79f,
        resistances = 0.32f,
    }
},

new() {
    name = "Molten Fires of Hephaestus Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 1.1f,
        energy = 2.0f,
        firingCooldownDivider = 0.25f,
        //speed = -0.2f,
        //capacity = 0.4f,
        hostility = 1.0f,
        resistances = 0.24f,
    }
},

new() {
    name = "Molten Fires of Hephaestus+ Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 1.1f,
        energy = 2.0f,
        firingCooldownDivider = 0.45f,
        //speed = -0.22f,
        //capacity = 0.45f,
        hostility = 1.0f,
        resistances = 0.24f,
    }
},

new() {
    name = "Phobos Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 1.0f,
        energyUseMultiplier = -0.2f,
        damage = 0.6f,
        //visibility = -0.72f,
    }
},

new() {
    name = "Poseidon's Defensive Mode Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 1.3f,
        shieldRegen = 1.2f,
        //radar = 0.7f,
        resistances = 0.18f,
        transferencePower = 0.8f,
    }
},

new() {
    name = "Poseidon's Reserve Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 2.0f,
        energy = 6.0f,
    }
},

new() {
    name = "Poseidon's Tsunami Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 0.7f,
        energy = 1.0f,
        energyRegen = -0.2f,
        energyUseMultiplier = -0.2f,
        damage = 0.72f,
        //thrust = 0.4f,
        //tractorPower = 0.4f,
    }
},

new() {
    name = "Poseidon's Tsunami+ Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 0.7f,
        energy = 1.0f,
        energyRegen = -0.25f,
        energyUseMultiplier = -0.25f,
        damage = 0.8f,
        //thrust = 0.4f,
        //tractorPower = 0.4f,
    }
},

new() {
    name = "War Chant of Ares Augmenter",
    tech = 21,
    multipliers = new() {
        energyRegen = 0.45f,
        damage = 0.9f,
        range = 0.2f,
        //speed = 0.2f,
        resistances = -0.25f,
        critChance = 0.15f,
    }
},

new() {
    name = "War Chant of Ares+ Augmenter",
    tech = 21,
    multipliers = new() {
        energyRegen = 0.45f,
        damage = 0.9f,
        range = 0.2f,
        //speed = 0.33f,
        resistances = -0.25f,
        critChance = 0.15f,
    }
},

new() {
    name = "Zeus Everlasting Mode Augmenter",
    tech = 21,
    multipliers = new() {
        energy = 1.9f,
        energyRegen = 0.77f,
        energyUseMultiplier = -0.23f,
        range = 1.7f,
    }
},

new() {
    name = "Zeus' Lightning Source Augmenter",
    tech = 21,
    multipliers = new() {
        energyRegen = 1.6f,
    }
},

new() {
    name = "Zeus' Planar Field Augmenter",
    tech = 21,
    multipliers = new() {
        shieldRegen = 0.5f,
        energyRegen = 0.2f,
        energyUseMultiplier = 0.3f,
        damage = 0.4f,
        range = 0.2f,
        //capacity = 0.3f,
        resistances = 0.19f,
    }
},

new() {
    name = "Zeus' Planar Field+ Augmenter",
    tech = 21,
    multipliers = new() {
        shieldRegen = 0.5f,
        energyRegen = 0.2f,
        energyUseMultiplier = 0.3f,
        damage = 0.4f,
        range = 0.5f,
        //capacity = 0.3f,
        resistances = 0.19f,
    }
},

new() {
    name = "Baby Troll Augmenter",
    tech = 10,
    multipliers = new() {
        shield = 0.5f,
        shieldRegen = 0.3f,
        energy = 0.5f,
        energyRegen = 0.2f,
        resistances = 0.17f,
    }
},

new() {
    name = "Troll Augmenter",
    tech = 12,
    multipliers = new() {
        shield = 0.6f,
        shieldRegen = 0.4f,
        energy = 0.5f,
        energyRegen = 0.2f,
        resistances = 0.18f,
    }
},

new() {
    name = "Gnarly Troll Augmenter",
    tech = 14,
    multipliers = new() {
        shield = 0.7f,
        shieldRegen = 0.5f,
        energy = 0.5f,
        energyRegen = 0.2f,
        resistances = 0.2f,
    }
},

new() {
    name = "Rock Troll Augmenter",
    tech = 16,
    multipliers = new() {
        shield = 0.8f,
        energy = 0.5f,
        energyRegen = 0.2f,
        resistances = 0.41f,
    }
},

new() {
    name = "Trick Troll Augmenter",
    tech = 16,
    multipliers = new() {
        shield = 0.8f,
        shieldRegen = 0.6f,
        energy = 0.5f,
        energyRegen = 0.2f,
        resistances = 0.21f,
    }
},

new() {
    name = "Vampyre Augmenter",
    tech = 18,
    multipliers = new() {
        shieldRegen = 0.44f,
        energyRegen = 0.3f,
        damage = 0.38f,
        //speed = 0.44f,
    }
},

new() {
    name = "Undead Narwhal Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 0.15f,
        energyRegen = 0.2f,
        energyUseMultiplier = -0.12f,
        damage = 0.4f,
        firingCooldownDivider = 0.2f,
        range = 0.25f,
        //speed = 0.3f,
        resistances = 0.07f,
    }
},

new() {
    name = "Bunny Augmenter",
    tech = 18,
    multipliers = new() {
        shieldRegen = 0.34f,
        energyRegen = 0.34f,
        damage = 0.34f,
        //thrust = 0.34f,
        //turning = 0.34f,
        resistances = 0.34f,
    }
},

new() {
    name = "Zombie Bunny Augmenter",
    tech = 21,
    multipliers = new() {
        shieldRegen = 0.44f,
        damage = 0.44f,
        //thrust = 0.44f,
        //turning = 0.44f,
        resistances = 0.44f,
    }
},

new() {
    name = "Antulaghu Zavas",
    tech = 7,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyRegen = 0.2f,
        energyUseMultiplier = -0.22f,
        resistances = 0.1f,
    }
},

new() {
    name = "Ayudhinlaghu Sattva",
    tech = 7,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyRegen = 0.2f,
        damage = 0.2f,
        //speed = 0.14f,
    }
},

new() {
    name = "Caralaghu Psu",
    tech = 7,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyRegen = 0.2f,
        firingCooldownDivider = 0.5f,
        range = 0.3f,
    }
},

new() {
    name = "Dhatrilaghu Bhava",
    tech = 7,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyRegen = 0.2f,
        range = 0.4f,
        transferencePower = 0.45f,
    }
},

new() {
    name = "Antuaguru Zavas",
    tech = 11,
    multipliers = new() {
        shieldRegen = 0.4f,
        energyRegen = 0.3f,
        energyUseMultiplier = -0.22f,
        resistances = 0.1f,
    }
},

new() {
    name = "Ayudhinaguru Sattva",
    tech = 11,
    multipliers = new() {
        shieldRegen = 0.4f,
        energyRegen = 0.3f,
        damage = 0.2f,
        //speed = 0.14f,
    }
},

new() {
    name = "Caraaguru Psu",
    tech = 11,
    multipliers = new() {
        shieldRegen = 0.4f,
        energyRegen = 0.3f,
        firingCooldownDivider = 0.5f,
        range = 0.3f,
    }
},

new() {
    name = "Dhatriaguru Bhava",
    tech = 11,
    multipliers = new() {
        shieldRegen = 0.4f,
        energyRegen = 0.3f,
        range = 0.4f,
        transferencePower = 0.5f,
    }
},

new() {
    name = "Antuguruka Zavas",
    tech = 15,
    multipliers = new() {
        shieldRegen = 0.5f,
        energyRegen = 0.4f,
        energyUseMultiplier = -0.28f,
        resistances = 0.1f,
    }
},

new() {
    name = "Ayudhinguruka Sattva",
    tech = 15,
    multipliers = new() {
        shieldRegen = 0.5f,
        energyRegen = 0.4f,
        damage = 0.3f,
        //speed = 0.14f,
    }
},

new() {
    name = "Caraguruka Psu",
    tech = 15,
    multipliers = new() {
        shieldRegen = 0.5f,
        energyRegen = 0.4f,
        firingCooldownDivider = 0.7f,
        range = 0.3f,
    }
},

new() {
    name = "Dhatriguruka Bhava",
    tech = 15,
    multipliers = new() {
        shieldRegen = 0.5f,
        energyRegen = 0.4f,
        range = 0.4f,
        transferencePower = 0.65f,
    }
},

new() {
    name = "Antualasa Zavas",
    tech = 19,
    multipliers = new() {
        shieldRegen = 0.6f,
        energyRegen = 0.5f,
        energyUseMultiplier = -0.32f,
        resistances = 0.1f,
    }
},

new() {
    name = "Ayudhinalasa Sattva",
    tech = 19,
    multipliers = new() {
        shieldRegen = 0.6f,
        energyRegen = 0.5f,
        damage = 0.3f,
        //speed = 0.18f,
    }
},

new() {
    name = "Caraalasa Psu",
    tech = 19,
    multipliers = new() {
        shieldRegen = 0.6f,
        energyRegen = 0.5f,
        firingCooldownDivider = 0.7f,
        range = 0.4f,
    }
},

new() {
    name = "Dhatrialasa Bhava",
    tech = 19,
    multipliers = new() {
        shieldRegen = 0.6f,
        energyRegen = 0.5f,
        range = 0.4f,
        transferencePower = 0.8f,
    }
},

new() {
    name = "Antu Zavas",
    tech = 20,
    multipliers = new() {
        shieldRegen = 0.6f,
        energyRegen = 0.6f,
        energyUseMultiplier = -0.32f,
        resistances = 0.1f,
    }
},

new() {
    name = "Ayudhin Sattva",
    tech = 20,
    multipliers = new() {
        shieldRegen = 0.6f,
        energyRegen = 0.6f,
        damage = 0.3f,
        //speed = 0.18f,
    }
},

new() {
    name = "Cara Psu",
    tech = 20,
    multipliers = new() {
        shieldRegen = 0.6f,
        energyRegen = 0.6f,
        firingCooldownDivider = 0.7f,
        range = 0.4f,
    }
},

new() {
    name = "Dhatri Bhava",
    tech = 20,
    multipliers = new() {
        shieldRegen = 0.6f,
        energyRegen = 0.6f,
        range = 0.4f,
        transferencePower = 0.8f,
    }
},

new() {
    name = "Antuatiguru Zavas",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        energyUseMultiplier = -0.36f,
        resistances = 0.1f,
    }
},

new() {
    name = "Ayudhinatiguru Sattva",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        damage = 0.3f,
        //speed = 0.18f,
    }
},

new() {
    name = "Bhisaj Bhava",
    tech = 22,
    multipliers = new() {
        shield = 0.55f,
        shieldRegen = 0.75f,
        energyRegen = 0.75f,
        range = 0.25f,
        //speed = 0.25f,
        hostility = -0.1f,
        transferencePower = 0.2f,
    }
},

new() {
    name = "Caraatiguru Psu",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        firingCooldownDivider = 0.8f,
        range = 0.4f,
    }
},

new() {
    name = "Dhatriatiguru Bhava",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.75f,
        energyRegen = 0.75f,
        range = 0.4f,
        transferencePower = 0.8f,
    }
},

new() {
    name = "Hantr Psu",
    tech = 22,
    multipliers = new() {
        shield = -0.3f,
        range = 0.35f,
        //tracking = 1.0f,
        //speed = 0.25f,
        //thrust = 1.5f,
        //turning = 1.0f,
        //visibility = -0.75f,
        critChance = 0.15f,
        critDamage = 1.2f,
        //weaponHold = 1.0f,
    }
},

new() {
    name = "Isvasa Sattva",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        energyUseMultiplier = -0.1f,
        //tracking = -0.6f,
        //radar = 2.0f,
        //visibility = 2.0f,
        //multifiring = 100.0f,
    }
},

new() {
    name = "Janayitri Zavas",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        range = 0.8f,
        //speed = 0.08f,
        resistances = 0.08f,
    }
},

new() {
    name = "Rajanicara Psu",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        damage = 0.2f,
        range = 0.4f,
        //speed = 0.08f,
        //visibility = -0.34f,
    }
},

new() {
    name = "Raurava Bhava",
    tech = 22,
    multipliers = new() {
        shield = 2.0f,
        damage = 1.0f,
        firingCooldownDivider = -0.4f,
        //speed = -0.1f,
        resistances = 0.1f,
    }
},

new() {
    name = "Saluna Psu",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        damage = -0.11f,
        //speed = 0.1f,
        //thrust = 0.7f,
        resistances = 0.15f,
        //tractorPower = 0.4f,
    }
},

new() {
    name = "Samdita Sattva",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        damage = 0.25f,
        //speed = 0.12f,
        //visibility = -0.56f,
    }
},

new() {
    name = "Samgrahaka Bhava",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.6f,
        energyRegen = 0.6f,
        range = 0.6f,
        //speed = 0.06f,
        //capacity = 0.06f,
        resistances = 0.2f,
        critChance = 0.16f,
    }
},

new() {
    name = "Subhatta Sattva",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        damage = 0.3f,
        //speed = 0.1f,
        hostility = 0.2f,
        resistances = 0.05f,
    }
},

new() {
    name = "Vacohara Psu",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        energyUseMultiplier = -0.13f,
        firingCooldownDivider = 0.5f,
        range = 0.3f,
        critChance = 0.1f,
    }
},

new() {
    name = "Vaidya Bhava",
    tech = 22,
    multipliers = new() {
        shield = 1.0f,
        shieldRegen = 0.7f,
        energyUseMultiplier = -0.15f,
        damage = 0.35f,
        firingCooldownDivider = 0.1f,
        resistances = 0.1f,
        critDamage = 0.3f,
        transferencePower = 0.5f,
    }
},

new() {
    name = "Vazi Zavas",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        //capacity = 0.43f,
        resistances = 0.1f,
    }
},

new() {
    name = "Zarkara Sattva",
    tech = 22,
    multipliers = new() {
        damage = 0.7f,
        firingCooldownDivider = 0.8f,
        //thrust = 1.0f,
        //turning = 0.4f,
        hostility = 0.8f,
        resistances = 0.25f,
    }
},

new() {
    name = "Mechanical Hound Augmenter",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.9f,
        damage = 0.8f,
        //speed = 0.1f,
        //thrust = 0.5f,
        //turning = 0.5f,
        transferencePower = 0.75f,
    }
},

new() {
    name = "Twisted Death Augmenter",
    tech = 22,
    multipliers = new() {
        damage = 0.15f,
        range = 0.4f,
        //speed = 0.3f,
        //weight = -0.4f,
        //capacity = 0.08f,
        //radar = 0.8f,
        //visibility = -0.85f,
        resistances = -0.1f,
        critChance = 0.2f,
        critDamage = 0.9f,
        //weaponHold = 0.5f,
    }
},

new() {
    name = "Twisted Tesla Augmenter",
    tech = 22,
    multipliers = new() {
        energy = 0.75f,
        energyRegen = 0.6f,
        energyUseMultiplier = -0.1f,
        damage = 0.9f,
        firingCooldownDivider = 0.3f,
        critChance = 0.1f,
    }
},

new() {
    name = "Celeste Mark Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 1.0f,
        damage = 0.65f,
        firingCooldownDivider = 0.65f,
        range = 0.5f,
        //thrust = 0.5f,
        critDamage = 0.3f,
    }
},

new() {
    name = "Celestial Angel Augmenter",
    tech = 23,
    multipliers = new() {
        shieldRegen = 1.0f,
        energyRegen = 0.4f,
        hostility = -0.8f,
        resistances = 0.07f,
        transferencePower = 0.6f,
    }
},

new() {
    name = "Celestial Bolt Augmenter",
    tech = 23,
    multipliers = new() {
        energyRegen = 0.6f,
        firingCooldownDivider = 0.5f,
        range = 0.3f,
        //tracking = 0.3f,
        //speed = 0.7f,
        //thrust = 1.0f,
        //turning = 0.3f,
        critChance = 0.14f,
    }
},

new() {
    name = "Celestial Burst Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.5f,
        energyUseMultiplier = 0.2f,
        damage = 0.82f,
        firingCooldownDivider = 1.0f,
        //speed = 0.25f,
        //thrust = 0.5f,
    }
},

new() {
    name = "Celestial Command Augmenter",
    tech = 23,
    multipliers = new() {
        shield = -0.2f,
        energyRegen = 0.5f,
        //speed = 0.5f,
        //thrust = 1.5f,
        resistances = 0.5f,
    }
},

new() {
    name = "Celestial Enduring Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 1.0f,
        energy = 1.0f,
        firingCooldownDivider = 0.75f,
        range = 0.5f,
        //speed = 0.38f,
        //thrust = 0.2f,
        //radar = 0.5f,
    }
},

new() {
    name = "Celestial Focus Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 1.0f,
        energyRegen = 0.7f,
        energyUseMultiplier = -0.1f,
        damage = -0.09f,
        firingCooldownDivider = 1.2f,
        //tracking = 0.4f,
        //speed = 0.05f,
        //capacity = 0.1f,
    }
},

new() {
    name = "Celestial Forge Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 2.65f,
        energy = -0.45f,
        energyUseMultiplier = 0.58f,
        //speed = 0.13f,
        //docking//speed = 1.0f,
        //thrust = 0.5f,
        //turning = 0.2f,
        resistances = 0.51f,
    }
},

new() {
    name = "Celestial Nebulae Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.6f,
        damage = 0.5f,
        firingCooldownDivider = 0.5f,
        //visibility = -0.37f,
        resistances = 0.3f,
        critChance = 0.2f,
    }
},

new() {
    name = "Celestial Rage Augmenter",
    tech = 23,
    multipliers = new() {
        firingCooldownDivider = 0.75f,
        range = -0.25f,
        //speed = 0.36f,
        resistances = 0.4f,
        critChance = 0.2f,
        critDamage = 0.8f,
    }
},

new() {
    name = "Celestial Reach Augmenter",
    tech = 23,
    multipliers = new() {
        energyRegen = 0.75f,
        energyUseMultiplier = -0.1f,
        damage = 0.75f,
        range = 0.35f,
        //capacity = 0.06f,
        //weaponsSlots = -1.0f,
    }
},

new() {
    name = "Celestial Restoration Augmenter",
    tech = 23,
    multipliers = new() {
        energy = 1.0f,
        energyRegen = 0.6f,
        range = 0.5f,
        //turning = 0.3f,
        resistances = 0.3f,
        transferencePower = 0.38f,
        //tractorRange = 0.3f,
    }
},

new() {
    name = "Celestial Warden Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.4f,
        energyRegen = 0.6f,
        energyUseMultiplier = -0.34f,
        damage = -0.1f,
        //tracking = 0.2f,
        //radar = 2.0f,
        resistances = 0.33f,
    }
},

new() {
    name = "Crescent Augmenter",
    tech = 23,
    multipliers = new() {
        energyRegen = 0.22f,
        damage = 0.95f,
        range = 0.22f,
        //tracking = -0.18f,
        //turning = 0.22f,
        //capacity = 0.22f,
        //visibility = 1.22f,
        hostility = 1.0f,
        resistances = -0.15f,
        critDamage = 0.99f,
    }
},

new() {
    name = "Eclipse Augmenter",
    tech = 23,
    multipliers = new() {
        shield = -0.15f,
        energyUseMultiplier = -0.3f,
        damage = 1.12f,
        //capacity = -0.05f,
        hostility = 0.5f,
        resistances = 0.2f,
        //weaponsSlots = -1.0f,
    }
},

new() {
    name = "Empyreal Analemma Augmenter",
    tech = 23,
    multipliers = new() {
        energy = -0.25f,
        energyRegen = 0.34f,
        //speed = 0.28f,
        //thrust = 4.0f,
        //turning = 0.75f,
        resistances = 0.47f,
    }
},

new() {
    name = "Empyreal Ascension Augmenter",
    tech = 23,
    multipliers = new() {
        shieldRegen = 0.5f,
        energy = 2.0f,
        energyRegen = 0.46f,
        range = 0.85f,
        //tracking = 0.5f,
        //thrust = -0.16f,
        //turning = -0.3f,
        //capacity = -0.25f,
        //visibility = -0.3f,
        transferencePower = 0.3f,
        //tractorPower = 0.3f,
        //weaponsSlots = 1.0f,
    }
},

new() {
    name = "Empyreal Discord Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 1.3f,
        energyRegen = 0.25f,
        damage = 0.15f,
        firingCooldownDivider = 0.35f,
        range = 0.2f,
        //tracking = 0.33f,
        //speed = 0.3f,
        //radar = 0.5f,
        //projectileVelocity = 0.33f,
    }
},

new() {
    name = "Empyreal Equinox Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.6f,
        shieldRegen = 1.0f,
        energy = 0.5f,
        range = -0.1f,
        //speed = 0.7f,
        //thrust = 0.75f,
        //capacity = 0.19f,
        //radar = 0.5f,
        //visibility = 0.75f,
    }
},

new() {
    name = "Empyreal Estelle Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 2.0f,
        shieldRegen = 0.15f,
        range = 0.46f,
        //thrust = 2.0f,
        //turning = -0.1f,
        //weight = -0.5f,
        resistances = 0.21f,
        //projectileVelocity = 0.2f,
    }
},

new() {
    name = "Empyreal Inharmony Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 1.2f,
        energy = 1.2f,
        damage = 0.22f,
        firingCooldownDivider = 0.3f,
        range = 0.3f,
        //speed = 0.18f,
        //thrust = 0.55f,
        resistances = 0.21f,
    }
},

new() {
    name = "Empyreal Rage Augmenter",
    tech = 23,
    multipliers = new() {
        energyUseMultiplier = -0.15f,
        damage = 0.6f,
        firingCooldownDivider = 1.85f,
        //speed = 0.13f,
        hostility = 0.25f,
        //weaponsSlots = -1.0f,
    }
},

new() {
    name = "Empyreal Rift Augmenter",
    tech = 23,
    multipliers = new() {
        shieldRegen = 0.59f,
        energy = 1.85f,
        energyUseMultiplier = -0.2f,
        range = 0.6f,
        //tracking = 0.6f,
        //docking//speed = 1.0f,
        //capacity = 0.13f,
        //intertialDampening = -0.3f,
        //weaponsSlots = 5.0f,
    }
},

new() {
    name = "Empyreal Schism Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.75f,
        shieldRegen = 0.5f,
        energy = 1.0f,
        energyRegen = 0.25f,
        damage = 0.3f,
        firingCooldownDivider = 0.3f,
        //tracking = 0.5f,
        critChance = 0.13f,
    }
},

new() {
    name = "Equinox Shielding Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.5f,
        shieldRegen = 0.75f,
        energyUseMultiplier = 0.2f,
        damage = 0.5f,
        firingCooldownDivider = 0.25f,
        resistances = 0.3f,
    }
},

new() {
    name = "Heavenly Foresight Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 1.0f,
        shieldRegen = -0.25f,
        energyRegen = -0.25f,
        damage = 0.7f,
        //radar = 5.0f,
        resistances = 0.14f,
        critDamage = 0.7f,
    }
},

new() {
    name = "Total Eclipse Illunis Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.5f,
        shieldRegen = 0.25f,
        energy = 1.0f,
        energyUseMultiplier = -0.3f,
        damage = 0.85f,
        resistances = -0.14f,
        critChance = 0.1f,
        critDamage = 1.35f,
        //weaponsSlots = -3.0f,
    }
},

new() {
    name = "Luminous Brace Levee Augmenter",
    tech = 23,
    multipliers = new() {
        energy = 3.0f,
        energyUseMultiplier = -0.33f,
        damage = 0.38f,
        range = 0.4f,
        resistances = 0.19f,
        critChance = 0.14f,
        critDamage = 0.7f,
    }
},

new() {
    name = "Luminous Intersticial Desistance Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 1.75f,
        energy = 0.8f,
        energyUseMultiplier = -0.25f,
        damage = 0.25f,
        //tracking = 0.75f,
        //capacity = 0.15f,
        critChance = 0.2f,
        critDamage = 1.0f,
        //weaponsSlots = -1.0f,
    }
},

new() {
    name = "Luminous Munitions Amplifier Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.44f,
        shieldRegen = 0.73f,
        energyUseMultiplier = -0.31f,
        damage = 0.61f,
        firingCooldownDivider = 0.73f,
        //capacity = 0.1f,
    }
},

new() {
    name = "Luminous Resplendent Fluxion Augmenter",
    tech = 23,
    multipliers = new() {
        energy = 0.65f,
        energyUseMultiplier = -0.15f,
        damage = 0.65f,
        firingCooldownDivider = 0.65f,
        range = 0.4f,
        //capacity = 0.13f,
        resistances = 0.16f,
        critChance = 0.12f,
        //weaponsSlots = 2.0f,
    }
},

new() {
    name = "Luminous Obliterative Integrity Augmenter",
    tech = 23,
    multipliers = new() {
        damage = 0.89f,
        firingCooldownDivider = 0.72f,
        resistances = 0.15f,
        critChance = 0.07f,
        critDamage = 0.7f,
        //weaponsSlots = 1.0f,
    }
},

new() {
    name = "Luminous Ossified Buttress Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 1.2f,
        shieldRegen = 1.0f,
        energy = 1.2f,
        energyRegen = 0.3f,
        damage = 0.46f,
        //thrust = 0.3f,
        //turning = 0.3f,
        transferencePower = 0.2f,
        //weaponsSlots = -1.0f,
    }
},

new() {
    name = "Luminous Ostentatious Prestige Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.9f,
        energyUseMultiplier = -0.1f,
        damage = 0.9f,
        range = 0.35f,
        hostility = 1.0f,
        resistances = 0.18f,
    }
},

new() {
    name = "Luminous Vitreous Stimulative Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.7f,
        shieldRegen = 0.6f,
        damage = 0.67f,
        //tracking = 0.5f,
        resistances = 0.19f,
        transferencePower = 0.53f,
    }
},

new() {
    name = "Lustrous Commination Ambit Augmenter",
    tech = 23,
    multipliers = new() {
        energy = 1.8f,
        energyUseMultiplier = 0.3f,
        damage = 0.86f,
        firingCooldownDivider = 0.75f,
        range = 0.5f,
        //radar = 0.4f,
        critDamage = 1.1f,
        //speed = -30.0f,
    }
},

new() {
    name = "Lustrous Mass Despoliation Augmenter",
    tech = 23,
    multipliers = new() {
        damage = 0.8f,
        firingCooldownDivider = 1.55f,
        //tracking = 0.35f,
        //speed = 0.1f,
        //thrust = 0.2f,
        //turning = 0.4f,
    }
},

new() {
    name = "Lustrous Preposterous Fusillade Augmenter",
    tech = 23,
    multipliers = new() {
        energyRegen = 0.7f,
        energyUseMultiplier = -0.35f,
        damage = 0.2f,
        //speed = 0.3f,
        //radar = 0.6f,
        hostility = 0.3f,
        critChance = 0.18f,
        critDamage = 0.5f,
    }
},

new() {
    name = "Lustrous Unalloyed Promontory Augmenter",
    tech = 23,
    multipliers = new() {
        damage = 1.0f,
        range = 0.65f,
        //tracking = 0.57f,
        //weight = 2.0f,
        resistances = 0.37f,
        critChance = 0.18f,
    }
},

new() {
    name = "Glamorous Crepuscularized Potentiality Augmenter",
    tech = 23,
    multipliers = new() {
        shieldRegen = 0.4f,
        energy = 0.6f,
        energyUseMultiplier = -0.1f,
        damage = 0.4f,
        firingCooldownDivider = 0.5f,
        range = 0.46f,
        resistances = 0.28f,
    }
},

new() {
    name = "Glamorous Verdured Potentiality Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.4f,
        energyRegen = 0.4f,
        energyUseMultiplier = -0.14f,
        damage = 0.6f,
        firingCooldownDivider = 0.5f,
        range = 0.47f,
        //radar = 0.3f,
    }
},

new() {
    name = "Wondrous Postulant Approbation Augmenter",
    tech = 23,
    multipliers = new() {
        shieldRegen = 0.48f,
        energyRegen = 0.54f,
        damage = 0.3f,
        firingCooldownDivider = 0.38f,
        //capacity = 0.13f,
        resistances = 0.14f,
    }
},

new() {
    name = "Aberrant Ordnance Augmenter",
    tech = 23,
    multipliers = new() {
        damage = 0.9f,
        range = 0.6f,
        //tracking = 1.2f,
        critChance = 0.2f,
        //projectileVelocity = 0.25f,
    }
},

new() {
    name = "Aberrant Spearhead Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.9f,
        energyRegen = 0.5f,
        firingCooldownDivider = 0.5f,
        //speed = 0.3f,
        hostility = 1.2f,
        resistances = 0.21f,
    }
},

new() {
    name = "Fallen Outrider Augmenter",
    tech = 23,
    multipliers = new() {
        shieldRegen = 0.5f,
        energyRegen = 0.4f,
        //speed = 0.5f,
        //radar = 1.0f,
        resistances = 0.34f,
    }
},

new() {
    name = "Junior Operative's Accurized Conduits Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 1.5f,
        energy = 1.5f,
        energyUseMultiplier = -0.24f,
        damage = 0.59f,
        firingCooldownDivider = 0.2f,
        //thrust = 0.33f,
        //visibility = 0.5f,
    }
},

new() {
    name = "Junior Operative's Cosmic Symmetry Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 3.0f,
        damage = 0.33f,
        firingCooldownDivider = 0.66f,
        //speed = 0.33f,
        //thrust = 0.6f,
        //turning = 0.33f,
        critChance = 0.02f,
        critDamage = 0.66f,
    }
},

new() {
    name = "Junior Operative's Guided Harmonizer Augmenter",
    tech = 20,
    multipliers = new() {
        energy = 0.8f,
        energyRegen = 0.45f,
        damage = 0.68f,
        firingCooldownDivider = 0.3f,
        range = 0.53f,
        //capacity = 0.05f,
    }
},

new() {
    name = "Junior Operative's Stalking Tracker Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.76f,
        firingCooldownDivider = -0.35f,
        range = 0.4f,
        //tracking = 1.2f,
        //capacity = 0.21f,
        //radar = 0.5f,
        //visibility = -0.55f,
        critChance = 0.15f,
        //projectileVelocity = -0.2f,
        //weaponsSlots = 1.0f,
    }
},

new() {
    name = "Operative's Accurized Conduits Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 1.5f,
        energy = 1.5f,
        energyUseMultiplier = -0.3f,
        damage = 0.59f,
        firingCooldownDivider = 0.2f,
        //thrust = 0.33f,
        //visibility = 0.5f,
    }
},

new() {
    name = "Operative's Cosmic Symmetry Augmenter",
    tech = 23,
    multipliers = new() {
        energy = 3.0f,
        damage = 0.33f,
        firingCooldownDivider = 0.66f,
        //speed = 0.33f,
        //thrust = 0.6f,
        //turning = 0.33f,
        critChance = 0.11f,
        critDamage = 0.66f,
    }
},

new() {
    name = "Operative's Guided Harmonizer Augmenter",
    tech = 23,
    multipliers = new() {
        energy = 0.8f,
        energyRegen = 0.45f,
        damage = 0.68f,
        firingCooldownDivider = 0.3f,
        range = 0.7f,
        //capacity = 0.05f,
    }
},

new() {
    name = "Operative's Stalking Tracker Augmenter",
    tech = 23,
    multipliers = new() {
        damage = 0.76f,
        firingCooldownDivider = -0.17f,
        range = 0.4f,
        //tracking = 1.2f,
        //capacity = 0.21f,
        //radar = 0.5f,
        //visibility = -0.55f,
        critChance = 0.15f,
        //projectileVelocity = -0.2f,
        //weaponsSlots = 1.0f,
    }
},

new() {
    name = "Gilded Necropolis Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.55f,
        shieldRegen = 0.5f,
        energy = 1.0f,
        energyUseMultiplier = 0.15f,
        //speed = 0.13f,
        //turning = -0.33f,
        //capacity = 0.1f,
        resistances = 0.55f,
        transferencePower = 0.45f,
        //weaponsSlots = -2.0f,
    }
},

new() {
    name = "Phased Fortification Augmenter",
    tech = 23,
    multipliers = new() {
        shield = -0.33f,
        energyRegen = 0.8f,
        energyUseMultiplier = -0.33f,
        //speed = -0.33f,
        //thrust = 0.6f,
        //turning = 0.2f,
        hostility = 0.5f,
        resistances = 0.45f,
        critChance = 0.17f,
    }
},

new() {
    name = "Redbeard's Modifications",
    tech = 23,
    multipliers = new() {
        shield = 0.6f,
        energyRegen = 0.45f,
        energyUseMultiplier = -0.45f,
        damage = 0.7f,
        //tracking = 0.38f,
        //weight = 1.0f,
        hostility = 0.4f,
    }
},

new() {
    name = "Two Tongued Augmenter",
    tech = 23,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
        damage = -0.1f,
        firingCooldownDivider = 0.5f,
        //tracking = 0.75f,
        //capacity = 0.27f,
        //radar = 1.0f,
        critDamage = -0.25f,
        //projectileVelocity = 0.75f,
        //multifiring = 100.0f,
    }
},

        };
    }
}
