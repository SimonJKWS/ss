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
            allItems.AddRange(chargers);
            allItems.AddRange(radars);
            allItems.AddRange(cloaks);
            allItems.AddRange(augmenters);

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

            public Weapon(string name, float damage, float rateOfFire, float range, float electricity) {
                this.name = name;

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
        public class Charger: ItemData {
            public float regen;
            public float elec;
        }
        public class Radar: ItemData {

        }
        public class Cloak: ItemData {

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
            new Weapon("Mad Thorax", 1548, 1 / 2.9f, 450, 1190),
            new Weapon("Lustrous Focused Ordnance Assemblage", 1062*3, 1/3.2f, 600, 5297),
            new Weapon("Luminous Transmographic Nullification Wave", -2592, (1 / 3.1f), 300, 2540),
            new Weapon("Imperiled Shield Revitalizer", -1157, (1 / 2.3f), 360, 972),
            new Weapon("Luminous Transmographic Nullification Lineament", -1051, (1 / 2.1f), 470, 773)
        };
        public static List<Shield> shields = new() {
            new Shield() {
    name = "Arcadian Shield",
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
        public static List<Energy> energies = new() {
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
        public static List<Engine> engines = new() {
            new() {
                name = "Placeholder"
            }
        };
        public static List<Capacitor> capacitors = new() {
            new() {
                name = "Placeholder"
            }
        };
        public static List<Charger> chargers = new() {
            new() {
                name = "Placeholder" } };
        public static List<Radar> radars = new() { new() { name = "Placeholder" } };
        public static List<Cloak> cloaks = new() { new() { name = "Placeholder" } };
        public static List<Augmenter> augmenters = new() {
           new() {
    name = "Junior Operative's Accurized Conduits Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 1.5f,
        energyUseMultiplier = -0.24f,
        damage = 0.59f,
        firingCooldownDivider = 0.2f,
    }
},

new() {
    name = "Junior Operative's Cosmic Symmetry Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.33f,
        firingCooldownDivider = 0.66f,
        critChance = 0.02f,
        critDamage = 0.66f,
    }
},

new() {
    name = "Junior Operative's Guided Harmonizer Augmenter",
    tech = 20,
    multipliers = new() {
        energyRegen = 0.45f,
        damage = 0.68f,
        firingCooldownDivider = 0.3f,
        range = 0.53f,
    }
},

new() {
    name = "Junior Operative's Stalking Tracker Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.76f,
        firingCooldownDivider = -0.35f,
        range = 0.4f,
        critChance = 0.15f,
    }
},

new() {
    name = "Operative's Accurized Conduits Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 1.5f,
        energyUseMultiplier = -0.3f,
        damage = 0.59f,
        firingCooldownDivider = 0.2f,
    }
},

new() {
    name = "Operative's Cosmic Symmetry Augmenter",
    tech = 23,
    multipliers = new() {
        damage = 0.33f,
        firingCooldownDivider = 0.66f,
        critChance = 0.11f,
        critDamage = 0.66f,
    }
},

new() {
    name = "Operative's Guided Harmonizer Augmenter",
    tech = 23,
    multipliers = new() {
        energyRegen = 0.45f,
        damage = 0.68f,
        firingCooldownDivider = 0.3f,
        range = 0.7f,
    }
},

new() {
    name = "Operative's Stalking Tracker Augmenter",
    tech = 23,
    multipliers = new() {
        damage = 0.76f,
        firingCooldownDivider = -0.17f,
        range = 0.4f,
        critChance = 0.15f,
    }
},

new() {
    name = "Gilded Necropolis Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.55f,
        shieldRegen = 0.5f,
        energyUseMultiplier = 0.15f,
        transferencePower = 0.45f,
    }
},

new() {
    name = "Phased Fortification Augmenter",
    tech = 23,
    multipliers = new() {
        shield = -0.33f,
        energyRegen = 0.8f,
        energyUseMultiplier = -0.33f,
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
    }
},

new() {
    name = "Two Tongued Augmenter",
    tech = 23,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
        damage = -0.1f,
        firingCooldownDivider = 0.5f,
        critDamage = -0.25f,
    }
},

new() {
    name = "Aberrant Ordnance Augmenter",
    tech = 23,
    multipliers = new() {
        damage = 0.9f,
        range = 0.6f,
        critChance = 0.2f,
    }
},

new() {
    name = "Aberrant Spearhead Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.9f,
        energyRegen = 0.5f,
        firingCooldownDivider = 0.5f,
    }
},

new() {
    name = "Fallen Outrider Augmenter",
    tech = 23,
    multipliers = new() {
        shieldRegen = 0.5f,
        energyRegen = 0.4f,
    }
},

new() {
    name = "Luminous Brace Levee Augmenter",
    tech = 23,
    multipliers = new() {
        energyUseMultiplier = -0.33f,
        damage = 0.38f,
        range = 0.4f,
        critChance = 0.14f,
        critDamage = 0.7f,
    }
},

new() {
    name = "Luminous Intersticial Desistance Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 1.75f,
        energyUseMultiplier = -0.25f,
        damage = 0.25f,
        critChance = 0.2f,
        critDamage = 1.0f,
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
    }
},

new() {
    name = "Luminous Resplendent Fluxion Augmenter",
    tech = 23,
    multipliers = new() {
        energyUseMultiplier = -0.15f,
        damage = 0.65f,
        firingCooldownDivider = 0.65f,
        range = 0.4f,
        critChance = 0.12f,
    }
},

new() {
    name = "Luminous Obliterative Integrity Augmenter",
    tech = 23,
    multipliers = new() {
        damage = 0.89f,
        firingCooldownDivider = 0.72f,
        critChance = 0.07f,
        critDamage = 0.7f,
    }
},

new() {
    name = "Luminous Ossified Buttress Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 1.2f,
        shieldRegen = 1.0f,
        energyRegen = 0.3f,
        damage = 0.46f,
        transferencePower = 0.2f,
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
    }
},

new() {
    name = "Luminous Vitreous Stimulative Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.7f,
        shieldRegen = 0.6f,
        damage = 0.67f,
        transferencePower = 0.53f,
    }
},

new() {
    name = "Lustrous Commination Ambit Augmenter",
    tech = 23,
    multipliers = new() {
        energyUseMultiplier = 0.3f,
        damage = 0.86f,
        firingCooldownDivider = 0.75f,
        range = 0.5f,
        critDamage = 1.1f,
    }
},

new() {
    name = "Lustrous Mass Despoliation Augmenter",
    tech = 23,
    multipliers = new() {
        damage = 0.8f,
        firingCooldownDivider = 1.55f,
    }
},

new() {
    name = "Lustrous Preposterous Fusillade Augmenter",
    tech = 23,
    multipliers = new() {
        energyRegen = 0.7f,
        energyUseMultiplier = -0.35f,
        damage = 0.2f,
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
        critChance = 0.18f,
    }
},

new() {
    name = "Glamorous Crepuscularized Potentiality Augmenter",
    tech = 23,
    multipliers = new() {
        shieldRegen = 0.4f,
        energyUseMultiplier = -0.1f,
        damage = 0.4f,
        firingCooldownDivider = 0.5f,
        range = 0.46f,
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
        critDamage = 0.3f,
    }
},

new() {
    name = "Celestial Angel Augmenter",
    tech = 23,
    multipliers = new() {
        shieldRegen = 1.0f,
        energyRegen = 0.4f,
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
    }
},

new() {
    name = "Celestial Command Augmenter",
    tech = 23,
    multipliers = new() {
        shield = -0.2f,
        energyRegen = 0.5f,
    }
},

new() {
    name = "Celestial Enduring Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.3f,
        shieldRegen = 1.0f,
        firingCooldownDivider = 0.75f,
        range = 0.5f,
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
    }
},

new() {
    name = "Celestial Forge Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 2.65f,
        energyUseMultiplier = 0.58f,
    }
},

new() {
    name = "Celestial Nebulae Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.6f,
        damage = 0.5f,
        firingCooldownDivider = 0.5f,
        critChance = 0.2f,
    }
},

new() {
    name = "Celestial Rage Augmenter",
    tech = 23,
    multipliers = new() {
        firingCooldownDivider = 0.75f,
        range = -0.25f,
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
    }
},

new() {
    name = "Celestial Restoration Augmenter",
    tech = 23,
    multipliers = new() {
        energyRegen = 0.6f,
        range = 0.5f,
        transferencePower = 0.38f,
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
    }
},

new() {
    name = "Crescent Augmenter",
    tech = 23,
    multipliers = new() {
        energyRegen = 0.22f,
        damage = 0.95f,
        range = 0.22f,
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
    }
},

new() {
    name = "Empyreal Analemma Augmenter",
    tech = 23,
    multipliers = new() {
        energyRegen = 0.34f,
    }
},

new() {
    name = "Empyreal Ascension Augmenter",
    tech = 23,
    multipliers = new() {
        shieldRegen = 0.5f,
        energyRegen = 0.46f,
        range = 0.85f,
        transferencePower = 0.3f,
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
    }
},

new() {
    name = "Empyreal Equinox Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.6f,
        shieldRegen = 1.0f,
        range = -0.1f,
    }
},

new() {
    name = "Empyreal Estelle Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 2.0f,
        shieldRegen = 0.15f,
        range = 0.46f,
    }
},

new() {
    name = "Empyreal Inharmony Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 1.2f,
        damage = 0.22f,
        firingCooldownDivider = 0.3f,
        range = 0.3f,
    }
},

new() {
    name = "Empyreal Rage Augmenter",
    tech = 23,
    multipliers = new() {
        energyUseMultiplier = -0.15f,
        damage = 0.6f,
        firingCooldownDivider = 1.85f,
    }
},

new() {
    name = "Empyreal Rift Augmenter",
    tech = 23,
    multipliers = new() {
        shieldRegen = 0.59f,
        energyUseMultiplier = -0.2f,
        range = 0.6f,
    }
},

new() {
    name = "Empyreal Schism Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.75f,
        shieldRegen = 0.5f,
        energyRegen = 0.25f,
        damage = 0.3f,
        firingCooldownDivider = 0.3f,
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
        critDamage = 0.7f,
    }
},

new() {
    name = "Total Eclipse Illunis Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.5f,
        shieldRegen = 0.25f,
        energyUseMultiplier = -0.3f,
        damage = 0.85f,
        critChance = 0.1f,
        critDamage = 1.35f,
    }
},

new() {
    name = "Mechanical Hound Augmenter",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.9f,
        damage = 0.8f,
        transferencePower = 0.75f,
    }
},

new() {
    name = "Twisted Death Augmenter",
    tech = 22,
    multipliers = new() {
        damage = 0.15f,
        range = 0.4f,
        critChance = 0.2f,
        critDamage = 0.9f,
    }
},

new() {
    name = "Twisted Tesla Augmenter",
    tech = 22,
    multipliers = new() {
        energyRegen = 0.6f,
        energyUseMultiplier = -0.1f,
        damage = 0.9f,
        firingCooldownDivider = 0.3f,
        critChance = 0.1f,
    }
},

new() {
    name = "Antulaghu Zavas",
    tech = 7,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyRegen = 0.2f,
        energyUseMultiplier = -0.22f,
    }
},

new() {
    name = "Ayudhinlaghu Sattva",
    tech = 7,
    multipliers = new() {
        shieldRegen = 0.2f,
        energyRegen = 0.2f,
        damage = 0.2f,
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
    }
},

new() {
    name = "Ayudhinaguru Sattva",
    tech = 11,
    multipliers = new() {
        shieldRegen = 0.4f,
        energyRegen = 0.3f,
        damage = 0.2f,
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
    }
},

new() {
    name = "Ayudhinguruka Sattva",
    tech = 15,
    multipliers = new() {
        shieldRegen = 0.5f,
        energyRegen = 0.4f,
        damage = 0.3f,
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
    }
},

new() {
    name = "Ayudhinalasa Sattva",
    tech = 19,
    multipliers = new() {
        shieldRegen = 0.6f,
        energyRegen = 0.5f,
        damage = 0.3f,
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
    }
},

new() {
    name = "Ayudhin Sattva",
    tech = 20,
    multipliers = new() {
        shieldRegen = 0.6f,
        energyRegen = 0.6f,
        damage = 0.3f,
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
    }
},

new() {
    name = "Ayudhinatiguru Sattva",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        damage = 0.3f,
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
        critChance = 0.15f,
        critDamage = 1.2f,
    }
},

new() {
    name = "Isvasa Sattva",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        energyUseMultiplier = -0.1f,
    }
},

new() {
    name = "Janayitri Zavas",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        range = 0.8f,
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
    }
},

new() {
    name = "Raurava Bhava",
    tech = 22,
    multipliers = new() {
        shield = 2.0f,
        damage = 1.0f,
        firingCooldownDivider = -0.4f,
    }
},

new() {
    name = "Saluna Psu",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        damage = -0.11f,
    }
},

new() {
    name = "Samdita Sattva",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.8f,
        energyRegen = 0.8f,
        damage = 0.25f,
    }
},

new() {
    name = "Samgrahaka Bhava",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.6f,
        energyRegen = 0.6f,
        range = 0.6f,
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
    }
},

new() {
    name = "Zarkara Sattva",
    tech = 22,
    multipliers = new() {
        damage = 0.7f,
        firingCooldownDivider = 0.8f,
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
    }
},

new() {
    name = "Combined Aspect of the Mastodon",
    tech = 20,
    multipliers = new() {
        shield = 0.88f,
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
    }
},

new() {
    name = "The Emperor's Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.5f,
        energyRegen = 0.25f,
        energyUseMultiplier = -0.26f,
        damage = 0.3f,
        firingCooldownDivider = 0.6f,
        range = 0.5f,
        critChance = 0.1f,
    }
},

new() {
    name = "Ultimate Art of Commanding Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 1.0f,
        energyRegen = 0.7f,
    }
},

new() {
    name = "Ultimate Art of Destruction Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.9f,
        energyUseMultiplier = -0.35f,
        damage = 0.45f,
        firingCooldownDivider = 0.3f,
    }
},

new() {
    name = "Ultimate Art of Engineering Augmenter",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.5f,
        energyRegen = 0.5f,
        energyUseMultiplier = -0.05f,
        damage = 0.35f,
        firingCooldownDivider = 0.1f,
        range = 0.35f,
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
        critChance = 0.1f,
    }
},

new() {
    name = "Ultimate Art of Stealth Augmenter",
    tech = 22,
    multipliers = new() {
        energyUseMultiplier = -0.05f,
        damage = 0.8f,
        critChance = 0.2f,
        critDamage = 1.0f,
    }
},

new() {
    name = "Two Dozen Roses Augmenter",
    tech = 18,
    multipliers = new() {
        shield = -0.33f,
        energyUseMultiplier = -0.22f,
        damage = 0.9f,
    }
},

new() {
    name = "Vesta Augmenter",
    tech = 18,
    multipliers = new() {
        shield = 0.6f,
        shieldRegen = 0.8f,
        damage = 0.4f,
        range = 0.4f,
    }
},

new() {
    name = "Calypso Augmenter",
    tech = 19,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new() {
    name = "Calypso+ Augmenter",
    tech = 19,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new() {
    name = "Green Augmenter",
    tech = 19,
    multipliers = new() {
        damage = 0.27f,
        firingCooldownDivider = 0.8f,
        range = 0.5f,
    }
},

new() {
    name = "La Buse Augmenter",
    tech = 19,
    multipliers = new() {
        firingCooldownDivider = 1.25f,
        critDamage = 0.6f,
    }
},

new() {
    name = "Reaver Augmenter",
    tech = 19,
    multipliers = new() {
        damage = 0.6f,
        range = 0.3f,
        critChance = 0.2f,
        critDamage = 0.4f,
    }
},

new() {
    name = "Sup. Augmenter Plug",
    tech = 19,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new() {
    name = "Wattage Augmenter",
    tech = 19,
    multipliers = new() {
        shield = 0.4f,
        energyRegen = 0.2f,
        energyUseMultiplier = -0.38f,
        damage = 0.4f,
        range = 0.5f,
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
    }
},

new() {
    name = "Arsonist's Augmenter",
    tech = 20,
    multipliers = new() {
        energyRegen = 0.6f,
        energyUseMultiplier = -0.33f,
        critChance = 0.15f,
        critDamage = 0.3f,
    }
},

new() {
    name = "Astralogica Augmenter",
    tech = 20,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new() {
    name = "Astranomologica Augmenter",
    tech = 20,
    multipliers = new() {
        // Add appropriate multipliers here
    }
},

new() {
    name = "Conclusion Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 1.7f,
        energyUseMultiplier = -0.3f,
        critChance = 0.22f,
        critDamage = 0.44f,
    }
},

new() {
    name = "Dark Gyre Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.6f,
        damage = 0.8f,
        range = 0.1f,
    }
},

new() {
    name = "Dark Inferno Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.7f,
        range = 0.55f,
    }
},

new() {
    name = "El Draque Augmenter",
    tech = 20,
    multipliers = new() {
        energyRegen = 0.67f,
        firingCooldownDivider = 1.0f,
        critDamage = 0.95f,
    }
},

new() {
    name = "Equalaugmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.22f,
        shieldRegen = 0.22f,
        energyRegen = 0.22f,
        energyUseMultiplier = -0.2f,
        range = 0.22f,
    }
},

new() {
    name = "Forgone Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 1.55f,
        energyUseMultiplier = -0.3f,
        critChance = 0.2f,
        critDamage = 0.4f,
    }
},

new() {
    name = "Greener Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.32f,
        firingCooldownDivider = 0.88f,
        range = 0.55f,
    }
},

new() {
    name = "Mad Scientist Augmenter",
    tech = 20,
    multipliers = new() {
        energyRegen = 0.7f,
        firingCooldownDivider = 0.85f,
    }
},

new() {
    name = "Mattock Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.44f,
        firingCooldownDivider = 0.66f,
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
    }
},

new() {
    name = "Pick Augmenter",
    tech = 20,
    multipliers = new() {
        damage = 0.45f,
        firingCooldownDivider = 0.6f,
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
    }
},

new() {
    name = "Qokujiii Qa'ik Akk'oj",
    tech = 20,
    multipliers = new() {
        shield = 0.5f,
        energyRegen = 0.5f,
        damage = 0.49f,
        firingCooldownDivider = 0.5f,
    }
},

new() {
    name = "Sivar's Augmenter",
    tech = 20,
    multipliers = new() {
        energyUseMultiplier = -0.25f,
        damage = 0.4f,
        firingCooldownDivider = 0.8f,
        critChance = -0.1f,
    }
},

new() {
    name = "Vulture Augmenter",
    tech = 20,
    multipliers = new() {
        shield = 0.5f,
        damage = 0.5f,
        firingCooldownDivider = 0.65f,
        range = -0.2f,
    }
},

new() {
    name = "Zombie Rat Broodmother's Augmenter",
    tech = 20,
    multipliers = new() {
        energyRegen = 0.75f,
        damage = 0.3f,
        range = 0.4f,
    }
},

new() {
    name = "Artemis Patrol Augmenter",
    tech = 21,
    multipliers = new() {
        range = 0.6f,
    }
},

new() {
    name = "Capital Defensive Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 0.7f,
        shieldRegen = 0.35f,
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
        critChance = -0.18f,
    }
},

new() {
    name = "Dark Thorn Augmenter",
    tech = 21,
    multipliers = new() {
        energyRegen = 0.8f,
        damage = 0.35f,
    }
},

new() {
    name = "Divine Wattage Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 0.4f,
        energyRegen = 0.3f,
        energyUseMultiplier = -0.43f,
        damage = 0.55f,
        range = 0.5f,
    }
},

new() {
    name = "Hawk Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 0.7f,
        energyUseMultiplier = -0.12f,
        damage = 0.8f,
        critChance = 0.1f,
    }
},

new() {
    name = "Hermes Patrol Augmenter",
    tech = 21,
    multipliers = new() {
        shieldRegen = 0.3f,
    }
},

new() {
    name = "Invigorating Aphrodite Augmenter",
    tech = 21,
    multipliers = new() {
        energyRegen = 0.7f,
        damage = 0.4f,
    }
},

new() {
    name = "Invigorating Dionysis Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 1.0f,
        energyRegen = 0.7f,
        damage = 0.24f,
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
    }
},

new() {
    name = "Markswoman Artemis Augmenter",
    tech = 21,
    multipliers = new() {
        damage = 0.2f,
        firingCooldownDivider = 0.2f,
        range = 1.5f,
    }
},

new() {
    name = "Nightfury's Anger",
    tech = 21,
    multipliers = new() {
        shield = 1.4f,
        energyUseMultiplier = 0.24f,
        damage = 0.7f,
        firingCooldownDivider = 0.9f,
        range = 0.5f,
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
    }
},

new() {
    name = "Racing Hermes Augmenter",
    tech = 21,
    multipliers = new() {
        shieldRegen = 0.5f,
    }
},

new() {
    name = "Raging Aphrodite Augmenter",
    tech = 21,
    multipliers = new() {
        damage = 0.8f,
        firingCooldownDivider = 0.8f,
    }
},

new() {
    name = "Raging Dionysis Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 1.0f,
        damage = 0.65f,
        firingCooldownDivider = 0.8f,
    }
},

new() {
    name = "Tarkin's Augmenter",
    tech = 21,
    multipliers = new() {
        shield = 1.0f,
        energyRegen = 0.4f,
        energyUseMultiplier = -0.18f,
        damage = -0.18f,
        firingCooldownDivider = 0.2f,
        range = 0.4f,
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
    }
},

new() {
    name = "Chronos Augmenter",
    tech = 22,
    multipliers = new() {
        damage = 0.58f,
    }
},

new() {
    name = "Chronos+ Augmenter",
    tech = 22,
    multipliers = new() {
        damage = 0.62f,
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
    }
},

new() {
    name = "Divine Augmenter",
    tech = 22,
    multipliers = new() {
        // Add appropriate multipliers here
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
    }
},

new() {
    name = "Grand Moff Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 1.75f,
        damage = -0.08f,
        range = 0.5f,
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
    }
},

new() {
    name = "Grand Navigator's Defensive Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.7f,
        shieldRegen = 0.4f,
        energyRegen = 0.45f,
    }
},

new() {
    name = "Grand Navigator's Offensive Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.65f,
        energyUseMultiplier = -0.16f,
        damage = 0.58f,
        firingCooldownDivider = 0.7f,
        range = 0.3f,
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
        energyRegen = 0.6f,
        energyUseMultiplier = -0.4f,
        range = -0.2f,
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
        transferencePower = 0.1f,
    }
},

new() {
    name = "Qa'ik Urk'qii Akk'oj",
    tech = 22,
    multipliers = new() {
        shieldRegen = 0.55f,
        damage = 0.55f,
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
    }
},

new() {
    name = "Rhea Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.64f,
        energyUseMultiplier = -0.48f,
    }
},

new() {
    name = "Rhea+ Augmenter",
    tech = 22,
    multipliers = new() {
        shield = 0.74f,
        energyUseMultiplier = -0.48f,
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
    }
},

new() {
    name = "Badger Charisma Augmenter",
    tech = 23,
    multipliers = new() {
        shield = 0.69f,
        shieldRegen = 0.69f,
        energyUseMultiplier = 0.69f,
    }
},
        };
    }
}
