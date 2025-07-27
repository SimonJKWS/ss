using static ssbot_6_cs.ShipPlanner;

namespace ssbot_6_cs
{
    internal class ItemDatabase
    {
        public enum ShipType { Undefined, LightFighter, HeavyFighter, SupportFreighter, IndustrialFreighter, CapitalShip }
        public struct Multipliers
        {
            public struct Multiplier
            {
                public List<float> additive;
                public List<float> multiplicative;

                public Multiplier()
                {
                    additive = new List<float>();
                    multiplicative = new List<float>();
                }
                public Multiplier(float value)
                {
                    additive = new List<float>();
                    multiplicative = new List<float>();
                    if (value != 0) additive.Add(value);
                }
                public static implicit operator Multiplier(float value) => new(value);

                public readonly void Add(Multiplier other)
                {
                    if (other.additive != null) additive.AddRange(other.additive);
                    if (other.multiplicative != null) multiplicative.AddRange(other.multiplicative);
                }
                public readonly void Multiply(Multiplier other)
                {
                    multiplicative.Add(other.GetFinalValue());
                }
                public readonly void Multiply(float value)
                {
                    multiplicative.Add(value);
                }
                public readonly float GetFinalValue()
                {
                    float result = 1;
                    for (int i = 0; i < additive.Count; i++)
                    {
                        result += additive[i];
                    }
                    for (int i = 0; i < multiplicative.Count; i++)
                    {
                        result *= multiplicative[i];
                    }
                    return result;
                }

                public bool IsEmpty()
                {
                    additive ??= new();
                    multiplicative ??= new();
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

            // New / Unused
            public Multiplier projectileVelocity;
            public Multiplier thrust;
            public Multiplier critResist;
            public Multiplier maxSpeed;
            public Multiplier turning;
            public Multiplier weight;
            public Multiplier capacity;
            public Multiplier tracking;
            public Multiplier radar;
            public Multiplier tractorPower;
            public Multiplier visibility;
            public Multiplier speed;
            public Multiplier weaponHold;
            public Multiplier dockingSpeed;
            public Multiplier multifiring;
            public Multiplier inertialDampening;
            public Multiplier reflectivity;
            public Multiplier weaponsSlots;
            public Multiplier tractorRange;
            public Multiplier tratorPower;

            public Multipliers()
            {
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

                // **now initialize the rest too**:
                projectileVelocity = new();
                thrust = new();
                critResist = new();
                maxSpeed = new();
                turning = new();
                weight = new();
                capacity = new();
                tracking = new();
                radar = new();
                tractorPower = new();
                visibility = new();
                speed = new();
                weaponHold = new();
                dockingSpeed = new();
                multifiring = new();
                inertialDampening = new();
                reflectivity = new();
                weaponsSlots = new();
                tractorRange = new();
                tratorPower = new();
            }
            public readonly void Add(Multipliers other)
            {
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

            public readonly void Multiply(Multipliers other)
            {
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
            public readonly void Multiply(float value)
            {
                shield.Multiply(value);
                energy.Multiply(value);
                shieldRegen.Multiply(value);
                energyRegen.Multiply(value);
                energyUseMultiplier.Multiply(value);
                damage.Multiply(value);
                range.Multiply(value);
                firingCooldownDivider.Multiply(value);
                hostility.Multiply(value);
                resistances.Multiply(value);
                critChance.Multiply(value);
                critDamage.Multiply(value);
                transferencePower.Multiply(value);
                transferenceEfficiency.Multiply(value);
            }

            public bool IsEmpty()
            {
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

            public string AsString { // property for debugger
                get {
                    var s = "";
                    if(shield.GetFinalValue() != 0) s += $"shield: {shield.GetFinalValue()} ";
                    if (shieldRegen.GetFinalValue() != 0) s += $"shieldRegen: {shieldRegen.GetFinalValue()} ";
                    if (energy.GetFinalValue() != 0) s += $"energy: {energy.GetFinalValue()} ";
                    if (energyRegen.GetFinalValue() != 0) s += $"energyRegen: {energyRegen.GetFinalValue()} ";
                    if (energyUseMultiplier.GetFinalValue() != 0) s += $"energyUseMultiplier: {energyUseMultiplier.GetFinalValue()} ";
                    if (damage.GetFinalValue() != 0) s += $"damage: {damage.GetFinalValue()} ";
                    if (range.GetFinalValue() != 0) s += $"range: {range.GetFinalValue()} ";
                    if (firingCooldownDivider.GetFinalValue() != 0) s += $"firingCooldownDivider: {firingCooldownDivider.GetFinalValue()} ";
                    if (hostility.GetFinalValue() != 0) s += $"hostility: {hostility.GetFinalValue()} ";
                    if (resistances.GetFinalValue() != 0) s += $"resistances: {resistances.GetFinalValue()} ";
                    if (critChance.GetFinalValue() != 0) s += $"critChance: {critChance.GetFinalValue()} ";
                    if (critDamage.GetFinalValue() != 0) s += $"critDamage: {critDamage.GetFinalValue()} ";
                    if (transferencePower.GetFinalValue() != 0) s += $"transferencePower: {transferencePower.GetFinalValue()} ";
                    if (transferenceEfficiency.GetFinalValue() != 0) s += $"transferenceEfficiency: {transferenceEfficiency.GetFinalValue()} ";
                    return s;
                }
            }
        }

        public abstract class ItemData
        {
            public string name = "";
            public int tech;
            public int size;

            public Multipliers multipliers;
            public bool hasAnyMultipiers { get; private set; }

            public override string ToString()
            {
                return name;
            }
            public void CheckIfHasMultipliers()
            {
                hasAnyMultipiers = multipliers.IsEmpty() == false;
            }
        }

        public static List<T> FilterItems<T>(
                List<T> items,
                List<(Func<T, double> Selector, bool HigherIsBetter)> criteria,
                int maxPerField = 5, bool filterExceptionForMultiplliers = false) where T : ItemData
        {
            var result = new HashSet<T>();
            foreach (var criterion in criteria)
            {
                List<T> sorted;
                if (criterion.HigherIsBetter)
                    sorted = items.OrderByDescending(criterion.Selector).ToList();
                else
                    sorted = items.OrderBy(criterion.Selector).ToList();
                foreach (var item in sorted.Take(maxPerField))
                    result.Add(item);
            }
            if (filterExceptionForMultiplliers)
            {
                foreach (var item in items)
                    if (item.multipliers.IsEmpty() == false)
                        result.Add(item);
            }
            if (result.Count == 0)
            {
                result.Add(items[0]);
            }
            return result.ToList();
        }

        public static void FixMultiplierShittery()
        {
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

            foreach (var item in allItems)
            {
                item.CheckIfHasMultipliers();
            }
        }

        public class Ship : ItemData
        {
            public int augSlots;
            public ShipType shipType;
            public int hullSpace;
            public int maxSpeed;
        }

        public class Weapon: ItemData
        {
            public float damage;
            public float firingCooldown;
            public float range;
            public float energyUse;
            public float firingRate;   // shots/sec
            public float cappedRange;  // +700 up to 2× base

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

            public Weapon(string name, int tech, int size, float damage, float range, float rateOfFire, float electricity, double DPS, double EPS, double DPE)
            {
                this.name = name;
                this.tech = tech;
                this.size = size;
                this.damage = damage;
                this.firingCooldown = rateOfFire;
                this.range = range;
                this.energyUse = electricity;

                this.dps = damage * rateOfFire;
                this.energyDrainPerSecond = (1 / rateOfFire) * electricity;
                this.sustainableFor = 1;
            }

            public Weapon(Weapon cloneFrom)
            {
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

            public void CalculateStats(
    float energyRegen,
    float energyBank,
    float energyUseMult,
    float rangeMult,
    float damageMult,
    float additionalDPS,
    float cooldownDivider,
    float critDamageMult,
    float critChance,                // e.g. 0.8276 for 82.76%
    float transferencePowerMult,
    float transferenceEffMult,
    float shieldRegen)
            {
                // 1) Energy use tweak
                energyUse *= energyUseMult;

                // 2) Range scaling + cap (+700 up to 2×)
                float rawRange = range * rangeMult;
                cappedRange = Math.Min(rawRange + 700f, rawRange * 2f);

                // 3) Damage & fire‑rate adjustments (+25% projectile bonus baked in)
                const float ProjectileBonus = 1.25f;
                damage = (damage + firingCooldown * additionalDPS)
                           * damageMult
                           * ProjectileBonus;
                firingCooldown = MathF.Max(firingCooldown / cooldownDivider, 0.1f);

                // 4) Expected‐value DPS calculation
                float shotsPerSec = 1f / firingCooldown;

                // Compute average crit multiplier:
                // (1−C) for non‑crit + C×Mcrit for crit
                float avgCritFactor = (1f - critChance) + critChance * critDamageMult;

                // Damage per shot including crit expectancy
                float damageAfterCrit = damage * avgCritFactor;

                // DPS = avg damage per shot × shots/sec
                dps = damageAfterCrit * shotsPerSec;
                // Crit‐only contribution = DPS − non‑crit DPS
                critDps = dps - (damage * shotsPerSec);

                // 5) Sustainable DPS (energy limited)
                float energyDrainPerSec = energyUse * firingCooldown;
                float sustainPct = energyRegen >= energyDrainPerSec
                                 ? 1f
                                 : energyRegen / energyDrainPerSec;
                sustainableDps = dps * sustainPct;

                // 6) HPS for negative‑damage “healer” builds
                if (damage < 0f)
                {
                    hps = -(damage * shotsPerSec) * transferencePowerMult;
                    critHps = -(damageAfterCrit * shotsPerSec) * transferencePowerMult;

                    float shieldPerSec = critHps / transferenceEffMult;
                    float shieldSustain = shieldRegen / shieldPerSec;
                    float allowedSustain = MathF.Min(sustainPct, shieldSustain);
                    sustainableHps = critHps * allowedSustain;
                }

                // 7) Damage‑per‑energy and “sustain time”
                dpe = damage / energyUse;
                float finalDrain = MathF.Max(energyDrainPerSec - energyRegen, 0.01f);
                sustainableFor = energyBank / finalDrain;
            }

            public float GetHostilityPerSecond(float hostility)
                => dps * hostility;
        }


        public class Shield : ItemData
        {
            public float bank;
            public float regen;
            public float elec;
            public float regenElec;
        }
        public class Energy : ItemData
        {
            public float bank;
            public float regen;
        }
        public class Engine : ItemData
        {
            public float thrust;
            public float turn;
            public float vis;

        }
        public class Capacitor : ItemData
        {
            public float shieldBank;
            public float energyBank;
            public float vis;
        }
        public class ShieldCharger : ItemData
        {
            public float regen;
            public float elec;
        }
        public class Radar : ItemData
        {
            public double vision;
            public float detection;
            public float elec;
            public float vis;
        }
        public class Cloak : ItemData
        {
            public float elec;
            public float detectionCloaking;
            public float visibilityCloaking;
        }
        public class Overloader : ItemData
        {
            public float elec;
        }
        public class Augmenter : ItemData
        {

        }

        public class Expander : ItemData
        {
            public int hull;

        }

        public static List<Ship> ships = new() {

            new Ship() {
                name = "Crystalline Shard",
                tech = 23,
                hullSpace = 646,
                maxSpeed = 178,
                shipType = ShipType.LightFighter,
                augSlots = 4,
                multipliers = new() {
                    energy = 0.25f,
                    energyRegen = 0.35f,
                    damage = 0.2f,
                    firingCooldownDivider = 0.1f,
                    tracking = 0.2f,
                    critChance = 0.2f,
                }
            },

            new Ship() {
                name = "Cybernetic Zebucart",
                tech = 23,
                hullSpace = 699,
                maxSpeed = 236,
                shipType = ShipType.LightFighter,
                augSlots = 4,
                multipliers = new() {
                    shield = 0.44f,
                    damage = 0.3f,
                    firingCooldownDivider = 0.25f,
                    range = -0.3f,
                    thrust = 0.3f,
                    critDamage = 1f
                }
            },

            new Ship() {
                name = "Empyreal Aphelion",
                tech = 23,
                hullSpace = 584,
                maxSpeed = 173,
                shipType = ShipType.LightFighter,
                augSlots = 4,
                multipliers = new() {
                    shield = 0.3f,
                    energy = 0.35f,
                    energyUseMultiplier = 0.1f,
                    damage = 0.23f,
                    firingCooldownDivider = 0.4f,
                    tracking = -0.55f,
                }
            },

            new Ship() {
                name = "Empyreal Equinox",
                tech = 23,
                hullSpace = 674,
                maxSpeed = 190,
                shipType = ShipType.LightFighter,
                augSlots = 4,
                multipliers = new() {
                    shield = 0.3f,
                    energy = 0.35f,
                    energyUseMultiplier = 0.1f,
                    damage = 0.1f,
                    firingCooldownDivider = 0.35f,
                    tracking = -0.5f,
                }
            },

            new Ship() {
                name = "Empyreal Perihelion",
                tech = 23,
                hullSpace = 687,
                maxSpeed = 192,
                shipType = ShipType.LightFighter,
                augSlots = 4,
                multipliers = new() {
                    shield = 0.3f,
                    energy = 0.35f,
                    energyUseMultiplier = 0.1f,
                    damage = 0.1f,
                    firingCooldownDivider = 0.75f,
                    tracking = -0.55f,
                }
            },

            new Ship() {
                name = "Pax Pugio",
                tech = 23,
                hullSpace = 447,
                maxSpeed = 189,
                shipType = ShipType.LightFighter,
                augSlots = 4,
                multipliers = new() {
                    shieldRegen = 0.4f,
                    energy = 2.25f,
                    energyRegen = -0.2f,
                    energyUseMultiplier = 0.15f,
                    damage = 0.51f,
                    firingCooldownDivider = 0.86f,
                    thrust = 0.25f,
                    radar = 0.35f,
                    critChance = -0.2f,
                }
            },

            new Ship() {
                name = "Ruined Haraka",
                tech = 23,
                hullSpace = 711,
                maxSpeed = 174,
                shipType = ShipType.LightFighter,
                augSlots = 4,
                multipliers = new() {
                    shield = 0.33f,
                    damage = 0.05f,
                    range = 0.15f,
                    tracking = 0.35f,
                    radar = 0.5f,
                    critDamage = 0.82f,
                    projectileVelocity = 0.5f,
                }
            },

            

            new Ship() {
                name = "Bisarme",
                tech = 23,
                hullSpace = 1627,
                maxSpeed = 106,
                shipType = ShipType.HeavyFighter,
                augSlots = 3,
                multipliers = new() {
                    shield = 0.2f,
                    shieldRegen = 0.33f,
                    energy = 0.35f,
                    energyRegen = 0.15f,
                    damage = 0.05f,
                    tracking = 0.35f,
                    radar = 0.5f,
                    critResist = 0.22f,
                    critChance = 0.2f,
                    critDamage = 0.4f,
                }
            },

            new Ship() {
                name = "Cybernetic Nullifier Edge",
                tech = 23,
                hullSpace = 1459,
                maxSpeed = 123,
                shipType = ShipType.HeavyFighter,
                augSlots = 3,
                multipliers = new() {
                    shieldRegen = 0.66f,
                    energy = 0.5f,
                    energyRegen = 0.2f,
                    damage = 0.62f,
                    critResist = 0.22f,
                    critChance = 0.2f,
                }
            },

            new Ship() {
                name = "Empyreal Aelia",
                tech = 23,
                hullSpace = 1507,
                maxSpeed = 106,
                shipType = ShipType.HeavyFighter,
                augSlots = 3,
                multipliers = new() {
                    shield = 0.3f,
                    energy = 1.03f,
                    energyRegen = 0.2f,
                    energyUseMultiplier = 0.1f,
                    firingCooldownDivider = 0.35f,
                    tracking = -0.5f,
                    critResist = 0.22f,
                }
            },

            new Ship() {
                name = "Empyreal Estelle",
                tech = 23,
                hullSpace = 1867,
                maxSpeed = 111,
                shipType = ShipType.HeavyFighter,
                augSlots = 3,
                multipliers = new() {
                    shield = 0.3f,
                    energy = 0.35f,
                    energyUseMultiplier = 0.1f,
                    damage = 0.1f,
                    firingCooldownDivider = 0.35f,
                    tracking = -0.5f,
                    critResist = 0.22f,
                }
            },

            new Ship() {
                name = "Empyreal Saros",
                tech = 23,
                hullSpace = 1902,
                maxSpeed = 109,
                shipType = ShipType.HeavyFighter,
                augSlots = 3,
                multipliers = new() {
                    shield = 0.3f,
                    energy = 0.35f,
                    energyUseMultiplier = 0.1f,
                    damage = 0.1f,
                    firingCooldownDivider = 0.35f,
                    tracking = -0.5f,
                    critResist = 0.22f,
                    critChance = 0.2f,
                }
            },

            new Ship() {
                name = "Masala",
                tech = 23,
                hullSpace = 1884,
                maxSpeed = 98,
                shipType = ShipType.HeavyFighter,
                augSlots = 3,
                multipliers = new() {
                    shieldRegen = 0.25f,
                    energy = 0.4f,
                    damage = 0.3f,
                    firingCooldownDivider = 0.25f,
                    critResist = 0.22f,
                    critChance = 0.2f,
                }
            },

            new Ship() {
                name = "Pax Gladius",
                tech = 23,
                hullSpace = 1290,
                maxSpeed = 134,
                shipType = ShipType.HeavyFighter,
                augSlots = 3,
                multipliers = new() {
                    shield = 0.5f,
                    shieldRegen = 0.4f,
                    energy = 2.25f,
                    energyRegen = -0.2f,
                    energyUseMultiplier = 0.15f,
                    damage = 0.62f,
                    firingCooldownDivider = 0.32f,
                    tracking = 0.2f,
                    radar = 0.35f,
                    critResist = 0.22f,
                    critChance = -0.2f,
                }
            },

            new Ship() {
                name = "Redbeard's Rogue",
                tech = 23,
                hullSpace = 1343,
                maxSpeed = 122,
                shipType = ShipType.HeavyFighter,
                augSlots = 3,
                multipliers = new() {
                    shield = -0.1f,
                    energyUseMultiplier = -0.14f,
                    damage = 0.1f,
                    tracking = -0.1f,
                    critResist = 0.22f,
                    critChance = 0.05f,
                    critDamage = 0.3f,
                }
            },

            new Ship() {
                name = "Resplendent Nullifier Edge",
                tech = 23,
                hullSpace = 1931,
                maxSpeed = 116,
                shipType = ShipType.HeavyFighter,
                augSlots = 3,
                multipliers = new() {
                    shieldRegen = 0.66f,
                    energy = 0.5f,
                    energyRegen = 0.2f,
                    damage = 0.62f,
                    critResist = 0.22f,
                    critChance = 0.2f,
                }
            },

            

            new Ship() {
                name = "Cybernetic Nullifier Shell",
                tech = 23,
                hullSpace = 1961,
                maxSpeed = 91,
                shipType = ShipType.SupportFreighter,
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
                hullSpace = 2410,
                maxSpeed = 100,
                shipType = ShipType.SupportFreighter,
                augSlots = 3,
                multipliers = new() {
                    shield = 0.3f,
                    shieldRegen = 0.46f,
                    energy = 0.35f,
                    energyUseMultiplier = 0.1f,
                    firingCooldownDivider = 0.35f,
                    tracking = -0.5f,
                    critChance = 0.2f,
                    transferencePower = 0.15f,
                }
            },

            new Ship() {
                name = "Empyreal Ascension",
                tech = 23,
                hullSpace = 2956,
                maxSpeed = 95,
                shipType = ShipType.SupportFreighter,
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
                hullSpace = 2545,
                maxSpeed = 95,
                shipType = ShipType.SupportFreighter,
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
                hullSpace = 2462,
                maxSpeed = 99,
                shipType = ShipType.SupportFreighter,
                augSlots = 3,
                multipliers = new() {
                    shieldRegen = 1.1f,
                    energy = 2.25f,
                    energyRegen = -0.2f,
                    energyUseMultiplier = 0.15f,
                    damage = 0.35f,
                    firingCooldownDivider = 0.2f,
                    radar = 0.35f,
                    critChance = -0.2f,
                    transferencePower = 0.32f,
                    transferenceEfficiency = 0.1f,
                }
            },

            new Ship() {
                name = "Resplendent Nullifier Shell",
                tech = 23,
                hullSpace = 2596,
                maxSpeed = 86,
                shipType = ShipType.SupportFreighter,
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
                hullSpace = 2297,
                maxSpeed = 91,
                shipType = ShipType.SupportFreighter,
                augSlots = 3,
                multipliers = new() {
                    shieldRegen = 0.33f,
                    energy = 0.5f,
                    energyRegen = 0.2f,
                    range = 0.15f,
                    thrust = 1.0f,
                    critChance = 0.2f,
                    tractorPower = 0.25f,
                    projectileVelocity = 0.5f,
                }
            },

            

            new Ship() {
                name = "Dark Cyborg Freighter",
                tech = 22,
                hullSpace = 9859,
                maxSpeed = 76,
                shipType = ShipType.IndustrialFreighter,
                augSlots = 2,
                multipliers = new() {
                    thrust = 2.13f,
                }
            },

            new Ship() {
                name = "Divine Behemoth",
                tech = 22,
                hullSpace = 39447,
                maxSpeed = 79,
                shipType = ShipType.IndustrialFreighter,
                augSlots = 2,
                multipliers = new() {
                    thrust = 4.13f,
                }
            },

            new Ship() {
                name = "Merchant Navy Contriver",
                tech = 22,
                hullSpace = 2375228,
                maxSpeed = 45,
                shipType = ShipType.IndustrialFreighter,
                augSlots = 2,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Ship() {
                name = "Celestial Oracle",
                tech = 23,
                hullSpace = 13653,
                maxSpeed = 99,
                shipType = ShipType.IndustrialFreighter,
                augSlots = 2,
                multipliers = new() {
                    shield = 0.05f,
                    energy = 0.25f,
                    firingCooldownDivider = 0.35f,
                    thrust = 2.2f,
                }
            },

            new Ship() {
                name = "Honey Badger",
                tech = 23,
                hullSpace = 17690,
                maxSpeed = 111,
                shipType = ShipType.IndustrialFreighter,
                augSlots = 2,
                multipliers = new() {
                    thrust = 2.7f,
                    turning = 0.75f,
                    tractorPower = 0.05f,
                }
            },

            

            new Ship() {
                name = "Crystalline Chelonia",
                tech = 23,
                hullSpace = 2635,
                maxSpeed = 91,
                shipType = ShipType.CapitalShip,
                augSlots = 2,
                multipliers = new() {
                    shield = 3.69f,
                    shieldRegen = 0.21f,
                    energy = 3.5f,
                    energyRegen = 0.4f,
                    thrust = 0.5f,
                    critResist = 0.28f,
                }
            },

            new Ship() {
                name = "Empyreal Analemma",
                tech = 23,
                hullSpace = 2748,
                maxSpeed = 95,
                shipType = ShipType.CapitalShip,
                augSlots = 2,
                multipliers = new() {
                    shield = 3.6f,
                    energy = 3.65f,
                    energyUseMultiplier = 0.1f,
                    damage = 0.1f,
                    firingCooldownDivider = 0.35f,
                    tracking = -0.5f,
                    critResist = 0.28f,
                }
            },

            new Ship() {
                name = "Empyreal Eclipse",
                tech = 23,
                hullSpace = 2801,
                maxSpeed = 95,
                shipType = ShipType.CapitalShip,
                augSlots = 2,
                multipliers = new() {
                    shield = 3.6f,
                    energy = 3.65f,
                    energyUseMultiplier = 0.1f,
                    damage = 0.1f,
                    firingCooldownDivider = 0.69f,
                    tracking = -0.5f,
                    critResist = 0.28f,
                }
            },

            new Ship() {
                name = "Empyreal Grand Eclipse",
                tech = 23,
                hullSpace = 2397,
                maxSpeed = 101,
                shipType = ShipType.CapitalShip,
                augSlots = 2,
                multipliers = new() {
                    shield = 4.12f,
                    energy = 3.0f,
                    energyUseMultiplier = 0.2f,
                    damage = 0.1f,
                    firingCooldownDivider = 1.03f,
                    tracking = -0.5f,
                    critResist = 0.28f,
                    critChance = 0.07f,
                    critDamage = 0.45f,
                }
            },

            new Ship() {
                name = "Empyreal Noctis",
                tech = 23,
                hullSpace = 2689,
                maxSpeed = 91,
                shipType = ShipType.CapitalShip,
                augSlots = 2,
                multipliers = new() {
                    shield = 3.6f,
                    shieldRegen = 0.21f,
                    energy = 3.65f,
                    critResist = 0.28f,
                    transferencePower = 0.15f,
                }
            },

            new Ship() {
                name = "Empyreal Total Eclipse",
                tech = 23,
                hullSpace = 2852,
                maxSpeed = 91,
                shipType = ShipType.CapitalShip,
                augSlots = 2,
                multipliers = new() {
                    shield = 4.12f,
                    energy = 3.0f,
                    energyUseMultiplier = 0.2f,
                    damage = 0.1f,
                    firingCooldownDivider = 0.65f,
                    tracking = -0.25f,
                    critResist = 0.75f,
                    critChance = 0.07f,
                    critDamage = 0.45f,
                }
            },

            new Ship() {
                name = "Pax Spatha",
                tech = 23,
                hullSpace = 2543,
                maxSpeed = 68,
                shipType = ShipType.CapitalShip,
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
                    tracking = 0.25f,
                    radar = 0.35f,
                    critResist = 0.28f,
                    critChance = -0.2f,
                }
            },

            new Ship() {
                name = "Ruined Shujaa",
                tech = 23,
                hullSpace = 2416,
                maxSpeed = 74,
                shipType = ShipType.CapitalShip,
                augSlots = 2,
                multipliers = new() {
                    shield = 4.3f,
                    energy = 3.3f,
                    energyUseMultiplier = -0.1f,
                    firingCooldownDivider = 0.5f,
                    range = 0.15f,
                    critResist = 0.28f,
                    critChance = 0.2f,
                    critDamage = 0.95f,
                    projectileVelocity = 0.5f,
                }
            },





                    };
        public static List<Weapon> weapons = new() {
        // name, tech, size, damage, range, recoil, elec, dps, eps, dpe 
        new Weapon("Lion V1 Bomb", 20, 216, 2187, 190, 1.9f, 2102, 1151.05, 1106.31, 1.040),
        new Weapon("Lion V2 Rocket", 20, 199, 2795, 680, 3.6f, 5375, 776.38, 1493.05, 0.520),
        new Weapon("Lion V3 Rocket", 20, 251, 1762, 680, 3.6f, 5533, 489.44, 1536.94, 0.310),
        new Weapon("Mad Thorax", 20, 94, 1548, 450, 2.9f, 1190, 533.79, 410.34, 1.300),
        new Weapon("Mercurian Disentegrator", 20, 65, 1004, 60, 1.7f, 1140, 590.58, 670.58, 0.880),
        new Weapon("Mercurian Emission", 20, 109, 711, 350, 2.3f, 1077, 309.13, 468.26, 0.660),
        new Weapon("Mercurian MagCannon", 20, 186, 1172, 830, 2.9f, 2092, 404.13, 721.37, 0.560),
        new Weapon("Mercurian Pulse Gun", 20, 151, 1328, 330, 2.1f, 1844, 632.38, 878.09, 0.720),
        new Weapon("Midas Touch", 20, 78, 1859, 360, 2.6f, 1733, 715.00, 666.53, 1.070),
        new Weapon("Nemesis Heavy Pulse Cannon", 20, 437, 2811, 600, 3.2f, 5019, 878.43, 1568.43, 0.560),
        new Weapon("Nemesis Pulse Cannon", 20, 209, 1590, 500, 2.4f, 2484, 662.50, 1035.00, 0.640),
        new Weapon("Panther Paws", 20, 58, 698, 140, 1.6f, 793, 436.25, 495.62, 0.880),
        new Weapon("Primal Lion V2 Rocket", 20, 216, 2979, 680, 3.6f, 5728, 827.50, 1591.11, 0.520),
        new Weapon("Primal Panther Paws", 20, 63, 759, 140, 1.6f, 862, 474.37, 538.75, 0.880),
        new Weapon("Ruination Pulse Cannon", 20, 209, 1473, 380, 2.2f, 2301, 669.54, 1045.90, 0.640),
        new Weapon("Shorted Zeus Bolt", 20, 75, 702, 350, 2.7f, 780, 260.00, 288.88, 0.900),
        new Weapon("Smashing Tusks", 20, 84, 828, 80, 1.6f, 1035, 517.50, 646.87, 0.800),
        new Weapon("Solarblast Pulse Cannon", 20, 97, 984, 300, 1.8f, 1257, 546.66, 698.33, 0.780),
        new Weapon("Solarlance Pulse Cannon", 20, 469, 2424, 600, 2.9f, 4427, 835.86, 1526.55, 0.540),
        new Weapon("Stygian Fist", 20, 227, 4511, 830, 4.0f, 11566, 1127.75, 2891.50, 0.390),
        new Weapon("Titan Laser", 20, 73, 474, 350, 2.3f, 718, 206.08, 312.17, 0.660),
        new Weapon("Titan Laser+", 20, 65, 497, 367, 2.3f, 718, 216.08, 312.17, 0.690),
        new Weapon("Titan Laser+2", 20, 58, 521, 385, 2.3f, 718, 226.52, 312.17, 0.720),
        new Weapon("Titan MagCannon", 20, 124, 868, 630, 2.9f, 1550, 299.31, 534.48, 0.560),
        new Weapon("Titan MagCannon+", 20, 112, 911, 661, 2.9f, 1550, 314.13, 534.48, 0.580),
        new Weapon("Titan MagCannon+2", 20, 100, 954, 693, 2.9f, 1550, 328.96, 534.48, 0.610),
        new Weapon("Titan Pulse Gun", 20, 139, 1178, 380, 2.4f, 1840, 490.83, 766.66, 0.640),
        new Weapon("Titan Pulse Gun+", 20, 125, 1236, 399, 2.4f, 1840, 515.00, 766.66, 0.670),
        new Weapon("Titan Pulse Gun+2", 20, 113, 1295, 418, 2.4f, 1840, 539.58, 766.66, 0.700),
        new Weapon("Titan Torpedo", 20, 156, 2519, 750, 3.8f, 4844, 662.89, 1274.73, 0.520),
        new Weapon("Titan Torpedo+", 20, 140, 2644, 787, 3.8f, 4844, 695.78, 1274.73, 0.540),
        new Weapon("Unt Faranji Paragon", 20, 125, 852, 550, 2.4f, 1352, 355.00, 563.33, 0.630),
        new Weapon("Amped Chain Lightning", 21, 214, 1382, 440, 3.9f, 2860, 354.35, 733.33, 0.480),
        new Weapon("Amped Jupiter Bolt", 21, 214, 1438, 390, 3.3f, 1746, 435.75, 529.09, 0.820),
        new Weapon("Amped Zeus Bolt", 21, 155, 1339, 390, 3.3f, 1625, 405.75, 492.42, 0.820),
        new Weapon("Amplified Jupiter Arc Lightning", 21, 230, 1484, 440, 3.9f, 3071, 380.51, 787.43, 0.480),
        new Weapon("Ball Lightning", 21, 249, 571, 390, 2.3f, 1485, 248.26, 645.65, 0.380),
        new Weapon("Bule Outbreak", 21, 122, 1227, 300, 1.8f, 1514, 681.66, 841.11, 0.810),
        new Weapon("Captain Kidd Blaster", 21, 217, 1702, 500, 2.5f, 2626, 680.80, 1050.40, 0.640),
        new Weapon("Chain Lightning", 21, 223, 921, 440, 3.9f, 2859, 236.15, 733.07, 0.320),
        new Weapon("Dark Ion Laser", 21, 114, 759, 350, 2.4f, 1131, 316.25, 471.25, 0.670),
        new Weapon("Flaming SnowCannon", 21, 179, 1146, 830, 3.0f, 2025, 382.00, 675.00, 0.560),
        new Weapon("Hephaestus' Blazing Hammer", 21, 96, 966, 350, 2.8f, 1055, 345.00, 376.78, 0.910),
        new Weapon("Hephaestus' Blazing Maul", 21, 114, 531, 350, 2.4f, 1130, 221.25, 470.83, 0.460),
        new Weapon("Hephaestus' Blazing Striker", 21, 114, 569, 350, 2.4f, 1284, 237.08, 535.00, 0.440),
        new Weapon("Hephaestus' Flashing Hammer", 21, 96, 966, 350, 2.8f, 1055, 345.00, 376.78, 0.910),
        new Weapon("Hephaestus' Flashing Maul", 21, 114, 531, 350, 2.4f, 1130, 221.25, 470.83, 0.460),
        new Weapon("Hephaestus' Flashing Striker", 21, 114, 569, 350, 2.4f, 1284, 237.08, 535.00, 0.440),
        new Weapon("Jupiter Arc Lightning", 21, 239, 989, 440, 3.9f, 3070, 253.58, 787.17, 0.320),
        new Weapon("Jupiter Radial Lightning", 21, 348, 675, 390, 2.3f, 1756, 293.47, 763.47, 0.380),
        new Weapon("MagCannon IX", 21, 73, 612, 500, 2.2f, 861, 278.18, 391.36, 0.710),
        new Weapon("MagCannon IX+", 21, 66, 642, 525, 2.2f, 861, 291.81, 391.36, 0.740),
        new Weapon("Massif Torch", 21, 0, 20, 30, 0.1f, 60, 200.00, 600.00, 0.330),
        new Weapon("Nectar Torch", 21, 25, 20, 30, 0.1f, 60, 200.00, 600.00, 0.330),
        new Weapon("Prometheus' Death Trebuchet", 21, 78, 642, 500, 2.2f, 924, 291.81, 419.99, 0.690),
        new Weapon("Really Big Lightning Bolt", 21, 580, 321, 510, 1.9f, 1328, 168.94, 698.94, 0.240),
        new Weapon("Singular Jupiter Bolt", 21, 103, 433, 260, 1.8f, 516, 240.55, 286.66, 0.830),
        new Weapon("Singular Zeus Bolt", 21, 53, 403, 260, 1.8f, 480, 223.88, 266.66, 0.830),
        new Weapon("Smashing Cestus", 21, 94, 975, 80, 1.7f, 1203, 573.52, 707.64, 0.810),
        new Weapon("Solarian Beam", 21, 105, 703, 350, 2.4f, 1047, 292.91, 436.25, 0.670),
        new Weapon("Solarian MagCannon", 21, 179, 1151, 830, 3.0f, 2026, 383.66, 675.33, 0.560),
        new Weapon("Solarian Pulse Gun", 21, 201, 1751, 380, 2.5f, 2702, 700.40, 1080.80, 0.640),
        new Weapon("Solarian Pulverizer", 21, 62, 1012, 60, 1.8f, 1135, 562.22, 630.55, 0.890),
        new Weapon("Vervaardiger EM-X", 21, 102, 1422, 90, 1.4f, 1281, 1015.71, 915.00, 1.110),
        new Weapon("Vulcan's Blazing Impact", 21, 122, 571, 350, 2.4f, 1215, 237.91, 506.25, 0.460),
        new Weapon("Vulcan's Blazing Malleus", 21, 122, 815, 350, 2.4f, 1214, 339.58, 505.83, 0.670),
        new Weapon("Vulcan's Blazing Percussor", 21, 122, 611, 350, 2.4f, 1379, 254.58, 574.58, 0.440),
        new Weapon("Vulcan's Flashing Impact", 21, 122, 571, 350, 2.4f, 1215, 237.91, 506.25, 0.460),
        new Weapon("Zeus Bolt", 21, 89, 852, 350, 2.8f, 931, 304.28, 332.50, 0.910),
        new Weapon("Zeus Lightning Torpedo", 21, 259, 1914, 830, 4.0f, 7269, 478.50, 1817.25, 0.260),
        new Weapon("Antu Zakti", 22, 145, 1378, 400, 2.2f, 1718, 626.36, 780.90, 0.800),
        new Weapon("Antu Zaktisamvita", 22, 156, 1378, 400, 2.2f, 1718, 626.36, 780.90, 0.800),
        new Weapon("Cara Zuladur'ara", 22, 212, 1042, 730, 2.6f, 1608, 400.76, 618.46, 0.640),
        new Weapon("Cara Zuladura", 22, 186, 965, 730, 2.6f, 1489, 371.15, 572.69, 0.640),
        new Weapon("Corrupted Cyborg Emission", 22, 299, 1440, 260, 3.1f, 2903, 464.51, 936.45, 0.490),
        new Weapon("Corrupted Cyborg Thorax", 22, 110, 1812, 460, 3.0f, 1352, 604.00, 450.66, 1.340),
        new Weapon("Dark Wave", 22, 226, 1009, 380, 2.6f, 4101, 388.07, 1577.30, 0.240),
        new Weapon("Faded Omega Laser", 22, 248, 2178, 440, 4.0f, 2927, 544.50, 731.75, 0.740),
        new Weapon("Flicker Clench", 22, 79, 1883, 370, 2.7f, 1703, 697.40, 630.74, 1.100),
        new Weapon("Fractal Beam", 22, 93, 947, 350, 2.9f, 1018, 326.55, 351.03, 0.930),
        new Weapon("Gigantic Solarian MagCannon", 22, 419, 1564, 1000, 3.4f, 3103, 460.00, 912.64, 0.500),
        new Weapon("Gigantic Solarian Pulse Gun", 22, 472, 2583, 600, 3.1f, 4500, 833.22, 1451.61, 0.570),
        new Weapon("Gigantic Solarian Pulverizer", 22, 472, 3846, 270, 3.4f, 6700, 1131.17, 1970.58, 0.570),
        new Weapon("Hazardous Psycho Nuclear Burst", 22, 137, 1435, 300, 1.9f, 1750, 755.26, 921.05, 0.820),
        new Weapon("Hazardous Psycho Nuclear Burst+", 22, 123, 1505, 315, 1.9f, 1750, 792.10, 921.05, 0.860),
        new Weapon("Light of War", 22, 78, 513, 370, 2.2f, 683, 233.18, 310.45, 0.750),
        new Weapon("MagCannon X", 22, 74, 614, 500, 2.2f, 852, 279.09, 387.27, 0.720),
        new Weapon("Omega Laser", 22, 167, 1480, 390, 3.4f, 1768, 435.29, 520.00, 0.830),
        new Weapon("Paxian Purifier", 22, 186, 1104, 630, 2.8f, 1960, 394.28, 700.00, 0.560),
        new Weapon("Quantum Cannon", 22, 209, 1869, 380, 2.6f, 2849, 718.84, 1095.76, 0.650),
        new Weapon("Smashing Talon", 22, 105, 1072, 80, 1.7f, 1307, 630.58, 768.82, 0.820),
        new Weapon("Solarian Nova", 22, 255, 1300, 90, 2.6f, 5284, 500.00, 2032.30, 0.240),
        new Weapon("Spiral Surge", 22, 228, 695, 510, 2.3f, 1245, 302.17, 541.30, 0.550),
        new Weapon("Twisted Torch", 22, 25, 20, 30, 0.1f, 60, 200.00, 600.00, 0.330),
        new Weapon("Vigorous Clench", 22, 79, 1883, 370, 2.7f, 1703, 697.40, 630.74, 1.100),
        new Weapon("Vyakula Zakti", 22, 44, 153, 380, 1.8f, 170, 85.00, 94.44, 0.900),
        new Weapon("Zazatamzu Pajca", 22, 108, 824, 350, 2.9f, 1342, 284.13, 462.75, 0.610),
        new Weapon("Celestial Particle Cannon", 23, 234, 1464, 380, 2.9f, 7849, 504.82, 2706.55, 0.180),
        new Weapon("Celestial Wither", 23, 240, 2333, 260, 4.1f, 3085, 569.02, 752.43, 0.750),
        new Weapon("Empyreal Pulse Cannon", 23, 234, 2563, 380, 2.9f, 3859, 883.79, 1330.68, 0.660),
        new Weapon("Fallen Secondary Desolation Beam", 23, 551, 3660, 320, 5.0f, 5532, 732.00, 1106.40, 0.660),
        new Weapon("Fleeting Strikes", 23, 310, 1656, 110, 3.2f, 3285, 517.50, 1026.56, 0.500),
        new Weapon("Imperiled Fractal Beam", 23, 104, 1080, 350, 3.0f, 1142, 360.00, 380.66, 0.940),
        new Weapon("Imperiled Quantum Cannon", 23, 234, 2068, 380, 2.6f, 3114, 795.38, 1197.69, 0.660),
        new Weapon("Imperiled Spiral Surge", 23, 255, 800, 510, 2.4f, 1410, 333.33, 587.50, 0.560),
        new Weapon("Lustrous Focused Ordnance Assemblage", 23, 552, 3078, 600, 3.2f, 5297, 961.87, 1655.31, 0.580),
        new Weapon("Pretty Spray", 23, 64, 348, 530, 2.0f, 433, 174.00, 216.50, 0.800),
        new Weapon("Red Bullets Alpha", 23, 182, 669, 200, 2.1f, 3504, 318.57, 1668.57, 0.190),
        new Weapon("Super Molten Copper", 24, 163, 1339, 440, 2.3f, 1771, 582.17, 770.00, 0.750),
        new Weapon("Basic Welding Beam", 1, 4, 71, 90, 1.0f, 211, 71.00, 211.00, 0.330),
        new Weapon("Zobitan Beam", 2, 14, 88, 210, 1.0f, 238, 88.00, 238.00, 0.360),
        new Weapon("Urqa'Qii", 3, 22, 77, 500, 1.0f, 167, 77.00, 167.00, 0.460),
        new Weapon("Heat Pulse", 4, 26, 94, 300, 0.8f, 169, 117.50, 211.25, 0.550),
        new Weapon("Molten Splash", 4, 17, 83, 210, 1.2f, 306, 69.16, 255.00, 0.270),
        new Weapon("Orange Aurora Beam", 4, 17, 148, 210, 1.2f, 305, 123.33, 254.16, 0.480),
        new Weapon("Fire Cannon", 5, 30, 111, 500, 1.1f, 233, 100.90, 211.81, 0.470),
        new Weapon("Vulcanite Magma Pulse", 5, 29, 141, 300, 1.0f, 250, 141.00, 250.00, 0.560),
        new Weapon("Immolation", 6, 40, 234, 90, 0.8f, 304, 292.50, 380.00, 0.760),
        new Weapon("Incineration", 6, 43, 252, 90, 0.8f, 328, 315.00, 410.00, 0.760),
        new Weapon("Molten Chain", 6, 21, 112, 210, 1.3f, 419, 86.15, 322.30, 0.260),
        new Weapon("Vulcanite Bigger Magma Pulse", 7, 67, 279, 330, 1.2f, 534, 232.50, 445.00, 0.520),
        new Weapon("Vulcanite Fire Spray", 7, 38, 194, 300, 1.1f, 334, 176.36, 303.63, 0.580),
        new Weapon("Ray of Mythos", 8, 88, 347, 390, 2.0f, 618, 173.50, 309.00, 0.560),
        new Weapon("Urqa'ka", 9, 38, 171, 500, 1.4f, 334, 122.14, 238.57, 0.510),
        new Weapon("Condemned Immolation", 10, 62, 435, 90, 1.0f, 543, 435.00, 543.00, 0.800),
        new Weapon("Fire Beam", 10, 59, 277, 230, 1.7f, 769, 162.94, 452.35, 0.360),
        new Weapon("Fire Bolt", 10, 28, 181, 230, 0.9f, 238, 201.11, 264.44, 0.760),
        new Weapon("Searing Beam", 10, 35, 224, 210, 1.5f, 560, 149.33, 373.33, 0.400),
        new Weapon("Seer's Fire", 10, 21, 696, 100, 2.2f, 1031, 316.36, 468.63, 0.670),
        new Weapon("Jack 'o Lantern Thorax", 11, 60, 687, 420, 2.5f, 708, 274.80, 283.20, 0.970),
        new Weapon("Cremater", 12, 70, 486, 90, 1.0f, 595, 486.00, 595.00, 0.810),
        new Weapon("Tiger Breath", 12, 57, 393, 90, 1.0f, 481, 393.00, 481.00, 0.810),
        new Weapon("Burning Petals", 13, 82, 280, 550, 1.7f, 570, 164.70, 335.29, 0.490),
        new Weapon("Conflagrater", 14, 131, 855, 100, 1.3f, 1141, 657.69, 877.69, 0.740),
        new Weapon("Great Immolation", 14, 69, 507, 150, 1.1f, 562, 460.90, 510.90, 0.900),
        new Weapon("Hell Fire", 14, 60, 354, 300, 1.4f, 552, 252.85, 394.28, 0.640),
        new Weapon("Hell Raiser", 14, 67, 397, 300, 1.4f, 619, 283.57, 442.14, 0.640),
        new Weapon("Primal Tiger Breath", 14, 69, 516, 90, 1.1f, 620, 469.09, 563.63, 0.830),
        new Weapon("Calcinator", 16, 145, 999, 100, 1.4f, 1869, 713.57, 1335.00, 0.530),
        new Weapon("Death Heated Over", 16, 74, 488, 300, 1.6f, 943, 305.00, 589.37, 0.510),
        new Weapon("Death Warmed Over", 16, 65, 427, 300, 1.6f, 825, 266.87, 515.62, 0.510),
        new Weapon("Reach of Prometheus", 16, 93, 287, 470, 1.9f, 679, 151.05, 357.36, 0.420),
        new Weapon("Scorch's Immolation", 16, 145, 999, 100, 1.4f, 1869, 713.57, 1335.00, 0.530),
        new Weapon("Seer's Fiery Fire", 16, 137, 1008, 100, 2.8f, 1333, 360.00, 476.07, 0.750),
        new Weapon("Snipers Fire", 16, 73, 481, 300, 1.6f, 930, 300.62, 581.25, 0.510),
        new Weapon("Prometheus' Thorax", 17, 83, 956, 440, 2.8f, 1133, 341.42, 404.64, 0.840),
        new Weapon("Uu Quu", 17, 66, 288, 300, 1.7f, 767, 169.41, 451.17, 0.370),
        new Weapon("Doomed Great Immolation", 18, 110, 807, 90, 1.3f, 1334, 620.76, 1026.15, 0.600),
        new Weapon("Jelly Laser", 18, 149, 675, 350, 2.6f, 895, 259.61, 344.23, 0.750),
        new Weapon("Plasmite Laser", 18, 85, 388, 210, 2.2f, 1085, 176.36, 493.18, 0.350),
        new Weapon("Sivar's Broken Glare", 18, 73, 369, 350, 2.6f, 944, 141.92, 363.07, 0.390),
        new Weapon("Great Uu Quu", 19, 94, 783, 150, 1.3f, 1055, 602.30, 811.53, 0.740),
        new Weapon("Burning Bloom", 20, 125, 460, 730, 2.2f, 967, 209.09, 439.54, 0.470),
        new Weapon("Faulty Hermes Fire Starter", 20, 173, 626, 630, 2.6f, 1642, 240.76, 631.53, 0.380),
        new Weapon("Hephaestus' Burning Mallet", 20, 93, 419, 350, 2.3f, 932, 182.17, 405.21, 0.440),
        new Weapon("Jiji Quu", 20, 120, 409, 350, 2.1f, 1001, 194.76, 476.66, 0.400),
        new Weapon("Lion Breath", 20, 129, 784, 330, 2.1f, 1600, 373.33, 761.90, 0.490),
        new Weapon("Lion Incinerator", 20, 84, 753, 90, 1.4f, 1222, 537.85, 872.85, 0.610),
        new Weapon("Primal Lion Breath", 20, 140, 835, 330, 2.1f, 1704, 397.61, 811.42, 0.490),
        new Weapon("Primal Lion Incinerator", 20, 91, 819, 90, 1.4f, 1329, 585.00, 949.28, 0.610),
        new Weapon("Radish Torch", 20, 25, 20, 30, 0.1f, 60, 200.00, 600.00, 0.330),
        new Weapon("Seer's Searing Fire", 20, 163, 1280, 100, 3.2f, 1580, 400.00, 493.75, 0.810),
        new Weapon("Sivar's Glare", 20, 93, 473, 350, 2.7f, 1170, 175.18, 433.33, 0.400),
        new Weapon("Ukukuu Qu", 20, 91, 516, 300, 1.6f, 947, 322.50, 591.87, 0.540),
        new Weapon("Burning Flower", 21, 193, 726, 830, 2.7f, 1693, 268.88, 627.03, 0.420),
        new Weapon("Dark Immolation", 21, 171, 1284, 100, 1.6f, 2295, 802.50, 1434.37, 0.550),
        new Weapon("Dark Infernal Armament", 21, 53, 1534, 660, 3.6f, 2767, 426.11, 768.61, 0.550),
        new Weapon("Darkness Warmed Over", 21, 157, 945, 330, 2.1f, 1905, 450.00, 907.14, 0.490),
        new Weapon("De-Focused Plasma Particle Distributor", 21, 237, 1730, 330, 2.3f, 3487, 752.17, 1516.08, 0.490),
        new Weapon("Hephaestus' Burning Hammer", 21, 96, 669, 350, 2.8f, 1074, 238.92, 383.57, 0.620),
        new Weapon("Hephaestus' Burning Maul", 21, 114, 368, 350, 2.4f, 1151, 153.33, 479.58, 0.310),
        new Weapon("Hephaestus' Burning Striker", 21, 114, 394, 350, 2.4f, 1307, 164.16, 544.58, 0.300),
        new Weapon("Hermes Fire Maker", 21, 208, 782, 630, 2.7f, 2023, 289.62, 749.25, 0.380),
        new Weapon("Hermes Fire Starter", 21, 194, 725, 630, 2.7f, 1875, 268.51, 694.44, 0.380),
        new Weapon("Mercurius Comet Blazer", 21, 223, 840, 630, 2.7f, 2173, 311.11, 804.81, 0.380),
        new Weapon("Vulcan's Burning Impact", 21, 122, 395, 350, 2.4f, 1235, 164.58, 514.58, 0.310),
        new Weapon("Vulcan's Burning Malleus", 21, 122, 565, 350, 2.4f, 1237, 235.41, 515.41, 0.450),
        new Weapon("Vulcan's Burning Percussor", 21, 122, 423, 350, 2.4f, 1403, 176.25, 584.58, 0.300),
        new Weapon("Amzuadizagni'a", 22, 349, 594, 390, 2.0f, 1564, 297.00, 782.00, 0.370),
        new Weapon("Amzuagni", 22, 195, 483, 210, 1.7f, 779, 284.11, 458.23, 0.620),
        new Weapon("Antu Agniparvata", 22, 263, 309, 390, 2.3f, 1849, 134.34, 803.91, 0.160),
        new Weapon("Antu Agniparvatasamvita", 22, 300, 333, 390, 2.3f, 1993, 144.78, 866.52, 0.160),
        new Weapon("Burning Blossom", 22, 216, 824, 830, 2.8f, 1895, 294.28, 676.78, 0.430),
        new Weapon("Caracara Talons", 22, 186, 782, 380, 2.8f, 1697, 279.28, 606.07, 0.460),
        new Weapon("Cracked Kalthi Fist", 22, 122, 1881, 740, 3.9f, 6112, 482.30, 1567.17, 0.300),
        new Weapon("Divine Immolation", 22, 264, 984, 110, 1.9f, 5229, 517.89, 2752.10, 0.180),
        new Weapon("Faded Assault Cannon", 22, 97, 891, 500, 2.6f, 1237, 342.69, 475.76, 0.720),
        new Weapon("Faulty Kalthi Fiery Pulse", 22, 65, 441, 400, 1.9f, 712, 232.10, 374.73, 0.610),
        new Weapon("Faulty Kalthi Fire", 22, 67, 472, 350, 2.9f, 745, 162.75, 256.89, 0.630),
        new Weapon("Flaming Clench", 22, 79, 1305, 370, 2.7f, 1734, 483.33, 642.22, 0.750),
        new Weapon("Fractured Kalthi Maul", 22, 144, 277, 390, 2.6f, 1042, 106.53, 400.76, 0.260),
        new Weapon("Hazardous Ruthless Burst", 22, 137, 995, 300, 1.9f, 1783, 523.68, 938.42, 0.550),
        new Weapon("Hazardous Ruthless Burst+", 22, 123, 1040, 315, 1.9f, 1401, 547.36, 737.36, 0.740),
        new Weapon("Janayitrideva Zazatagni", 22, 102, 270, 370, 2.0f, 794, 135.00, 397.00, 0.340),
        new Weapon("Jiqaz'Uu qa", 22, 183, 2294, 670, 3.7f, 4392, 620.00, 1187.02, 0.520),
        new Weapon("Kalthi Fiery Pulse", 22, 98, 660, 400, 1.9f, 1066, 347.36, 561.05, 0.610),
        new Weapon("Kalthi Fire", 22, 100, 708, 350, 2.9f, 1118, 244.13, 385.51, 0.630),
        new Weapon("Kalthi Fist", 22, 183, 2821, 740, 3.9f, 9167, 723.33, 2350.51, 0.300),
        new Weapon("Kalthi Immolation", 22, 114, 1146, 90, 1.5f, 1827, 764.00, 1218.00, 0.620),
        new Weapon("Kalthi Maul", 22, 217, 435, 390, 2.6f, 1636, 167.30, 629.23, 0.260),
        new Weapon("Lunarian Pulse Gun", 22, 164, 946, 440, 2.2f, 1698, 430.00, 771.81, 0.550),
        new Weapon("Malfunctioning Kalthi Immolation", 22, 76, 760, 90, 1.5f, 1211, 506.66, 807.33, 0.620),
        new Weapon("Titan's Fire", 22, 201, 1011, 630, 3.1f, 2579, 326.12, 831.93, 0.390),
        new Weapon("Ukukuu Quu", 22, 226, 1173, 380, 2.4f, 2064, 488.75, 860.00, 0.560),
        new Weapon("Urqa Ukukuu Ki Qu", 22, 109, 642, 300, 1.7f, 904, 377.64, 531.76, 0.710),
        new Weapon("Cyborg Pulse Gun", 23, 170, 903, 330, 2.1f, 1776, 430.00, 845.71, 0.500),
        new Weapon("Empyreal Cascade", 23, 504, 1680, 230, 2.2f, 3929, 763.63, 1785.90, 0.420),
        new Weapon("Empyreal Flame Cannon", 23, 234, 1432, 380, 2.6f, 3169, 550.76, 1218.84, 0.450),
        new Weapon("Empyreal Incinerator", 23, 184, 1620, 100, 1.8f, 2844, 900.00, 1580.00, 0.560),
        new Weapon("Empyreal Wave Manipulator", 23, 826, 2313, 600, 3.9f, 6300, 593.07, 1615.38, 0.360),
        new Weapon("Fallen Firestarter", 23, 310, 956, 440, 3.2f, 2787, 298.75, 870.93, 0.340),
        new Weapon("Incineration Rocket", 23, 261, 2569, 690, 3.8f, 6940, 676.05, 1826.31, 0.370),
        new Weapon("Wildfire Bomb", 23, 545, 2419, 230, 2.2f, 3734, 1099.54, 1697.27, 0.640),
        new Weapon("Gigantic Mining Laser", 1, 12, 122, 112, 1.0f, 301, 122.00, 301.00, 0.400),
        new Weapon("Micro Mining Laser", 1, 2, 92, 81, 1.0f, 216, 92.00, 216.00, 0.420),
        new Weapon("Mining Laser", 1, 3, 98, 90, 1.0f, 241, 98.00, 241.00, 0.400),
        new Weapon("Mining Laser Deluxe", 1, 4, 87, 90, 0.9f, 235, 96.66, 261.11, 0.370),
        new Weapon("Mining Laser+", 1, 3, 102, 94, 1.0f, 241, 102.00, 241.00, 0.420),
        new Weapon("Nano Mining Laser", 1, 1, 90, 76, 1.0f, 204, 90.00, 204.00, 0.440),
        new Weapon("Oversized Mining Laser", 1, 6, 112, 103, 1.0f, 277, 112.00, 277.00, 0.400),
        new Weapon("Gigantic Mining Laser II", 4, 60, 188, 262, 1.2f, 432, 156.66, 360.00, 0.430),
        new Weapon("Green Aurora Beam", 4, 17, 165, 210, 1.2f, 378, 137.50, 315.00, 0.430),
        new Weapon("Micro Mining Laser II", 4, 8, 143, 189, 1.2f, 311, 119.16, 259.16, 0.450),
        new Weapon("Mining Laser II", 4, 15, 151, 210, 1.2f, 346, 125.83, 288.33, 0.430),
        new Weapon("Mining Laser II+", 4, 14, 158, 220, 1.2f, 346, 131.66, 288.33, 0.450),
        new Weapon("Mining Laser Supreme", 4, 49, 146, 230, 0.9f, 409, 162.22, 454.44, 0.350),
        new Weapon("Nano Mining Laser II", 4, 4, 139, 178, 1.2f, 294, 115.83, 245.00, 0.470),
        new Weapon("Oversized Mining Laser II", 4, 30, 173, 241, 1.2f, 397, 144.16, 330.83, 0.430),
        new Weapon("Mzungu Trading Defense", 5, 69, 127, 350, 0.9f, 313, 141.11, 347.77, 0.400),
        new Weapon("Gigantic Mining Laser III", 7, 180, 255, 437, 1.4f, 547, 182.14, 390.71, 0.460),
        new Weapon("Micro Mining Laser III", 7, 23, 193, 315, 1.4f, 394, 137.85, 281.42, 0.480),
        new Weapon("Mining Laser III", 7, 45, 204, 350, 1.4f, 438, 145.71, 312.85, 0.460),
        new Weapon("Mining Laser III+", 7, 41, 214, 367, 1.4f, 438, 152.85, 312.85, 0.480),
        new Weapon("Nano Mining Laser III", 7, 11, 188, 297, 1.4f, 372, 134.28, 265.71, 0.500),
        new Weapon("Oversized Mining Laser III", 7, 90, 234, 402, 1.4f, 503, 167.14, 359.28, 0.460),
        new Weapon("Abstructor", 9, 42, 200, 500, 1.3f, 376, 153.84, 289.23, 0.530),
        new Weapon("Mining Laser IV", 10, 60, 293, 350, 1.6f, 591, 183.12, 369.37, 0.490),
        new Weapon("Mzungu Trading Cover", 10, 104, 210, 350, 1.1f, 466, 190.90, 423.63, 0.450),
        new Weapon("Anti-Capital System Mk I", 12, 51, 276, 300, 1.4f, 494, 197.14, 352.85, 0.550),
        new Weapon("Bear Maul", 12, 183, 336, 390, 1.5f, 797, 224.00, 531.33, 0.420),
        new Weapon("Capital Armageddon Laser Core", 13, 184, 231, 470, 1.3f, 484, 177.69, 372.30, 0.470),
        new Weapon("Cardinal's Excommunicator", 13, 124, 535, 630, 2.0f, 1179, 267.50, 589.50, 0.450),
        new Weapon("Excommunicator", 13, 54, 280, 500, 1.5f, 493, 186.66, 328.66, 0.560),
        new Weapon("Primal Bear Fury", 14, 100, 246, 350, 1.6f, 766, 153.75, 478.75, 0.320),
        new Weapon("Primal Bear Maul", 14, 246, 293, 390, 1.5f, 1014, 195.33, 676.00, 0.280),
        new Weapon("Mining Laser V", 15, 74, 408, 350, 2.0f, 749, 204.00, 374.50, 0.540),
        new Weapon("Mzungu Trading Riposte", 15, 140, 325, 350, 1.4f, 656, 232.14, 468.57, 0.490),
        new Weapon("Seer's Underminer", 15, 130, 999, 100, 2.7f, 1494, 370.00, 553.33, 0.660),
        new Weapon("The Preacher", 15, 63, 335, 500, 1.6f, 585, 209.37, 365.62, 0.570),
        new Weapon("Anti-Capital System Mk II", 16, 63, 352, 500, 1.7f, 592, 207.05, 348.23, 0.590),
        new Weapon("Capital Armageddon Laser Prototype", 16, 145, 297, 470, 1.4f, 589, 212.14, 420.71, 0.500),
        new Weapon("Capital Laser Prototype", 16, 134, 275, 470, 1.4f, 545, 196.42, 389.28, 0.500),
        new Weapon("Demolishing Discharge", 17, 157, 1000, 500, 2.2f, 1803, 454.54, 819.54, 0.550),
        new Weapon("Capital Armageddon Laser", 18, 158, 337, 470, 1.5f, 645, 224.66, 430.00, 0.520),
        new Weapon("Capital Laser", 18, 147, 312, 470, 1.5f, 597, 208.00, 398.00, 0.520),
        new Weapon("Green Battle Laser", 18, 235, 312, 470, 1.5f, 597, 208.00, 398.00, 0.520),
        new Weapon("Anti-Capital System Mk III", 19, 72, 432, 500, 1.9f, 695, 227.36, 365.78, 0.620),
        new Weapon("Seer's Over-underminer", 19, 156, 1345, 100, 3.1f, 1876, 433.87, 605.16, 0.710),
        new Weapon("Vervaardiger 'Rock Crusher' MG-X", 19, 87, 930, 150, 1.3f, 948, 715.38, 729.23, 0.980),
        new Weapon("Advanced Capital Armageddon Laser", 20, 172, 378, 470, 1.6f, 700, 236.25, 437.50, 0.540),
        new Weapon("Advanced Capital Laser", 20, 159, 350, 470, 1.6f, 648, 218.75, 405.00, 0.540),
        new Weapon("Anti-Capital System Mk IV", 20, 75, 444, 500, 1.9f, 704, 233.68, 370.52, 0.630),
        new Weapon("Demolishing Pulse", 20, 194, 1296, 500, 2.4f, 2250, 540.00, 937.50, 0.570),
        new Weapon("Great Open Uu Quu Excommunicator", 20, 100, 724, 300, 1.6f, 1028, 452.50, 642.50, 0.700),
        new Weapon("Hephaestus' Forging Mallet", 20, 93, 592, 210, 2.3f, 996, 257.39, 433.04, 0.590),
        new Weapon("Kikale Mzungu Warfare", 20, 175, 425, 350, 1.6f, 787, 265.62, 491.87, 0.540),
        new Weapon("Mzungu Mkingaji", 20, 603, 878, 440, 2.2f, 2032, 399.09, 923.63, 0.430),
        new Weapon("Urquan Uppercut", 20, 151, 357, 350, 1.9f, 1001, 187.89, 526.84, 0.350),
        new Weapon("Zebra Spitter", 20, 76, 546, 500, 2.1f, 866, 260.00, 412.38, 0.630),
        new Weapon("Advanced Red Photon Asteroid Drill", 21, 249, 747, 390, 2.3f, 1511, 324.78, 656.95, 0.490),
        new Weapon("Anti-Capital System Mk V", 21, 78, 476, 500, 2.0f, 744, 238.00, 372.00, 0.630),
        new Weapon("Dark Diablo's Fork", 21, 209, 820, 390, 2.6f, 1659, 315.38, 638.07, 0.490),
        new Weapon("Dark Flaming Excommunicator", 21, 84, 515, 500, 2.0f, 824, 257.50, 412.00, 0.620),
        new Weapon("Dark Gyre Mining Laser", 21, 190, 1069, 230, 2.8f, 1966, 381.78, 702.14, 0.540),
        new Weapon("Demolishing Surge", 21, 217, 1498, 500, 2.5f, 2568, 599.20, 1027.20, 0.580),
        new Weapon("Hephaestus' Forging Hammer", 21, 96, 945, 210, 2.8f, 1147, 337.50, 409.64, 0.820),
        new Weapon("Hephaestus' Forging Maul", 21, 114, 519, 210, 2.4f, 1227, 216.25, 511.25, 0.420),
        new Weapon("Hephaestus' Forging Striker", 21, 114, 556, 210, 2.4f, 1394, 231.66, 580.83, 0.390),
        new Weapon("Red Photon Asteroid Drill", 21, 231, 692, 390, 2.3f, 1400, 300.86, 608.69, 0.490),
        new Weapon("Strontium Miner", 21, 121, 518, 350, 2.2f, 965, 235.45, 438.63, 0.530),
        new Weapon("Vulcan's Forging Impact", 21, 122, 558, 210, 2.4f, 1319, 232.50, 549.58, 0.420),
        new Weapon("Vulcan's Forging Malleus", 21, 122, 797, 210, 2.4f, 1319, 332.08, 549.58, 0.600),
        new Weapon("Vulcan's Forging Percussor", 21, 122, 598, 210, 2.4f, 1500, 249.16, 625.00, 0.390),
        new Weapon("Adamantiumized Titan Mining Laser", 22, 519, 2771, 530, 4.8f, 4729, 577.29, 985.20, 0.580),
        new Weapon("Akara Zuladura", 22, 160, 694, 730, 2.6f, 3305, 266.92, 1271.15, 0.200),
        new Weapon("Amzuzazat Rasas", 22, 180, 1413, 390, 3.4f, 1875, 415.58, 551.47, 0.750),
        new Weapon("Antu Pralinata", 22, 263, 595, 390, 2.3f, 1795, 258.69, 780.43, 0.330),
        new Weapon("Antu Pralinatasamvita", 22, 300, 642, 390, 2.3f, 1936, 279.13, 841.73, 0.330),
        new Weapon("Defective Kalthi Planetary Blaster", 22, 150, 657, 230, 2.6f, 2967, 252.69, 1141.15, 0.220),
        new Weapon("Defective Kalthi Planetary Demolisher", 22, 154, 1442, 110, 4.0f, 2153, 360.50, 538.25, 0.660),
        new Weapon("Demolishing Blast", 22, 243, 1717, 500, 2.6f, 2908, 660.38, 1118.46, 0.590),
        new Weapon("Dhatri Akramavar", 22, 210, 1352, 550, 2.6f, 2318, 520.00, 891.53, 0.580),
        new Weapon("Dhatri Devazaktirasa", 22, 222, 1025, 550, 2.6f, 1757, 394.23, 675.76, 0.580),
        new Weapon("Dhatri Zaktirasa", 22, 186, 950, 550, 2.6f, 1628, 365.38, 626.15, 0.580),
        new Weapon("Empyreal Comet Cracker", 22, 525, 2376, 1140, 4.8f, 11605, 495.00, 2417.70, 0.200),
        new Weapon("Gigantic Mining Rocket", 22, 376, 2075, 687, 3.3f, 3440, 628.78, 1042.42, 0.600),
        new Weapon("Kalthi Capital Planetary Demolisher", 22, 518, 2333, 320, 4.1f, 5429, 569.02, 1324.14, 0.420),
        new Weapon("Kalthi Planetary Blaster", 22, 226, 986, 230, 2.6f, 4453, 379.23, 1712.69, 0.220),
        new Weapon("Kalthi Planetary Demolisher", 22, 231, 2163, 110, 4.0f, 3230, 540.75, 807.50, 0.660),
        new Weapon("Lunarian Beam", 22, 228, 686, 390, 2.3f, 1365, 298.26, 593.47, 0.500),
        new Weapon("Lunarian Ray", 22, 246, 741, 390, 2.3f, 1475, 322.17, 641.30, 0.500),
        new Weapon("Micro Mining Rocket", 22, 47, 1574, 495, 3.3f, 2476, 476.96, 750.30, 0.630),
        new Weapon("Mining Rocket", 22, 94, 1660, 550, 3.3f, 2752, 503.03, 833.93, 0.600),
        new Weapon("Mining Rocket+", 22, 85, 1743, 577, 3.3f, 2752, 528.18, 833.93, 0.630),
        new Weapon("Mining Rocket+2", 22, 76, 1826, 605, 3.3f, 2752, 553.33, 833.93, 0.660),
        new Weapon("Nano Mining Rocket", 22, 24, 1530, 467, 3.3f, 2339, 463.63, 708.78, 0.650),
        new Weapon("Oversized Mining Rocket", 22, 188, 1908, 632, 3.3f, 3164, 578.18, 958.78, 0.600),
        new Weapon("Seer's Sideminer", 22, 176, 1579, 100, 3.4f, 2096, 464.41, 616.47, 0.750),
        new Weapon("Selenite Pulverizer", 22, 98, 1002, 180, 1.9f, 1357, 527.36, 714.21, 0.730),
        new Weapon("Titan Mining Laser", 22, 231, 1802, 440, 4.0f, 2691, 450.50, 672.75, 0.660),
        new Weapon("Empyreal Extracting Cannon", 23, 170, 910, 440, 2.5f, 4818, 364.00, 1927.20, 0.180),
        new Weapon("Kuhani Repeater", 23, 224, 1214, 630, 2.9f, 2309, 418.62, 796.20, 0.520),
        new Weapon("Luminous Focused Excavation Distributor", 23, 269, 2454, 190, 2.1f, 3016, 1168.57, 1436.19, 0.810),
        new Weapon("Lustrous Continuous Gyroscopic Borer", 23, 109, 1070, 440, 2.6f, 2358, 411.53, 906.92, 0.450),
        new Weapon("Operative's Crusher", 23, 353, 966, 580, 2.8f, 2129, 345.00, 760.35, 0.450),
        new Weapon("Wondrous Engrossed Boring Distributor", 23, 94, 954, 150, 1.5f, 938, 636.00, 625.33, 1.010),
        new Weapon("Fly Pellet", 0, 3, 27, 200, 0.5f, 21, 54.00, 42.00, 1.280),
        new Weapon("Harassment Pellets", 0, 10, 23, 320, 0.6f, 23, 38.33, 38.33, 1.000),
        new Weapon("Ogvassal Pellet Gun", 1, 18, 66, 300, 0.9f, 86, 73.33, 95.55, 0.760),
        new Weapon("Cadet Catapult", 2, 23, 104, 180, 0.8f, 111, 130.00, 138.75, 0.930),
        new Weapon("Gigantic Retreator", 3, 100, 113, 375, 0.9f, 120, 125.55, 133.33, 0.940),
        new Weapon("Oversized Retreator", 3, 50, 104, 345, 0.9f, 110, 115.55, 122.22, 0.940),
        new Weapon("Retreator", 3, 25, 91, 300, 0.9f, 96, 101.11, 106.66, 0.940),
        new Weapon("Retreator+", 3, 23, 95, 315, 0.9f, 96, 105.55, 106.66, 0.980),
        new Weapon("Vulcanite Shards", 3, 23, 111, 300, 0.9f, 117, 123.33, 130.00, 0.940),
        new Weapon("Paint Abuser", 4, 27, 124, 300, 0.9f, 129, 137.77, 143.33, 0.960),
        new Weapon("Paint Abuser+", 4, 24, 130, 315, 0.9f, 129, 144.44, 143.33, 1.000),
        new Weapon("Egg Shooter", 5, 33, 152, 400, 1.0f, 155, 152.00, 155.00, 0.980),
        new Weapon("Enforcer Catapult", 5, 33, 181, 180, 1.0f, 185, 181.00, 185.00, 0.970),
        new Weapon("Undead Dungspray", 5, 30, 124, 300, 1.1f, 150, 112.72, 136.36, 0.820),
        new Weapon("Gigantic Ploughboy", 6, 140, 258, 100, 1.0f, 261, 258.00, 261.00, 0.980),
        new Weapon("Mason Mini Mass D", 6, 20, 127, 230, 0.8f, 102, 158.75, 127.50, 1.240),
        new Weapon("Micro Ploughboy", 6, 18, 196, 72, 1.0f, 188, 196.00, 188.00, 1.040),
        new Weapon("Nano Ploughboy", 6, 9, 190, 68, 1.0f, 177, 190.00, 177.00, 1.070),
        new Weapon("Oversized Ploughboy", 6, 70, 238, 92, 1.0f, 240, 238.00, 240.00, 0.990),
        new Weapon("Ploughboy", 6, 35, 207, 80, 1.0f, 209, 207.00, 209.00, 0.990),
        new Weapon("Ploughboy+", 6, 32, 217, 84, 1.0f, 209, 217.00, 209.00, 1.030),
        new Weapon("Swabbies Musket", 6, 52, 291, 180, 1.2f, 293, 242.50, 244.16, 0.990),
        new Weapon("Big ol' Rifle", 8, 70, 431, 330, 1.5f, 469, 287.33, 312.66, 0.910),
        new Weapon("Buccaneer's Blunderbuss", 8, 68, 338, 300, 1.3f, 331, 260.00, 254.61, 1.020),
        new Weapon("Gigantic Mass Driver", 8, 164, 263, 375, 1.1f, 257, 239.09, 233.63, 1.020),
        new Weapon("Mass Driver", 8, 41, 211, 300, 1.1f, 206, 191.81, 187.27, 1.020),
        new Weapon("Mass Driver+", 8, 37, 221, 315, 1.1f, 206, 200.90, 187.27, 1.070),
        new Weapon("Micro Mass Driver", 8, 21, 200, 270, 1.1f, 185, 181.81, 168.18, 1.080),
        new Weapon("Nano Mass Driver", 8, 10, 194, 255, 1.1f, 175, 176.36, 159.09, 1.100),
        new Weapon("Oversized Mass Driver", 8, 82, 242, 345, 1.1f, 236, 220.00, 214.54, 1.020),
        new Weapon("Rinduan Missilecannon", 8, 34, 120, 500, 1.2f, 137, 100.00, 114.16, 0.870),
        new Weapon("Scratch Maker", 8, 38, 196, 300, 1.1f, 192, 178.18, 174.54, 1.020),
        new Weapon("Scratch Maker+", 8, 34, 205, 315, 1.1f, 192, 186.36, 174.54, 1.060),
        new Weapon("Sergeant's Catapult", 8, 43, 344, 180, 1.3f, 337, 264.61, 259.23, 1.020),
        new Weapon("Mzungu Pellet Stream", 9, 47, 260, 300, 1.2f, 251, 216.66, 209.16, 1.030),
        new Weapon("Astral Pellets", 10, 45, 198, 500, 1.4f, 220, 141.42, 157.14, 0.900),
        new Weapon("Barbe Rouge's Cannon", 10, 89, 448, 180, 1.4f, 426, 320.00, 304.28, 1.050),
        new Weapon("Constable Catapult", 10, 53, 436, 180, 1.4f, 415, 311.42, 296.42, 1.050),
        new Weapon("Dust Launcher", 10, 41, 184, 500, 1.4f, 204, 131.42, 145.71, 0.900),
        new Weapon("Mzungu Oversized Pellet Stream", 10, 50, 275, 300, 1.2f, 261, 229.16, 217.50, 1.050),
        new Weapon("Shaolin Kick Torpedo", 10, 57, 942, 550, 2.8f, 1141, 336.42, 407.50, 0.820),
        new Weapon("Shaolin Strike Torpedo", 10, 64, 1069, 550, 2.8f, 1295, 381.78, 462.50, 0.820),
        new Weapon("Earthshaking Driver", 11, 114, 740, 230, 1.9f, 868, 389.47, 456.84, 0.850),
        new Weapon("Mzungu Gigantic Pellet Stream", 11, 90, 447, 330, 1.5f, 466, 298.00, 310.66, 0.950),
        new Weapon("Hole Driller", 12, 41, 236, 300, 1.3f, 218, 181.53, 167.69, 1.080),
        new Weapon("Hole Driller+", 12, 37, 247, 315, 1.3f, 218, 190.00, 167.69, 1.130),
        new Weapon("Monkey Fling", 12, 87, 450, 330, 1.5f, 464, 300.00, 309.33, 0.960),
        new Weapon("Elmer's Rifle", 13, 101, 688, 440, 1.9f, 698, 362.10, 367.36, 0.980),
        new Weapon("Vazaha Twerp", 13, 60, 546, 180, 1.6f, 498, 341.25, 311.25, 1.090),
        new Weapon("Primal Monkey Fling", 14, 100, 509, 330, 1.7f, 799, 299.41, 470.00, 0.630),
        new Weapon("Vazaha Lout", 14, 64, 603, 180, 1.7f, 543, 354.70, 319.41, 1.110),
        new Weapon("Face Hugger Acid Spit", 15, 63, 634, 140, 1.5f, 512, 422.66, 341.33, 1.230),
        new Weapon("Vervaardiger 'Kamikaze' PS-Y", 15, 141, 1059, 100, 1.3f, 747, 814.61, 574.61, 1.410),
        new Weapon("Glue Gun", 16, 69, 478, 300, 1.6f, 428, 298.75, 267.50, 1.110),
        new Weapon("Metal Decapitator", 16, 51, 341, 300, 1.6f, 299, 213.12, 186.87, 1.140),
        new Weapon("Metal Decapitator+", 16, 46, 358, 315, 1.6f, 299, 223.75, 186.87, 1.190),
        new Weapon("Shard Grenade", 16, 141, 568, 330, 2.1f, 1476, 270.47, 702.85, 0.380),
        new Weapon("Catapult", 17, 113, 899, 330, 2.2f, 864, 408.63, 392.72, 1.040),
        new Weapon("Executionner Catapult", 17, 129, 1027, 330, 2.2f, 987, 466.81, 448.63, 1.040),
        new Weapon("Gigantic Catapult", 17, 452, 1123, 412, 2.2f, 1080, 510.45, 490.90, 1.030),
        new Weapon("Glue Sprayer", 17, 77, 525, 300, 1.6f, 464, 328.12, 290.00, 1.130),
        new Weapon("Oversized Catapult", 17, 226, 1033, 379, 2.2f, 993, 469.54, 451.36, 1.040),
        new Weapon("Repulsor", 17, 52, 426, 60, 1.4f, 335, 304.28, 239.28, 1.270),
        new Weapon("Vervaardiger 'Lance IV' PS-T", 17, 95, 810, 90, 2.5f, 631, 324.00, 252.40, 1.280),
        new Weapon("Egg Chain Gun", 18, 77, 726, 300, 1.9f, 620, 382.10, 326.31, 1.170),
        new Weapon("Rock Launcher", 18, 66, 500, 300, 2.2f, 490, 227.27, 222.72, 1.020),
        new Weapon("Hot Glue Gun", 19, 79, 558, 300, 1.7f, 481, 328.23, 282.94, 1.160),
        new Weapon("Siege Catapult", 19, 85, 804, 300, 2.0f, 678, 402.00, 339.00, 1.180),
        new Weapon("Vigilante Catapult", 19, 81, 765, 300, 2.0f, 645, 382.50, 322.50, 1.180),
        new Weapon("Warm Death Catapult", 19, 72, 508, 500, 2.2f, 501, 230.90, 227.72, 1.010),
        new Weapon("Antimatter Driver", 20, 88, 632, 300, 1.8f, 526, 351.11, 292.22, 1.200),
        new Weapon("Earthshaking Cannon", 20, 194, 1587, 230, 2.7f, 1653, 587.77, 612.22, 0.960),
        new Weapon("Faulty Hermes Caduceus", 20, 185, 741, 100, 2.7f, 831, 274.44, 307.77, 0.890),
        new Weapon("Flaming Swingarm Catapult", 20, 209, 1268, 230, 2.4f, 1501, 528.33, 625.41, 0.840),
        new Weapon("Hailstorm", 20, 72, 578, 240, 1.6f, 437, 361.25, 273.12, 1.320),
        new Weapon("Hot Glue Sprayer", 20, 83, 750, 300, 2.0f, 639, 375.00, 319.50, 1.170),
        new Weapon("Lion Quick Snap", 20, 144, 1886, 660, 3.5f, 2149, 538.85, 614.00, 0.870),
        new Weapon("Medium Powered Knocker", 20, 84, 532, 400, 1.8f, 443, 295.55, 246.11, 1.200),
        new Weapon("Primal Lion Quick Snap", 20, 94, 1899, 660, 3.5f, 2596, 542.57, 741.71, 0.730),
        new Weapon("Primal Rhino Cannon", 20, 181, 893, 630, 2.9f, 1063, 307.93, 366.55, 0.840),
        new Weapon("Primal Rhino Cannons", 20, 217, 1314, 630, 3.2f, 1564, 410.62, 488.75, 0.840),
        new Weapon("Primal Rhino Ray", 20, 117, 464, 90, 2.1f, 515, 220.95, 245.23, 0.900),
        new Weapon("Primal Rhino Rays", 20, 211, 486, 350, 2.1f, 540, 231.42, 257.14, 0.900),
        new Weapon("Primal Zebra Bite Lasergun", 20, 151, 1097, 100, 3.2f, 902, 342.81, 281.87, 1.210),
        new Weapon("Primal Zebra Hooves Torpedoe", 20, 99, 1412, 600, 3.4f, 1448, 415.29, 425.88, 0.970),
        new Weapon("Pulsius Sharpshooter", 20, 95, 546, 450, 1.8f, 455, 303.33, 252.77, 1.200),
        new Weapon("Pulsius Sharpshooter+", 20, 86, 573, 472, 1.8f, 455, 318.33, 252.77, 1.250),
        new Weapon("Rhino Cannon", 20, 166, 821, 630, 2.9f, 977, 283.10, 336.89, 0.840),
        new Weapon("Rhino Cannons", 20, 217, 1314, 630, 3.2f, 1564, 410.62, 488.75, 0.840),
        new Weapon("Rhino Ray", 20, 98, 565, 90, 2.3f, 570, 245.65, 247.82, 0.990),
        new Weapon("Rhino Rays", 20, 191, 585, 350, 2.3f, 590, 254.34, 256.52, 0.990),
        new Weapon("Titanium Shredder", 20, 60, 433, 300, 1.8f, 360, 240.55, 200.00, 1.200),
        new Weapon("Titanium Shredder+", 20, 54, 454, 315, 1.8f, 360, 252.22, 200.00, 1.260),
        new Weapon("Undead Rat Breath", 20, 72, 657, 240, 1.7f, 497, 386.47, 292.35, 1.320),
        new Weapon("Veneration Cylinder", 20, 147, 910, 330, 2.1f, 842, 433.33, 400.95, 1.080),
        new Weapon("Vervaardiger 'Lance V' PS-Y", 20, 108, 945, 90, 2.7f, 700, 350.00, 259.25, 1.350),
        new Weapon("Zebra Bite Lasergun", 20, 138, 1060, 100, 3.2f, 872, 331.25, 272.50, 1.210),
        new Weapon("Zebra Hooves Torpedoe", 20, 91, 1558, 600, 3.4f, 1597, 458.23, 469.70, 0.970),
        new Weapon("Blockade Runner", 21, 84, 528, 400, 1.8f, 434, 293.33, 241.11, 1.210),
        new Weapon("Captain Bling Mass Driver", 21, 242, 1334, 500, 2.5f, 1372, 533.60, 548.79, 0.970),
        new Weapon("Corrupted Pulse", 21, 201, 1538, 380, 2.8f, 1582, 549.28, 565.00, 0.970),
        new Weapon("Earthshaking Onslaught", 21, 217, 1824, 230, 2.8f, 1876, 651.42, 670.00, 0.970),
        new Weapon("Frag Grenade", 21, 242, 1062, 380, 2.9f, 2913, 366.20, 1004.48, 0.360),
        new Weapon("Giant High Powered Knockers", 21, 217, 1178, 500, 2.5f, 1211, 471.20, 484.40, 0.970),
        new Weapon("Hermes Caduceus", 21, 213, 900, 100, 2.8f, 993, 321.42, 354.64, 0.900),
        new Weapon("Hermes Stinging Caduceus", 21, 260, 1720, 110, 3.9f, 1566, 441.02, 401.53, 1.090),
        new Weapon("Hermes Triflic Caduceus", 21, 227, 972, 100, 2.8f, 1073, 347.14, 383.21, 0.900),
        new Weapon("High Powered Knocker", 21, 87, 546, 400, 1.8f, 449, 303.33, 249.44, 1.210),
        new Weapon("High Powered Knockers", 21, 94, 590, 400, 1.8f, 485, 327.77, 269.44, 1.210),
        new Weapon("Scythe's Edge", 21, 23, 428, 200, 1.3f, 257, 329.23, 197.69, 1.660),
        new Weapon("Trident Prongs", 21, 87, 591, 180, 1.8f, 486, 328.33, 270.00, 1.210),
        new Weapon("Undead Narwhal Horn", 21, 161, 1250, 100, 3.3f, 1011, 378.78, 306.36, 1.230),
        new Weapon("Ayudhin Dvezakti", 22, 137, 984, 300, 2.2f, 800, 447.27, 363.63, 1.230),
        new Weapon("Ayudhin Dvezaktikrura", 22, 175, 1064, 300, 2.2f, 865, 483.63, 393.18, 1.230),
        new Weapon("Dangerous Dung", 22, 272, 1507, 500, 2.6f, 1566, 579.61, 602.30, 0.960),
        new Weapon("Delquadrikamdon's Cannon", 22, 251, 1424, 500, 2.6f, 1447, 547.69, 556.53, 0.980),
        new Weapon("Earthshaking Barrage", 22, 243, 2010, 230, 2.8f, 2042, 717.85, 729.28, 0.980),
        new Weapon("Faded Torpedo", 22, 28, 1124, 410, 2.9f, 798, 387.58, 275.17, 1.400),
        new Weapon("Savika Azurasa", 22, 108, 716, 300, 1.9f, 582, 376.84, 306.31, 1.230),
        new Weapon("Bors Lance", 23, 489, 2621, 600, 3.7f, 3007, 708.37, 812.70, 0.870),
        new Weapon("Carcinizer Claw", 23, 234, 1574, 230, 2.6f, 1580, 605.38, 607.69, 0.990),
        new Weapon("Celestial Trebuchet", 23, 261, 3614, 960, 4.5f, 4921, 803.11, 1093.55, 0.730),
        new Weapon("Empyreal Breaker Cannon", 23, 234, 904, 380, 2.9f, 2420, 311.72, 834.48, 0.370),
        new Weapon("Empyreal Heavy Driver", 23, 234, 1879, 380, 2.9f, 1886, 647.93, 650.34, 0.990),
        new Weapon("Luminous Impeded Trifurcated Arsenal", 23, 251, 1230, 630, 3.0f, 1404, 410.00, 468.00, 0.870),
        new Weapon("Lustrous Tempered Bifurcated Arsenal", 23, 224, 1096, 630, 3.0f, 1251, 365.33, 417.00, 0.870),
        new Weapon("Molten Metal Sprayer", 23, 217, 1380, 380, 2.6f, 1417, 530.76, 545.00, 0.970),
        new Weapon("Outrider Light Torpedo", 23, 114, 2432, 680, 3.8f, 3179, 640.00, 836.57, 0.760),
        new Weapon("Ruined Forerunner Torpedo", 23, 122, 908, 370, 2.8f, 1453, 324.28, 518.92, 0.620),
        new Weapon("The Five Piece", 23, 234, 1805, 380, 2.9f, 1812, 622.41, 624.82, 0.990),
        new Weapon("Ethereal Prototype", 1, 11, 92, 210, 1.0f, 254, 92.00, 254.00, 0.360),
        new Weapon("Gigantic Neutron Laser", 1, 12, 108, 112, 1.0f, 301, 108.00, 301.00, 0.350),
        new Weapon("Micro Neutron Laser", 1, 2, 82, 81, 1.0f, 216, 82.00, 216.00, 0.370),
        new Weapon("Nano Neutron Laser", 1, 1, 80, 76, 1.0f, 204, 80.00, 204.00, 0.390),
        new Weapon("Neutron Laser", 1, 3, 87, 90, 1.0f, 241, 87.00, 241.00, 0.360),
        new Weapon("Neutron Laser+", 1, 3, 91, 94, 1.0f, 241, 91.00, 241.00, 0.370),
        new Weapon("Oversized Neutron Laser", 1, 6, 100, 103, 1.0f, 277, 100.00, 277.00, 0.360),
        new Weapon("Jelly's Laser Beam", 2, 10, 84, 210, 1.2f, 238, 70.00, 198.33, 0.350),
        new Weapon("Point Defense", 2, 18, 43, 210, 0.5f, 127, 86.00, 254.00, 0.330),
        new Weapon("Ethereal Laser", 3, 14, 121, 210, 1.1f, 319, 110.00, 290.00, 0.370),
        new Weapon("Ethereal Laser+", 3, 13, 127, 220, 1.1f, 319, 115.45, 290.00, 0.390),
        new Weapon("Gigantic Ethereal Laser", 3, 56, 151, 262, 1.1f, 398, 137.27, 361.81, 0.370),
        new Weapon("Micro Ethereal Laser", 3, 7, 114, 189, 1.1f, 287, 103.63, 260.90, 0.390),
        new Weapon("Nano Ethereal Laser", 3, 4, 111, 178, 1.1f, 271, 100.90, 246.36, 0.400),
        new Weapon("Oversized Ethereal Laser", 3, 28, 139, 241, 1.1f, 366, 126.36, 332.72, 0.370),
        new Weapon("Beta Gatling Laser", 4, 15, 75, 210, 0.5f, 142, 150.00, 284.00, 0.520),
        new Weapon("Gigantic Neutron Laser II", 4, 64, 181, 262, 1.2f, 467, 150.83, 389.16, 0.380),
        new Weapon("Micro Neutron Laser II", 4, 8, 137, 189, 1.2f, 336, 114.16, 280.00, 0.400),
        new Weapon("Nano Neutron Laser II", 4, 4, 133, 178, 1.2f, 317, 110.83, 264.16, 0.410),
        new Weapon("Neutron Laser II", 4, 16, 145, 210, 1.2f, 374, 120.83, 311.66, 0.380),
        new Weapon("Neutron Laser II+", 4, 14, 152, 220, 1.2f, 374, 126.66, 311.66, 0.400),
        new Weapon("Oversized Neutron Laser II", 4, 32, 166, 241, 1.2f, 430, 138.33, 358.33, 0.380),
        new Weapon("Point Defense Beta", 4, 23, 53, 210, 0.5f, 150, 106.00, 300.00, 0.350),
        new Weapon("White Aurora Beam", 4, 17, 154, 210, 1.2f, 397, 128.33, 330.83, 0.380),
        new Weapon("Radiation Blast", 5, 40, 302, 300, 1.1f, 580, 274.54, 527.27, 0.520),
        new Weapon("Radiation Gun", 5, 26, 143, 500, 1.2f, 325, 119.16, 270.83, 0.440),
        new Weapon("Voltage Laser", 5, 19, 128, 210, 1.1f, 355, 116.36, 322.72, 0.360),
        new Weapon("Bule Invader", 6, 33, 132, 500, 1.1f, 294, 119.99, 267.27, 0.440),
        new Weapon("Bule Trans-Dim Laser", 6, 51, 204, 350, 1.3f, 503, 156.92, 386.92, 0.400),
        new Weapon("Ethereal Laser II", 6, 21, 154, 210, 1.2f, 418, 128.33, 348.33, 0.360),
        new Weapon("Ethereal Laser II+", 6, 19, 161, 220, 1.2f, 418, 134.16, 348.33, 0.380),
        new Weapon("Gigantic Ethereal Laser II", 6, 84, 192, 262, 1.2f, 522, 160.00, 435.00, 0.360),
        new Weapon("Micro Ethereal Laser II", 6, 11, 146, 189, 1.2f, 376, 121.66, 313.33, 0.380),
        new Weapon("Nano Ethereal Laser II", 6, 5, 141, 178, 1.2f, 355, 117.50, 295.83, 0.390),
        new Weapon("Oversized Ethereal Laser II", 6, 42, 177, 241, 1.2f, 480, 147.50, 400.00, 0.360),
        new Weapon("Swabbies Dirk", 6, 28, 222, 210, 1.3f, 548, 170.76, 421.53, 0.400),
        new Weapon("Momma's Slicer", 7, 28, 160, 210, 1.1f, 425, 145.45, 386.36, 0.370),
        new Weapon("Buccaneer's Cutlass", 8, 38, 290, 210, 1.5f, 686, 193.33, 457.33, 0.420),
        new Weapon("Gamma Gatling Laser", 8, 22, 100, 210, 0.5f, 173, 200.00, 346.00, 0.570),
        new Weapon("Ghostly Beam", 8, 60, 192, 350, 1.3f, 500, 147.69, 384.61, 0.380),
        new Weapon("Jij'uku Qo", 8, 50, 386, 230, 1.7f, 1015, 227.05, 597.05, 0.380),
        new Weapon("Point Defense Gamma", 8, 34, 71, 210, 0.5f, 184, 142.00, 368.00, 0.380),
        new Weapon("Sangrenel Cannon", 8, 46, 426, 180, 1.3f, 783, 327.69, 602.30, 0.540),
        new Weapon("Soul Beam", 8, 57, 183, 350, 1.3f, 476, 140.76, 366.15, 0.380),
        new Weapon("Soul Beam Refraction", 8, 24, 120, 210, 1.5f, 405, 80.00, 270.00, 0.290),
        new Weapon("Capital Vortex Laser", 9, 129, 216, 390, 1.6f, 874, 135.00, 546.25, 0.240),
        new Weapon("Gigantic Neutron Laser III", 9, 36, 345, 112, 1.5f, 800, 230.00, 533.33, 0.430),
        new Weapon("Micro Neutron Laser III", 9, 5, 261, 81, 1.5f, 576, 174.00, 384.00, 0.450),
        new Weapon("Nano Neutron Laser III", 9, 2, 254, 76, 1.5f, 544, 169.33, 362.66, 0.460),
        new Weapon("Neutron Laser III", 9, 9, 276, 90, 1.5f, 640, 184.00, 426.66, 0.430),
        new Weapon("Neutron Laser III+", 9, 8, 289, 94, 1.5f, 640, 192.66, 426.66, 0.450),
        new Weapon("Oversized Neutron Laser III", 9, 18, 317, 103, 1.5f, 736, 211.33, 490.66, 0.430),
        new Weapon("Oversized Soul Beam", 9, 206, 406, 440, 1.9f, 1294, 213.68, 681.05, 0.310),
        new Weapon("Swirlation", 9, 11, 334, 90, 1.5f, 774, 222.66, 516.00, 0.430),
        new Weapon("Zig Zag and Swirl", 9, 10, 294, 90, 1.5f, 681, 196.00, 454.00, 0.430),
        new Weapon("Ethereal Laser III", 10, 61, 215, 350, 1.5f, 537, 143.33, 358.00, 0.400),
        new Weapon("Ethereal Laser III+", 10, 55, 225, 367, 1.5f, 537, 150.00, 358.00, 0.410),
        new Weapon("Gigantic Ethereal Laser III", 10, 244, 268, 437, 1.5f, 671, 178.66, 447.33, 0.390),
        new Weapon("Gigantic Soul Beam", 10, 279, 707, 320, 2.4f, 2525, 294.58, 1052.08, 0.280),
        new Weapon("Micro Ethereal Laser III", 10, 31, 203, 315, 1.5f, 483, 135.33, 322.00, 0.420),
        new Weapon("Nano Ethereal Laser III", 10, 15, 198, 297, 1.5f, 456, 132.00, 304.00, 0.430),
        new Weapon("Oversized Ethereal Laser III", 10, 122, 247, 402, 1.5f, 617, 164.66, 411.33, 0.400),
        new Weapon("Sniper's Spotty Beam", 10, 25, 84, 350, 1.2f, 100, 70.00, 83.33, 0.840),
        new Weapon("Bule Calumniator", 12, 65, 440, 300, 1.3f, 763, 338.46, 586.92, 0.570),
        new Weapon("Bule Inquisitor", 12, 57, 388, 300, 1.3f, 673, 298.46, 517.69, 0.570),
        new Weapon("Delta Gatling Laser", 12, 29, 121, 210, 0.5f, 193, 242.00, 386.00, 0.620),
        new Weapon("Ethereal Laser X", 12, 95, 667, 260, 2.4f, 1822, 277.91, 759.16, 0.360),
        new Weapon("Ethereal Laser X+", 12, 86, 700, 273, 2.4f, 1822, 291.66, 759.16, 0.380),
        new Weapon("Gigantic Ethereal Laser X", 12, 380, 833, 325, 2.4f, 2277, 347.08, 948.75, 0.360),
        new Weapon("Micro Ethereal Laser X", 12, 48, 632, 234, 2.4f, 1639, 263.33, 682.91, 0.380),
        new Weapon("Nano Ethereal Laser X", 12, 24, 614, 221, 2.4f, 1548, 255.83, 645.00, 0.390),
        new Weapon("Oversized Ethereal Laser X", 12, 190, 767, 299, 2.4f, 2095, 319.58, 872.91, 0.360),
        new Weapon("Point Defense Delta", 12, 45, 86, 210, 0.5f, 206, 172.00, 412.00, 0.410),
        new Weapon("Tiger Claw", 12, 86, 904, 260, 2.8f, 1810, 322.85, 646.42, 0.490),
        new Weapon("Green Point Defense", 13, 30, 90, 170, 0.5f, 192, 180.00, 384.00, 0.460),
        new Weapon("Green Radiation Blast", 13, 52, 389, 240, 1.2f, 605, 324.16, 504.16, 0.640),
        new Weapon("Alpha Beam", 14, 254, 753, 440, 2.6f, 1980, 289.61, 761.53, 0.380),
        new Weapon("Primal Tiger Claw", 14, 108, 1126, 260, 3.0f, 2172, 375.33, 724.00, 0.510),
        new Weapon("Basil Chill Ray", 15, 106, 272, 350, 1.8f, 618, 151.11, 343.33, 0.440),
        new Weapon("Ethereal Laser U", 15, 89, 375, 210, 1.8f, 852, 208.33, 473.33, 0.440),
        new Weapon("Gigantic Neutronia", 15, 240, 672, 287, 2.3f, 1543, 292.17, 670.86, 0.430),
        new Weapon("Mercedian Nano Reaver", 15, 127, 306, 210, 1.4f, 695, 218.57, 496.42, 0.440),
        new Weapon("Micro Neutronia", 15, 30, 510, 207, 2.3f, 1111, 221.73, 483.04, 0.450),
        new Weapon("Nano Neutronia", 15, 15, 496, 195, 2.3f, 1049, 215.65, 456.08, 0.470),
        new Weapon("Neutronia", 15, 112, 538, 230, 2.3f, 1235, 233.91, 536.95, 0.430),
        new Weapon("Neutronia+", 15, 54, 564, 241, 2.3f, 1235, 245.21, 536.95, 0.450),
        new Weapon("Oversized Neutronia", 15, 120, 618, 264, 2.3f, 1420, 268.69, 617.39, 0.430),
        new Weapon("Reaver's Convertor", 15, 32, 47, 230, 1.0f, 64, 47.00, 64.00, 0.730),
        new Weapon("Epsilon Gatling Laser", 16, 78, 139, 210, 0.5f, 206, 278.00, 412.00, 0.670),
        new Weapon("Point Defense Epsilon", 16, 117, 98, 210, 0.5f, 218, 196.00, 436.00, 0.440),
        new Weapon("Radiation Cone", 16, 76, 875, 180, 1.8f, 1439, 486.11, 799.44, 0.600),
        new Weapon("Gigantic Gigo Laser", 17, 729, 937, 530, 2.4f, 2935, 390.41, 1222.91, 0.310),
        new Weapon("Reaver's Breath", 17, 69, 486, 300, 1.9f, 906, 255.78, 476.84, 0.530),
        new Weapon("Bule Defiler", 18, 77, 634, 300, 1.7f, 1016, 372.94, 597.64, 0.620),
        new Weapon("Ethereal Laser S", 18, 102, 454, 210, 2.0f, 978, 227.00, 489.00, 0.460),
        new Weapon("Neutron Point Defense", 18, 126, 111, 350, 0.5f, 239, 222.00, 478.00, 0.460),
        new Weapon("Damaged Irradiating Pulse", 19, 81, 588, 300, 1.7f, 1453, 345.88, 854.70, 0.400),
        new Weapon("Doomsday Bomb", 19, 95, 2231, 650, 3.5f, 5809, 637.42, 1659.71, 0.380),
        new Weapon("MoveZigZagger", 19, 110, 668, 210, 2.3f, 1286, 290.43, 559.13, 0.510),
        new Weapon("Neutralizing Discharge", 19, 171, 1042, 500, 2.3f, 2060, 453.04, 895.65, 0.500),
        new Weapon("Neutron Bomb", 19, 90, 1718, 600, 3.3f, 3355, 520.60, 1016.66, 0.510),
        new Weapon("Neutronia Big MagCannon", 19, 178, 1122, 380, 2.8f, 2540, 400.71, 907.14, 0.440),
        new Weapon("ZigZagger", 19, 105, 694, 90, 2.3f, 1336, 301.73, 580.86, 0.510),
        new Weapon("Brackish Poseidon Current", 20, 97, 379, 350, 2.1f, 789, 180.47, 375.71, 0.480),
        new Weapon("Bule Abadi Befouler", 20, 88, 746, 300, 1.8f, 1165, 414.44, 647.22, 0.640),
        new Weapon("Dark Curse Gatling", 20, 175, 215, 230, 0.5f, 331, 430.00, 662.00, 0.640),
        new Weapon("Hephaestus' Glowing Mallet", 20, 93, 555, 210, 2.3f, 1051, 241.30, 456.95, 0.520),
        new Weapon("Irradiating Pulse", 20, 209, 1326, 380, 2.4f, 4046, 552.50, 1685.83, 0.320),
        new Weapon("Lion Scratch", 20, 102, 461, 210, 2.1f, 960, 219.52, 457.14, 0.480),
        new Weapon("Neutralizing Pulse", 20, 194, 1215, 500, 2.4f, 2373, 506.25, 988.75, 0.510),
        new Weapon("Point Defense Zeta", 20, 140, 109, 210, 0.5f, 227, 218.00, 454.00, 0.480),
        new Weapon("Primal Lion Scratch", 20, 111, 501, 210, 2.1f, 1043, 238.57, 496.66, 0.480),
        new Weapon("Sterile Cannon", 20, 172, 655, 940, 2.6f, 1462, 251.92, 562.30, 0.440),
        new Weapon("Sucky Ares Sapper", 20, 53, 370, 420, 2.4f, 467, 154.16, 194.58, 0.790),
        new Weapon("The Emperor's Drone Controller", 20, 137, 489, 210, 1.9f, 1018, 257.36, 535.78, 0.480),
        new Weapon("The Emperor's Ray", 20, 182, 859, 390, 2.7f, 1807, 318.14, 669.25, 0.470),
        new Weapon("The Emperors Ray", 20, 23, 232, 230, 1.5f, 313, 154.66, 208.66, 0.740),
        new Weapon("Unholy Laser", 20, 93, 835, 210, 2.7f, 1159, 309.25, 429.25, 0.720),
        new Weapon("Zeta Gatling Laser", 20, 93, 154, 210, 0.5f, 213, 308.00, 426.00, 0.720),
        new Weapon("Amplificative Oscillation Ion Emitter", 21, 224, 578, 390, 2.6f, 1880, 222.30, 723.07, 0.300),
        new Weapon("Ares Sapper", 21, 64, 452, 420, 2.5f, 561, 180.80, 224.40, 0.800),
        new Weapon("Bloodstained Ares Sapper", 21, 69, 538, 370, 2.5f, 668, 215.20, 267.20, 0.800),
        new Weapon("Bloodstained Mars Sapper", 21, 74, 578, 370, 2.5f, 717, 231.20, 286.80, 0.800),
        new Weapon("Dark Maelstrom's Rocket", 21, 114, 1860, 540, 3.2f, 3522, 581.25, 1100.62, 0.520),
        new Weapon("Dark Scorch's Hecatomb", 21, 72, 999, 70, 1.3f, 1022, 768.46, 786.15, 0.970),
        new Weapon("Distilled Neptune Current", 21, 96, 403, 280, 1.9f, 750, 212.10, 394.73, 0.530),
        new Weapon("Distilled Poseidon Current", 21, 89, 375, 280, 1.9f, 698, 197.36, 367.36, 0.530),
        new Weapon("Ethereal Laser Z", 21, 116, 537, 210, 2.2f, 1100, 244.09, 499.99, 0.480),
        new Weapon("Heavy Ares Sapper", 21, 96, 631, 530, 2.8f, 862, 225.35, 307.85, 0.730),
        new Weapon("Heavy Bloodstained Ares Sapper", 21, 96, 697, 470, 2.8f, 952, 248.92, 340.00, 0.730),
        new Weapon("Heavy Bloodstained Mars Sapper", 21, 104, 748, 470, 2.8f, 1021, 267.14, 364.64, 0.730),
        new Weapon("Heavy Mars Sapper", 21, 104, 678, 530, 2.8f, 926, 242.14, 330.71, 0.730),
        new Weapon("Hephaestus' Glowing Hammer", 21, 96, 886, 210, 2.8f, 1210, 316.42, 432.14, 0.730),
        new Weapon("Hephaestus' Glowing Maul", 21, 114, 487, 210, 2.4f, 1296, 202.91, 540.00, 0.370),
        new Weapon("Hephaestus' Glowing Striker", 21, 114, 522, 210, 2.4f, 1473, 217.50, 613.75, 0.350),
        new Weapon("Nanite Ares Sapper", 21, 45, 326, 390, 2.1f, 356, 155.23, 169.52, 0.910),
        new Weapon("Nanite Mars Sapper", 21, 48, 351, 390, 2.1f, 383, 167.14, 182.38, 0.910),
        new Weapon("Neptune Hippios Current", 21, 134, 472, 470, 2.2f, 967, 214.54, 439.54, 0.480),
        new Weapon("Neutralizing Surge", 21, 217, 1405, 500, 2.5f, 2710, 562.00, 1084.00, 0.510),
        new Weapon("Poseidon Current", 21, 116, 465, 350, 2.2f, 952, 211.36, 432.72, 0.480),
        new Weapon("Poseidon Hippios Current", 21, 125, 439, 470, 2.2f, 899, 199.54, 408.63, 0.480),
        new Weapon("Surging Neptune Current", 21, 224, 787, 390, 2.6f, 1791, 302.69, 688.84, 0.430),
        new Weapon("Surging Neptune Hippios Current", 21, 224, 688, 510, 2.6f, 1566, 264.61, 602.30, 0.430),
        new Weapon("Surging Poseidon Current", 21, 209, 732, 390, 2.6f, 1666, 281.53, 640.76, 0.430),
        new Weapon("Surging Poseidon Hippios Current", 21, 209, 641, 510, 2.6f, 1459, 246.53, 561.15, 0.430),
        new Weapon("Vulcan's Flashing Malleus", 21, 122, 679, 350, 2.4f, 1264, 282.91, 526.66, 0.530),
        new Weapon("Vulcan's Flashing Percussor", 21, 122, 509, 350, 2.4f, 1436, 212.08, 598.33, 0.350),
        new Weapon("Vulcan's Glowing Impact", 21, 122, 523, 210, 2.4f, 1391, 217.91, 579.58, 0.370),
        new Weapon("Vulcan's Glowing Malleus", 21, 122, 747, 210, 2.4f, 1391, 311.25, 579.58, 0.530),
        new Weapon("Vulcan's Glowing Percussor", 21, 122, 560, 210, 2.4f, 1580, 233.33, 658.33, 0.350),
        new Weapon("Ayudhin Akrama", 22, 120, 686, 350, 2.5f, 1257, 274.40, 502.80, 0.540),
        new Weapon("Ayudhin Akramakrura", 22, 149, 741, 350, 2.5f, 1358, 296.40, 543.20, 0.540),
        new Weapon("Bule Abadi Transgressor", 22, 91, 789, 300, 1.9f, 1202, 415.26, 632.63, 0.650),
        new Weapon("Cirdan's Proton Stream", 22, 172, 1283, 330, 2.2f, 2173, 583.18, 987.72, 0.590),
        new Weapon("Corrupted Conversion Ray", 22, 22, 21, 310, 1.6f, 28, 13.12, 17.50, 0.750),
        new Weapon("Corrupted Cyborg Neutronizer", 22, 231, 1859, 260, 4.0f, 3123, 464.75, 780.75, 0.590),
        new Weapon("Damaged Kalthi Scopic Blaster", 22, 134, 989, 630, 3.4f, 2146, 290.88, 631.17, 0.460),
        new Weapon("Damaged Kalthi Striker", 22, 98, 269, 210, 2.0f, 821, 134.50, 410.50, 0.320),
        new Weapon("Hazardous Oomping Burst", 22, 137, 1195, 300, 1.9f, 1821, 628.94, 958.42, 0.650),
        new Weapon("Hazardous Oomping Burst+", 22, 123, 1250, 315, 1.9f, 1821, 657.89, 958.42, 0.680),
        new Weapon("Kalthi Elucidator Beam", 22, 260, 1207, 260, 3.4f, 2765, 355.00, 813.23, 0.430),
        new Weapon("Kalthi Scopic Blaster", 22, 201, 1484, 630, 3.4f, 3220, 436.47, 947.05, 0.460),
        new Weapon("Kalthi Striker", 22, 148, 404, 210, 2.0f, 1234, 202.00, 617.00, 0.320),
        new Weapon("Lunarian Pulverizer", 22, 98, 1026, 80, 1.9f, 1564, 540.00, 823.15, 0.650),
        new Weapon("Neutralizing Blast", 22, 243, 1609, 500, 2.6f, 3065, 618.84, 1178.84, 0.520),
        new Weapon("Neutron Clench", 22, 79, 1569, 370, 2.7f, 1774, 581.11, 657.03, 0.880),
        new Weapon("Point Defense Xray", 22, 34, 55, 140, 0.5f, 120, 110.00, 240.00, 0.450),
        new Weapon("Polarized Catapult", 22, 209, 1542, 380, 2.6f, 2938, 593.07, 1130.00, 0.520),
        new Weapon("Rajanicaravizvadrz Matra", 22, 271, 589, 230, 2.3f, 1884, 256.08, 819.13, 0.310),
        new Weapon("Salvaged Kalthi Elucidator Beam", 22, 173, 804, 260, 3.4f, 1842, 236.47, 541.76, 0.430),
        new Weapon("Selenite Beam", 22, 277, 1111, 260, 3.1f, 2799, 358.38, 902.90, 0.390),
        new Weapon("Selenite Ray", 22, 299, 1200, 260, 3.1f, 3024, 387.09, 975.48, 0.390),
        new Weapon("Subjugator Laser", 22, 197, 203, 350, 1.7f, 759, 119.41, 446.47, 0.260),
        new Weapon("Vazi Pralinata", 22, 263, 371, 390, 2.3f, 1888, 161.30, 820.86, 0.190),
        new Weapon("Vazi Pralinatasamvita", 22, 300, 401, 390, 2.3f, 2041, 174.34, 887.39, 0.190),
        new Weapon("Withering Burst", 22, 102, 1957, 610, 3.5f, 3651, 559.14, 1043.14, 0.530),
        new Weapon("Celestial Defiler", 23, 114, 2736, 680, 3.8f, 6705, 720.00, 1764.47, 0.400),
        new Weapon("Empyreal Solar Pulse", 23, 234, 1281, 380, 2.9f, 8584, 441.72, 2960.00, 0.140),
        new Weapon("Imperiled Polarized Catapult", 23, 234, 1704, 380, 2.6f, 3207, 655.38, 1233.46, 0.530),
        new Weapon("Imperiled Withering Burst", 23, 114, 2222, 620, 3.6f, 4084, 617.22, 1134.44, 0.540),
        new Weapon("Luminous Accelerated Accretion Applicator", 23, 300, 4991, 850, 4.2f, 15291, 1188.33, 3640.71, 0.320),
        new Weapon("Luminous Distended Refractive Emission", 23, 356, 1747, 440, 3.5f, 3938, 499.14, 1125.14, 0.440),
        new Weapon("Operative's Blaster", 23, 234, 1302, 230, 2.5f, 6808, 520.80, 2723.20, 0.190),
        new Weapon("Out of Phase", 23, 435, 1564, 750, 3.6f, 3825, 434.44, 1062.50, 0.400),
        new Weapon("Point Defense Omega", 23, 261, 201, 260, 0.5f, 453, 402.00, 906.00, 0.440),
        new Weapon("Red Beam Alpha", 23, 186, 1375, 230, 3.5f, 2296, 392.85, 656.00, 0.590),
        new Weapon("Wondrous Swelled Refractive Emission", 23, 106, 687, 350, 3.0f, 1376, 229.00, 458.66, 0.490),
        new Weapon("Cadet Beam", 1, 7, 65, 250, 0.6f, 159, 108.33, 265.00, 0.400),
        new Weapon("Cadet's Beam", 1, 12, 95, 210, 0.9f, 331, 105.55, 367.77, 0.280),
        new Weapon("Gigantic Surgical Laser", 1, 28, 198, 125, 1.1f, 698, 180.00, 634.54, 0.280),
        new Weapon("Micro Surgical Laser", 1, 4, 150, 90, 1.1f, 503, 136.36, 457.27, 0.290),
        new Weapon("Nano Surgical Laser", 1, 2, 146, 85, 1.1f, 475, 132.72, 431.81, 0.300),
        new Weapon("Oversized Surgical Laser", 1, 14, 182, 114, 1.1f, 642, 165.45, 583.63, 0.280),
        new Weapon("Surgical Laser", 1, 7, 159, 100, 1.1f, 559, 144.54, 508.18, 0.280),
        new Weapon("Surgical Laser+", 1, 6, 166, 105, 1.1f, 559, 150.90, 508.18, 0.290),
        new Weapon("Volcom's Beam", 3, 30, 191, 350, 1.3f, 423, 146.92, 325.38, 0.450),
        new Weapon("Gigantic X-Surgical Laser", 4, 64, 471, 137, 1.6f, 1737, 294.37, 1085.62, 0.270),
        new Weapon("Micro X-Surgical Laser", 4, 8, 357, 99, 1.6f, 1251, 223.12, 781.87, 0.280),
        new Weapon("Nano X-Surgical Laser", 4, 4, 347, 93, 1.6f, 1181, 216.87, 738.12, 0.290),
        new Weapon("Oversized X-Surgical Laser", 4, 32, 433, 126, 1.6f, 1598, 270.62, 998.75, 0.270),
        new Weapon("X-Surgical Laser", 4, 16, 377, 110, 1.6f, 1390, 235.62, 868.75, 0.270),
        new Weapon("X-Surgical Laser+", 4, 14, 395, 115, 1.6f, 1390, 246.87, 868.75, 0.280),
        new Weapon("Precision X-Surgical Laser", 5, 11, 466, 100, 1.7f, 1095, 274.11, 644.11, 0.420),
        new Weapon("Psionic Wave Amplifier Alpha", 7, 23, 657, 110, 2.2f, 1664, 298.63, 756.36, 0.390),
        new Weapon("Stock Cutting Beam", 7, 23, 286, 210, 1.4f, 790, 204.28, 564.28, 0.360),
        new Weapon("Corticotomy Laser", 8, 22, 422, 210, 1.7f, 837, 248.23, 492.35, 0.500),
        new Weapon("Plunder Beam", 8, 26, 341, 210, 1.5f, 922, 227.33, 614.66, 0.360),
        new Weapon("Lancing Shiv", 9, 43, 360, 80, 1.1f, 745, 327.27, 677.27, 0.480),
        new Weapon("Lobectomy Laser", 11, 34, 484, 210, 1.7f, 1232, 284.70, 724.70, 0.390),
        new Weapon("Vazaha Kiss", 11, 79, 2141, 130, 3.2f, 5711, 669.06, 1784.68, 0.370),
        new Weapon("Leopard Scratch", 12, 32, 470, 210, 1.8f, 1173, 261.11, 651.66, 0.400),
        new Weapon("Psionic Wave Amplifier Beta", 12, 36, 1250, 110, 2.8f, 2861, 446.42, 1021.78, 0.430),
        new Weapon("Slate Thorax", 12, 64, 1095, 420, 2.5f, 1372, 438.00, 548.79, 0.790),
        new Weapon("Thyme Cannon", 12, 85, 520, 550, 1.8f, 1336, 288.88, 742.22, 0.380),
        new Weapon("Vervaardiger 'Lancetor' SG-U", 12, 62, 708, 90, 1.0f, 991, 708.00, 991.00, 0.710),
        new Weapon("Liposuction", 13, 55, 510, 300, 1.4f, 998, 364.28, 712.85, 0.510),
        new Weapon("The Swan Maker", 13, 63, 582, 300, 1.4f, 1138, 415.71, 812.85, 0.510),
        new Weapon("Mass Lipo Driver", 14, 64, 571, 300, 1.4f, 1102, 407.85, 787.14, 0.510),
        new Weapon("Open Heart Laser", 14, 76, 486, 350, 1.9f, 1168, 255.78, 614.73, 0.410),
        new Weapon("Primal Leopard Scratch", 14, 54, 577, 210, 1.9f, 1387, 303.68, 730.00, 0.410),
        new Weapon("Transmyocardial Revascularization Laser", 14, 74, 696, 350, 2.2f, 1227, 316.36, 557.72, 0.560),
        new Weapon("Vazaha Embrace", 14, 94, 2777, 130, 3.7f, 6996, 750.54, 1890.81, 0.390),
        new Weapon("Cutpurse Laser", 15, 235, 1552, 110, 2.7f, 4580, 574.81, 1696.29, 0.330),
        new Weapon("Horoscopist Thorax", 15, 79, 1337, 430, 2.6f, 1591, 514.23, 611.92, 0.840),
        new Weapon("Lacerating Petals", 15, 92, 514, 550, 1.9f, 1283, 270.52, 675.26, 0.400),
        new Weapon("Open Heart Lantern", 15, 142, 536, 390, 2.3f, 2130, 233.04, 926.08, 0.250),
        new Weapon("Open Heart Excommunication", 16, 63, 420, 500, 1.7f, 909, 247.05, 534.70, 0.460),
        new Weapon("Overdone Liposuction", 16, 65, 653, 300, 1.6f, 1227, 408.12, 766.87, 0.530),
        new Weapon("Psionic Wave Amplifier Gamma", 16, 189, 1477, 110, 3.3f, 3139, 447.57, 951.21, 0.470),
        new Weapon("Anterolateral Thoracotomy Laser", 17, 86, 868, 350, 2.5f, 1450, 347.20, 580.00, 0.590),
        new Weapon("Improved Massive Offensive Tracking Laser", 17, 518, 1183, 530, 2.8f, 4235, 422.50, 1512.50, 0.270),
        new Weapon("Nyunachid Amzu", 17, 159, 500, 210, 1.5f, 1253, 333.33, 835.33, 0.390),
        new Weapon("Vazaha Caress", 17, 419, 3127, 130, 4.1f, 7463, 762.68, 1820.24, 0.410),
        new Weapon("Vervaardiger 'Luxator' SG-T", 17, 80, 1050, 90, 1.2f, 1401, 875.00, 1167.50, 0.740),
        new Weapon("Bule Stethl", 18, 438, 3201, 130, 4.3f, 7508, 744.41, 1746.04, 0.420),
        new Weapon("Larceny Laser", 18, 270, 1881, 110, 3.0f, 5264, 627.00, 1754.66, 0.350),
        new Weapon("Love Cylinder", 18, 63, 532, 500, 2.0f, 1117, 266.00, 558.50, 0.470),
        new Weapon("Morgan's Liposuction", 18, 55, 802, 140, 1.6f, 1335, 501.25, 834.37, 0.600),
        new Weapon("Prognosticator Cylinder", 18, 72, 592, 500, 2.0f, 1243, 296.00, 621.50, 0.470),
        new Weapon("Vampyre Fang", 18, 140, 432, 210, 1.5f, 1064, 288.00, 709.33, 0.400),
        new Weapon("Damaged Excise Pulse Cannon", 19, 186, 1452, 500, 2.3f, 3282, 631.30, 1426.95, 0.440),
        new Weapon("Toomuch Liposuction", 19, 74, 763, 300, 1.7f, 1379, 448.82, 811.17, 0.550),
        new Weapon("Excise Pulse Cannon", 20, 209, 1684, 500, 2.4f, 3758, 701.66, 1565.83, 0.440),
        new Weapon("Hephaestus' Paring Mallet", 20, 93, 641, 350, 2.3f, 1387, 278.69, 603.04, 0.460),
        new Weapon("Lacerating Bloom", 20, 125, 676, 730, 2.2f, 1567, 307.27, 712.27, 0.430),
        new Weapon("Lancing Tusks", 20, 84, 876, 80, 1.6f, 1564, 547.50, 977.50, 0.560),
        new Weapon("Panther Fang", 20, 138, 1514, 100, 3.2f, 2670, 473.12, 834.37, 0.560),
        new Weapon("Panther Fangs", 20, 271, 1881, 100, 3.2f, 3317, 587.81, 1036.56, 0.560),
        new Weapon("Primal Panther Fangs", 20, 151, 1567, 100, 3.2f, 2763, 489.68, 863.43, 0.560),
        new Weapon("Psionic Wave Amplifier Delta", 20, 225, 1890, 110, 3.8f, 3750, 497.36, 986.84, 0.500),
        new Weapon("Sweeney T's Razor", 20, 120, 625, 350, 2.1f, 1488, 297.61, 708.57, 0.420),
        new Weapon("Dark Diablo's Trident", 21, 209, 977, 390, 2.6f, 2542, 375.76, 977.69, 0.380),
        new Weapon("Hephaestus' Paring Hammer", 21, 96, 1022, 350, 2.8f, 1595, 365.00, 569.64, 0.640),
        new Weapon("Hephaestus' Paring Maul", 21, 114, 562, 350, 2.4f, 1709, 234.16, 712.08, 0.320),
        new Weapon("Hephaestus' Paring Striker", 21, 114, 602, 350, 2.4f, 1941, 250.83, 808.75, 0.310),
        new Weapon("Kleptomaniac Laser", 21, 306, 2224, 110, 3.3f, 5918, 673.93, 1793.33, 0.370),
        new Weapon("Lacerating Flower", 21, 193, 1068, 830, 2.7f, 2747, 395.55, 1017.40, 0.380),
        new Weapon("Lancing Cestus", 21, 94, 1032, 80, 1.7f, 1820, 607.05, 1070.58, 0.560),
        new Weapon("Strontium Cannon", 21, 188, 1412, 630, 3.0f, 3632, 470.66, 1210.66, 0.380),
        new Weapon("Vervaardiger 'Lacerator' SG-X", 21, 102, 1506, 90, 1.4f, 1938, 1075.71, 1384.28, 0.770),
        new Weapon("Vulcan's Paring Impact", 21, 122, 604, 350, 2.4f, 1837, 251.66, 765.41, 0.320),
        new Weapon("Vulcan's Paring Malleus", 21, 122, 863, 350, 2.4f, 1837, 359.58, 765.41, 0.460),
        new Weapon("Vulcan's Paring Percussor", 21, 122, 647, 350, 2.4f, 2087, 269.58, 869.58, 0.310),
        new Weapon("Capital Death Trebuchet Driver", 22, 496, 3144, 450, 3.1f, 8002, 1014.19, 2581.29, 0.390),
        new Weapon("Capital Lipo Driver", 22, 159, 1811, 330, 2.4f, 3505, 754.58, 1460.41, 0.510),
        new Weapon("Cara Amzuchid", 22, 73, 905, 170, 2.5f, 1263, 362.00, 505.20, 0.710),
        new Weapon("Cara Amzuchidara", 22, 99, 977, 170, 2.5f, 1364, 390.80, 545.60, 0.710),
        new Weapon("Chid Adiz Mardana", 22, 84, 1191, 240, 1.8f, 1886, 661.66, 1047.77, 0.630),
        new Weapon("Corrupted Cyborg Incision", 22, 299, 1524, 260, 3.1f, 4389, 491.61, 1415.80, 0.340),
        new Weapon("Corrupted Cyborg Reach", 22, 46, 457, 390, 2.1f, 561, 217.61, 267.14, 0.810),
        new Weapon("Harrier Talons", 22, 186, 1176, 630, 2.8f, 2916, 420.00, 1041.42, 0.400),
        new Weapon("Hazardous PUT-TY Burst", 22, 137, 1520, 300, 1.9f, 2648, 800.00, 1393.68, 0.570),
        new Weapon("Hazardous PUT-TY Burst+", 22, 123, 1595, 315, 1.9f, 2648, 839.47, 1393.68, 0.600),
        new Weapon("Lacerating Blossom", 22, 216, 1216, 830, 2.8f, 3084, 434.28, 1101.42, 0.390),
        new Weapon("Lancing Talon", 22, 105, 1136, 80, 1.7f, 1979, 668.23, 1164.11, 0.570),
        new Weapon("Phased Cannon", 22, 151, 1306, 200, 2.0f, 2528, 653.00, 1264.00, 0.510),
        new Weapon("Rajanicaragupta Amzuchid", 22, 110, 1134, 350, 2.9f, 1741, 391.03, 600.34, 0.650),
        new Weapon("Resection Clench", 22, 79, 1992, 370, 2.7f, 2574, 737.77, 953.33, 0.770),
        new Weapon("Selenite Pulse Gun", 22, 226, 2136, 380, 2.6f, 4651, 821.53, 1788.84, 0.450),
        new Weapon("Single Lacerating Blossom", 22, 216, 1222, 830, 2.8f, 3099, 436.42, 1106.78, 0.390),
        new Weapon("Vampyre Large Fang", 22, 274, 782, 230, 2.0f, 2002, 391.00, 1001.00, 0.390),
        new Weapon("Crystalline Cannon", 23, 193, 1803, 380, 3.3f, 4410, 546.36, 1336.36, 0.400),
        new Weapon("Empyreal Divide", 23, 464, 2494, 320, 5.0f, 8160, 498.80, 1632.00, 0.300),
        new Weapon("Imperiled Phased Cannon", 23, 170, 1518, 200, 2.1f, 2903, 722.85, 1382.38, 0.520),
        new Weapon("Luminous Destabilizing Implosion Rigidifier", 23, 618, 2450, 600, 3.4f, 21445, 720.58, 6307.35, 0.110),
        new Weapon("Luminous Discrete Oscillator Cluster", 23, 575, 4089, 130, 5.0f, 8830, 817.80, 1766.00, 0.460),
        new Weapon("Luminous Iterative Focusing Emitter", 23, 131, 3099, 460, 3.1f, 4340, 999.67, 1400.00, 0.710),
        new Weapon("Operative's Barrage", 23, 435, 2562, 750, 4.0f, 7162, 640.50, 1790.50, 0.350),
        new Weapon("Slice and Dice", 23, 170, 1590, 330, 2.2f, 3040, 722.72, 1381.81, 0.520),
        new Weapon("Wondrous Weakened Ruptured Rigidifier", 23, 74, 877, 240, 1.7f, 1372, 515.88, 807.05, 0.630),
        new Weapon("Gigantic Shield Transference", 1, 24, 47, 237, 0.5f, 40, 94.00, 80.00, 1.170),
        new Weapon("Micro Shield Transference", 1, 3, 36, 171, 0.5f, 28, 72.00, 56.00, 1.280),
        new Weapon("Monkey Shield Transference", 1, 12, 38, 240, 0.5f, 35, 76.00, 70.00, 1.080),
        new Weapon("Nano Shield Transference", 1, 2, 35, 161, 0.5f, 27, 70.00, 54.00, 1.290),
        new Weapon("Oversized Shield Transference", 1, 12, 43, 218, 0.5f, 36, 86.00, 72.00, 1.190),
        new Weapon("Shield Transference", 1, 6, 38, 190, 0.5f, 32, 76.00, 64.00, 1.180),
        new Weapon("Shield Transference+", 1, 5, 39, 199, 0.5f, 32, 78.00, 64.00, 1.210),
        new Weapon("Jack Healer", 2, 14, 51, 240, 0.5f, 45, 102.00, 90.00, 1.130),
        new Weapon("Gigantic Shield Transference II", 4, 104, 76, 375, 0.6f, 65, 126.66, 108.33, 1.160),
        new Weapon("Micro Shield Transference II", 4, 13, 57, 270, 0.6f, 46, 95.00, 76.66, 1.230),
        new Weapon("Monkey Shield Transference II", 4, 28, 53, 300, 0.6f, 45, 88.33, 75.00, 1.170),
        new Weapon("Nano Shield Transference II", 4, 7, 56, 255, 0.6f, 44, 93.33, 73.33, 1.270),
        new Weapon("Oversized Shield Transference II", 4, 52, 70, 345, 0.6f, 59, 116.66, 98.33, 1.180),
        new Weapon("Rime Shield Transference", 4, 18, 75, 240, 0.6f, 64, 125.00, 106.66, 1.170),
        new Weapon("Shield Transference II", 4, 26, 61, 300, 0.6f, 52, 101.66, 86.66, 1.170),
        new Weapon("Shield Transference II+", 4, 23, 64, 315, 0.6f, 52, 106.66, 86.66, 1.230),
        new Weapon("Healing Burst I", 7, 35, 183, 250, 0.9f, 161, 203.33, 178.88, 1.130),
        new Weapon("Parasitic Shield Transference I", 7, 35, 75, 190, 0.6f, 54, 125.00, 90.00, 1.380),
        new Weapon("Gigantic Shield Transference III", 8, 80, 87, 300, 0.6f, 62, 145.00, 103.33, 1.400),
        new Weapon("Micro Shield Transference III", 8, 10, 66, 216, 0.6f, 45, 110.00, 75.00, 1.460),
        new Weapon("Monkey Shield Transference III", 8, 41, 82, 300, 0.7f, 64, 117.14, 91.42, 1.280),
        new Weapon("Nano Shield Transference III", 8, 5, 64, 204, 0.6f, 42, 106.66, 70.00, 1.520),
        new Weapon("Oversized Shield Transference III", 8, 40, 80, 276, 0.6f, 57, 133.33, 95.00, 1.400),
        new Weapon("Shield Transference III", 8, 20, 70, 240, 0.6f, 50, 116.66, 83.33, 1.400),
        new Weapon("Shield Transference III+", 8, 18, 73, 252, 0.6f, 50, 121.66, 83.33, 1.460),
        new Weapon("Constable Wand", 10, 56, 176, 240, 0.8f, 131, 220.00, 163.75, 1.340),
        new Weapon("Engineer Chain Gatling Transfer MK I", 10, 65, 81, 300, 0.5f, 60, 162.00, 120.00, 1.350),
        new Weapon("Anti UnDe-Puzzler", 11, 55, 145, 300, 0.8f, 106, 181.25, 132.50, 1.360),
        new Weapon("De-Puzzeler", 11, 48, 128, 300, 0.8f, 93, 160.00, 116.25, 1.370),
        new Weapon("Healing Burst II", 11, 47, 274, 250, 1.1f, 222, 249.09, 201.81, 1.230),
        new Weapon("Monkey De-Puzzeler", 11, 55, 116, 300, 0.8f, 85, 145.00, 106.25, 1.360),
        new Weapon("Parasitic Shield Transference II", 11, 63, 123, 190, 0.8f, 82, 153.75, 102.50, 1.500),
        new Weapon("Elephant Beam", 12, 218, 169, 550, 0.9f, 134, 187.77, 148.88, 1.260),
        new Weapon("De-UnMaker", 14, 65, 183, 300, 0.9f, 126, 203.33, 140.00, 1.450),
        new Weapon("Engineer Chain Gatling Transfer MK II", 14, 180, 86, 500, 0.5f, 59, 172.00, 118.00, 1.450),
        new Weapon("Monkey Reformatter", 14, 65, 147, 300, 0.9f, 101, 163.33, 112.22, 1.450),
        new Weapon("Primal Elephant Beam", 14, 264, 174, 550, 1.0f, 133, 174.00, 133.00, 1.300),
        new Weapon("Reformatter", 14, 58, 162, 300, 0.9f, 112, 180.00, 124.44, 1.440),
        new Weapon("Healing Burst III", 15, 166, 375, 250, 1.3f, 281, 288.46, 216.15, 1.330),
        new Weapon("Parasitic Shield Transference III", 15, 152, 160, 190, 0.9f, 98, 177.77, 108.88, 1.630),
        new Weapon("Parasitic Shield Transference III+", 15, 82, 168, 199, 0.9f, 98, 186.66, 108.88, 1.710),
        new Weapon("Lover's Embrace", 16, 234, 260, 330, 1.1f, 192, 236.36, 174.54, 1.350),
        new Weapon("Engineer Chain Gatling Transfer MK III", 17, 211, 94, 500, 0.5f, 62, 188.00, 124.00, 1.510),
        new Weapon("Monkey Un-Reformatter", 17, 167, 179, 300, 1.0f, 117, 179.00, 117.00, 1.520),
        new Weapon("Re-Engineerer", 17, 129, 438, 90, 1.2f, 285, 365.00, 237.50, 1.530),
        new Weapon("Un-Reformatter", 17, 159, 213, 300, 1.0f, 139, 213.00, 139.00, 1.530),
        new Weapon("Vazaha Monkey Re-structron", 17, 137, 373, 90, 1.2f, 243, 310.83, 202.50, 1.530),
        new Weapon("Vazaha Re-structron", 17, 131, 444, 90, 1.2f, 289, 370.00, 240.83, 1.530),
        new Weapon("Apprentice's Wand", 18, 118, 170, 240, 0.9f, 99, 188.88, 110.00, 1.710),
        new Weapon("Master Chain Gatling Transfer Prototype", 18, 367, 131, 330, 0.5f, 93, 262.00, 186.00, 1.400),
        new Weapon("Golagoay Vazaha Re-structron", 19, 168, 286, 100, 1.1f, 180, 259.99, 163.63, 1.580),
        new Weapon("Healing Burst IV", 19, 200, 484, 250, 1.5f, 338, 322.66, 225.33, 1.430),
        new Weapon("Parasitic Shield Transference IV", 19, 192, 199, 190, 1.0f, 114, 199.00, 114.00, 1.740),
        new Weapon("Parasitic Shield Transference IV+", 19, 107, 208, 199, 1.0f, 114, 208.00, 114.00, 1.820),
        new Weapon("Armada Chain Gatling Transfer", 20, 239, 102, 500, 0.5f, 63, 204.00, 126.00, 1.610),
        new Weapon("Armada Charge Wand", 20, 201, 255, 300, 1.0f, 158, 255.00, 158.00, 1.610),
        new Weapon("Armada Wand", 20, 154, 194, 300, 1.0f, 120, 194.00, 120.00, 1.610),
        new Weapon("Brackish Poseidon Shield Transference", 20, 146, 147, 500, 1.0f, 91, 147.00, 91.00, 1.610),
        new Weapon("Bunny Resurrection", 20, 129, 339, 500, 1.3f, 210, 260.76, 161.53, 1.610),
        new Weapon("Chain Gatling Overcharger", 20, 276, 91, 330, 0.5f, 63, 182.00, 126.00, 1.440),
        new Weapon("Lover's Protection", 20, 279, 315, 330, 1.2f, 217, 262.50, 180.83, 1.450),
        new Weapon("Master Chain Gatling Transfer", 20, 399, 126, 330, 0.5f, 87, 252.00, 174.00, 1.440),
        new Weapon("Primal Rhino Restructuranter", 20, 312, 692, 280, 1.8f, 534, 384.44, 296.66, 1.290),
        new Weapon("Rhino Restructuranter", 20, 338, 531, 300, 1.5f, 410, 354.00, 273.33, 1.290),
        new Weapon("The Emperor's Wand", 20, 164, 250, 400, 1.1f, 155, 227.27, 140.90, 1.610),
        new Weapon("Distilled Neptune Shield Transference", 21, 131, 183, 320, 1.0f, 102, 183.00, 102.00, 1.790),
        new Weapon("Distilled Poseidon Shield Transference", 21, 134, 142, 400, 1.0f, 79, 142.00, 79.00, 1.790),
        new Weapon("Faranji Gatling Shield Transference", 21, 332, 125, 300, 0.5f, 76, 250.00, 152.00, 1.640),
        new Weapon("Neptune Hippios Shield Transference", 21, 202, 210, 500, 1.1f, 128, 190.90, 116.36, 1.640),
        new Weapon("Parasitic Shield Transference V", 21, 224, 208, 190, 1.0f, 115, 208.00, 115.00, 1.800),
        new Weapon("Parasitic Shield Transference V+", 21, 131, 218, 199, 1.0f, 115, 218.00, 115.00, 1.890),
        new Weapon("Poseidon Hippios Shield Transference", 21, 188, 196, 500, 1.1f, 120, 178.18, 109.09, 1.630),
        new Weapon("Poseidon Shield Transference", 21, 174, 181, 500, 1.1f, 110, 164.54, 99.99, 1.640),
        new Weapon("Surging Neptune Hippios Shield Transference", 21, 359, 850, 280, 1.8f, 646, 472.22, 358.88, 1.310),
        new Weapon("Surging Neptune Shield Transference", 21, 422, 556, 300, 1.6f, 422, 347.50, 263.75, 1.310),
        new Weapon("Surging Poseidon Hippios Shield Transference", 21, 393, 563, 300, 1.6f, 428, 351.87, 267.50, 1.310),
        new Weapon("Surging Poseidon Shield Transference", 21, 432, 378, 380, 1.4f, 287, 270.00, 205.00, 1.310),
        new Weapon("Vazaha Chain Gatling Bound", 21, 584, 189, 380, 0.5f, 144, 378.00, 288.00, 1.310),
        new Weapon("Alien Regenerative Burst", 22, 197, 347, 400, 1.2f, 209, 289.16, 174.16, 1.660),
        new Weapon("Dhatri Bhisaj", 22, 180, 220, 500, 1.1f, 132, 200.00, 119.99, 1.660),
        new Weapon("Dhatri Bhisajdeva", 22, 195, 233, 500, 1.1f, 140, 211.81, 127.27, 1.660),
        new Weapon("Dhatri Bhisajdeva'a", 22, 209, 258, 500, 1.1f, 155, 234.54, 140.90, 1.660),
        new Weapon("Healing Burst V", 22, 225, 552, 250, 1.6f, 367, 345.00, 229.37, 1.500),
        new Weapon("Kalthi Aid", 22, 177, 299, 400, 1.2f, 179, 249.16, 149.16, 1.670),
        new Weapon("Mythos Stream", 22, 180, 222, 500, 1.1f, 133, 201.81, 120.90, 1.660),
        new Weapon("Oozing Parasitic Shield Transference", 22, 281, 254, 190, 1.1f, 138, 230.90, 125.45, 1.840),
        new Weapon("Oozing Parasitic Shield Transference+", 22, 174, 266, 199, 1.1f, 138, 241.81, 125.45, 1.920),
        new Weapon("Oozing Parasitic Shield Transference+2", 22, 156, 279, 209, 1.1f, 138, 253.63, 125.45, 2.020),
        new Weapon("Point Defense Gatling Shield Transference", 22, 63, 60, 500, 0.5f, 26, 120.00, 52.00, 2.300),
        new Weapon("Shattered Kalthi Aid", 22, 118, 191, 400, 1.2f, 115, 159.16, 95.83, 1.660),
        new Weapon("Shield Revitalizer", 22, 789, 830, 360, 2.0f, 709, 415.00, 354.50, 1.170),
        new Weapon("Vaidaya Bhisajamzu", 22, 485, 385, 330, 1.3f, 256, 296.15, 196.92, 1.500),
        new Weapon("Celestial Astrarium Wand", 23, 972, 686, 750, 1.8f, 577, 381.11, 320.55, 1.180),
        new Weapon("Celestial Surge Transference", 23, 423, 598, 300, 1.7f, 440, 351.76, 258.82, 1.350),
        new Weapon("Empyreal Transference", 23, 392, 664, 300, 1.7f, 488, 390.58, 287.05, 1.360),
        new Weapon("Imperiled Shield Revitalizer", 23, 884, 915, 360, 2.0f, 769, 457.50, 384.50, 1.180),
        new Weapon("Luminous Transmographic Nullification Lineament", 23, 413, 951, 470, 1.9f, 699, 500.52, 367.89, 1.360),
                };
        public static List<Shield> shields = new() {

            

            new Shield() {
                name = "Antu Varman",
                tech = 22,
                bank = 109000,
                regen = 1154,
                size = 317,
                elec = 40,
                regenElec = 140,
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
                elec = 42,
                regenElec = 150,
                multipliers = new() {
                    energyRegen = 0.07f,
                    weight = -0.05f,
                    resistances = 0.04f,
                }
            },

            new Shield() {
                name = "Ayudhin Kavaca",
                tech = 22,
                bank = 76300,
                regen = 1060,
                size = 169,
                elec = 1,
                regenElec = 19,
                multipliers = new() {
                    energyRegen = 0.05f,
                    tracking = 0.08f,
                }
            },

            new Shield() {
                name = "Ayudhin Kavacakrura",
                tech = 22,
                bank = 82400,
                regen = 1144,
                size = 188,
                elec = 1,
                regenElec = 20,
                multipliers = new() {
                    energyRegen = 0.07f,
                    energyUseMultiplier = -0.04f,
                    tracking = 0.08f,
                }
            },

            new Shield() {
                name = "Bhisaj Kavaca",
                tech = 22,
                bank = 95800,
                regen = 1793,
                size = 1267,
                elec = 25,
                regenElec = 258,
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
                elec = 5,
                regenElec = 54,
                multipliers = new() {
                    energyRegen = 0.07f,
                    firingCooldownDivider = 0.1f,
                    speed = 0.05f,
                }
            },

            new Shield() {
                name = "Cara Krmikosa",
                tech = 22,
                bank = 76200,
                regen = 1060,
                size = 86,
                elec = 5,
                regenElec = 51,
                multipliers = new() {
                    energyRegen = 0.05f,
                    speed = 0.05f,
                }
            },

            new Shield() {
                name = "Corrupted Ducky",
                tech = 22,
                bank = 41800,
                regen = 1956,
                size = 32,
                elec = 16,
                regenElec = 526,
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
                elec = 1,
                regenElec = 14,
                multipliers = new() {
                    firingCooldownDivider = 0.2f,
                    speed = 0.2f,
                    resistances = -0.03f,
                }
            },

            new Shield() {
                name = "Dhatri Sicaya",
                tech = 22,
                bank = 95100,
                regen = 1004,
                size = 136,
                elec = 38,
                regenElec = 125,
                multipliers = new() {
                    energyRegen = 0.05f,
                    tractorPower = 0.05f,
                }
            },

            new Shield() {
                name = "Dhatri Sicayadeva",
                tech = 22,
                bank = 103000,
                regen = 1087,
                size = 154,
                elec = 40,
                regenElec = 134,
                multipliers = new() {
                    energyRegen = 0.07f,
                    speed = 0.03f,
                    tractorPower = 0.07f,
                }
            },

            new Shield() {
                name = "Enduring Bulwark",
                tech = 22,
                bank = 113000,
                regen = 1192,
                size = 357,
                elec = 41,
                regenElec = 144,
                multipliers = new() {
                    energy = -0.05f,
                    energyRegen = 0.25f,
                    thrust = 0.2f,
                    weight = 0.1f,
                }
            },

            new Shield() {
                name = "Gargantuan Give and Take",
                tech = 22,
                bank = 112000,
                regen = 1773,
                size = 1593,
                elec = 27,
                regenElec = 181,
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
                elec = 25,
                regenElec = 377,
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
                elec = 1,
                regenElec = 11,
                multipliers = new() {
                    speed = 0.65f,
                    weight = -0.2f,
                }
            },

            new Shield() {
                name = "Lunarian Destructor Shield",
                tech = 22,
                bank = 95100,
                regen = 1004,
                size = 156,
                elec = 38,
                regenElec = 125,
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
                elec = 53,
                regenElec = 118,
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
                elec = 53,
                regenElec = 118,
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
                elec = 0,
                regenElec = 8,
                multipliers = new() {
                    speed = 0.6f,
                    radar = -0.2f,
                    visibility = -0.2f,
                }
            },

            new Shield() {
                name = "Lurker's Blind",
                tech = 22,
                bank = 87600,
                regen = 1219,
                size = 185,
                elec = 5,
                regenElec = 58,
                multipliers = new() {
                    radar = -0.15f,
                    visibility = -0.25f,
                }
            },

            new Shield() {
                name = "Mini Moe Mail",
                tech = 22,
                bank = 77600,
                regen = 1232,
                size = 147,
                elec = 22,
                regenElec = 129,
                multipliers = new() {
                    damage = 0.05f,
                    firingCooldownDivider = 0.15f,
                    speed = 0.1f,
                }
            },

            new Shield() {
                name = "Moe Minion Mane",
                tech = 22,
                bank = 118000,
                regen = 205,
                size = 250,
                elec = 85,
                regenElec = 102,
                multipliers = new() {
                    firingCooldownDivider = 0.15f,
                    speed = 0.1f,
                }
            },

            new Shield() {
                name = "Mythical Safeguard",
                tech = 22,
                bank = 95000,
                regen = 1777,
                size = 806,
                elec = 25,
                regenElec = 256,
                multipliers = new() {
                    speed = -0.05f,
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
                elec = 37,
                regenElec = 120,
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
                elec = 30,
                regenElec = 86,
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
                elec = 0,
                regenElec = 8,
                multipliers = new() {
                    speed = 0.75f,
                    radar = -0.35f,
                    visibility = -0.3f,
                }
            },

            new Shield() {
                name = "Selenite Destructor Shield",
                tech = 22,
                bank = 129000,
                regen = 935,
                size = 319,
                elec = 59,
                regenElec = 140,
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
                elec = 90,
                regenElec = 110,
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
                elec = 90,
                regenElec = 110,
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
                elec = 24,
                regenElec = 147,
                multipliers = new() {
                    damage = 0.05f,
                    tracking = 0.35f,
                }
            },

            new Shield() {
                name = "UrQa Qa'Uka Juju",
                tech = 22,
                bank = 118000,
                regen = 1244,
                size = 306,
                elec = 42,
                regenElec = 150,
                multipliers = new() {
                    firingCooldownDivider = 0.3f,
                    thrust = 0.1f,
                    turning = 0.1f,
                }
            },

            new Shield() {
                name = "Vaidaya Krmikosa",
                tech = 22,
                bank = 130000,
                regen = 226,
                size = 267,
                elec = 90,
                regenElec = 109,
                multipliers = new() {
                    speed = -0.05f,
                    resistances = 0.11f,
                }
            },

            new Shield() {
                name = "Wanderer's Web",
                tech = 22,
                bank = 92700,
                regen = 1473,
                size = 295,
                elec = 25,
                regenElec = 153,
                multipliers = new() {
                    range = 0.25f,
                    radar = 0.2f,
                }
            },

            new Shield() {
                name = "Aberrant Flow",
                tech = 23,
                bank = 114000,
                regen = 196,
                size = 815,
                elec = 84,
                regenElec = 100,
                multipliers = new() {
                    energyRegen = 0.3f,
                    speed = 0.35f,
                }
            },

            new Shield() {
                name = "Aberrant Stream",
                tech = 23,
                bank = 109000,
                regen = 188,
                size = 730,
                elec = 82,
                regenElec = 97,
                multipliers = new() {
                    energyRegen = 0.25f,
                    speed = 0.3f,
                }
            },

            new Shield() {
                name = "Celestial Equator Shield",
                tech = 23,
                bank = 92500,
                regen = 1904,
                size = 1082,
                elec = 25,
                regenElec = 342,
                multipliers = new() {
                    tracking = -0.05f,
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
                elec = 63,
                regenElec = 150,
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
                elec = 20,
                regenElec = 165,
                multipliers = new() {
                    speed = 0.6f,
                    thrust = 1.0f,
                }
            },

            new Shield() {
                name = "Celestial Matrix Shield",
                tech = 23,
                bank = 127000,
                regen = 2006,
                size = 2492,
                elec = 29,
                regenElec = 196,
                multipliers = new() {
                    damage = 0.15f,
                    range = 0.1f,
                    tracking = -0.05f,
                }
            },

            new Shield() {
                name = "Celestial Nebula Protector",
                tech = 23,
                bank = 91100,
                regen = 1257,
                size = 147,
                elec = 5,
                regenElec = 57,
                multipliers = new() {
                    thrust = 0.5f,
                    tractorPower = 0.25f,
                }
            },

            new Shield() {
                name = "Celestial Sanctuary",
                tech = 23,
                bank = 136000,
                regen = 980,
                size = 292,
                elec = 60,
                regenElec = 141,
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
                elec = 26,
                regenElec = 164,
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
                elec = 41,
                regenElec = 138,
                multipliers = new() {
                    turning = 0.1f,
                }
            },

            new Shield() {
                name = "Empyreal Bulwark",
                tech = 23,
                bank = 116000,
                regen = 838,
                size = 150,
                elec = 56,
                regenElec = 125,
                multipliers = new() {
                    thrust = 0.2f,
                }
            },

            new Shield() {
                name = "Empyreal Heater",
                tech = 23,
                bank = 121000,
                regen = 1263,
                size = 265,
                elec = 43,
                regenElec = 148,
                multipliers = new() {
                    turning = 0.1f,
                    resistances = 0.05f,
                }
            },

            new Shield() {
                name = "Empyreal Pavise",
                tech = 23,
                bank = 121000,
                regen = 1263,
                size = 279,
                elec = 43,
                regenElec = 148,
                multipliers = new() {
                    energyUseMultiplier = -0.1f,
                    range = 0.25f,
                    turning = 0.1f,
                }
            },

            new Shield() {
                name = "Haraka Aegis",
                tech = 23,
                bank = 118000,
                regen = 1630,
                size = 446,
                elec = 6,
                regenElec = 73,
                multipliers = new() {
                    damage = 0.3f,
                    radar = 0.25f,
                }
            },

            new Shield() {
                name = "Imperiled Desolator's Matrix",
                tech = 23,
                bank = 67600,
                regen = 931,
                size = 89,
                elec = 1,
                regenElec = 16,
                multipliers = new() {
                    firingCooldownDivider = 0.2f,
                    speed = 0.2f,
                    resistances = -0.03f,
                }
            },

            new Shield() {
                name = "Imperiled Enduring Bulwark",
                tech = 23,
                bank = 133000,
                regen = 1393,
                size = 420,
                elec = 45,
                regenElec = 161,
                multipliers = new() {
                    energy = -0.05f,
                    energyRegen = 0.25f,
                    thrust = 0.2f,
                    weight = 0.1f,
                }
            },

            new Shield() {
                name = "Imperiled Lurker's Blind",
                tech = 23,
                bank = 103000,
                regen = 1425,
                size = 217,
                elec = 6,
                regenElec = 65,
                multipliers = new() {
                    radar = -0.15f,
                    visibility = -0.25f,
                }
            },

            new Shield() {
                name = "Imperiled Mythical Safeguard",
                tech = 23,
                bank = 112000,
                regen = 2076,
                size = 948,
                elec = 27,
                regenElec = 286,
                multipliers = new() {
                    speed = -0.05f,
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
                elec = 26,
                regenElec = 164,
                multipliers = new() {
                    damage = 0.05f,
                    tracking = 0.35f,
                }
            },

            new Shield() {
                name = "Imperiled Wanderer's Web",
                tech = 23,
                bank = 109000,
                regen = 1720,
                size = 347,
                elec = 27,
                regenElec = 170,
                multipliers = new() {
                    range = 0.25f,
                    radar = 0.2f,
                }
            },

            new Shield() {
                name = "Luminous Abated Impedance Shell",
                tech = 23,
                bank = 174000,
                regen = 1255,
                size = 1062,
                elec = 69,
                regenElec = 173,
                multipliers = new() {
                    range = 0.4f,
                    tracking = 0.25f,
                    speed = -0.05f,
                }
            },

            new Shield() {
                name = "Luminous Consecrated Crystalline Form",
                tech = 23,
                bank = 90000,
                regen = 4169,
                size = 2305,
                elec = 25,
                regenElec = 1067,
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
                elec = 90,
                regenElec = 108,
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
                elec = 26,
                regenElec = 382,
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
                elec = 25,
                regenElec = 147,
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
                elec = 91,
                regenElec = 110,
                multipliers = new() {
                    speed = -0.1f,
                    thrust = 0.2f,
                    turning = 0.4f,
                }
            },

            new Shield() {
                name = "Psionic Aegis",
                tech = 23,
                bank = 104000,
                regen = 1927,
                size = 449,
                elec = 26,
                regenElec = 266,
                multipliers = new() {
                    energyRegen = 0.2f,
                    tracking = 0.35f,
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
                elec = 25,
                regenElec = 248,
                multipliers = new() {
                    energyRegen = 0.15f,
                    tracking = 0.3f,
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
                elec = 21,
                regenElec = 836,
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
                elec = 44,
                regenElec = 153,
                multipliers = new() {
                    energyRegen = 0.15f,
                    damage = 0.4f,
                    firingCooldownDivider = -0.1f,
                    speed = 0.07f,
                }
            },

            new Shield() {
                name = "Refuge in Defiance",
                tech = 23,
                bank = 100000,
                regen = 1581,
                size = 314,
                elec = 25,
                regenElec = 156,
                multipliers = new() {
                    energyRegen = 0.1f,
                    firingCooldownDivider = 0.3f,
                    speed = 0.12f,
                }
            },

            new Shield() {
                name = "The Wall",
                tech = 23,
                bank = 147000,
                regen = 253,
                size = 827,
                elec = 95,
                regenElec = 116,
                multipliers = new() {
                    speed = -0.05f,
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
                elec = 25,
                regenElec = 157,
                multipliers = new() {
                    energyUseMultiplier = 0.1f,
                    damage = 0.1f,
                    firingCooldownDivider = 0.25f,
                }
            },

        };
        public static List<Energy> energies = new() {

            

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
                    tractorPower = 0.08f,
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
                    speed = 0.2f,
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
                    speed = 0.1f,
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
                    turning = 0.12f,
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
                    turning = 0.3f,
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
                    speed = 0.05f,
                }
            },

            new Energy() {
                name = "Empyreal Inferno Core",
                tech = 23,
                size = 192,
                bank = 19900,
                regen = 902.50f,
                multipliers = new() {
                    speed = 0.2f,
                }
            },

            new Energy() {
                name = "Empyreal Radiance Reactor",
                tech = 23,
                size = 489,
                bank = 16700,
                regen = 1088.33f,
                multipliers = new() {
                    tracking = -0.15f,
                    thrust = 0.4f,
                    turning = 0.2f,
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
                    speed = 0.2f,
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
                    speed = 0.1f,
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
                    turning = 0.12f,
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
                    speed = 0.25f,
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
                    tractorPower = 0.2f,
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
                    tracking = 0.4f,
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
        public static List<Engine> engines = new()
        {
                

                new Engine() {
                    name = "Antu Zrgga",
                    tech = 22,
                    size = 350,
                    thrust = 121700,
                    turn = 11510,
                    vis = 1243,
                    multipliers = new() {
                        shieldRegen = 0.03f,
                        energyRegen = 0.02f,
                    }
                },

                new Engine() {
                    name = "Antu Zrggasamvita",
                    tech = 22,
                    size = 438,
                    thrust = 131500,
                    turn = 12430,
                    vis = 1289,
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
                    thrust = 49200,
                    turn = 10240,
                    vis = 424,
                    multipliers = new() {
                        shieldRegen = 0.03f,
                        energyRegen = 0.02f,
                    }
                },

                new Engine() {
                    name = "Ayudhin Pucchakrura",
                    tech = 22,
                    size = 233,
                    thrust = 53200,
                    turn = 11060,
                    vis = 437,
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
                    thrust = 136100,
                    turn = 10640,
                    vis = 1566,
                    multipliers = new() {
                        energyRegen = 2.5f,
                    }
                },

                new Engine() {
                    name = "Broken Kalthi Advance",
                    tech = 22,
                    size = 76,
                    thrust = 28500,
                    turn = 3570,
                    vis = 512,
                    multipliers = new() {
                        // Add appropriate multipliers here
                    }
                },

                new Engine() {
                    name = "Cara Sur'ara",
                    tech = 22,
                    size = 111,
                    thrust = 28600,
                    turn = 6720,
                    vis = 315,
                    multipliers = new() {
                        shieldRegen = 0.05f,
                        energyRegen = 0.05f,
                        speed = 0.03f,
                    }
                },

                new Engine() {
                    name = "Cara Sura",
                    tech = 22,
                    size = 54,
                    thrust = 26500,
                    turn = 6230,
                    vis = 307,
                    multipliers = new() {
                        shieldRegen = 0.03f,
                        energyRegen = 0.02f,
                    }
                },

                new Engine() {
                    name = "Dhatri Yantra",
                    tech = 22,
                    size = 182,
                    thrust = 86400,
                    turn = 14650,
                    vis = 632,
                    multipliers = new() {
                        shieldRegen = 0.03f,
                        energyRegen = 0.02f,
                    }
                },

                new Engine() {
                    name = "Dhatri Yantradeva",
                    tech = 22,
                    size = 259,
                    thrust = 93300,
                    turn = 15820,
                    vis = 653,
                    multipliers = new() {
                        shieldRegen = 0.05f,
                        energyRegen = 0.05f,
                        range = 0.05f,
                        tracking = 0.05f,
                        radar = 0.05f,
                    }
                },

                new Engine() {
                    name = "Gargantuan Fission Thrust",
                    tech = 22,
                    size = 584,
                    thrust = 83300,
                    turn = 6510,
                    vis = 1244,
                    multipliers = new() {
                        // Add appropriate multipliers here
                    }
                },

                new Engine() {
                    name = "Invigorated Propulsor",
                    tech = 22,
                    size = 124,
                    thrust = 23100,
                    turn = 3620,
                    vis = 50,
                    multipliers = new() {
                        energyRegen = 0.25f,
                    }
                },

                new Engine() {
                    name = "Janella Propella",
                    tech = 22,
                    size = 37,
                    thrust = 11800,
                    turn = 1390,
                    vis = 10,
                    multipliers = new() {
                        energyRegen = 0.25f,
                    }
                },

                new Engine() {
                    name = "Janella Propella+",
                    tech = 22,
                    size = 33,
                    thrust = 12390,
                    turn = 1459,
                    vis = 10,
                    multipliers = new() {
                        energyRegen = 0.25f,
                    }
                },

                new Engine() {
                    name = "Kalthi Advance",
                    tech = 22,
                    size = 171,
                    thrust = 42800,
                    turn = 5360,
                    vis = 607,
                    multipliers = new() {
                        energyRegen = 0.05f,
                        hostility = 0.2f,
                    }
                },

                new Engine() {
                    name = "Lunarian Thruster",
                    tech = 22,
                    size = 133,
                    thrust = 60300,
                    turn = 7550,
                    vis = 704,
                    multipliers = new() {
                        energyUseMultiplier = -0.02f,
                        resistances = 0.01f,
                    }
                },

                new Engine() {
                    name = "Miniaturized Nuclear Thruster",
                    tech = 22,
                    size = 82,
                    thrust = 46200,
                    turn = 5430,
                    vis = 663,
                    multipliers = new() {
                        // Add appropriate multipliers here
                    }
                },

                new Engine() {
                    name = "Mythos Pusher",
                    tech = 22,
                    size = 145,
                    thrust = 82800,
                    turn = 5500,
                    vis = 1444,
                    multipliers = new() {
                        // Add appropriate multipliers here
                    }
                },

                new Engine() {
                    name = "Phased Delver",
                    tech = 22,
                    size = 114,
                    thrust = 19800,
                    turn = 3090,
                    vis = 25,
                    multipliers = new() {
                        shield = 0.15f,
                        visibility = -0.1f,
                    }
                },

                new Engine() {
                    name = "SPIRE Drive",
                    tech = 22,
                    size = 268,
                    thrust = 31200,
                    turn = 4880,
                    vis = 50,
                    multipliers = new() {
                        energyUseMultiplier = -0.07f,
                        hostility = 0.2f,
                        projectileVelocity = 0.25f,
                    }
                },

                new Engine() {
                    name = "Selenite Thruster",
                    tech = 22,
                    size = 176,
                    thrust = 65200,
                    turn = 8150,
                    vis = 728,
                    multipliers = new() {
                        energyUseMultiplier = -0.05f,
                        resistances = 0.02f,
                    }
                },

                new Engine() {
                    name = "Triple Destroyer Ion Engine Frame",
                    tech = 22,
                    size = 903,
                    thrust = 134600,
                    turn = 15780,
                    vis = 1068,
                    multipliers = new() {
                        weight = 0.2f,
                    }
                },

                new Engine() {
                    name = "Twisted Quadruple Thruster",
                    tech = 22,
                    size = 361,
                    thrust = 90300,
                    turn = 19770,
                    vis = 519,
                    multipliers = new() {
                        shield = 0.05f,
                        speed = 0.25f,
                    }
                },

                new Engine() {
                    name = "Wave Splitter",
                    tech = 22,
                    size = 340,
                    thrust = 39700,
                    turn = 6210,
                    vis = 488,
                    multipliers = new() {
                        damage = 0.05f,
                        resistances = 0.05f,
                        tractorPower = 0.15f,
                    }
                },

                new Engine() {
                    name = "Zero Point Energized",
                    tech = 22,
                    size = 232,
                    thrust = 61300,
                    turn = 9590,
                    vis = 585,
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
                    thrust = 253600,
                    turn = 5950,
                    vis = 6804,
                    multipliers = new() {
                        damage = 0.05f,
                        transferencePower = 0.15f,
                    }
                },

                new Engine() {
                    name = "CXY-4000 Engine",
                    tech = 23,
                    size = 329,
                    thrust = 112000,
                    turn = 4380,
                    vis = 2767,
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
                    thrust = 143100,
                    turn = 9510,
                    vis = 1870,
                    multipliers = new() {
                        speed = 0.1f,
                    }
                },

                new Engine() {
                    name = "Celestial Drive",
                    tech = 23,
                    size = 388,
                    thrust = 105100,
                    turn = 3280,
                    vis = 3332,
                    multipliers = new() {
                        damage = 0.08f,
                        firingCooldownDivider = 0.08f,
                    }
                },

                new Engine() {
                    name = "Celestial Thruster",
                    tech = 23,
                    size = 266,
                    thrust = 88900,
                    turn = 2780,
                    vis = 3072,
                    multipliers = new() {
                        firingCooldownDivider = 0.08f,
                    }
                },

                new Engine() {
                    name = "Empyreal Churn",
                    tech = 23,
                    size = 287,
                    thrust = 82900,
                    turn = 2980,
                    vis = 2594,
                    multipliers = new() {
                        energyUseMultiplier = -0.05f,
                        capacity = 0.05f,
                    }
                },

                new Engine() {
                    name = "Empyreal Displacer",
                    tech = 23,
                    size = 417,
                    thrust = 168000,
                    turn = 9450,
                    vis = 2367,
                    multipliers = new() {
                        shield = 0.15f,
                        tracking = -0.15f,
                        speed = 0.15f,
                    }
                },

                new Engine() {
                    name = "Empyreal Glider",
                    tech = 23,
                    size = 191,
                    thrust = 57000,
                    turn = 2940,
                    vis = 1537,
                    multipliers = new() {
                        energyUseMultiplier = -0.03f,
                        capacity = 0.03f,
                    }
                },

                new Engine() {
                    name = "Fallen Propulsor",
                    tech = 23,
                    size = 348,
                    thrust = 50700,
                    turn = 9520,
                    vis = 50,
                    multipliers = new() {
                        damage = 0.1f,
                        visibility = -0.2f,
                    }
                },

                new Engine() {
                    name = "Glorious Resolve",
                    tech = 23,
                    size = 190,
                    thrust = 83800,
                    turn = 5570,
                    vis = 1452,
                    multipliers = new() {
                        energyUseMultiplier = -0.07f,
                        damage = 0.1f,
                        speed = -0.08f,
                    }
                },

                new Engine() {
                    name = "HBT-900 Engine",
                    tech = 23,
                    size = 303,
                    thrust = 69400,
                    turn = 21710,
                    vis = 353,
                    multipliers = new() {
                        firingCooldownDivider = 0.15f,
                        tracking = 0.3f,
                    }
                },

                new Engine() {
                    name = "Imperiled Invigorated Propulsor",
                    tech = 23,
                    size = 129,
                    thrust = 32400,
                    turn = 5070,
                    vis = 450,
                    multipliers = new() {
                        energyRegen = 0.25f,
                    }
                },

                new Engine() {
                    name = "Imperiled Phased Delver",
                    tech = 23,
                    size = 121,
                    thrust = 22100,
                    turn = 3470,
                    vis = 25,
                    multipliers = new() {
                        shield = 0.15f,
                        visibility = -0.1f,
                    }
                },

                new Engine() {
                    name = "Imperiled SPIRE Drive",
                    tech = 23,
                    size = 281,
                    thrust = 35000,
                    turn = 5470,
                    vis = 50,
                    multipliers = new() {
                        energyUseMultiplier = -0.07f,
                        hostility = 0.2f,
                        projectileVelocity = 0.25f,
                    }
                },

                new Engine() {
                    name = "Imperiled Wave Splitter",
                    tech = 23,
                    size = 356,
                    thrust = 44400,
                    turn = 6950,
                    vis = 511,
                    multipliers = new() {
                        damage = 0.05f,
                        resistances = 0.05f,
                        tractorPower = 0.15f,
                    }
                },

                new Engine() {
                    name = "Luminous Diametrical Harmonization Shunt",
                    tech = 23,
                    size = 584,
                    thrust = 115700,
                    turn = 18080,
                    vis = 770,
                    multipliers = new() {
                        range = -0.1f,
                        speed = -0.1f,
                        resistances = 0.15f,
                        energyRegen = 3.0f,
                    }
                },

                new Engine() {
                    name = "Luminous Orthogonal Parallel Ionizer",
                    tech = 23,
                    size = 287,
                    thrust = 60200,
                    turn = 12510,
                    vis = 459,
                    multipliers = new() {
                        energyUseMultiplier = -0.15f,
                        resistances = 0.05f,
                    }
                },

                new Engine() {
                    name = "Matriarchal Drive",
                    tech = 23,
                    size = 349,
                    thrust = 398200,
                    turn = 12450,
                    vis = 6400,
                    multipliers = new() {
                        // Add appropriate multipliers here
                    }
                },

                new Engine() {
                    name = "Mercenary Drive",
                    tech = 23,
                    size = 233,
                    thrust = 85900,
                    turn = 5700,
                    vis = 1469,
                    multipliers = new() {
                        energyRegen = 0.08f,
                        radar = 0.3f,
                    }
                },

                new Engine() {
                    name = "RDX-7000 Engine",
                    tech = 23,
                    size = 397,
                    thrust = 70600,
                    turn = 22060,
                    vis = 356,
                    multipliers = new() {
                        damage = -0.07f,
                        resistances = 0.15f,
                    }
                },

                new Engine() {
                    name = "Redbeard's Impeller",
                    tech = 23,
                    size = 205,
                    thrust = 104000,
                    turn = 6340,
                    vis = 1744,
                    multipliers = new() {
                        energyRegen = -0.1f,
                        energyUseMultiplier = -0.15f,
                    }
                },

                new Engine() {
                    name = "VZN-1000 Engine",
                    tech = 23,
                    size = 269,
                    thrust = 97400,
                    turn = 5030,
                    vis = 1980,
                    multipliers = new() {
                        speed = 0.13f,
                    }
                },

                new Engine() {
                    name = "Wondrous Propulsive Retroactive Dimunizer",
                    tech = 23,
                    size = 133,
                    thrust = 39500,
                    turn = 3090,
                    vis = 885,
                    multipliers = new() {
                        damage = 0.2f,
                        tracking = 0.15f,
                        resistances = -0.1f,
                    }
                },

                new Engine() {
                    name = "XJQ-5000 Engine",
                    tech = 23,
                    size = 247,
                    thrust = 60900,
                    turn = 3140,
                    vis = 1586,
                    multipliers = new() {
                        projectileVelocity = 0.35f,
                    }
                },

                new Engine() {
                    name = "ZYR-200 Engine",
                    tech = 23,
                    size = 230,
                    thrust = 59900,
                    turn = 9360,
                    vis = 579,
                    multipliers = new() {
                        energy = 0.2f,
                    }
                },

                        };
        public static List<Capacitor> capacitors = new()
         {
           

            new Capacitor() {
                name = "Luxurious Oversized Liberty Shield Capacitor",
                tech = 17,
                size = 312,
                vis = 9,
                shieldBank = 158000,
                energyBank = 0,
                multipliers = new() {
                    resistances = 0.03f,
                }
            },

            new Capacitor() {
                name = "Massif III Capacitor",
                tech = 17,
                size = 75,
                vis = 0,
                shieldBank = 141800,
                energyBank = 0,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Capacitor() {
                name = "Oversized Liberty Shield Capacitor",
                tech = 17,
                size = 380,
                vis = 0,
                shieldBank = 175800,
                energyBank = 0,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Capacitor() {
                name = "Periodic Planck Skein Attractor",
                tech = 18,
                size = 130,
                vis = 51,
                shieldBank = 78000,
                energyBank = 0,
                multipliers = new() {
                    speed = -0.03f,
                    inertialDampening = -0.25f,
                }
            },

            new Capacitor() {
                name = "Liberty Shield Capacitor VI",
                tech = 20,
                size = 110,
                vis = 0,
                shieldBank = 114400,
                energyBank = 0,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Capacitor() {
                name = "Luxurious Liberty Shield Capacitor VI",
                tech = 20,
                size = 90,
                vis = 6,
                shieldBank = 106600,
                energyBank = 0,
                multipliers = new() {
                    resistances = 0.02f,
                }
            },

            new Capacitor() {
                name = "Strange Planck Skein Attractor",
                tech = 20,
                size = 150,
                vis = 61,
                shieldBank = 91400,
                energyBank = 0,
                multipliers = new() {
                    speed = -0.04f,
                    inertialDampening = -0.30f,
                }
            },

            new Capacitor() {
                name = "Gigantic Shield Capacitor",
                tech = 21,
                size = 500,
                vis = 0,
                shieldBank = 299800,
                energyBank = 0,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Capacitor() {
                name = "Twisted Planck Skein Attractor",
                tech = 21,
                size = 75,
                vis = 72,
                shieldBank = 67000,
                energyBank = 0,
                multipliers = new() {
                    speed = -0.05f,
                    inertialDampening = -0.35f,
                }
            },

            new Capacitor() {
                name = "Antu Kostha",
                tech = 22,
                size = 85,
                vis = 1,
                shieldBank = 135200,
                energyBank = 0,
                multipliers = new() {
                    hostility = 0.05f,
                }
            },

            new Capacitor() {
                name = "Empyreal Shielding Capacitor",
                tech = 23,
                size = 200,
                vis = 0,
                shieldBank = 209600,
                energyBank = 0,
                multipliers = new() {
                    tracking = -0.05f,
                }
            },

            new Capacitor() {
                name = "ZYR-200 Capacitor",
                tech = 23,
                size = 443,
                vis = 16,
                shieldBank = 263000,
                energyBank = 0,
                multipliers = new() {
                    energyRegen = 0.10f,
                }
            },

            

            new Capacitor() {
                name = "Strange Planck Gravity Transmuter",
                tech = 20,
                size = 150,
                vis = 61,
                shieldBank = 0,
                energyBank = 15200,
                multipliers = new() {
                    speed = -0.04f,
                    inertialDampening = -0.30f,
                }
            },

            new Capacitor() {
                name = "Dark Kobaldstein's Circuit",
                tech = 21,
                size = 150,
                vis = 4,
                shieldBank = 0,
                energyBank = 28600,
                multipliers = new() {
                    energy = 0.20f,
                }
            },

            new Capacitor() {
                name = "Gigantic Energy Capacitor",
                tech = 21,
                size = 500,
                vis = 0,
                shieldBank = 0,
                energyBank = 49800,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Capacitor() {
                name = "Twisted Planck Gravity Transmuter",
                tech = 21,
                size = 75,
                vis = 72,
                shieldBank = 0,
                energyBank = 11000,
                multipliers = new() {
                    speed = -0.05f,
                    inertialDampening = -0.35f,
                }
            },

            new Capacitor() {
                name = "Watt Capacitor",
                tech = 21,
                size = 25,
                vis = 2,
                shieldBank = 0,
                energyBank = 18800,
                multipliers = new() {
                    energy = 0.10f,
                }
            },

            new Capacitor() {
                name = "Zebucapacitor",
                tech = 21,
                size = 200,
                vis = 8,
                shieldBank = 0,
                energyBank = 29400,
                multipliers = new() {
                    energy = 0.10f,
                    dockingSpeed = 1.25f,
                }
            },

            new Capacitor() {
                name = "Aku Qui'Oj",
                tech = 22,
                size = 105,
                vis = 5,
                shieldBank = 0,
                energyBank = 25800,
                multipliers = new() {
                    energyRegen = 0.05f,
                    energyUseMultiplier = -0.05f,
                }
            },

            new Capacitor() {
                name = "Janayitri Kostha",
                tech = 22,
                size = 85,
                vis = 4,
                shieldBank = 0,
                energyBank = 21800,
                multipliers = new() {
                    firingCooldownDivider = 0.05f,
                }
            },

            new Capacitor() {
                name = "Empyreal Reserve Capacitor",
                tech = 23,
                size = 470,
                vis = 12,
                shieldBank = 0,
                energyBank = 50000,
                multipliers = new() {
                    damage = 0.10f,
                    tracking = -0.20f,
                }
            },

            new Capacitor() {
                name = "XJQ-5000 Capacitor",
                tech = 23,
                size = 353,
                vis = 16,
                shieldBank = 0,
                energyBank = 39200,
                multipliers = new() {
                    shieldRegen = 0.15f,
                }
            },

            

            new Capacitor() {
                name = "Landauer Games",
                tech = 21,
                size = 15,
                vis = 0,
                shieldBank = 42500,
                energyBank = 4250,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Capacitor() {
                name = "Divine Capacitor",
                tech = 22,
                size = 300,
                vis = 0,
                shieldBank = 167600,
                energyBank = 27050,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Capacitor() {
                name = "CXY-4000 Capacitor",
                tech = 23,
                size = 75,
                vis = 12,
                shieldBank = 86500,
                energyBank = 8650,
                multipliers = new() {
                    range = 0.15f,
                }
            },

            new Capacitor() {
                name = "Empyreal Dual Capacitor",
                tech = 23,
                size = 150,
                vis = 0,
                shieldBank = 121400,
                energyBank = 19650,
                multipliers = new() {
                    tracking = -0.05f,
                }
            },

            new Capacitor() {
                name = "VZN-1000 Capacitor",
                tech = 23,
                size = 200,
                vis = 8,
                shieldBank = 127000,
                energyBank = 20450,
                multipliers = new() {
                    firingCooldownDivider = 0.10f,
                }
            },


                    };
        public static List<ShieldCharger> shieldchargers = new() {
            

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
                    tracking = -0.1f,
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
        public static List<Radar> radars = new()
        {
            

            new Radar() {
                name = "Fine Tuned Mercurian Pharos",
                tech = 20,
                size = 20,
                vision = 3.59,
                detection = 6800,
                elec = 54,
                vis = 385,
                multipliers = new() {
                    shield = 0.15f,
                    tracking = 0.25f,
                }
            },

            new Radar() {
                name = "Fine Tuned Titan Radar+",
                tech = 20,
                size = 97,
                vision = 4.01,
                detection = 5900,
                elec = 22,
                vis = 158,
                multipliers = new() {
                    tracking = 0.25f,
                }
            },

            new Radar() {
                name = "Gigantic Tunnel Vision",
                tech = 20,
                size = 211,
                vision = 3.91,
                detection = 6750,
                elec = 37,
                vis = 262,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Lion Flair",
                tech = 20,
                size = 48,
                vision = 3.64,
                detection = 5400,
                elec = 25,
                vis = 185,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Mercurian Pharos",
                tech = 20,
                size = 16,
                vision = 3.64,
                detection = 4750,
                elec = 16,
                vis = 126,
                multipliers = new() {
                    shield = 0.1f,
                }
            },

            new Radar() {
                name = "Primal Lion Flair",
                tech = 20,
                size = 46,
                vision = 3.63,
                detection = 5150,
                elec = 21,
                vis = 160,
                multipliers = new() {
                    tracking = 0.06f,
                }
            },

            new Radar() {
                name = "Primal Rhino Radar",
                tech = 20,
                size = 92,
                vision = 3.96,
                detection = 5600,
                elec = 20,
                vis = 142,
                multipliers = new() {
                    range = 0.05f,
                }
            },

            new Radar() {
                name = "Primal Zebra Heightened Senses",
                tech = 20,
                size = 34,
                vision = 3.63,
                detection = 4700,
                elec = 16,
                vis = 125,
                multipliers = new() {
                    tracking = 0.06f,
                }
            },

            new Radar() {
                name = "Rhino Radar",
                tech = 20,
                size = 101,
                vision = 3.98,
                detection = 6150,
                elec = 25,
                vis = 183,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Shorted Zeus Radar",
                tech = 20,
                size = 84,
                vision = 3.26,
                detection = 5150,
                elec = 35,
                vis = 268,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "The Emperor's Eyes",
                tech = 20,
                size = 104,
                vision = 4.05,
                detection = 6350,
                elec = 26,
                vis = 187,
                multipliers = new() {
                    range = 0.22f,
                }
            },

            new Radar() {
                name = "Titan Radar",
                tech = 20,
                size = 91,
                vision = 3.68,
                detection = 5550,
                elec = 25,
                vis = 188,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Titan Radar+",
                tech = 20,
                size = 98,
                vision = 3.93,
                detection = 6000,
                elec = 25,
                vis = 180,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Zebra Heightened Senses",
                tech = 20,
                size = 35,
                vision = 3.64,
                detection = 4900,
                elec = 18,
                vis = 138,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Amped Jupiter Olympios Radar",
                tech = 21,
                size = 696,
                vision = 4.36,
                detection = 9150,
                elec = 63,
                vis = 418,
                multipliers = new() {
                    energyRegen = 0.1f,
                }
            },

            new Radar() {
                name = "Amped Jupiter Radar",
                tech = 21,
                size = 293,
                vision = 4.44,
                detection = 9450,
                elec = 65,
                vis = 429,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Amped Zeus Olympios Radar",
                tech = 21,
                size = 593,
                vision = 3.99,
                detection = 7800,
                elec = 53,
                vis = 367,
                multipliers = new() {
                    energyRegen = 0.1f,
                }
            },

            new Radar() {
                name = "Amped Zeus Radar",
                tech = 21,
                size = 250,
                vision = 4.06,
                detection = 8050,
                elec = 55,
                vis = 376,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Distilled Neptune Radar",
                tech = 21,
                size = 20,
                vision = 3.87,
                detection = 6100,
                elec = 28,
                vis = 202,
                multipliers = new() {
                    energy = 0.15f,
                }
            },

            new Radar() {
                name = "Distilled Poseidon Radar",
                tech = 21,
                size = 17,
                vision = 3.58,
                detection = 5250,
                elec = 24,
                vis = 181,
                multipliers = new() {
                    energy = 0.15f,
                }
            },

            new Radar() {
                name = "Jupiter Olympios Radar",
                tech = 21,
                size = 143,
                vision = 4.29,
                detection = 8900,
                elec = 61,
                vis = 408,
                multipliers = new() {
                    energyRegen = 0.1f,
                }
            },

            new Radar() {
                name = "Neptune Hippios Radar",
                tech = 21,
                size = 58,
                vision = 4.04,
                detection = 6600,
                elec = 30,
                vis = 215,
                multipliers = new() {
                    energy = 0.3f,
                }
            },

            new Radar() {
                name = "Poseidon Hippios Radar",
                tech = 21,
                size = 50,
                vision = 3.72,
                detection = 5650,
                elec = 26,
                vis = 191,
                multipliers = new() {
                    energy = 0.3f,
                }
            },

            new Radar() {
                name = "Poseidon Radar",
                tech = 21,
                size = 44,
                vision = 3.48,
                detection = 4950,
                elec = 23,
                vis = 173,
                multipliers = new() {
                    energy = 0.15f,
                }
            },

            new Radar() {
                name = "Singular Jupiter Radar",
                tech = 21,
                size = 51,
                vision = 3.93,
                detection = 7600,
                elec = 52,
                vis = 360,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Singular Zeus Radar",
                tech = 21,
                size = 44,
                vision = 3.64,
                detection = 6500,
                elec = 45,
                vis = 318,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Solarian Scanner",
                tech = 21,
                size = 69,
                vision = 3.89,
                detection = 5400,
                elec = 19,
                vis = 138,
                multipliers = new() {
                    resistances = 0.05f,
                }
            },

            new Radar() {
                name = "Surging Neptune Hippios Radar",
                tech = 21,
                size = 245,
                vision = 4.45,
                detection = 7850,
                elec = 36,
                vis = 246,
                multipliers = new() {
                    energy = 0.3f,
                }
            },

            new Radar() {
                name = "Surging Neptune Radar",
                tech = 21,
                size = 124,
                vision = 4.36,
                detection = 7600,
                elec = 35,
                vis = 240,
                multipliers = new() {
                    energy = 0.15f,
                }
            },

            new Radar() {
                name = "Surging Poseidon Hippios Radar",
                tech = 21,
                size = 210,
                vision = 4.07,
                detection = 6700,
                elec = 31,
                vis = 217,
                multipliers = new() {
                    energy = 0.3f,
                }
            },

            new Radar() {
                name = "Surging Poseidon Radar",
                tech = 21,
                size = 106,
                vision = 4.0,
                detection = 6500,
                elec = 30,
                vis = 212,
                multipliers = new() {
                    energy = 0.15f,
                }
            },

            new Radar() {
                name = "Twisted Blaster Eye",
                tech = 21,
                size = 34,
                vision = 3.8,
                detection = 4650,
                elec = 13,
                vis = 99,
                multipliers = new() {
                    energyRegen = 0.02f,
                }
            },

            new Radar() {
                name = "Twisted Eyeballs",
                tech = 21,
                size = 92,
                vision = 4.17,
                detection = 5550,
                elec = 15,
                vis = 112,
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
                vision = 3.38,
                detection = 3700,
                elec = 10,
                vis = 85,
                multipliers = new() {
                    speed = 0.01f,
                    capacity = 0.01f,
                }
            },

            new Radar() {
                name = "Zeus Olympios Radar",
                tech = 21,
                size = 122,
                vision = 3.94,
                detection = 7600,
                elec = 52,
                vis = 360,
                multipliers = new() {
                    energyRegen = 0.1f,
                }
            },

            new Radar() {
                name = "Zeus Radar",
                tech = 21,
                size = 108,
                vision = 3.68,
                detection = 6700,
                elec = 45,
                vis = 326,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Antu Locana",
                tech = 22,
                size = 60,
                vision = 3.75,
                detection = 6900,
                elec = 47,
                vis = 333,
                multipliers = new() {
                    shieldRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Antu Samvitalocana",
                tech = 22,
                size = 65,
                vision = 3.94,
                detection = 7600,
                elec = 52,
                vis = 360,
                multipliers = new() {
                    shieldRegen = 0.07f,
                    energyUseMultiplier = -0.1f,
                }
            },

            new Radar() {
                name = "Ayudhin Drsti",
                tech = 22,
                size = 57,
                vision = 3.66,
                detection = 6600,
                elec = 45,
                vis = 322,
                multipliers = new() {
                    shieldRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Ayudhin Kruradrsti",
                tech = 22,
                size = 59,
                vision = 3.73,
                detection = 6850,
                elec = 47,
                vis = 331,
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
                vision = 3.77,
                detection = 7000,
                elec = 48,
                vis = 337,
                multipliers = new() {
                    shieldRegen = 0.07f,
                    tractorPower = 0.13f,
                }
            },

            new Radar() {
                name = "Dhatri Niza",
                tech = 22,
                size = 58,
                vision = 3.7,
                detection = 6700,
                elec = 45,
                vis = 326,
                multipliers = new() {
                    shieldRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Fragmented Kalthi Wareyes",
                tech = 22,
                size = 96,
                vision = 4.04,
                detection = 5800,
                elec = 20,
                vis = 146,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Kalthi Wareyes",
                tech = 22,
                size = 100,
                vision = 4.16,
                detection = 6100,
                elec = 21,
                vis = 151,
                multipliers = new() {
                    damage = 0.03f,
                    firingCooldownDivider = 0.03f,
                }
            },

            new Radar() {
                name = "Lightbringer",
                tech = 22,
                size = 259,
                vision = 4.38,
                detection = 8300,
                elec = 46,
                vis = 309,
                multipliers = new() {
                    firingCooldownDivider = 0.15f,
                }
            },

            new Radar() {
                name = "Lunarian Detector",
                tech = 22,
                size = 45,
                vision = 3.74,
                detection = 5000,
                elec = 17,
                vis = 131,
                multipliers = new() {
                    energy = -0.05f,
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Mythos Scanners",
                tech = 22,
                size = 48,
                vision = 3.66,
                detection = 5450,
                elec = 25,
                vis = 186,
                multipliers = new() {
                    energyUseMultiplier = -0.03f,
                    resistances = 0.03f,
                }
            },

            new Radar() {
                name = "Selenite Detector",
                tech = 22,
                size = 48,
                vision = 3.85,
                detection = 5300,
                elec = 19,
                vis = 136,
                multipliers = new() {
                    energy = -0.1f,
                    energyRegen = 0.1f,
                }
            },

            new Radar() {
                name = "Torchbearer",
                tech = 22,
                size = 18,
                vision = 3.87,
                detection = 5350,
                elec = 19,
                vis = 137,
                multipliers = new() {
                    shield = 0.15f,
                }
            },

            new Radar() {
                name = "Twisted Dragon Eyeball",
                tech = 22,
                size = 94,
                vision = 4.22,
                detection = 5650,
                elec = 16,
                vis = 113,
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
                vision = 3.42,
                detection = 3800,
                elec = 10,
                vis = 87,
                multipliers = new() {
                    speed = 0.02f,
                    capacity = 0.02f,
                }
            },

            new Radar() {
                name = "Twisted Mechanical Eye",
                tech = 22,
                size = 46,
                vision = 3.94,
                detection = 5000,
                elec = 14,
                vis = 105,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Unobfuscator",
                tech = 22,
                size = 80,
                vision = 4.24,
                detection = 6300,
                elec = 22,
                vis = 155,
                multipliers = new() {
                    range = 0.15f,
                    tracking = 0.15f,
                }
            },

            new Radar() {
                name = "Vazi Locana",
                tech = 22,
                size = 116,
                vision = 4.13,
                detection = 9500,
                elec = 86,
                vis = 575,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Brazen Gossamer",
                tech = 23,
                size = 79,
                vision = 3.91,
                detection = 6250,
                elec = 29,
                vis = 206,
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
                vision = 3.72,
                detection = 5650,
                elec = 26,
                vis = 191,
                multipliers = new() {
                    speed = 0.1f,
                }
            },

            new Radar() {
                name = "Grand Tower",
                tech = 23,
                size = 126,
                vision = 3.92,
                detection = 10500,
                elec = 140,
                vis = 936,
                multipliers = new() {
                    range = 0.15f,
                }
            },

            new Radar() {
                name = "Imperiled Lightbringer",
                tech = 23,
                size = 257,
                vision = 4.36,
                detection = 8250,
                elec = 45,
                vis = 307,
                multipliers = new() {
                    firingCooldownDivider = 0.15f,
                }
            },

            new Radar() {
                name = "Imperiled Torchbearer",
                tech = 23,
                size = 18,
                vision = 3.86,
                detection = 5300,
                elec = 19,
                vis = 136,
                multipliers = new() {
                    shield = 0.15f,
                }
            },

            new Radar() {
                name = "Imperiled Unobfuscator",
                tech = 23,
                size = 79,
                vision = 4.22,
                detection = 6250,
                elec = 22,
                vis = 154,
                multipliers = new() {
                    range = 0.15f,
                    tracking = 0.15f,
                }
            },

            new Radar() {
                name = "Luminous Decanted Visionary Triangulator",
                tech = 23,
                size = 162,
                vision = 4.27,
                detection = 10150,
                elec = 92,
                vis = 607,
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
                vision = 3.93,
                detection = 8700,
                elec = 79,
                vis = 535,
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
                vision = 3.61,
                detection = 2900,
                elec = 3,
                vis = 30,
                multipliers = new() {
                    turning = 0.1f,
                    weight = -0.1f,
                    capacity = -0.05f,
                    resistances = 0.04f,
                }
            },

            new Radar() {
                name = "Operative's Scanners",
                tech = 23,
                size = 83,
                vision = 4.06,
                detection = 6650,
                elec = 30,
                vis = 216,
                multipliers = new() {
                    tracking = 0.1f,
                    resistances = 0.04f,
                }
            },
            

            new Radar() {
                name = "Bloodstained Ares Radar",
                tech = 21,
                size = 12,
                vision = 3.58,
                detection = 1250,
                elec = 7,
                vis = 31,
                multipliers = new() {
                    damage = 0.06f,
                }
            },

            new Radar() {
                name = "Bloodstained Mars Radar",
                tech = 21,
                size = 13,
                vision = 3.87,
                detection = 1400,
                elec = 9,
                vis = 35,
                multipliers = new() {
                    damage = 0.06f,
                }
            },

            new Radar() {
                name = "Heavy Bloodstained Ares Radar",
                tech = 21,
                size = 31,
                vision = 4.06,
                detection = 1500,
                elec = 10,
                vis = 37,
                multipliers = new() {
                    damage = 0.06f,
                }
            },

            new Radar() {
                name = "Heavy Bloodstained Mars Radar",
                tech = 21,
                size = 35,
                vision = 4.43,
                detection = 1700,
                elec = 10,
                vis = 42,
                multipliers = new() {
                    damage = 0.06f,
                }
            },

            new Radar() {
                name = "Heavy Pretender Ares Radar",
                tech = 21,
                size = 31,
                vision = 4.09,
                detection = 1500,
                elec = 10,
                vis = 37,
                multipliers = new() {
                    damage = 0.03f,
                }
            },

            new Radar() {
                name = "Heavy Pretender Mars Radar",
                tech = 21,
                size = 35,
                vision = 4.47,
                detection = 1700,
                elec = 10,
                vis = 42,
                multipliers = new() {
                    damage = 0.03f,
                }
            },

            new Radar() {
                name = "Hermes Quicksilver Radar",
                tech = 21,
                size = 12,
                vision = 3.62,
                detection = 1300,
                elec = 6,
                vis = 26,
                multipliers = new() {
                    speed = 0.02f,
                }
            },

            new Radar() {
                name = "Hermes Radar",
                tech = 21,
                size = 11,
                vision = 3.38,
                detection = 1150,
                elec = 5,
                vis = 23,
                multipliers = new() {
                    speed = 0.02f,
                }
            },

            new Radar() {
                name = "Hydra Eyes",
                tech = 21,
                size = 17,
                vision = 3.62,
                detection = 1300,
                elec = 8,
                vis = 32,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Mercury Quicksilver Radar",
                tech = 21,
                size = 14,
                vision = 3.91,
                detection = 1450,
                elec = 7,
                vis = 28,
                multipliers = new() {
                    speed = 0.02f,
                }
            },

            new Radar() {
                name = "Nanite Pretender Ares Radar",
                tech = 21,
                size = 9,
                vision = 3.42,
                detection = 1200,
                elec = 7,
                vis = 30,
                multipliers = new() {
                    damage = 0.03f,
                }
            },

            new Radar() {
                name = "Nanite Pretender Mars Radar",
                tech = 21,
                size = 10,
                vision = 3.68,
                detection = 1300,
                elec = 8,
                vis = 32,
                multipliers = new() {
                    damage = 0.03f,
                }
            },

            new Radar() {
                name = "Pretender Ares Radar",
                tech = 21,
                size = 11,
                vision = 3.37,
                detection = 1150,
                elec = 6,
                vis = 28,
                multipliers = new() {
                    damage = 0.03f,
                }
            },

            new Radar() {
                name = "Scopic Hermes Quicksilver Radar",
                tech = 21,
                size = 18,
                vision = 3.72,
                detection = 1350,
                elec = 6,
                vis = 27,
                multipliers = new() {
                    speed = 0.04f,
                }
            },

            new Radar() {
                name = "Scopic Hermes Radar",
                tech = 21,
                size = 15,
                vision = 3.64,
                detection = 1300,
                elec = 6,
                vis = 26,
                multipliers = new() {
                    speed = 0.04f,
                }
            },

            new Radar() {
                name = "Scopic Mercury Quicksilver Radar",
                tech = 21,
                size = 20,
                vision = 4.04,
                detection = 1500,
                elec = 7,
                vis = 30,
                multipliers = new() {
                    speed = 0.04f,
                }
            },

            new Radar() {
                name = "Scopic Mercury Radar",
                tech = 21,
                size = 16,
                vision = 3.94,
                detection = 1450,
                elec = 7,
                vis = 28,
                multipliers = new() {
                    speed = 0.04f,
                }
            },

            new Radar() {
                name = "Tapered Hermes Radar",
                tech = 21,
                size = 10,
                vision = 3.58,
                detection = 1250,
                elec = 6,
                vis = 25,
                multipliers = new() {
                    speed = 0.02f,
                }
            },

            new Radar() {
                name = "Tapered Mercury Radar",
                tech = 21,
                size = 11,
                vision = 3.87,
                detection = 1400,
                elec = 7,
                vis = 28,
                multipliers = new() {
                    speed = 0.02f,
                }
            },

            new Radar() {
                name = "Astral Sight",
                tech = 22,
                size = 150,
                vision = 4.75,
                detection = 1850,
                elec = 3,
                vis = 11,
                multipliers = new() {
                    hostility = -0.12f,
                }
            },

            new Radar() {
                name = "Cara Aracaksan",
                tech = 22,
                size = 17,
                vision = 3.58,
                detection = 1250,
                elec = 11,
                vis = 46,
                multipliers = new() {
                    shieldRegen = 0.07f,
                    speed = 0.07f,
                }
            },

            new Radar() {
                name = "Cara Caksan",
                tech = 22,
                size = 16,
                vision = 3.51,
                detection = 1250,
                elec = 11,
                vis = 46,
                multipliers = new() {
                    shieldRegen = 0.05f,
                }
            },

            new Radar() {
                name = "Hidden Eyes",
                tech = 22,
                size = 33,
                vision = 4.22,
                detection = 1600,
                elec = 1,
                vis = 8,
                multipliers = new() {
                    speed = 0.1f,
                }
            },

            new Radar() {
                name = "Lunarian Locator",
                tech = 22,
                size = 24,
                vision = 3.85,
                detection = 1400,
                elec = 2,
                vis = 8,
                multipliers = new() {
                    damage = 0.01f,
                    capacity = 0.01f,
                }
            },

            new Radar() {
                name = "Sahvitra Caksan",
                tech = 22,
                size = 16,
                vision = 3.41,
                detection = 1200,
                elec = 10,
                vis = 45,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Radar() {
                name = "Selenite Locator",
                tech = 22,
                size = 25,
                vision = 3.99,
                detection = 1450,
                elec = 2,
                vis = 9,
                multipliers = new() {
                    damage = 0.02f,
                    capacity = 0.02f,
                }
            },

            new Radar() {
                name = "Unseen Glare",
                tech = 22,
                size = 59,
                vision = 4.32,
                detection = 1650,
                elec = 2,
                vis = 10,
                multipliers = new() {
                    damage = 0.07f,
                }
            },

            new Radar() {
                name = "Imperiled Astral Sight",
                tech = 23,
                size = 149,
                vision = 4.73,
                detection = 1850,
                elec = 3,
                vis = 11,
                multipliers = new() {
                    hostility = -0.12f,
                }
            },

            new Radar() {
                name = "Imperiled Hidden Eyes",
                tech = 23,
                size = 32,
                vision = 4.17,
                detection = 1550,
                elec = 1,
                vis = 7,
                multipliers = new() {
                    speed = 0.1f,
                }
            },

            new Radar() {
                name = "Imperiled Unseen Glare",
                tech = 23,
                size = 57,
                vision = 4.27,
                detection = 1600,
                elec = 2,
                vis = 10,
                multipliers = new() {
                    damage = 0.07f,
                }
            },
                    };
        public static List<Cloak> cloaks = new()
         {
            

            new Cloak() {
                name = "UrQa KoQuii Qa",
                tech = 20,
                size = 66,
                elec = 103,
                detectionCloaking = 0.949f,
                visibilityCloaking = 0.75f,
                multipliers = new() {
                    damage = 0.04f,
                }
            },

            new Cloak() {
                name = "Dark Phase Shift Cloak",
                tech = 21,
                size = 35,
                elec = 285,
                detectionCloaking = 0.956f,
                visibilityCloaking = 0.76f,
                multipliers = new() {
                    shieldRegen = -0.1f,
                    speed = 0.02f,
                    resistances = 0.15f,
                }
            },

            new Cloak() {
                name = "Hermes Black Cape",
                tech = 21,
                size = 55,
                elec = 155,
                detectionCloaking = 0.948f,
                visibilityCloaking = 0.75f,
                multipliers = new() {
                    speed = 0.04f,
                    weight = -0.1f,
                }
            },

            new Cloak() {
                name = "Hermes Black Cloak",
                tech = 21,
                size = 142,
                elec = 171,
                detectionCloaking = 0.957f,
                visibilityCloaking = 0.76f,
                multipliers = new() {
                    speed = 0.04f,
                    weight = -0.2f,
                }
            },

            new Cloak() {
                name = "Hermes Quicksilver Black Cape",
                tech = 21,
                size = 69,
                elec = 180,
                detectionCloaking = 0.957f,
                visibilityCloaking = 0.76f,
                multipliers = new() {
                    speed = 0.08f,
                    weight = -0.1f,
                }
            },

            new Cloak() {
                name = "Hermes Quicksilver Black Cloak",
                tech = 21,
                size = 161,
                elec = 196,
                detectionCloaking = 0.961f,
                visibilityCloaking = 0.76f,
                multipliers = new() {
                    speed = 0.08f,
                    weight = -0.2f,
                }
            },

            new Cloak() {
                name = "Hermes Tapered Black Cape",
                tech = 21,
                size = 27,
                elec = 134,
                detectionCloaking = 0.951f,
                visibilityCloaking = 0.76f,
                multipliers = new() {
                    speed = 0.04f,
                    weight = -0.1f,
                }
            },

            new Cloak() {
                name = "Mercury Quicksilver Ebony Cape",
                tech = 21,
                size = 75,
                elec = 180,
                detectionCloaking = 0.96f,
                visibilityCloaking = 0.76f,
                multipliers = new() {
                    speed = 0.08f,
                    weight = -0.1f,
                }
            },

            new Cloak() {
                name = "Mercury Quicksilver Ebony Cloak",
                tech = 21,
                size = 177,
                elec = 196,
                detectionCloaking = 0.965f,
                visibilityCloaking = 0.77f,
                multipliers = new() {
                    speed = 0.08f,
                    weight = -0.2f,
                }
            },

            new Cloak() {
                name = "Mercury Tapered Ebony Cape",
                tech = 21,
                size = 30,
                elec = 134,
                detectionCloaking = 0.956f,
                visibilityCloaking = 0.76f,
                multipliers = new() {
                    speed = 0.04f,
                    weight = -0.1f,
                }
            },

            new Cloak() {
                name = "Quantum Identity Refractor",
                tech = 21,
                size = 102,
                elec = 167,
                detectionCloaking = 0.953f,
                visibilityCloaking = 0.76f,
                multipliers = new() {
                    damage = 0.1f,
                    speed = 0.02f,
                    critChance = 0.02f,
                }
            },

            new Cloak() {
                name = "Twisted Blaster Cloak",
                tech = 21,
                size = 80,
                elec = 118,
                detectionCloaking = 0.941f,
                visibilityCloaking = 0.75f,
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
                detectionCloaking = 0.917f,
                visibilityCloaking = 0.73f,
                multipliers = new() {
                    damage = 0.02f,
                    speed = 0.1f,
                }
            },

            new Cloak() {
                name = "Delquadrikamdon's Disguise",
                tech = 22,
                size = 184,
                elec = 525,
                detectionCloaking = 0.972f,
                visibilityCloaking = 0.77f,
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
                detectionCloaking = 0.956f,
                visibilityCloaking = 0.76f,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Cloak() {
                name = "Perilous Concealing",
                tech = 22,
                size = 66,
                elec = 176,
                detectionCloaking = 0.957f,
                visibilityCloaking = 0.76f,
                multipliers = new() {
                    damage = 0.05f,
                    radar = 0.25f,
                }
            },

            new Cloak() {
                name = "Perilous Shrouding",
                tech = 22,
                size = 21,
                elec = 144,
                detectionCloaking = 0.914f,
                visibilityCloaking = 0.73f,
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
                detectionCloaking = 0.9541f,
                visibilityCloaking = 0.76f,
                multipliers = new() {
                    critDamage = 0.1f,
                }
            },

            new Cloak() {
                name = "Rajanicaragupta Misa",
                tech = 22,
                size = 101,
                elec = 196,
                detectionCloaking = 0.957f,
                visibilityCloaking = 0.76f,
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
                detectionCloaking = 0.932f,
                visibilityCloaking = 0.74f,
                multipliers = new() {
                    damage = 0.05f,
                    speed = 0.1f,
                }
            },

            new Cloak() {
                name = "Twisted Mechanical Cloak",
                tech = 22,
                size = 97,
                elec = 136,
                detectionCloaking = 0.952f,
                visibilityCloaking = 0.76f,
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
                detectionCloaking = 0.935f,
                visibilityCloaking = 0.74f,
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
                detectionCloaking = 0.964f,
                visibilityCloaking = 0.77f,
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
                detectionCloaking = 0.974f,
                visibilityCloaking = 0.77f,
                multipliers = new() {
                    shieldRegen = 0.3f,
                }
            },

            new Cloak() {
                name = "LMD-800 Cloak",
                tech = 23,
                size = 49,
                elec = 143,
                detectionCloaking = 0.949f,
                visibilityCloaking = 0.75f,
                multipliers = new() {
                    range = -0.1f,
                    tracking = 0.35f,
                }
            },

            new Cloak() {
                name = "Masala's Mantle",
                tech = 23,
                size = 113,
                elec = 187,
                detectionCloaking = 0.955f,
                visibilityCloaking = 0.76f,
                multipliers = new() {
                    speed = 0.08f,
                    critChance = 0.12f,
                }
            },

            new Cloak() {
                name = "Masala's Robe",
                tech = 23,
                size = 113,
                elec = 191,
                detectionCloaking = 0.955f,
                visibilityCloaking = 0.76f,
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
                detectionCloaking = 0.955f,
                visibilityCloaking = 0.76f,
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
                detectionCloaking = 0.955f,
                visibilityCloaking = 0.76f,
                multipliers = new() {
                    resistances = 0.05f,
                    tractorPower = 0.15f,
                }
            },

            new Cloak() {
                name = "Total Eclipse Obscurer",
                tech = 23,
                size = 310,
                elec = 377,
                detectionCloaking = 0.979f,
                visibilityCloaking = 0.78f,
                multipliers = new() {
                    tracking = -0.1f,
                    critChance = 0.07f,
                    critDamage = 0.15f,
                }
            },

                    };
        public static List<Overloader> overloaders = new() {
            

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
                    tracking = -0.25f,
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
                    tracking = 0.25f,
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
                    tracking = 0.42f,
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
                    tracking = -0.67f,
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
                    tracking = 0.35f,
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
                    tracking = -0.33f,
                    resistances = -0.15f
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
                    tracking = 0.65f,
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
        public static List<Augmenter> augmenters = new() {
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
                    tracking = 0.65f,
                }
            },

            new() {
                name = "Adv. Minor Monkey Augmenter",
                tech = 1,
                multipliers = new() {
                    thrust = 6.2f,
                    turning = 0.8f,
                }
            },

            new() {
                name = "Adv. Minor Patrol Augmenter",
                tech = 1,
                multipliers = new() {
                    radar = 2.1f,
                    visibility = -0.63f,
                }
            },

            new() {
                name = "Adv. Minor Racer Augmenter",
                tech = 1,
                multipliers = new() {
                    speed = 0.2f,
                    dockingSpeed = 4.0f,
                    thrust = 0.9f,
                    turning = 0.28f,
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
                    weight = -0.18f,
                    capacity = 0.4f,
                }
            },

            new() {
                name = "Minor Artillery Augmenter",
                tech = 1,
                multipliers = new() {
                    damage = 0.3f,
                    firingCooldownDivider = -0.35f,
                    range = 0.29f,
                    tracking = 0.2f,
                }
            },

            new() {
                name = "Minor Assassin Augmenter",
                tech = 1,
                multipliers = new() {
                    damage = 0.12f,
                    speed = 0.06f,
                    radar = 0.5f,
                    visibility = -0.33f,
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
                    tracking = -0.2f,
                }
            },

            new() {
                name = "Minor Defender Augmenter",
                tech = 1,
                multipliers = new() {
                    shield = 0.4f,
                    energyRegen = 0.1f,
                    firingCooldownDivider = 0.05f,
                    turning = 0.1f,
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
                    speed = 0.1f,
                }
            },

            new() {
                name = "Minor Harrier Augmenter",
                tech = 1,
                multipliers = new() {
                    damage = 0.13f,
                    firingCooldownDivider = 0.2f,
                    range = 0.2f,
                    speed = 0.12f,
                    thrust = 1.6f,
                    turning = -0.33f,
                    visibility = 1.0f,
                }
            },

            new() {
                name = "Minor Hauling Augmenter",
                tech = 1,
                multipliers = new() {
                    energy = 1.0f,
                    thrust = 2.0f,
                    turning = 0.6f,
                    capacity = 0.3f,
                    inertialDampening = 1.0f,
                    tractorPower = 0.22f,
                }
            },

            new() {
                name = "Minor Holding Augmenter",
                tech = 1,
                multipliers = new() {
                    energyRegen = 0.1f,
                    weight = -0.1f,
                    capacity = 0.34f,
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
                    weight = -0.1f,
                }
            },

            new() {
                name = "Minor Interceptor Augmenter",
                tech = 1,
                multipliers = new() {
                    energy = 0.3f,
                    damage = 0.1f,
                    tracking = 0.3f,
                    speed = 0.08f,
                    thrust = 1.0f,
                    turning = 0.4f,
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
                    speed = 0.06f,
                    thrust = 0.6f,
                    turning = 0.6f,
                    visibility = 2.0f,
                }
            },

            new() {
                name = "Minor Marauder Augmenter",
                tech = 1,
                multipliers = new() {
                    damage = 0.25f,
                    speed = 0.1f,
                    thrust = 0.6f,
                    turning = 0.5f,
                    capacity = 0.05f,
                    visibility = -0.33f,
                    resistances = -0.18f,
                }
            },

            new() {
                name = "Minor Marksman Augmenter",
                tech = 1,
                multipliers = new() {
                    range = 0.48f,
                    tracking = 0.6f,
                }
            },

            new() {
                name = "Minor Messenger Augmenter",
                tech = 1,
                multipliers = new() {
                    shield = 0.2f,
                    energy = 0.15f,
                    speed = 0.3f,
                    dockingSpeed = 0.5f,
                    thrust = 0.2f,
                    turning = 0.1f,
                    weight = -0.07f,
                }
            },

            new() {
                name = "Minor Monkey Augmenter",
                tech = 1,
                multipliers = new() {
                    thrust = 5.9f,
                    turning = 0.7f,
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
                    radar = 2.1f,
                    visibility = -0.59f,
                }
            },

            new() {
                name = "Minor Racer Augmenter",
                tech = 1,
                multipliers = new() {
                    speed = 0.19f,
                    dockingSpeed = 4.0f,
                    thrust = 0.8f,
                    turning = 0.18f,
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
                    weight = -0.15f,
                    capacity = 0.38f,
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
                    visibility = -0.12f,
                    resistances = 0.02f,
                    critChance = 0.03f,
                }
            },

            new() {
                name = "Minor Smuggling Augmenter",
                tech = 1,
                multipliers = new() {
                    shield = 0.4f,
                    thrust = 0.5f,
                    turning = 0.4f,
                    capacity = 0.19f,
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
                    tracking = 0.2f,
                    capacity = 0.04f,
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
                    speed = 0.05f,
                    thrust = 0.2f,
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
                    tracking = 0.8f,
                }
            },

            new() {
                name = "Adv. Basic Monkey Augmenter",
                tech = 6,
                multipliers = new() {
                    thrust = 9.4f,
                    turning = 1.9f,
                }
            },

            new() {
                name = "Adv. Basic Patrol Augmenter",
                tech = 6,
                multipliers = new() {
                    radar = 3.7f,
                    visibility = -0.76f,
                }
            },

            new() {
                name = "Adv. Basic Racer Augmenter",
                tech = 6,
                multipliers = new() {
                    speed = 0.51f,
                    dockingSpeed = 5.0f,
                    thrust = 1.1f,
                    turning = 0.32f,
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
                    weight = -0.26f,
                    capacity = 0.74f,
                }
            },

            new() {
                name = "Basic Artillery Augmenter",
                tech = 6,
                multipliers = new() {
                    damage = 0.5f,
                    firingCooldownDivider = -0.32f,
                    range = 0.35f,
                    tracking = 0.4f,
                    critChance = 0.01f,
                }
            },

            new() {
                name = "Basic Assassin Augmenter",
                tech = 6,
                multipliers = new() {
                    damage = 0.18f,
                    speed = 0.2f,
                    radar = 1.0f,
                    visibility = -0.33f,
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
                    tracking = -0.2f,
                }
            },

            new() {
                name = "Basic Defender Augmenter",
                tech = 6,
                multipliers = new() {
                    shield = 0.5f,
                    energyRegen = 0.2f,
                    firingCooldownDivider = 0.13f,
                    turning = 0.2f,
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
                    speed = 0.26f,
                }
            },

            new() {
                name = "Basic Harrier Augmenter",
                tech = 6,
                multipliers = new() {
                    damage = 0.2f,
                    firingCooldownDivider = 0.3f,
                    range = 0.5f,
                    speed = 0.2f,
                    thrust = 1.6f,
                    turning = -0.33f,
                    visibility = 1.0f,
                }
            },

            new() {
                name = "Basic Hauling Augmenter",
                tech = 6,
                multipliers = new() {
                    energy = 1.0f,
                    thrust = 2.0f,
                    turning = 0.6f,
                    capacity = 0.4f,
                    inertialDampening = 0.4f,
                    tractorPower = 0.35f,
                }
            },

            new() {
                name = "Basic Holding Augmenter",
                tech = 6,
                multipliers = new() {
                    energyRegen = 0.3f,
                    weight = -0.18f,
                    capacity = 0.5f,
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
                    weight = -0.18f,
                }
            },

            new() {
                name = "Basic Interceptor Augmenter",
                tech = 6,
                multipliers = new() {
                    energy = 0.6f,
                    damage = 0.25f,
                    tracking = 0.4f,
                    speed = 0.1f,
                    thrust = 2.0f,
                    turning = 0.6f,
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
                    speed = 0.1f,
                    thrust = 0.6f,
                    turning = 0.6f,
                    visibility = 2.0f,
                }
            },

            new() {
                name = "Basic Marauder Augmenter",
                tech = 6,
                multipliers = new() {
                    damage = 0.41f,
                    speed = 0.16f,
                    thrust = 0.75f,
                    turning = 0.75f,
                    capacity = 0.1f,
                    visibility = -0.33f,
                    resistances = -0.18f,
                }
            },

            new() {
                name = "Basic Marksman Augmenter",
                tech = 6,
                multipliers = new() {
                    range = 1.06f,
                    tracking = 0.75f,
                }
            },

            new() {
                name = "Basic Messenger Augmenter",
                tech = 6,
                multipliers = new() {
                    shield = 0.4f,
                    energy = 0.4f,
                    speed = 0.36f,
                    dockingSpeed = 2.0f,
                    thrust = 1.0f,
                    turning = 0.6f,
                    weight = -0.18f,
                }
            },

            new() {
                name = "Basic Monkey Augmenter",
                tech = 6,
                multipliers = new() {
                    thrust = 8.5f,
                    turning = 1.8f,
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
                    radar = 3.7f,
                    visibility = -0.73f,
                }
            },

            new() {
                name = "Basic Racer Augmenter",
                tech = 6,
                multipliers = new() {
                    speed = 0.48f,
                    dockingSpeed = 5.0f,
                    thrust = 1.0f,
                    turning = 0.2f,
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
                    speed = 0.05f,
                    hostility = -0.18f,
                    transferencePower = 0.2f,
                }
            },

            new() {
                name = "Basic Sardine Augmenter",
                tech = 6,
                multipliers = new() {
                    weight = -0.23f,
                    capacity = 0.69f,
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
                    visibility = -0.25f,
                    resistances = 0.07f,
                    critChance = 0.04f,
                }
            },

            new() {
                name = "Basic Smuggling Augmenter",
                tech = 6,
                multipliers = new() {
                    shield = 0.4f,
                    speed = 0.17f,
                    thrust = 1.0f,
                    turning = 0.8f,
                    capacity = 0.3f,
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
                    tracking = 0.2f,
                    capacity = 0.05f,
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
                    speed = 0.05f,
                    thrust = 0.2f,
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
                    tracking = 0.95f,
                }
            },

            new() {
                name = "Adv. Std. Monkey Augmenter",
                tech = 11,
                multipliers = new() {
                    thrust = 14.5f,
                    turning = 2.55f,
                }
            },

            new() {
                name = "Adv. Std. Patrol Augmenter",
                tech = 11,
                multipliers = new() {
                    radar = 5.8f,
                    visibility = -0.81f,
                }
            },

            new() {
                name = "Adv. Std. Racer Augmenter",
                tech = 11,
                multipliers = new() {
                    speed = 0.83f,
                    dockingSpeed = 6.0f,
                    thrust = 1.3f,
                    turning = 0.34f,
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
                    weight = -0.33f,
                    capacity = 1.1f,
                }
            },

            new() {
                name = "Std. Artillery Augmenter",
                tech = 11,
                multipliers = new() {
                    damage = 0.6f,
                    firingCooldownDivider = -0.31f,
                    range = 0.7f,
                    tracking = 0.6f,
                    critChance = 0.03f,
                }
            },

            new() {
                name = "Std. Assassin Augmenter",
                tech = 11,
                multipliers = new() {
                    damage = 0.23f,
                    speed = 0.25f,
                    radar = 1.0f,
                    visibility = -0.4f,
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
                    tracking = -0.2f,
                }
            },

            new() {
                name = "Std. Defender Augmenter",
                tech = 11,
                multipliers = new() {
                    shield = 0.8f,
                    energyRegen = 0.3f,
                    firingCooldownDivider = 0.22f,
                    turning = 0.3f,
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
                    speed = 0.3f,
                }
            },

            new() {
                name = "Std. Harrier Augmenter",
                tech = 11,
                multipliers = new() {
                    damage = 0.39f,
                    firingCooldownDivider = 0.35f,
                    range = 0.5f,
                    speed = 0.3f,
                    thrust = 1.6f,
                    turning = -0.33f,
                    visibility = 1.0f,
                }
            },

            new() {
                name = "Std. Hauling Augmenter",
                tech = 11,
                multipliers = new() {
                    energy = 1.0f,
                    thrust = 2.0f,
                    turning = 0.6f,
                    capacity = 0.6f,
                    inertialDampening = 0.4f,
                    tractorPower = 0.6f,
                }
            },

            new() {
                name = "Std. Holding Augmenter",
                tech = 11,
                multipliers = new() {
                    energyRegen = 0.55f,
                    weight = -0.33f,
                    capacity = 0.6f,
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
                    weight = -0.18f,
                }
            },

            new() {
                name = "Std. Interceptor Augmenter",
                tech = 11,
                multipliers = new() {
                    energy = 0.6f,
                    damage = 0.34f,
                    tracking = 0.5f,
                    speed = 0.3f,
                    thrust = 2.0f,
                    turning = 0.6f,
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
                    speed = 0.24f,
                    thrust = 0.6f,
                    turning = 0.6f,
                    visibility = 2.0f,
                }
            },

            new() {
                name = "Std. Marauder Augmenter",
                tech = 11,
                multipliers = new() {
                    damage = 0.57f,
                    speed = 0.22f,
                    thrust = 1.0f,
                    turning = 1.0f,
                    capacity = 0.14f,
                    visibility = -0.33f,
                    resistances = -0.18f,
                }
            },

            new() {
                name = "Std. Marksman Augmenter",
                tech = 11,
                multipliers = new() {
                    range = 1.66f,
                    tracking = 0.9f,
                }
            },

            new() {
                name = "Std. Messenger Augmenter",
                tech = 11,
                multipliers = new() {
                    shield = 0.6f,
                    energy = 0.6f,
                    speed = 0.6f,
                    dockingSpeed = 2.6f,
                    thrust = 1.0f,
                    turning = 0.6f,
                    weight = -0.26f,
                }
            },

            new() {
                name = "Std. Monkey Augmenter",
                tech = 11,
                multipliers = new() {
                    thrust = 13.0f,
                    turning = 2.45f,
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
                    radar = 5.8f,
                    visibility = -0.79f,
                }
            },

            new() {
                name = "Std. Racer Augmenter",
                tech = 11,
                multipliers = new() {
                    speed = 0.77f,
                    dockingSpeed = 6.0f,
                    thrust = 1.2f,
                    turning = 0.22f,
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
                    speed = 0.1f,
                    hostility = -0.33f,
                    transferencePower = 0.3f,
                }
            },

            new() {
                name = "Std. Sardine Augmenter",
                tech = 11,
                multipliers = new() {
                    weight = -0.31f,
                    capacity = 1.0f,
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
                    visibility = -0.26f,
                    resistances = 0.14f,
                    critChance = 0.06f,
                }
            },

            new() {
                name = "Std. Smuggling Augmenter",
                tech = 11,
                multipliers = new() {
                    shield = 0.4f,
                    speed = 0.44f,
                    thrust = 1.0f,
                    turning = 0.8f,
                    capacity = 0.4f,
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
                    tracking = 0.2f,
                    capacity = 0.09f,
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
                    speed = 0.1f,
                    thrust = 0.2f,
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
                    tracking = 1.05f,
                }
            },

            new() {
                name = "Adv. Good Monkey Augmenter",
                tech = 14,
                multipliers = new() {
                    thrust = 18.0f,
                    turning = 2.9f,
                }
            },

            new() {
                name = "Adv. Good Patrol Augmenter",
                tech = 14,
                multipliers = new() {
                    radar = 6.9f,
                    visibility = -0.84f,
                }
            },

            new() {
                name = "Adv. Good Racer Augmenter",
                tech = 14,
                multipliers = new() {
                    speed = 0.99f,
                    dockingSpeed = 7.0f,
                    thrust = 1.5f,
                    turning = 0.36f,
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
                    weight = -0.4f,
                    capacity = 1.28f,
                }
            },

            new() {
                name = "Good Artillery Augmenter",
                tech = 14,
                multipliers = new() {
                    damage = 0.7f,
                    firingCooldownDivider = -0.3f,
                    range = 0.8f,
                    tracking = 0.6f,
                    critChance = 0.07f,
                }
            },

            new() {
                name = "Good Assassin Augmenter",
                tech = 14,
                multipliers = new() {
                    damage = 0.3f,
                    speed = 0.28f,
                    radar = 2.0f,
                    visibility = -0.4f,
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
                    tracking = -0.33f,
                }
            },

            new() {
                name = "Good Defender Augmenter",
                tech = 14,
                multipliers = new() {
                    shield = 0.8f,
                    energyRegen = 0.3f,
                    firingCooldownDivider = 0.35f,
                    turning = 0.4f,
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
                    speed = 0.32f,
                }
            },

            new() {
                name = "Good Harrier Augmenter",
                tech = 14,
                multipliers = new() {
                    damage = 0.46f,
                    firingCooldownDivider = 0.4f,
                    range = 0.5f,
                    speed = 0.4f,
                    thrust = 1.6f,
                    turning = -0.33f,
                    visibility = 1.0f,
                }
            },

            new() {
                name = "Good Hauling Augmenter",
                tech = 14,
                multipliers = new() {
                    energy = 1.0f,
                    thrust = 2.0f,
                    turning = 0.6f,
                    capacity = 0.7f,
                    inertialDampening = 0.4f,
                    tractorPower = 0.8f,
                }
            },

            new() {
                name = "Good Holding Augmenter",
                tech = 14,
                multipliers = new() {
                    energyRegen = 0.57f,
                    weight = -0.33f,
                    capacity = 0.8f,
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
                    weight = -0.18f,
                }
            },

            new() {
                name = "Good Interceptor Augmenter",
                tech = 14,
                multipliers = new() {
                    energy = 0.6f,
                    damage = 0.4f,
                    tracking = 0.6f,
                    speed = 0.38f,
                    thrust = 2.0f,
                    turning = 0.6f,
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
                    speed = 0.28f,
                    thrust = 0.6f,
                    turning = 0.6f,
                    visibility = 2.0f,
                }
            },

            new() {
                name = "Good Marauder Augmenter",
                tech = 14,
                multipliers = new() {
                    damage = 0.7f,
                    speed = 0.26f,
                    thrust = 1.0f,
                    turning = 1.0f,
                    capacity = 0.16f,
                    visibility = -0.33f,
                    resistances = -0.18f,
                }
            },

            new() {
                name = "Good Marksman Augmenter",
                tech = 14,
                multipliers = new() {
                    range = 2.0f,
                    tracking = 1.0f,
                }
            },

            new() {
                name = "Good Messenger Augmenter",
                tech = 14,
                multipliers = new() {
                    shield = 0.6f,
                    energy = 0.6f,
                    speed = 0.8f,
                    dockingSpeed = 3.0f,
                    thrust = 1.0f,
                    turning = 0.6f,
                    weight = -0.26f,
                }
            },

            new() {
                name = "Good Monkey Augmenter",
                tech = 14,
                multipliers = new() {
                    thrust = 16.0f,
                    turning = 2.8f,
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
                    radar = 6.9f,
                    visibility = -0.81f,
                }
            },

            new() {
                name = "Good Racer Augmenter",
                tech = 14,
                multipliers = new() {
                    speed = 0.92f,
                    dockingSpeed = 7.0f,
                    thrust = 1.4f,
                    turning = 0.24f,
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
                    speed = 0.13f,
                    hostility = -0.33f,
                    transferencePower = 0.4f,
                }
            },

            new() {
                name = "Good Sardine Augmenter",
                tech = 14,
                multipliers = new() {
                    weight = -0.37f,
                    capacity = 1.2f,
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
                    visibility = -0.29f,
                    resistances = 0.15f,
                    critChance = 0.08f,
                }
            },

            new() {
                name = "Good Smuggling Augmenter",
                tech = 14,
                multipliers = new() {
                    shield = 0.4f,
                    speed = 0.57f,
                    thrust = 1.0f,
                    turning = 0.8f,
                    capacity = 0.5f,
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
                    tracking = 0.2f,
                    capacity = 0.11f,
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
                    speed = 0.14f,
                    thrust = 0.4f,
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
                    tracking = 1.2f,
                }
            },

            new() {
                name = "Adv. Exc. Monkey Augmenter",
                tech = 17,
                multipliers = new() {
                    thrust = 21.0f,
                    turning = 3.3f,
                }
            },

            new() {
                name = "Adv. Exc. Patrol Augmenter",
                tech = 17,
                multipliers = new() {
                    radar = 8.0f,
                    visibility = -0.86f,
                }
            },

            new() {
                name = "Adv. Exc. Racer Augmenter",
                tech = 17,
                multipliers = new() {
                    speed = 1.1f,
                    dockingSpeed = 10.0f,
                    thrust = 1.7f,
                    turning = 0.38f,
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
                    weight = -0.46f,
                    capacity = 1.47f,
                }
            },

            new() {
                name = "Exc. Artillery Augmenter",
                tech = 17,
                multipliers = new() {
                    damage = 0.75f,
                    firingCooldownDivider = -0.29f,
                    range = 0.95f,
                    tracking = 0.8f,
                    critChance = 0.1f,
                }
            },

            new() {
                name = "Exc. Assassin Augmenter",
                tech = 17,
                multipliers = new() {
                    damage = 0.4f,
                    speed = 0.29f,
                    radar = 2.0f,
                    visibility = -0.57f,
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
                    tracking = -0.33f,
                }
            },

            new() {
                name = "Exc. Defender Augmenter",
                tech = 17,
                multipliers = new() {
                    shield = 1.0f,
                    energyRegen = 0.3f,
                    firingCooldownDivider = 0.47f,
                    turning = 0.4f,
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
                    speed = 0.36f,
                }
            },

            new() {
                name = "Exc. Harrier Augmenter",
                tech = 17,
                multipliers = new() {
                    damage = 0.6f,
                    firingCooldownDivider = 0.5f,
                    range = 0.5f,
                    speed = 0.4f,
                    thrust = 1.6f,
                    turning = -0.33f,
                    visibility = 1.0f,
                }
            },

            new() {
                name = "Exc. Hauling Augmenter",
                tech = 17,
                multipliers = new() {
                    energy = 1.0f,
                    thrust = 2.0f,
                    turning = 0.6f,
                    capacity = 0.8f,
                    inertialDampening = 0.4f,
                    tractorPower = 1.0f,
                }
            },

            new() {
                name = "Exc. Holding Augmenter",
                tech = 17,
                multipliers = new() {
                    energyRegen = 0.63f,
                    weight = -0.4f,
                    capacity = 0.9f,
                    inertialDampening = -0.18f,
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
                    weight = -0.18f,
                }
            },

            new() {
                name = "Exc. Interceptor Augmenter",
                tech = 17,
                multipliers = new() {
                    energy = 0.6f,
                    damage = 0.4f,
                    tracking = 0.7f,
                    speed = 0.6f,
                    thrust = 2.0f,
                    turning = 0.6f,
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
                    speed = 0.32f,
                    thrust = 0.6f,
                    turning = 0.6f,
                    visibility = 2.0f,
                }
            },

            new() {
                name = "Exc. Marauder Augmenter",
                tech = 17,
                multipliers = new() {
                    damage = 0.8f,
                    speed = 0.3f,
                    thrust = 1.0f,
                    turning = 1.0f,
                    capacity = 0.2f,
                    visibility = -0.33f,
                    resistances = -0.18f,
                }
            },

            new() {
                name = "Exc. Marksman Augmenter",
                tech = 17,
                multipliers = new() {
                    range = 2.33f,
                    tracking = 1.15f,
                }
            },

            new() {
                name = "Exc. Messenger Augmenter",
                tech = 17,
                multipliers = new() {
                    shield = 0.8f,
                    energy = 0.6f,
                    speed = 0.9f,
                    dockingSpeed = 3.6f,
                    thrust = 1.0f,
                    turning = 0.6f,
                    weight = -0.33f,
                }
            },

            new() {
                name = "Exc. Monkey Augmenter",
                tech = 17,
                multipliers = new() {
                    thrust = 18.8f,
                    turning = 3.2f,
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
                    radar = 8.0f,
                    visibility = -0.83f,
                }
            },

            new() {
                name = "Exc. Racer Augmenter",
                tech = 17,
                multipliers = new() {
                    speed = 1.01f,
                    dockingSpeed = 10.0f,
                    thrust = 1.6f,
                    turning = 0.26f,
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
                    speed = 0.18f,
                    hostility = -0.33f,
                    transferencePower = 0.6f,
                }
            },

            new() {
                name = "Exc. Sardine Augmenter",
                tech = 17,
                multipliers = new() {
                    weight = -0.44f,
                    capacity = 1.36f,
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
                    visibility = -0.32f,
                    resistances = 0.17f,
                    critChance = 0.1f,
                }
            },

            new() {
                name = "Exc. Smuggling Augmenter",
                tech = 17,
                multipliers = new() {
                    shield = 0.4f,
                    speed = 0.6f,
                    thrust = 1.0f,
                    turning = 0.8f,
                    capacity = 0.5f,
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
                    tracking = 0.2f,
                    capacity = 0.15f,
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
                    speed = 0.2f,
                    thrust = 0.5f,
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
                    tracking = 1.0f,
                    radar = 0.5f,
                }
            },

            new() {
                name = "Adamanturized Monkey Augmenter",
                tech = 20,
                multipliers = new() {
                    speed = 0.4f,
                    dockingSpeed = 4.0f,
                    thrust = 18.0f,
                    turning = 2.9f,
                }
            },

            new() {
                name = "Adamanturized Patrol Augmenter",
                tech = 20,
                multipliers = new() {
                    radar = 4.0f,
                    visibility = -0.87f,
                    tractorPower = 0.95f,
                }
            },

            new() {
                name = "Adamanturized Racer Augmenter",
                tech = 20,
                multipliers = new() {
                    speed = 1.42f,
                    dockingSpeed = 11.0f,
                    thrust = 1.9f,
                    turning = 0.3f,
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
                    weight = -0.55f,
                    capacity = 1.78f,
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
                    tracking = 1.35f,
                }
            },

            new() {
                name = "Adv. Sup. Monkey Augmenter",
                tech = 20,
                multipliers = new() {
                    thrust = 24.5f,
                    turning = 3.6f,
                }
            },

            new() {
                name = "Adv. Sup. Patrol Augmenter",
                tech = 20,
                multipliers = new() {
                    radar = 9.0f,
                    visibility = -0.87f,
                }
            },

            new() {
                name = "Adv. Sup. Racer Augmenter",
                tech = 20,
                multipliers = new() {
                    speed = 1.27f,
                    dockingSpeed = 11.0f,
                    thrust = 1.9f,
                    turning = 0.4f,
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
                    weight = -0.52f,
                    capacity = 1.65f,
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
                    tracking = 1.0f,
                    radar = 0.5f,
                }
            },

            new() {
                name = "Demented Monkey Augmenter",
                tech = 20,
                multipliers = new() {
                    speed = 0.3f,
                    dockingSpeed = 3.0f,
                    thrust = 18.0f,
                    turning = 2.9f,
                }
            },

            new() {
                name = "Demented Patrol Augmenter",
                tech = 20,
                multipliers = new() {
                    radar = 4.0f,
                    visibility = -0.87f,
                    tractorPower = 0.75f,
                }
            },

            new() {
                name = "Demented Racer Augmenter",
                tech = 20,
                multipliers = new() {
                    speed = 1.29f,
                    dockingSpeed = 11.0f,
                    thrust = 1.9f,
                    turning = 0.3f,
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
                    weight = -0.55f,
                    capacity = 1.65f,
                }
            },

            new() {
                name = "Sup. Artillery Augmenter",
                tech = 20,
                multipliers = new() {
                    damage = 0.8f,
                    firingCooldownDivider = -0.25f,
                    range = 1.1f,
                    tracking = 1.0f,
                    critChance = 0.13f,
                }
            },

            new() {
                name = "Sup. Assassin Augmenter",
                tech = 20,
                multipliers = new() {
                    damage = 0.45f,
                    speed = 0.3f,
                    radar = 2.0f,
                    visibility = -0.71f,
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
                    tracking = -0.33f,
                }
            },

            new() {
                name = "Sup. Defender Augmenter",
                tech = 20,
                multipliers = new() {
                    shield = 1.0f,
                    energyRegen = 0.36f,
                    firingCooldownDivider = 0.6f,
                    turning = 0.4f,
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
                    speed = 0.38f,
                }
            },

            new() {
                name = "Sup. Harrier Augmenter",
                tech = 20,
                multipliers = new() {
                    damage = 0.67f,
                    firingCooldownDivider = 0.55f,
                    range = 0.5f,
                    speed = 0.5f,
                    thrust = 1.6f,
                    turning = -0.33f,
                    visibility = 1.0f,
                }
            },

            new() {
                name = "Sup. Hauling Augmenter",
                tech = 20,
                multipliers = new() {
                    energy = 1.0f,
                    thrust = 2.0f,
                    turning = 0.6f,
                    capacity = 0.9f,
                    inertialDampening = 0.4f,
                    tractorPower = 1.15f,
                }
            },

            new() {
                name = "Sup. Holding Augmenter",
                tech = 20,
                multipliers = new() {
                    energyRegen = 0.65f,
                    weight = -0.46f,
                    capacity = 1.1f,
                    inertialDampening = -0.18f,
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
                    weight = -0.18f,
                }
            },

            new() {
                name = "Sup. Interceptor Augmenter",
                tech = 20,
                multipliers = new() {
                    energy = 0.6f,
                    damage = 0.4f,
                    tracking = 0.8f,
                    speed = 0.7f,
                    thrust = 2.0f,
                    turning = 0.6f,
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
                    speed = 0.36f,
                    thrust = 0.6f,
                    turning = 0.6f,
                    visibility = 2.0f,
                }
            },

            new() {
                name = "Sup. Marauder Augmenter",
                tech = 20,
                multipliers = new() {
                    damage = 0.9f,
                    speed = 0.4f,
                    thrust = 1.0f,
                    turning = 1.0f,
                    capacity = 0.2f,
                    visibility = -0.33f,
                    resistances = -0.18f,
                }
            },

            new() {
                name = "Sup. Marksman Augmenter",
                tech = 20,
                multipliers = new() {
                    range = 2.65f,
                    tracking = 1.3f,
                }
            },

            new() {
                name = "Sup. Messenger Augmenter",
                tech = 20,
                multipliers = new() {
                    shield = 0.8f,
                    energy = 0.6f,
                    speed = 1.1f,
                    dockingSpeed = 4.0f,
                    thrust = 1.0f,
                    turning = 0.6f,
                    weight = -0.33f,
                }
            },

            new() {
                name = "Sup. Monkey Augmenter",
                tech = 20,
                multipliers = new() {
                    thrust = 22.0f,
                    turning = 3.5f,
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
                    radar = 9.0f,
                    visibility = -0.85f,
                }
            },

            new() {
                name = "Sup. Racer Augmenter",
                tech = 20,
                multipliers = new() {
                    speed = 1.17f,
                    dockingSpeed = 11.0f,
                    thrust = 1.8f,
                    turning = 0.28f,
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
                    speed = 0.2f,
                    hostility = -0.33f,
                    transferencePower = 0.9f,
                }
            },

            new() {
                name = "Sup. Sardine Augmenter",
                tech = 20,
                multipliers = new() {
                    weight = -0.5f,
                    capacity = 1.54f,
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
                    visibility = -0.35f,
                    resistances = 0.21f,
                    critChance = 0.1f,
                }
            },

            new() {
                name = "Sup. Smuggling Augmenter",
                tech = 20,
                multipliers = new() {
                    shield = 0.4f,
                    speed = 0.78f,
                    thrust = 1.0f,
                    turning = 0.8f,
                    capacity = 0.55f,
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
                    tracking = 0.3f,
                    capacity = 0.15f,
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
                    speed = 0.2f,
                    thrust = 0.6f,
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
                    tracking = 1.0f,
                    critChance = 0.15f,
                }
            },

            new() {
                name = "Ult. Assassin Augmenter",
                tech = 22,
                multipliers = new() {
                    damage = 0.5f,
                    speed = 0.31f,
                    radar = 2.0f,
                    visibility = -0.75f,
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
                    tracking = -0.25f,
                }
            },

            new() {
                name = "Ult. Defender Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 1.0f,
                    energyRegen = 0.4f,
                    firingCooldownDivider = 0.6f,
                    turning = 0.4f,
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
                    speed = 0.4f,
                }
            },

            new() {
                name = "Ult. Harrier Augmenter",
                tech = 22,
                multipliers = new() {
                    damage = 0.69f,
                    firingCooldownDivider = 0.6f,
                    range = 0.5f,
                    speed = 0.6f,
                    thrust = 1.6f,
                    turning = -0.33f,
                    visibility = 1.0f,
                }
            },

            new() {
                name = "Ult. Hauling Augmenter",
                tech = 22,
                multipliers = new() {
                    energy = 1.0f,
                    thrust = 2.0f,
                    turning = 0.6f,
                    capacity = 1.0f,
                    inertialDampening = 0.4f,
                    tractorPower = 1.25f,
                }
            },

            new() {
                name = "Ult. Holding Augmenter",
                tech = 22,
                multipliers = new() {
                    energyRegen = 0.65f,
                    weight = -0.46f,
                    capacity = 1.2f,
                    inertialDampening = -0.33f,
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
                    weight = -0.18f,
                    resistances = -0.05f,
                }
            },

            new() {
                name = "Ult. Interceptor Augmenter",
                tech = 22,
                multipliers = new() {
                    energy = 1.0f,
                    damage = 0.45f,
                    tracking = 1.0f,
                    speed = 0.7f,
                    thrust = 2.0f,
                    turning = 0.6f,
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
                    speed = 0.4f,
                    thrust = 0.6f,
                    turning = 0.6f,
                    visibility = 2.0f,
                }
            },

            new() {
                name = "Ult. Marauder Augmenter",
                tech = 22,
                multipliers = new() {
                    damage = 1.0f,
                    speed = 0.42f,
                    thrust = 1.0f,
                    turning = 1.0f,
                    capacity = 0.2f,
                    visibility = -0.33f,
                    resistances = -0.18f,
                }
            },

            new() {
                name = "Ult. Messenger Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 0.8f,
                    energy = 0.8f,
                    speed = 1.15f,
                    dockingSpeed = 6.0f,
                    thrust = 1.0f,
                    turning = 0.6f,
                    weight = -0.46f,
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
                    speed = 0.2f,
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
                    visibility = -0.4f,
                    resistances = 0.24f,
                    critChance = 0.1f,
                }
            },

            new() {
                name = "Ult. Smuggling Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 0.4f,
                    speed = 0.87f,
                    thrust = 1.0f,
                    turning = 0.8f,
                    capacity = 0.6f,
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
                    tracking = 0.3f,
                    capacity = 0.15f,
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
                    speed = 0.2f,
                    thrust = 0.6f,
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
                name = "Divine Wattage Augmenter",
                tech = 21,
                multipliers = new() {
                    shield = 0.4f,
                    energy = 0.2f,
                    energyRegen = 0.3f,
                    energyUseMultiplier = -0.43f,
                    damage = 0.55f,
                    range = 0.5f,
                    visibility = 3.0f,
                }
            },

            new() {
                name = "Hawk Augmenter",
                tech = 21,
                multipliers = new() {
                    shield = 0.7f,
                    energyUseMultiplier = -0.12f,
                    damage = 0.8f,
                    tracking = 0.3f,
                    speed = 0.14f,
                    thrust = 0.6f,
                    turning = 0.3f,
                    radar = 1.0f,
                    visibility = 1.0f,
                    critChance = 0.1f,
                }
            },

            new() {
                name = "Hermes Patrol Augmenter",
                tech = 21,
                multipliers = new() {
                    shieldRegen = 0.3f,
                    speed = 0.4f,
                    dockingSpeed = 2.4f,
                    thrust = 1.1f,
                    radar = 8.0f,
                    visibility = -0.61f,
                }
            },

            new() {
                name = "Invigorating Aphrodite Augmenter",
                tech = 21,
                multipliers = new() {
                    energy = 1.9f,
                    energyRegen = 0.7f,
                    damage = 0.4f,
                    dockingSpeed = 3.0f,
                    thrust = 0.6f,
                    turning = 0.6f,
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
                    dockingSpeed = 2.0f,
                    thrust = -0.26f,
                    turning = -0.1f,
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
                    turning = 0.4f,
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
                    tracking = 2.0f,
                    visibility = -0.34f,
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
                    speed = 0.15f,
                    thrust = -0.18f,
                    turning = -0.33f,
                    capacity = -0.1f,
                    radar = -0.26f,
                    visibility = 2.0f,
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
                    tracking = 0.4f,
                    thrust = -0.18f,
                    turning = -0.33f,
                    capacity = -0.1f,
                    visibility = 2.0f,
                    resistances = 0.3f,
                }
            },

            new() {
                name = "Racing Hermes Augmenter",
                tech = 21,
                multipliers = new() {
                    shieldRegen = 0.5f,
                    speed = 0.6f,
                    dockingSpeed = 12.0f,
                    thrust = 2.6f,
                    turning = 0.38f,
                    visibility = -0.61f,
                }
            },

            new() {
                name = "Raging Aphrodite Augmenter",
                tech = 21,
                multipliers = new() {
                    damage = 0.8f,
                    firingCooldownDivider = 0.8f,
                    dockingSpeed = 3.0f,
                    thrust = 0.6f,
                    turning = 0.6f,
                }
            },

            new() {
                name = "Raging Dionysis Augmenter",
                tech = 21,
                multipliers = new() {
                    shield = 1.0f,
                    damage = 0.65f,
                    firingCooldownDivider = 0.8f,
                    dockingSpeed = 2.0f,
                    thrust = -0.26f,
                    turning = -0.1f,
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
                    thrust = 0.4f,
                    turning = 0.4f,
                    visibility = 1.0f,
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
                    tracking = 0.95f,
                    dockingSpeed = 0.6f,
                    turning = 0.4f,
                    weaponsSlots = 1.0f,
                }
            },

            new() {
                name = "Chronos Augmenter",
                tech = 22,
                multipliers = new() {
                    energy = 0.58f,
                    damage = 0.58f,
                    capacity = 0.58f,
                    tractorPower = 0.58f,
                }
            },

            new() {
                name = "Chronos+ Augmenter",
                tech = 22,
                multipliers = new() {
                    energy = 0.62f,
                    damage = 0.62f,
                    capacity = 0.62f,
                    tractorPower = 0.62f,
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
                    dockingSpeed = 1.0f,
                    thrust = -0.18f,
                    turning = 0.4f,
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
                    dockingSpeed = 12.5f,
                    thrust = 0.72f,
                    turning = 0.4f,
                    weight = -0.61f,
                    capacity = 1.2f,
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
                    projectileVelocity = 0.5f,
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
                    visibility = -0.5f,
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
                    thrust = 1.5f,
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
                    capacity = 0.4f,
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
                    visibility = 4.0f,
                    resistances = 0.4f,
                    inertialDampening = -0.53f,
                    weaponHold = 0.5f,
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
                    capacity = 0.09f,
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
                    inertialDampening = -0.33f,
                }
            },

            new() {
                name = "Rhea Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 0.64f,
                    energyUseMultiplier = -0.48f,
                    speed = 0.64f,
                    turning = 0.64f,
                    radar = 0.64f,
                }
            },

            new() {
                name = "Rhea+ Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 0.74f,
                    energyUseMultiplier = -0.48f,
                    speed = 0.74f,
                    turning = 0.74f,
                    radar = 0.74f,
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
                    tracking = 0.6f,
                }
            },

            new() {
                name = "Badger Charisma Augmenter",
                tech = 23,
                multipliers = new() {
                    shield = 0.69f,
                    shieldRegen = 0.69f,
                    energyUseMultiplier = 0.69f,
                    thrust = 0.69f,
                    weight = -0.69f,
                    capacity = 0.69f,
                    visibility = 0.69f,
                    hostility = 0.69f,
                    resistances = 0.28f,
                    weaponsSlots = -1.0f,
                }
            },

            

            new() {
                name = "Ultimate Art of Commanding Augmenter",
                tech = 22,
                multipliers = new() {
                    shield = 1.0f,
                    energy = 1.2f,
                    energyRegen = 0.7f,
                    thrust = 0.6f,
                    capacity = 0.4f,
                    radar = 0.8f,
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
                    weaponHold = 0.5f,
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
                    speed = 0.1f,
                    capacity = 0.1f,
                    resistances = 0.1f,
                    tractorRange = 0.2f,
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
                    speed = 0.4f,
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
                    capacity = 0.1f,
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
                    tracking = 0.5f,
                    radar = 0.8f,
                    visibility = -0.5f,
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
                    speed = 0.09f,
                    radar = 1.0f,
                    visibility = -0.67f,
                    critChance = 0.2f,
                    critDamage = 1.0f,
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
                    speed = 0.12f,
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
                    tracking = 0.24f,
                    speed = 0.35f,
                    turning = 0.22f,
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
                    speed = 0.2f,
                    radar = 2.0f,
                    visibility = -0.56f,
                    critChance = -0.16f,
                    critDamage = 1.5f,
                }
            },

            new() {
                name = "Cunning of Hermes+ Augmenter",
                tech = 21,
                multipliers = new() {
                    damage = 0.45f,
                    speed = 0.2f,
                    radar = 2.0f,
                    visibility = -0.56f,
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
                    tracking = -0.3f,
                    capacity = 0.5f,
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
                    visibility = -0.72f,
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
                    speed = 0.2f,
                    capacity = 0.2f,
                }
            },

            new() {
                name = "Hephaestus' Skin Augmenter",
                tech = 21,
                multipliers = new() {
                    capacity = 0.2f,
                    resistances = 0.7f,
                }
            },

            new() {
                name = "Hermes Swiftness Augmenter",
                tech = 21,
                multipliers = new() {
                    speed = 1.5f,
                    visibility = -0.4f,
                }
            },

            new() {
                name = "Jovian Augmenter",
                tech = 21,
                multipliers = new() {
                    shield = 0.5f,
                    shieldRegen = 0.5f,
                    energy = 0.5f,
                    visibility = -0.79f,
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
                    speed = -0.2f,
                    capacity = 0.4f,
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
                    speed = -0.22f,
                    capacity = 0.45f,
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
                    visibility = -0.72f,
                }
            },

            new() {
                name = "Poseidon's Defensive Mode Augmenter",
                tech = 21,
                multipliers = new() {
                    shield = 1.3f,
                    shieldRegen = 1.2f,
                    radar = 0.7f,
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
                    thrust = 0.4f,
                    tractorPower = 0.4f,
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
                    thrust = 0.4f,
                    tractorPower = 0.4f,
                }
            },

            new() {
                name = "War Chant of Ares Augmenter",
                tech = 21,
                multipliers = new() {
                    energyRegen = 0.45f,
                    damage = 0.9f,
                    range = 0.2f,
                    speed = 0.2f,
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
                    speed = 0.33f,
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
                    capacity = 0.3f,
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
                    capacity = 0.3f,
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
                    speed = 0.44f,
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
                    speed = 0.3f,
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
                    thrust = 0.34f,
                    turning = 0.34f,
                    resistances = 0.34f,
                }
            },

            new() {
                name = "Zombie Bunny Augmenter",
                tech = 21,
                multipliers = new() {
                    shieldRegen = 0.44f,
                    damage = 0.44f,
                    thrust = 0.44f,
                    turning = 0.44f,
                    resistances = 0.44f,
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
                    speed = 0.25f,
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
                    tracking = 1.0f,
                    speed = 0.25f,
                    thrust = 1.5f,
                    turning = 1.0f,
                    visibility = -0.75f,
                    critChance = 0.15f,
                    critDamage = 1.2f,
                    weaponHold = 1.0f,
                }
            },

            new() {
                name = "Isvasa Sattva",
                tech = 22,
                multipliers = new() {
                    shieldRegen = 0.8f,
                    energyRegen = 0.8f,
                    energyUseMultiplier = -0.1f,
                    tracking = -0.6f,
                    radar = 2.0f,
                    visibility = 2.0f,
                    multifiring = 100.0f,
                }
            },

            new() {
                name = "Janayitri Zavas",
                tech = 22,
                multipliers = new() {
                    shieldRegen = 0.8f,
                    energyRegen = 0.8f,
                    range = 0.8f,
                    speed = 0.08f,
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
                    speed = 0.08f,
                    visibility = -0.34f,
                }
            },

            new() {
                name = "Raurava Bhava",
                tech = 22,
                multipliers = new() {
                    shield = 2.0f,
                    damage = 1.0f,
                    firingCooldownDivider = -0.4f,
                    speed = -0.1f,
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
                    speed = 0.1f,
                    thrust = 0.7f,
                    resistances = 0.15f,
                    tractorPower = 0.4f,
                }
            },

            new() {
                name = "Samdita Sattva",
                tech = 22,
                multipliers = new() {
                    shieldRegen = 0.8f,
                    energyRegen = 0.8f,
                    damage = 0.25f,
                    speed = 0.12f,
                    visibility = -0.56f,
                }
            },

            new() {
                name = "Samgrahaka Bhava",
                tech = 22,
                multipliers = new() {
                    shieldRegen = 0.6f,
                    energyRegen = 0.6f,
                    range = 0.6f,
                    speed = 0.06f,
                    capacity = 0.06f,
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
                    speed = 0.1f,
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
                    capacity = 0.43f,
                    resistances = 0.1f,
                }
            },

            new() {
                name = "Zarkara Sattva",
                tech = 22,
                multipliers = new() {
                    damage = 0.7f,
                    firingCooldownDivider = 0.8f,
                    thrust = 1.0f,
                    turning = 0.4f,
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
                    speed = 0.1f,
                    thrust = 0.5f,
                    turning = 0.5f,
                    transferencePower = 0.75f,
                }
            },

            new() {
                name = "Twisted Death Augmenter",
                tech = 22,
                multipliers = new() {
                    damage = 0.15f,
                    range = 0.4f,
                    speed = 0.3f,
                    weight = -0.4f,
                    capacity = 0.08f,
                    radar = 0.8f,
                    visibility = -0.85f,
                    resistances = -0.1f,
                    critChance = 0.2f,
                    critDamage = 0.9f,
                    weaponHold = 0.5f,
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
                    thrust = 0.5f,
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
                    tracking = 0.3f,
                    speed = 0.7f,
                    thrust = 1.0f,
                    turning = 0.3f,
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
                    speed = 0.25f,
                    thrust = 0.5f,
                }
            },

            new() {
                name = "Celestial Command Augmenter",
                tech = 23,
                multipliers = new() {
                    shield = -0.2f,
                    energyRegen = 0.5f,
                    speed = 0.5f,
                    thrust = 1.5f,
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
                    speed = 0.38f,
                    thrust = 0.2f,
                    radar = 0.5f,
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
                    tracking = 0.4f,
                    speed = 0.05f,
                    capacity = 0.1f,
                }
            },

            new() {
                name = "Celestial Forge Augmenter",
                tech = 23,
                multipliers = new() {
                    shield = 2.65f,
                    energy = -0.45f,
                    energyUseMultiplier = 0.58f,
                    speed = 0.13f,
                    dockingSpeed = 1.0f,
                    thrust = 0.5f,
                    turning = 0.2f,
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
                    visibility = -0.37f,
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
                    speed = 0.36f,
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
                    capacity = 0.06f,
                    weaponsSlots = -1.0f,
                }
            },

            new() {
                name = "Celestial Restoration Augmenter",
                tech = 23,
                multipliers = new() {
                    energy = 1.0f,
                    energyRegen = 0.6f,
                    range = 0.5f,
                    turning = 0.3f,
                    resistances = 0.3f,
                    transferencePower = 0.38f,
                    tractorRange = 0.3f,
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
                    tracking = 0.2f,
                    radar = 2.0f,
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
                    tracking = -0.18f,
                    turning = 0.22f,
                    capacity = 0.22f,
                    visibility = 1.22f,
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
                    capacity = -0.05f,
                    hostility = 0.5f,
                    resistances = 0.2f,
                    weaponsSlots = -1.0f,
                }
            },

            new() {
                name = "Empyreal Analemma Augmenter",
                tech = 23,
                multipliers = new() {
                    energy = -0.25f,
                    energyRegen = 0.34f,
                    speed = 0.28f,
                    thrust = 4.0f,
                    turning = 0.75f,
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
                    tracking = 0.5f,
                    thrust = -0.16f,
                    turning = -0.3f,
                    capacity = -0.25f,
                    visibility = -0.3f,
                    transferencePower = 0.3f,
                    tractorPower = 0.3f,
                    weaponsSlots = 1.0f,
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
                    tracking = 0.33f,
                    speed = 0.3f,
                    radar = 0.5f,
                    projectileVelocity = 0.33f,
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
                    speed = 0.7f,
                    thrust = 0.75f,
                    capacity = 0.19f,
                    radar = 0.5f,
                    visibility = 0.75f,
                }
            },

            new() {
                name = "Empyreal Estelle Augmenter",
                tech = 23,
                multipliers = new() {
                    shield = 2.0f,
                    shieldRegen = 0.15f,
                    range = 0.46f,
                    thrust = 2.0f,
                    turning = -0.1f,
                    weight = -0.5f,
                    resistances = 0.21f,
                    projectileVelocity = 0.2f,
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
                    speed = 0.18f,
                    thrust = 0.55f,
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
                    speed = 0.13f,
                    hostility = 0.25f,
                    weaponsSlots = -1.0f,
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
                    tracking = 0.6f,
                    dockingSpeed = 1.0f,
                    capacity = 0.13f,
                    inertialDampening = -0.3f,
                    weaponsSlots = 5.0f,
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
                    tracking = 0.5f,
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
                    radar = 5.0f,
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
                    weaponsSlots = -3.0f,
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
                    tracking = 0.75f,
                    capacity = 0.15f,
                    critChance = 0.2f,
                    critDamage = 1.0f,
                    weaponsSlots = -1.0f,
                }
            },

            new() {
                name = "Cybernetic Gonzales Augmenter",
                tech = 23,
                multipliers = new() {
                    shield = 1.15f,
                    energyUseMultiplier = -0.2f,
                    damage = 0.2f,
                    range = 0.4f,
                    tracking = 0.6f,
                    speed = 0.3f, 
                    thrust = -0.325f,
                    turning = -0.325f,
                    critChance = 0.1f,
                    critDamage = 0.88f,
                }
            },
            new() {
                name = "Angre's Modifications",
                tech = 23,
                multipliers = new() {
                    shield = 0.62f,
                    energyUseMultiplier = 0.18f,
                    damage = 0.78f,
                    resistances = 0.23f,
                    critChance = 0.18f,
                    critDamage = 0.78f,
                    weaponsSlots = 2f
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
                    capacity = 0.1f,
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
                    capacity = 0.13f,
                    resistances = 0.16f,
                    critChance = 0.12f,
                    weaponsSlots = 2.0f,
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
                    weaponsSlots = 1.0f,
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
                    thrust = 0.3f,
                    turning = 0.3f,
                    transferencePower = 0.2f,
                    weaponsSlots = -1.0f,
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
                    tracking = 0.5f,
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
                    radar = 0.4f,
                    critDamage = 1.1f,
                    speed = -30.0f,
                }
            },

            new() {
                name = "Lustrous Mass Despoliation Augmenter",
                tech = 23,
                multipliers = new() {
                    damage = 0.8f,
                    firingCooldownDivider = 1.55f,
                    tracking = 0.35f,
                    speed = 0.1f,
                    thrust = 0.2f,
                    turning = 0.4f,
                }
            },

            new() {
                name = "Lustrous Preposterous Fusillade Augmenter",
                tech = 23,
                multipliers = new() {
                    energyRegen = 0.7f,
                    energyUseMultiplier = -0.35f,
                    damage = 0.2f,
                    speed = 0.3f,
                    radar = 0.6f,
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
                    tracking = 0.57f,
                    weight = 2.0f,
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
                    radar = 0.3f,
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
                    capacity = 0.13f,
                    resistances = 0.14f,
                }
            },

            new() {
                name = "Aberrant Ordnance Augmenter",
                tech = 23,
                multipliers = new() {
                    damage = 0.9f,
                    range = 0.6f,
                    tracking = 1.2f,
                    critChance = 0.2f,
                    projectileVelocity = 0.25f,
                }
            },

            new() {
                name = "Aberrant Spearhead Augmenter",
                tech = 23,
                multipliers = new() {
                    shield = 0.9f,
                    energyRegen = 0.5f,
                    firingCooldownDivider = 0.5f,
                    speed = 0.3f,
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
                    speed = 0.5f,
                    radar = 1.0f,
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
                    thrust = 0.33f,
                    visibility = 0.5f,
                }
            },

            new() {
                name = "Junior Operative's Cosmic Symmetry Augmenter",
                tech = 20,
                multipliers = new() {
                    energy = 3.0f,
                    damage = 0.33f,
                    firingCooldownDivider = 0.66f,
                    speed = 0.33f,
                    thrust = 0.6f,
                    turning = 0.33f,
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
                    capacity = 0.05f,
                }
            },

            new() {
                name = "Junior Operative's Stalking Tracker Augmenter",
                tech = 20,
                multipliers = new() {
                    damage = 0.76f,
                    firingCooldownDivider = -0.35f,
                    range = 0.4f,
                    tracking = 1.2f,
                    capacity = 0.21f,
                    radar = 0.5f,
                    visibility = -0.55f,
                    critChance = 0.15f,
                    projectileVelocity = -0.2f,
                    weaponsSlots = 1.0f,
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
                    thrust = 0.33f,
                    visibility = 0.5f,
                }
            },

            new() {
                name = "Operative's Cosmic Symmetry Augmenter",
                tech = 23,
                multipliers = new() {
                    energy = 3.0f,
                    damage = 0.33f,
                    firingCooldownDivider = 0.66f,
                    speed = 0.33f,
                    thrust = 0.6f,
                    turning = 0.33f,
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
                    capacity = 0.05f,
                }
            },

            new() {
                name = "Operative's Stalking Tracker Augmenter",
                tech = 23,
                multipliers = new() {
                    damage = 0.76f,
                    firingCooldownDivider = -0.17f,
                    range = 0.4f,
                    tracking = 1.2f,
                    capacity = 0.21f,
                    radar = 0.5f,
                    visibility = -0.55f,
                    critChance = 0.15f,
                    projectileVelocity = -0.2f,
                    weaponsSlots = 1.0f,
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
                    speed = 0.13f,
                    turning = -0.33f,
                    capacity = 0.1f,
                    resistances = 0.55f,
                    transferencePower = 0.45f,
                    weaponsSlots = -2.0f,
                }
            },

            new() {
                name = "Phased Fortification Augmenter",
                tech = 23,
                multipliers = new() {
                    shield = -0.33f,
                    energyRegen = 0.8f,
                    energyUseMultiplier = -0.33f,
                    speed = -0.33f,
                    thrust = 0.6f,
                    turning = 0.2f,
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
                    tracking = 0.38f,
                    weight = 1.0f,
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
                    tracking = 0.75f,
                    capacity = 0.27f,
                    radar = 1.0f,
                    critDamage = -0.25f,
                    projectileVelocity = 0.75f,
                    multifiring = 100.0f,
                }
            },

                    };
        public static List<Expander> expanders = new() {
            
            new Expander() {
                name = "Dark Maelstrom's Closet",
                tech = 21,
                size = 25,
                hull = 220,
                multipliers = new() {
                    critResist = 0.03f,
                    transferenceEfficiency = 0.1f,
                }
            },

            new Expander() {
                name = "External Double Weapon Mount",
                tech = 21,
                size = 10,
                hull = 70,
                multipliers = new() {
                    resistances = -0.04f,
                }
            },

            new Expander() {
                name = "Hephaestus Coppersmith Expander",
                tech = 21,
                size = 16,
                hull = 190,
                multipliers = new() {
                    resistances = 0.03f,
                }
            },

            new Expander() {
                name = "Hephaestus Expander",
                tech = 21,
                size = 10,
                hull = 150,
                multipliers = new() {
                    resistances = 0.01f,
                }
            },

            new Expander() {
                name = "Hybridized Demon Expansion",
                tech = 21,
                size = 16,
                hull = 220,
                multipliers = new() {
                    speed = -0.04f,
                    capacity = 0.05f,
                }
            },

            new Expander() {
                name = "Hydra Head",
                tech = 21,
                size = 16,
                hull = 130,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Expander() {
                name = "Poseidon Expander",
                tech = 21,
                size = 10,
                hull = 160,
                multipliers = new() {
                    energy = 0.1f,
                }
            },

            new Expander() {
                name = "Poseidon Hippios Expander",
                tech = 21,
                size = 16,
                hull = 220,
                multipliers = new() {
                    energy = 0.2f,
                }
            },

            new Expander() {
                name = "Zebucargo Bay",
                tech = 21,
                size = 25,
                hull = 290,
                multipliers = new() {
                    weight = 0.01f,
                }
            },

            new Expander() {
                name = "Zeus Expander",
                tech = 21,
                size = 10,
                hull = 120,
                multipliers = new() {
                    energyRegen = 0.05f,
                }
            },

            new Expander() {
                name = "Zeus Olympios Expander",
                tech = 21,
                size = 16,
                hull = 150,
                multipliers = new() {
                    energyRegen = 0.1f,
                }
            },

            new Expander() {
                name = "Battle Pods",
                tech = 22,
                size = 10,
                hull = 40,
                multipliers = new() {
                    damage = 0.1f,
                    resistances = 0.01f,
                }
            },

            new Expander() {
                name = "Dhatri Prasrti",
                tech = 22,
                size = 16,
                hull = 210,
                multipliers = new() {
                    speed = 0.03f,
                    capacity = 0.03f,
                }
            },

            new Expander() {
                name = "Divine Cargobay",
                tech = 22,
                size = 16,
                hull = 170,
                multipliers = new() {
                    capacity = 0.1f,
                }
            },

            new Expander() {
                name = "Divine Hull Expansion",
                tech = 22,
                size = 16,
                hull = 240,
                multipliers = new() {
                    weight = -0.02f,
                    capacity = 0.03f,
                }
            },

            new Expander() {
                name = "Fractalized Hollowed Wing Expansions",
                tech = 22,
                size = 25,
                hull = 290,
                multipliers = new() {
                    turning = -0.15f,
                    resistances = 0.03f,
                }
            },

            new Expander() {
                name = "Heavy Armored Pockets",
                tech = 22,
                size = 25,
                hull = 130,
                multipliers = new() {
                    resistances = 0.1f,
                }
            },

            new Expander() {
                name = "Hollowed Wing Expansions",
                tech = 22,
                size = 16,
                hull = 280,
                multipliers = new() {
                    turning = -0.25f,
                }
            },

            new Expander() {
                name = "Janayitri Prasrti",
                tech = 22,
                size = 16,
                hull = 160,
                multipliers = new() {
                    speed = 0.03f,
                    capacity = 0.08f,
                }
            },

            new Expander() {
                name = "Syut'atiguru Prasrti",
                tech = 22,
                size = 10,
                hull = 130,
                multipliers = new() {
                    speed = 0.03f,
                }
            },

            new Expander() {
                name = "Syut'atiguru Punarjata",
                tech = 22,
                size = 16,
                hull = 190,
                multipliers = new() {
                    energyRegen = 0.03f,
                }
            },

            new Expander() {
                name = "Transcendental Broom Closet",
                tech = 22,
                size = 16,
                hull = 290,
                multipliers = new() {
                    weight = 0.05f,
                }
            },

            new Expander() {
                name = "Ultimate Demon Expansion",
                tech = 22,
                size = 16,
                hull = 220,
                multipliers = new() {
                    speed = -0.02f,
                    capacity = 0.07f,
                }
            },

            new Expander() {
                name = "Empyreal Vault",
                tech = 23,
                size = 25,
                hull = 320,
                multipliers = new() {
                    energyUseMultiplier = -0.03f,
                    tracking = -0.05f,
                    weight = 0.03f,
                }
            },

            new Expander() {
                name = "GJK-2000 Hull Expander",
                tech = 23,
                size = 16,
                hull = 100,
                multipliers = new() {
                    speed = 0.15f,
                }
            },

            new Expander() {
                name = "Gladiator's Chamber",
                tech = 23,
                size = 16,
                hull = 190,
                multipliers = new() {
                    critChance = 0.07f,
                }
            },

            new Expander() {
                name = "POM-600 Hull Expander",
                tech = 23,
                size = 25,
                hull = 340,
                multipliers = new() {
                    // Add appropriate multipliers here
                }
            },

            new Expander() {
                name = "Puzzling Partition",
                tech = 23,
                size = 16,
                hull = 200,
                multipliers = new() {
                    turning = 0.15f,
                    weight = -0.1f,
                }
            },

            new Expander() {
                name = "Quantum Compartment",
                tech = 23,
                size = 25,
                hull = 210,
                multipliers = new() {
                    capacity = 0.1f,
                }
            },


                    };


    }
}
