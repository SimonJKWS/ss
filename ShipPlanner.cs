using System;
using System.Diagnostics;
using static System.Reflection.Metadata.BlobBuilder;
using static ssbot_6_cs.ItemDatabase;
using static ssbot_6_cs.ItemDatabase.Multipliers;
using static ssbot_6_cs.ShipPlanner;
using static ssbot_6_cs.ShipPlanner.Candidate;
using System.Collections.Generic;
using System.Linq;

namespace ssbot_6_cs
{
    internal partial class ShipPlanner
    {
        public struct Stats
        {
            // --- Core Stats ---
            public float shield;
            public float shieldRegen;
            public float energy;
            public float energyRegen;

            // these get shown in “Misc”
            public float additionalEnergyRegen;
            public float passiveEnergyDrain;
            public float energyUseMultiplier;

            // --- Weapon Stats ---
            public float dps;
            public float critDps;
            public float sustainableDps;
            public float hps;
            public float sustainableHps;
            public float critChance;
            public float critDamage;
            public float firingCooldownDivider;  // your ‘rate of fire’ value
            public float range;
            public float firingRate;

            // --- Mobility Stats ---
            public float capacity;
            public float speed;
            public float thrust;
            public float turning;
            public float weight;
            public float visibility;

            // --- Defense Stats ---
            public float resistances;
            public float tracking;
            public float radar;
            public float hostility;
            public float inertialDampening;

            // --- Transference Stats ---
            public float transferencePower;
            public float transferenceEfficiency;

            public List<ItemDatabase.Weapon> finalWeaponStats;


        }

        #region SETUP
        public List<ItemDatabase.Weapon> inputWeapons = new();

        public float scoreValue_shield = 0;
        public float scoreValue_shieldRegen = 0;
        public float scoreValue_dps = 0;
        public float scoreValue_sustainableDps = 0;
        public float scoreValue_resist = 0;
        public float scoreValue_elec = 0;
        public float scoreValue_hostility = 0;
        public float scoreValue_energy = 0;
        public float scoreValue_range = 0;
        public float scoreValue_critChance = 0;
        public float scoreValue_critDamage = 0;
        public List<float> GetAllScores()
        {
            return new List<float> {
                scoreValue_shield,
                scoreValue_shieldRegen,
                scoreValue_dps,
                scoreValue_sustainableDps,
                scoreValue_resist,
                scoreValue_elec,
                scoreValue_hostility,
                scoreValue_energy,
                scoreValue_range,
                scoreValue_critChance,
                scoreValue_critDamage
            };
        }

        public int maxShipTech = 99;
        public int minShipTech = 20;
        public int minItemTech = 0;
        public int minAugTech = 0;
        public float minWeaponSustainability = 30f; // in seconds
        public float minElecRegen = 1f;
        public float additionalElec = 115;
        public float additionalDPSStat = 0;
        public float rangeFromZen = 700;
        public int augTweaking = 10; // +0.5% agu per level
        public int impTweaking = 5; // +1% aug per level

        public int GeneticPopulationSize { get; set; } = 1000;
        public int GeneticGenerations { get; set; } = 1000;
        public float GeneticCrossoverRate { get; set; } = 0.7f;
        public float GeneticMutationRate { get; set; } = 0.1f;

        public List<CharacterClass> classes = new();
        public List<ItemDatabase.Ship> ships = new();
        public List<ItemDatabase.Shield> shields = new();
        public List<ItemDatabase.Energy> energies = new();
        public List<ItemDatabase.Engine> engines = new();
        public List<ItemDatabase.Capacitor> capacitors = new();
        public List<ItemDatabase.ShieldCharger> chargers = new();
        public List<ItemDatabase.Overloader> overloaders = new();
        public List<ItemDatabase.Radar> radars = new();
        public List<ItemDatabase.Cloak> cloaks = new();
        public List<ItemDatabase.Augmenter> augmenters = new();

        #endregion
        private int runningMode = 0;
        private bool cancel = false;
        private long possibleCombinations;
        private long thisIteration;
        private long startTimestamp;
        public CharacterClass AllowedClass { get; set; }
        BuildGeneticAlgorithm ga;


        public void UpdateViableItems()
        {
            ships = ItemDatabase.ships.Where(s => s.tech >= minShipTech && s.tech <= maxShipTech).ToList();
            shields = ItemDatabase.shields.Where(s => s.tech >= minItemTech).ToList();
            energies = ItemDatabase.energies.Where(s => s.tech >= minItemTech).ToList();
            engines = ItemDatabase.engines.Where(s => s.tech >= minItemTech).ToList();
            capacitors = ItemDatabase.capacitors.Where(s => s.tech >= minItemTech).ToList();
            overloaders = ItemDatabase.overloaders.Where(s => s.tech >= minItemTech).ToList();
            chargers = ItemDatabase.shieldchargers.Where(s => s.tech >= minItemTech).ToList();
            radars = ItemDatabase.radars.Where(s => s.tech >= minItemTech).ToList();
            cloaks = ItemDatabase.cloaks.Where(s => s.tech >= minItemTech).ToList();
            augmenters = ItemDatabase.augmenters.Where(s => s.tech >= minAugTech && s.tech <= maxShipTech).ToList();

            shields = ItemDatabase.FilterItems(
                shields,
                new() {
                    (s => s.bank, true),
                    (s => s.regen, true),
                },
                2, false
            );
            energies = ItemDatabase.FilterItems(
                energies,
                new() {
                    (s => s.bank, true),
                    (s => s.regen, true),
                },
                2, false
            );
            engines = ItemDatabase.FilterItems(
                engines,
                new()
                {

                },
                2, false
            );
            capacitors = ItemDatabase.FilterItems(
                capacitors,
                new() {
                    (s => s.shieldBank, true),
                    (s => s.energyBank, true),
                },
                2, false
            );
            chargers = ItemDatabase.FilterItems(
                chargers,
                new() {
                    (s => s.regen, true),
                },
                2, false
            );
            radars = ItemDatabase.FilterItems(
                radars,
                new()
                {

                },
                2, false
            );
            cloaks = ItemDatabase.FilterItems(
                cloaks,
                new()
                {
                },
                2, false
            );

        }

        public long GetPossibleCombinations()
        {
            long total = 0;

            foreach (var ship in ships)
            {
                int augSlots = ship.augSlots;

                // Avoid Math.Pow with 0 augs — treat as 1 combo
                long augCombos = augSlots > 0
                    ? (long)Math.Pow(augmenters.Count, augSlots)
                    : 1;

                long combosForShip =
                    shields.Count *
                    energies.Count *
                    engines.Count *
                    capacitors.Count *
                    overloaders.Count *
                    chargers.Count *
                    radars.Count *
                    cloaks.Count *
                    augCombos;

                total += combosForShip;
            }

            possibleCombinations = total;
            return total;
        }

        public class Build
        {
            public Stats stats;
            public ItemDatabase.Multipliers totalMultipliers = new();
            public Dictionary<string, float> RawMultipliers { get; } = new Dictionary<string, float>();
            public CharacterClass? _class;
            private List<ItemDatabase.Weapon> weapons = new();
            public ItemDatabase.Ship? ship;
            public ItemDatabase.Shield? shield;
            public ItemDatabase.Shield? shield2;
            public ItemDatabase.Energy? energy;
            public ItemDatabase.Energy? energy2;
            public ItemDatabase.Engine? engine;
            public ItemDatabase.Engine? engine2;
            public ItemDatabase.Capacitor? capacitor;
            public ItemDatabase.Capacitor? capacitor2;
            public ItemDatabase.Overloader? overloader;
            public ItemDatabase.Overloader? overloader2;
            public ItemDatabase.Expander? expander;
            public ItemDatabase.Expander? expander2;
            public ItemDatabase.ShieldCharger? charger;
            public ItemDatabase.ShieldCharger? charger2;
            public ItemDatabase.Radar? radar;
            public ItemDatabase.Cloak? cloak;
            public ItemDatabase.Augmenter? augmenter1;
            public ItemDatabase.Augmenter? augmenter2;
            public ItemDatabase.Augmenter? augmenter3;
            public ItemDatabase.Augmenter? augmenter4;
            public ItemDatabase.Augmenter? augmenter5;
            public ItemDatabase.Augmenter? augmenter6;


            public void AddWeapon(ItemDatabase.Weapon w)
            {
                if (w != null) weapons.Add(w);
            }

            public IReadOnlyList<ItemDatabase.Weapon> Weapons => weapons;


            public struct ItemSlots
            {
                public int shieldSlots;
                public int energySlots;
                public int capacitorSlots;
                public ItemSlots() { }
                public static ItemSlots One => new ItemSlots()
                {
                    shieldSlots = 1,
                    energySlots = 1,
                    capacitorSlots = 1,
                };
            }
            public ItemSlots itemSlots = ItemSlots.One;

            public double score;
            public void SumMultipliers(ShipPlanner plannerSettings)
            {
                // 1) Reset
                totalMultipliers = new ItemDatabase.Multipliers();
                RawMultipliers.Clear();

                float augTweaking = plannerSettings.augTweaking * 0.005f
                                 + plannerSettings.impTweaking * 0.01f;

                // 2) All equipped gear (including augmenters)
                var items = new ItemDatabase.ItemData[]
                {
        ship, shield, shield2,
        energy, energy2,
        engine, engine2,
        capacitor, capacitor2,
        charger, charger2,
        radar, cloak,
        expander, expander2,
        overloader, overloader2,
        augmenter1, augmenter2, augmenter3,
        augmenter4, augmenter5, augmenter6
                };

                // 3) Reflect over each stat (field) in your Multipliers struct
                var fields = typeof(ItemDatabase.Multipliers).GetFields();
                foreach (var field in fields)
                {
                    // 3a) Sum all gear/augmenter **additives** into fsum
                    float fsum = 0f;

                    //   – Augmenters (with “augTweaking”)
                    foreach (var it in items)
                        if (it is ItemDatabase.Augmenter aug && aug.hasAnyMultipiers)
                        {
                            var augMult = (ItemDatabase.Multipliers.Multiplier)field.GetValue(aug.multipliers);
                            foreach (var add in augMult.additive ?? Enumerable.Empty<float>())
                            {
                                float tweaked = add >= 0
                                    ? add * (1 + augTweaking) + 1
                                    : (1 - -add) / (1 + (-add * augTweaking));
                                float factor = tweaked >= 1 ? tweaked - 1 : -1f / tweaked + 1;
                                fsum += factor;
                            }
                        }

                    //   – Regular items (positive adds raw; negative goes through n→b transform)
                    foreach (var it in items)
                        if (it != null
                         && !(it is ItemDatabase.Augmenter)
                         && it.hasAnyMultipiers)
                        {
                            var itemMult = (ItemDatabase.Multipliers.Multiplier)field.GetValue(it.multipliers);

                            foreach (var add in itemMult.additive ?? Enumerable.Empty<float>())
                            {
                                if (add >= 0f)
                                {
                                    // positive bonuses still add directly
                                    fsum += add;
                                }
                                else
                                {
                                    // negative bonuses get turned into a stronger penalty:
                                    // same formula as for augmenters but no augTweaking
                                    float tweaked = 1f - (-add);
                                    float factor = tweaked >= 1f
                                        ? tweaked - 1f
                                        : -1f / tweaked + 1f;
                                    fsum += factor;
                                }
                            }
                        }

                    // 3b) Convert that additive sum → a base multiplier
                    float bsum = fsum >= 0f
                        ? fsum + 1f
                        : -1f / (fsum - 1f);

                    // 4) NOW fold in **all** skills as pure ×‑factors, **per field**:
                    //    – General skills
                    foreach (var sk in GeneralSkills.All)
                    {
                        var m = (ItemDatabase.Multipliers.Multiplier)
                                    typeof(ItemDatabase.Multipliers)
                                          .GetField(field.Name)
                                          .GetValue(sk.Multipliers);
                        // additive list → (1 + add)
                        foreach (var add in m.additive ?? Enumerable.Empty<float>())
                            bsum *= (1f + add);
                        // any explicit multiplicative list
                        foreach (var mul in m.multiplicative ?? Enumerable.Empty<float>())
                            bsum *= mul;
                    }

                    //    – Class skills (if any)
                    if (_class.HasValue
                     && ship != null
                     && ClassData.All.TryGetValue(_class.Value, out var cd))
                    {
                        foreach (var sk in cd.classSkills)
                        {
                            var m = (ItemDatabase.Multipliers.Multiplier)
                                        typeof(ItemDatabase.Multipliers)
                                              .GetField(field.Name)
                                              .GetValue(sk.GetMultipliers(ship.shipType));
                            foreach (var add in m.additive ?? Enumerable.Empty<float>())
                                bsum *= (1f + add);
                            foreach (var mul in m.multiplicative ?? Enumerable.Empty<float>())
                                bsum *= mul;
                        }
                    }

                    // 5) Record the **final** multiplier for this stat
                    RawMultipliers[field.Name] = bsum;

                    // 6) Store it into totalMultipliers so the rest of your code “just works”
                    var baseMult = (ItemDatabase.Multipliers.Multiplier)field.GetValue(totalMultipliers);
                    baseMult.Multiply(bsum);
                    field.SetValueDirect(__makeref(totalMultipliers), baseMult);
                }
            }
            public void CalculateStats(ShipPlanner plannerSettings)
            {
                // 1) pull out your multipliers
                float shieldMult = totalMultipliers.shield.GetFinalValue();
                float energyMult = totalMultipliers.energy.GetFinalValue();
                float shieldRegenMult = totalMultipliers.shieldRegen.GetFinalValue();
                float energyRegenMult = totalMultipliers.energyRegen.GetFinalValue();
                float energyUseMult = totalMultipliers.energyUseMultiplier.GetFinalValue();
                float damageMult = totalMultipliers.damage.GetFinalValue();
                float rangeMult = totalMultipliers.range.GetFinalValue();
                float cooldownDiv = totalMultipliers.firingCooldownDivider.GetFinalValue();
                float critDamageMult = totalMultipliers.critDamage.GetFinalValue();
                float critMultiplier = totalMultipliers.critChance.GetFinalValue();
                float critBonus = critMultiplier - 1f;          // strip off the implicit “+1.0”  
                float critChance = critBonus;           // 5% base + all your bonuses  
                float transPowerMult = totalMultipliers.transferencePower.GetFinalValue();
                float transEffMult = totalMultipliers.transferenceEfficiency.GetFinalValue();

                // 3) base banks & regens
                float shieldBank = (shield?.bank ?? 0)
                                 + ((itemSlots.shieldSlots >= 2) ? (shield2?.bank ?? 0) : 0);
                float energyBank = (energy?.bank ?? 0)
                                 + ((itemSlots.energySlots >= 2) ? (energy2?.bank ?? 0) : 0);

                float baseShieldRegen = (shield?.regen ?? 0)
                                      + ((itemSlots.shieldSlots >= 2) ? (shield2?.regen ?? 0) : 0);
                float baseEnergyRegen = (energy?.regen ?? 0)
                                      + ((itemSlots.energySlots >= 2) ? (energy2?.regen ?? 0) : 0);

                // 4) apply multiplers to get final shield/energy
                stats.shield = shieldBank * shieldMult
                             + (capacitor?.shieldBank ?? 0);
                stats.energy = energyBank * energyMult
                             + (capacitor?.energyBank ?? 0);

                stats.shieldRegen = baseShieldRegen * shieldRegenMult
                                 + (charger?.regen ?? 0);
                // passive drain from shield charger, cloak, overloader…
                stats.passiveEnergyDrain = (shield?.elec ?? 0)
                                         + (charger?.elec ?? 0)
                                         + (cloak?.elec ?? 0)
                                         + (overloader?.elec ?? 0);
                stats.energyRegen = baseEnergyRegen * energyRegenMult
                                 + plannerSettings.additionalElec
                                 - stats.passiveEnergyDrain;
                stats.additionalEnergyRegen = plannerSettings.additionalElec;
                stats.energyUseMultiplier = energyUseMult;

                // 5) weapon loop (unchanged)
                float bestTotalDps = 0f;
                float bestCritBonusDps = 0f;
                float bestDps = 0, bestSustainDps = 0, bestHps = 0, bestSustainHps = 0;
                float elec = stats.energyRegen;
                foreach (var wdef in plannerSettings.inputWeapons)
                {
                    var w = new ItemDatabase.Weapon(wdef);
                    w.CalculateStats(
                        stats.energyRegen,
                        stats.energy,
                        stats.energyUseMultiplier,
                        rangeMult,
                        damageMult,
                        plannerSettings.additionalDPSStat,
                        cooldownDiv,
                        critDamageMult,
                        critChance,
                        transPowerMult,
                        transEffMult,
                        stats.shieldRegen);

                    // track best DPS/HPS
                    bestHps = MathF.Max(bestHps, w.critHps);
                    bestSustainHps = MathF.Max(bestSustainHps, w.sustainableHps);
                    bestTotalDps = MathF.Max(bestTotalDps, w.dps);
                    bestCritBonusDps = MathF.Max(bestCritBonusDps, w.critDps);
                    bestSustainDps = MathF.Max(bestSustainDps, w.sustainableDps);

                    // **important**: use the weapon’s cappedRange and firingCooldown
                    stats.range = w.cappedRange;          // post‑cap range
                    stats.firingCooldownDivider = 1f / w.firingCooldown; // shots/sec if you still need it
                    stats.firingRate = w.firingCooldown;  // seconds/shot
                }

                // after loop:

                stats.dps = bestTotalDps;
                stats.critDps = bestCritBonusDps;
                stats.sustainableDps = bestSustainDps;
                stats.hps = bestHps;
                stats.sustainableHps = bestSustainHps;

                // 6) everything else is just multiplier × base‐stat

                // capacity: hullSpace + any expanders → × multiplier
                int expHull = (expander?.hull ?? 0)
                            + (expander2?.hull ?? 0);
                float baseCap = ship.hullSpace + expHull;
                stats.capacity = baseCap * totalMultipliers.capacity.GetFinalValue();

                // speed from ship.maxSpeed :contentReference[oaicite:0]{index=0}
                stats.speed = ship.maxSpeed * totalMultipliers.speed.GetFinalValue();

                stats.weight = 8_739_264f;
                // 8) Compute on‑screen thrust as (T / W) * 10 000
                //    where T is your “raw” thrust stat (post‑multiplier)
                float rawThrustStat = ((engine?.thrust ?? 0f)
                                    + (engine2?.thrust ?? 0f))
                                    * totalMultipliers.thrust.GetFinalValue();

                float W = stats.weight;
                float accelPerSec = rawThrustStat / W;      // a = T/W
                stats.thrust = accelPerSec * 10000f;        // display = a * 10 000

                // 9) Compute turning in deg/sec:
                //    revs/sec = (152 × rawTurningStat) / W
                //    deg/sec  = revs/sec × 360
                float rawTurningStat = ((engine?.turn ?? 0f)
                                     + (engine2?.turn ?? 0f))
                                     * totalMultipliers.turning.GetFinalValue();

                float revsPerSec = (152f * rawTurningStat) / stats.weight;
                stats.turning = revsPerSec * 360f;



                // visibility comes from engine.vis + radar.vis + capacitor.vis + cloak.visibilityCloaking :contentReference[oaicite:3]{index=3}
                float baseVis = (capacitor?.vis ?? 0)

                              + (radar?.vis ?? 0);
                stats.visibility = baseVis * totalMultipliers.visibility.GetFinalValue();

                // sensors & defense
                stats.tracking = totalMultipliers.tracking.GetFinalValue();
                stats.radar = (radar?.detection ?? 0) * totalMultipliers.radar.GetFinalValue();
                stats.inertialDampening = totalMultipliers.inertialDampening.GetFinalValue();

                // pure multipliers
                stats.hostility = totalMultipliers.hostility.GetFinalValue();
                stats.resistances = totalMultipliers.resistances.GetFinalValue();

                // transference
                stats.transferencePower = transPowerMult;
                stats.transferenceEfficiency = transEffMult;

                // final crit
                stats.critChance = critChance;
                stats.critDamage = critDamageMult;
            }



            public double GetBuildScore(ShipPlanner plannerSettings)
            {
                if (!IsAcceptableBuild(plannerSettings)) return 0;
                double total = 0;
                total += stats.shield * plannerSettings.scoreValue_shield;
                total += stats.shieldRegen * plannerSettings.scoreValue_shieldRegen;
                total += stats.dps * plannerSettings.scoreValue_dps;
                total += stats.sustainableDps * plannerSettings.scoreValue_sustainableDps;
                total += stats.resistances * plannerSettings.scoreValue_resist;
                total += stats.energyRegen * plannerSettings.scoreValue_elec;
                total += stats.critChance * plannerSettings.scoreValue_critChance;
                total += stats.critDamage * plannerSettings.scoreValue_critDamage;
                total += stats.hostility * plannerSettings.scoreValue_hostility;
                total += stats.energy * plannerSettings.scoreValue_energy;
                return total;
            }
            public bool IsAcceptableBuild(ShipPlanner plannerSettings)
            {
                bool ok = weapons.Count == 0;
                foreach (var weapon in weapons)
                {
                    if (weapon.sustainableFor >= plannerSettings.minWeaponSustainability)
                    {
                        ok = true;
                        break;
                    }
                }
                if (!ok) return false;
                if (plannerSettings.minElecRegen >= stats.energyRegen) return false;
                return true;
            }

            public void SaveToFile(ShipPlanner plannerSettings, string buildName)
            {
                var path = "builds/" + buildName + ".txt";

                if (!Directory.Exists("builds"))
                {
                    Directory.CreateDirectory("builds");
                }
                using (StreamWriter sw = File.CreateText(path))
                {
                    // Write down scores first
                    sw.WriteLine("=== Scores ");
                    sw.WriteLine("Shield score: " + stats.shield * plannerSettings.scoreValue_shield);
                    sw.WriteLine("Shield regen score: " + stats.shieldRegen * plannerSettings.scoreValue_shieldRegen);
                    sw.WriteLine("DPS score: " + stats.dps * plannerSettings.scoreValue_dps);
                    sw.WriteLine("Sustainable DPS score: " + stats.sustainableDps * plannerSettings.scoreValue_sustainableDps);
                    sw.WriteLine("Resistances score: " + stats.resistances * plannerSettings.scoreValue_resist);
                    sw.WriteLine("Energy regen score: " + stats.energyRegen * plannerSettings.scoreValue_elec);
                    // Write down weapons
                    sw.WriteLine("=== Weapons ");
                    foreach (var weapon in weapons)
                    {
                        sw.WriteLine("Weapon: " + weapon.name);
                        sw.WriteLine("DPE: " + weapon.dpe);
                        sw.WriteLine("DPS: " + weapon.dps);
                        sw.WriteLine("Crit DPS: " + weapon.critDps);
                        sw.WriteLine("Sustainable DPS: " + weapon.sustainableDps);
                        sw.WriteLine("HPS: " + weapon.hps);
                        sw.WriteLine("Crit HPS: " + weapon.critHps);
                        sw.WriteLine("Sustainable HPS: " + weapon.sustainableHps);
                    }
                    // Write down stats
                    sw.WriteLine("=== Stats ");
                    sw.WriteLine("Shield: " + stats.shield);
                    sw.WriteLine("Energy: " + stats.energy);
                    sw.WriteLine("Shield regen: " + stats.shieldRegen);
                    sw.WriteLine("Energy regen: " + stats.energyRegen);
                    sw.WriteLine("Passive energy drain: " + stats.passiveEnergyDrain);
                    sw.WriteLine("Energy use multiplier: " + stats.energyUseMultiplier);
                    sw.WriteLine("Hostility: " + stats.hostility);
                    sw.WriteLine("Resistances: " + stats.resistances);
                    sw.WriteLine("DPS: " + stats.dps);
                    sw.WriteLine("Sustainable DPS: " + stats.sustainableDps);
                    sw.WriteLine("HPS: " + stats.hps);
                    sw.WriteLine("Sustainable HPS: " + stats.sustainableHps);
                    sw.WriteLine("Additional energy regen: " + stats.additionalEnergyRegen);
                    sw.WriteLine("Crit chance: " + stats.critChance);
                    sw.WriteLine("Crit damage: " + stats.critDamage);
                    // write down items
                    sw.WriteLine("=== Items ");
                    sw.WriteLine("Ship: " + (ship?.name ?? "N/A"));
                    sw.WriteLine("Shield: " + shield!.name);
                    sw.WriteLine("Energy: " + energy!.name);
                    sw.WriteLine("Engine: " + engine!.name);
                    sw.WriteLine("Capacitor: " + capacitor!.name);
                    sw.WriteLine("Charger: " + charger!.name);
                    sw.WriteLine("Radar: " + radar!.name);
                    sw.WriteLine("Cloak: " + cloak!.name);
                    sw.WriteLine("Augmenter 1: " + augmenter1?.name);
                    sw.WriteLine("Augmenter 2: " + augmenter2?.name);
                    sw.WriteLine("Augmenter 3: " + augmenter3?.name);
                    sw.WriteLine("Augmenter 4: " + augmenter4?.name);
                    sw.WriteLine("Augmenter 5: " + augmenter5?.name);
                    sw.WriteLine("Augmenter 6: " + augmenter6?.name);
                    sw.WriteLine("=== End ");
                }
            }
        }

        #region OLD
        /*
         * private static IEnumerable<object[]> CartesianProduct(object[][] arrays) {
            if (arrays.Any(a => a == null || a.Length == 0))
                yield break;

            int[] indices = new int[arrays.Length];
            object[] combination = new object[arrays.Length];

            while (true) {
                for (int i = 0; i < arrays.Length; i++) {
                    combination[i] = arrays[i][indices[i]];
                }
                yield return combination;

                for (int pos = arrays.Length - 1; pos >= 0; pos--) {
                    if (++indices[pos] < arrays[pos].Length)
                        break;
                    indices[pos] = 0;
                    if (pos == 0)
                        yield break;
                }
            }
        }


         * public async Task<List<Build>> GetBestBuilds(ShipPlanner plannerSettings, int limit) {
            runningMode = 0;
            startTimestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();
            List<Build> ret = new List<Build>();
            thisIteration = 0;

            object[][] arrays = new object[12][];
            arrays[0] = ships.ToArray();
            arrays[1] = shields.ToArray();
            arrays[2] = energies.ToArray();
            arrays[3] = engines.ToArray();
            arrays[4] = capacitors.ToArray();
            arrays[5] = chargers.ToArray();
            arrays[6] = radars.ToArray();
            arrays[7] = cloaks.ToArray();
            arrays[8] = augmenters.ToArray();
            arrays[9] = augmenters.ToArray();
            arrays[10] = augmenters.ToArray();
            arrays[11] = augmenters.ToArray();

            const int delayThreshold = 10000;
            foreach (object[] combination in CartesianProduct(arrays)) {
                thisIteration++;
                if (thisIteration % delayThreshold == 0)
                    await Task.Delay(1);

                var ship = (ItemDatabase.Ship)combination[0];
                var augmenter1 = (ItemDatabase.Augmenter)combination[8];
                var augmenter2 = (ItemDatabase.Augmenter)combination[9];
                var augmenter3 = (ItemDatabase.Augmenter)combination[10];
                var augmenter4 = (ItemDatabase.Augmenter)combination[11];

                int shipTech = ship.tech;
                if (shipTech < augmenter1.tech || shipTech < augmenter2.tech ||
                    shipTech < augmenter3.tech || shipTech < augmenter4.tech)
                    continue;

                var shield = (ItemDatabase.Shield)combination[1];
                var energy = (ItemDatabase.Energy)combination[2];
                var engine = (ItemDatabase.Engine)combination[3];
                var capacitor = (ItemDatabase.Capacitor)combination[4];
                var charger = (ItemDatabase.ShieldCharger)combination[5];
                var radar = (ItemDatabase.Radar)combination[6];
                var cloak = (ItemDatabase.Cloak)combination[7];

                Build build = new Build();
                int augSlots = ship.augSlots;
                if (augSlots >= 1)
                    build.augmenter1 = augmenter1;
                if (augSlots >= 2)
                    build.augmenter2 = augmenter2;
                if (augSlots >= 3)
                    build.augmenter3 = augmenter3;
                if (augSlots >= 4)
                    build.augmenter4 = augmenter4;

                build.ship = ship;
                build.shield = shield;
                build.energy = energy;
                build.engine = engine;
                build.capacitor = capacitor;
                build.charger = charger;
                build.radar = radar;
                build.cloak = cloak;

                build.SumMultipliers();
                build.CalculateStats(this);
                build.score = build.GetBuildScore(this);
                if (!build.IsAcceptableBuild(plannerSettings) || build.score < 0)
                    continue;
                ret.Add(build);
            }

            Program.Log($"GetBestBuild() finished, total evaluated: {thisIteration} out of {possibleCombinations} expected");
            ret.Sort((a, b) => b.score.CompareTo(a.score));
            if (ret.Count > limit)
                ret = ret.GetRange(0, limit);
            return ret;
        }
        */
        #endregion
        public async Task<List<Build>> GetBestBuildsGenetic(ShipPlanner plannerSettings, int limit, IProgress<GAProgressInfo> progress)
        {
            cancel = false;
            bool allZero = true;
            foreach (var score in GetAllScores())
            {
                if (score < 0)
                {
                    Program.Log("Score is negative, aborting");
                    return new List<Build>();
                }
                if (score != 0.0f)
                {
                    allZero = false;
                }
            }
            if (allZero)
            {
                Program.Log("All scores are zero, aborting");
                return new List<Build>();
            }

            runningMode = 1;
            startTimestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();

            int allIndices = Enum.GetValues(typeof(Candidate.GeneType)).Length;
            object[][] arrays = new object[allIndices][];


            arrays[(int)Candidate.GeneType.Ship] = ships.ToArray();
            arrays[(int)Candidate.GeneType.Shield] = shields.ToArray();
            arrays[(int)Candidate.GeneType.Shield2] = shields.ToArray();
            arrays[(int)Candidate.GeneType.Energy] = energies.ToArray();
            arrays[(int)Candidate.GeneType.Energy2] = energies.ToArray();
            arrays[(int)Candidate.GeneType.Engine] = engines.ToArray();
            arrays[(int)Candidate.GeneType.Overloader] = overloaders.ToArray();
            arrays[(int)Candidate.GeneType.Capacitor] = capacitors.ToArray();
            arrays[(int)Candidate.GeneType.Capacitor2] = capacitors.ToArray();
            arrays[(int)Candidate.GeneType.Charger] = chargers.ToArray();
            arrays[(int)Candidate.GeneType.Radar] = radars.ToArray();
            arrays[(int)Candidate.GeneType.Cloak] = cloaks.ToArray();
            arrays[(int)Candidate.GeneType.Augmenter1] = augmenters.ToArray();
            arrays[(int)Candidate.GeneType.Augmenter2] = augmenters.ToArray();
            arrays[(int)Candidate.GeneType.Augmenter3] = augmenters.ToArray();
            arrays[(int)Candidate.GeneType.Augmenter4] = augmenters.ToArray();

            // ← INSERT DEBUG LOOP HERE:
            foreach (var gt in Enum.GetValues(typeof(Candidate.GeneType)).Cast<Candidate.GeneType>())
            {
                var list = arrays[(int)gt];
                Debug.WriteLine($"{gt} → {list.Length} items");
            }

            ga = new BuildGeneticAlgorithm(arrays, this);
            ga.PopulationSize = plannerSettings.GeneticPopulationSize;
            ga.Generations = plannerSettings.GeneticGenerations;
            ga.CrossoverRate = plannerSettings.GeneticCrossoverRate;
            ga.MutationRate = plannerSettings.GeneticMutationRate;

            return await ga.Run(limit, progress);
        }

        public float GetIterationSpeed()
        {
            long now = DateTimeOffset.Now.ToUnixTimeMilliseconds();
            long elapsed = now - startTimestamp;
            if (runningMode == 0)
            {
                return thisIteration / (elapsed / 1000f);
            }
            else if (runningMode == 1)
            {
                return ga.currentGeneration / (elapsed / 1000f);
            }
            return 0;
        }

        public float GetRemainingTimeSeconds()
        {
            if (runningMode == 0)
            {
                return (possibleCombinations - thisIteration) / GetIterationSpeed();
            }
            else if (runningMode == 1)
            {
                return (ga.Generations - ga.currentGeneration) / GetIterationSpeed();
            }
            return 0;
        }

        public string GetProgressString()
        {
            double current = 0;
            double total = 1;
            float percent = 0;
            float speed = 0;
            float time = 0;
            if (runningMode == 0)
            {
                //return $"{thisIteration}/{possibleCombinations} ({(thisIteration / (float)possibleCombinations) * 100}%), {GetIterationSpeed()} iterations/s, {GetRemainingTimeSeconds()}s remaining";
                current = thisIteration;
                total = possibleCombinations;
                percent = (float)(current / total) * 100;
                speed = GetIterationSpeed();
                time = GetRemainingTimeSeconds();
            }
            else if (runningMode == 1)
            {
                //return $"{ga.currentGeneration}/{ga.Generations} ({(ga.currentGeneration / (float)ga.Generations) * 100}%), {GetIterationSpeed()} generations/s, {GetRemainingTimeSeconds()}s remaining";
                current = ga.currentGeneration;
                total = ga.Generations;
                percent = (float)(current / total) * 100;
                speed = GetIterationSpeed();
                time = GetRemainingTimeSeconds();
            }
            return $"{current}/{total} ({percent:F1}%), {speed:F1} iterations/s, {time:F0}s remaining";
        }

        public void Cancel()
        {
            cancel = true;
        }
    }

    #region GENETIC
    internal partial class ShipPlanner
    {
        public class Candidate
        {
            public int[] Genes;
            public double Fitness;
            public enum GeneType
            {
                Ship,
                Shield,
                Shield2,
                Energy,
                Energy2,
                Engine,
                Overloader,
                Capacitor,
                Capacitor2,
                Charger,
                Radar,
                Cloak,
                Augmenter1,
                Augmenter2,
                Augmenter3,
                Augmenter4
            }

            public static int allGeneTypesCount => Enum.GetValues(typeof(GeneType)).Length;

            public Candidate(int geneCount)
            {
                Genes = new int[geneCount];
            }

            public void BuildRandom(Random random, object[][] arrays)
            {
                for (int gene = 0; gene < allGeneTypesCount; gene++)
                {
                    Genes[gene] = random.Next(arrays[gene].Length);
                }

                // Get the ship so we can validate augmenters
                var ship = (ItemDatabase.Ship)arrays[(int)GeneType.Ship][Genes[(int)GeneType.Ship]];

                // Only process the specific augmenter genes
                foreach (var gene in new[] {
        GeneType.Augmenter1,
        GeneType.Augmenter2,
        GeneType.Augmenter3,
        GeneType.Augmenter4
    })
                {
                    int geneIndex = (int)gene;
                    var pool = arrays[geneIndex];

                    var validIndices = new List<int>();
                    for (int j = 0; j < pool.Length; j++)
                    {
                        if (pool[j] is ItemDatabase.Augmenter augmenter && augmenter.tech <= ship.tech)
                        {
                            validIndices.Add(j);
                        }
                    }

                    Genes[geneIndex] = validIndices.Count > 0
                        ? validIndices[random.Next(validIndices.Count)]
                        : random.Next(pool.Length);
                }
            }
        }


        public class GAProgressInfo
        {
            public int CurrentGeneration { get; set; }
            public int TotalGenerations { get; set; }
            public int LastImprovementGeneration { get; set; }
            public double SecondsSinceLastImprovement { get; set; }
            public int IterationsSinceLastImprovement { get; set; }
            public int ImprovementsInWindow { get; set; }
        }

        public class BuildGeneticAlgorithm
        {
            private readonly object[][] _arrays;
            private readonly ShipPlanner _planner;
            private readonly int _geneCount;
            private readonly Random _random = new Random();

            public int PopulationSize { get; set; } = 1000;
            public int Generations { get; set; } = 1000;
            public float CrossoverRate { get; set; } = 0.7f;
            public float MutationRate { get; set; } = 0.1f;

            public int currentGeneration { get; private set; }
            public int LastImprovementGeneration { get; private set; } = 0;
            public long LastImprovementTimestamp { get; private set; } = 0;
            private Queue<int> improvementGenerations = new Queue<int>();
            private int windowSize = 50;
            public int ImprovementsInWindow { get; private set; } = 0;

            public BuildGeneticAlgorithm(object[][] arrays, ShipPlanner planner)
            {
                _arrays = arrays;
                _planner = planner;
                _geneCount = Candidate.allGeneTypesCount;
            }
            private List<Candidate> InitializePopulation()
            {
                var population = new List<Candidate>();
                const int maxAttempts = 5000;

                for (int i = 0; i < PopulationSize; i++)
                {
                    Candidate candidate = null;
                    double fitness = -1;
                    int attempts = 0;
                    while (attempts < maxAttempts && fitness < 0)
                    {
                        candidate = new Candidate(_geneCount);
                        candidate.BuildRandom(_random, _arrays);

                        fitness = EvaluateCandidate(candidate);
                        attempts++;
                    }

                    if (candidate != null && fitness > 0)
                    {
                        candidate.Fitness = fitness;
                        population.Add(candidate);
                    }
                }
                return population;
            }

            private void Mutate(Candidate candidate)
            {
                for (int i = 0; i < _geneCount; i++)
                {
                    if (_random.NextDouble() < MutationRate)
                    {
                        if (i >= _arrays[i].Length - 4)
                        {
                            var ship = (ItemDatabase.Ship)_arrays[(int)GeneType.Ship][candidate.Genes[(int)GeneType.Ship]];
                            List<int> validIndices = new List<int>();
                            for (int j = 0; j < _arrays[i].Length; j++)
                            {
                                var augmenter = (ItemDatabase.Augmenter)_arrays[i][j];
                                if (augmenter.tech <= ship.tech)
                                    validIndices.Add(j);
                            }
                            if (validIndices.Count == 0)
                                candidate.Genes[i] = _random.Next(_arrays[i].Length);
                            else
                                candidate.Genes[i] = validIndices[_random.Next(validIndices.Count)];
                        }
                        else
                        {
                            candidate.Genes[i] = _random.Next(_arrays[i].Length);
                        }
                    }
                }
            }

            private (Candidate, Candidate) Crossover(Candidate parent1, Candidate parent2)
            {
                Candidate child1 = new Candidate(_geneCount);
                Candidate child2 = new Candidate(_geneCount);
                int crossoverPoint = _random.Next(1, _geneCount);
                for (int i = 0; i < _geneCount; i++)
                {
                    if (i < crossoverPoint)
                    {
                        child1.Genes[i] = parent1.Genes[i];
                        child2.Genes[i] = parent2.Genes[i];
                    }
                    else
                    {
                        child1.Genes[i] = parent2.Genes[i];
                        child2.Genes[i] = parent1.Genes[i];
                    }
                }
                return (child1, child2);
            }

            private static Build.ItemSlots GetSlotsForClass(CharacterClass cls)
            {
                var slots = Build.ItemSlots.One;
                switch (cls)
                {
                    case CharacterClass.ShieldMonkey: slots.shieldSlots = 2; break;
                    case CharacterClass.Engineer: slots.energySlots = 2; break;
                    case CharacterClass.Ranger:
                    case CharacterClass.Berserker: slots.capacitorSlots = 2; break;
                }
                return slots;
            }

            private Build FillBuildFromGenes(Candidate candidate)
            {
                var cls = _planner.AllowedClass;
                var build = new Build
                {
                    _class = cls,
                    itemSlots = GetSlotsForClass(cls)
                };

                build.ship = (ItemDatabase.Ship)_arrays[(int)GeneType.Ship][candidate.Genes[(int)GeneType.Ship]];
                build.shield = (Shield)_arrays[(int)GeneType.Shield][candidate.Genes[(int)GeneType.Shield]];
                if (build.itemSlots.shieldSlots >= 2)
                    build.shield2 = (Shield)_arrays[(int)GeneType.Shield2][candidate.Genes[(int)GeneType.Shield2]];

                build.energy = (Energy)_arrays[(int)GeneType.Energy][candidate.Genes[(int)GeneType.Energy]];
                if (build.itemSlots.energySlots >= 2)
                    build.energy2 = (Energy)_arrays[(int)GeneType.Energy2][candidate.Genes[(int)GeneType.Energy2]];

                build.engine = (Engine)_arrays[(int)GeneType.Engine][candidate.Genes[(int)GeneType.Engine]];
                build.overloader = (Overloader)_arrays[(int)GeneType.Overloader][candidate.Genes[(int)GeneType.Overloader]];

                build.capacitor = (Capacitor)_arrays[(int)GeneType.Capacitor][candidate.Genes[(int)GeneType.Capacitor]];
                if (build.itemSlots.capacitorSlots >= 2)
                    build.capacitor2 = (Capacitor)_arrays[(int)GeneType.Capacitor2][candidate.Genes[(int)GeneType.Capacitor2]];

                build.charger = (ShieldCharger)_arrays[(int)GeneType.Charger][candidate.Genes[(int)GeneType.Charger]];
                build.radar = (Radar)_arrays[(int)GeneType.Radar][candidate.Genes[(int)GeneType.Radar]];
                build.cloak = (Cloak)_arrays[(int)GeneType.Cloak][candidate.Genes[(int)GeneType.Cloak]];

                if (build.ship.augSlots >= 1)
                    build.augmenter1 = (Augmenter)_arrays[(int)GeneType.Augmenter1][candidate.Genes[(int)GeneType.Augmenter1]];
                if (build.ship.augSlots >= 2)
                    build.augmenter2 = (Augmenter)_arrays[(int)GeneType.Augmenter2][candidate.Genes[(int)GeneType.Augmenter2]];
                if (build.ship.augSlots >= 3)
                    build.augmenter3 = (Augmenter)_arrays[(int)GeneType.Augmenter3][candidate.Genes[(int)GeneType.Augmenter3]];
                if (build.ship.augSlots >= 4)
                    build.augmenter4 = (Augmenter)_arrays[(int)GeneType.Augmenter4][candidate.Genes[(int)GeneType.Augmenter4]];

                return build;
            }


            private Candidate TournamentSelection(List<Candidate> population, int tournamentSize = 5)
            {
                Candidate best = null;
                for (int i = 0; i < tournamentSize; i++)
                {
                    Candidate candidate = population[_random.Next(population.Count)];
                    if (best == null || candidate.Fitness > best.Fitness)
                        best = candidate;
                }
                return best;
            }
            private double EvaluateCandidate(Candidate candidate)
            {
                var build = FillBuildFromGenes(candidate);

                int shipTech = build.ship.tech;
                if (shipTech < build.augmenter1?.tech || shipTech < build.augmenter2?.tech ||
                    shipTech < build.augmenter3?.tech || shipTech < build.augmenter4?.tech)
                    return -1;

                build.SumMultipliers(_planner);
                build.CalculateStats(_planner);
                build.score = build.GetBuildScore(_planner);

                return build.IsAcceptableBuild(_planner) && build.score >= 0
                    ? build.score
                    : -1;
            }

            public async Task<List<Build>> Run(int limit, IProgress<GAProgressInfo> progress)
            {
                List<Candidate> population = InitializePopulation();
                Candidate bestCandidate = population.OrderByDescending(c => c.Fitness).First();

                for (currentGeneration = 0; currentGeneration < Generations; currentGeneration++)
                {
                    if (_planner.cancel)
                    {
                        _planner.cancel = false;
                        Program.Log("Genetic algorithm cancelled");
                        break;
                    }

                    var newPopulation = new List<Candidate>();

                    while (newPopulation.Count < PopulationSize)
                    {
                        Candidate parent1 = TournamentSelection(population);
                        Candidate parent2 = TournamentSelection(population);

                        Candidate child1, child2;
                        if (_random.NextDouble() < CrossoverRate)
                        {
                            (child1, child2) = Crossover(parent1, parent2);
                        }
                        else
                        {
                            child1 = new Candidate(_geneCount) { Genes = (int[])parent1.Genes.Clone() };
                            child2 = new Candidate(_geneCount) { Genes = (int[])parent2.Genes.Clone() };
                        }
                        Mutate(child1);
                        Mutate(child2);
                        child1.Fitness = EvaluateCandidate(child1);
                        child2.Fitness = EvaluateCandidate(child2);
                        newPopulation.Add(child1);
                        newPopulation.Add(child2);
                    }

                    population = newPopulation;
                    Candidate genBest = population.OrderByDescending(c => c.Fitness).First();
                    if (genBest.Fitness > bestCandidate.Fitness)
                    {
                        bestCandidate = genBest;
                        LastImprovementGeneration = currentGeneration;
                        LastImprovementTimestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();
                        improvementGenerations.Enqueue(currentGeneration);
                    }

                    // Remove improvements older than the sliding window (e.g. last 50 generations)
                    while (improvementGenerations.Count > 0 && improvementGenerations.Peek() <= currentGeneration - windowSize)
                    {
                        improvementGenerations.Dequeue();
                    }
                    ImprovementsInWindow = improvementGenerations.Count;

                    // Create a GAProgressInfo instance to report detailed progress
                    var info = new GAProgressInfo
                    {
                        CurrentGeneration = currentGeneration,
                        TotalGenerations = Generations,
                        LastImprovementGeneration = LastImprovementGeneration,
                        IterationsSinceLastImprovement = currentGeneration - LastImprovementGeneration,
                        SecondsSinceLastImprovement = (DateTimeOffset.Now.ToUnixTimeMilliseconds() - LastImprovementTimestamp) / 1000.0,
                        ImprovementsInWindow = ImprovementsInWindow
                    };
                    progress?.Report(info);

                    await Task.Delay(10);
                }

                void AddCandidate(ref List<Build> list, Candidate candidate)
                {
                    var build = FillBuildFromGenes(candidate);

                    int shipTech = build.ship.tech;
                    if (shipTech < build.augmenter1?.tech || shipTech < build.augmenter2?.tech ||
                        shipTech < build.augmenter3?.tech || shipTech < build.augmenter4?.tech)
                        return;

                    build.SumMultipliers(_planner);
                    build.CalculateStats(_planner);
                    build.score = build.GetBuildScore(_planner);

                    if (!build.IsAcceptableBuild(_planner) || build.score < 0)
                        return;

                    list.Add(build);
                }

                List<Build> ret = new List<Build>();
                AddCandidate(ref ret, bestCandidate);
                foreach (var candidate in population)
                {
                    AddCandidate(ref ret, candidate);
                    if (ret.Count >= limit) break;
                }

                return ret;
            }
        }

    }
    #endregion
}