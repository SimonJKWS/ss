using System;
using System.Collections.Generic;
using System.Linq;
using static ssbot_6_cs.ItemDatabase;

namespace ssbot_6_cs
{
    // Enum for dropdown-backed character classes
    public enum CharacterClass
    {
        Ranger,
        Gunner,
        Engineer,
        ShieldMonkey,
        FleetCommander,
        SpeedDemon,
        Berserker,
        Seer
    }

    /// <summary>
    /// Holds per-class skills, multipliers, and slot overrides.
    /// </summary>
    internal class ClassData
    {
        public string name;

        public struct ClassSkill
        {
            public string name;
            public ItemDatabase.Multipliers baseMultipliers;
            public Dictionary<ItemDatabase.ShipType, ItemDatabase.Multipliers> shipMultipliers;
            public Dictionary<ItemDatabase.ShipType, ShipPlanner.Build.ItemSlots> itemSlots;
            public bool IsAdditive;

            public ItemDatabase.Multipliers GetMultipliers(ItemDatabase.ShipType shipType)
            {
                if (shipMultipliers != null && shipMultipliers.TryGetValue(shipType, out var shipMultiplier))
                {
                    var ret = new ItemDatabase.Multipliers();
                    ret.Add(baseMultipliers);
                    ret.Add(shipMultiplier);
                    return ret;
                }
                else
                {
                    return baseMultipliers;
                }
            }
        }

        public List<ClassSkill> classSkills;
        public Dictionary<ItemDatabase.ShipType, ItemDatabase.Multipliers> multipliersPerShipType;
        public Dictionary<ItemDatabase.ShipType, ShipPlanner.Build.ItemSlots> itemSlotsPerShipType;
        public static Dictionary<CharacterClass, ClassData> All = new();

        /// <summary>
        /// Aggregates class skills into per-ship-type multipliers and slot definitions.
        /// </summary>
        public void SetupClass()
        {
            multipliersPerShipType = new Dictionary<ItemDatabase.ShipType, ItemDatabase.Multipliers>();
            itemSlotsPerShipType = new Dictionary<ItemDatabase.ShipType, ShipPlanner.Build.ItemSlots>();

            foreach (var shipType in Enum.GetValues(typeof(ItemDatabase.ShipType)).Cast<ItemDatabase.ShipType>())
            {
                var combinedMult = new ItemDatabase.Multipliers();
                foreach (var skill in classSkills)
                {
                    var m = skill.GetMultipliers(shipType);
                    combinedMult.Add(m);
                }
                multipliersPerShipType[shipType] = combinedMult;

                itemSlotsPerShipType[shipType] = new ShipPlanner.Build.ItemSlots();
                foreach (var skill in classSkills)
                {
                    if (skill.itemSlots != null && skill.itemSlots.TryGetValue(shipType, out var slots))
                    {
                        itemSlotsPerShipType[shipType] = slots;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Initializes all class data.
        /// </summary>
        public static void Setup()
        {
            ClassSkill cs;

            // === Ranger ===
            Ranger = new ClassData
            {
                name = nameof(Ranger),
                classSkills = new List<ClassSkill>()
            };

            // Ranger Damage Boost
            cs = new ClassSkill
            {
                name = "Ranger: Damage Boost",
                baseMultipliers = new ItemDatabase.Multipliers
                {
                    shield = 0.04f,
                    damage = 0.20f
                },
                shipMultipliers = new Dictionary<ItemDatabase.ShipType, ItemDatabase.Multipliers>
                {
                    { ItemDatabase.ShipType.HeavyFighter, new ItemDatabase.Multipliers { damage = 0.20f } }
                },
                itemSlots = null,
                IsAdditive = true
            };
            Ranger.classSkills.Add(cs);
            Ranger.SetupClass();

            // === SpeedDemon ===
            SpeedDemon = new ClassData
            {
                name = nameof(SpeedDemon),
                classSkills = new List<ClassSkill>()
            };

            // Zen of Light Fighters (multiplicative)
            cs = new ClassSkill
            {
                name = "Zen of Light Fighters",
                baseMultipliers = new ItemDatabase.Multipliers
                {
                    turning = 1.0f,
                    thrust = 1.0f,
                    radar = 0.50f,
                    capacity = 0.335f
                },
                shipMultipliers = new(),
                itemSlots = null,
                IsAdditive = false
            };
            SpeedDemon.classSkills.Add(cs);

            // Zen of Speed Demon (multiplicative)
            cs = new ClassSkill
            {
                name = "Zen of Speed Demon",
                baseMultipliers = new ItemDatabase.Multipliers
                {
                    firingCooldownDivider = 0.50f,
                    speed = 0.25f
                },
                shipMultipliers = new(),
                itemSlots = null,
                IsAdditive = false
            };
            SpeedDemon.classSkills.Add(cs);

            // Recon Focus (additive)
            cs = new ClassSkill
            {
                name = "Recon Focus",
                baseMultipliers = new ItemDatabase.Multipliers { shieldRegen = 0.90f, thrust = 0.6f, turning = 0.6f, radar = 0.45f },
                shipMultipliers = new(),
                itemSlots = null,
                IsAdditive = false
            };
            SpeedDemon.classSkills.Add(cs);

            // Speed Demon Class Mastery (multiplicative)
            cs = new ClassSkill
            {
                name = "Speed Demon Class",
                baseMultipliers = new ItemDatabase.Multipliers
                {
                    energyUseMultiplier = -0.22f,
                    damage = 0.78f,   // combined 0.78 + 0.25
                    firingCooldownDivider = 0.12f,
                    speed = 0.20f
                },
                shipMultipliers = new(),
                itemSlots = null,
                IsAdditive = false
            };
            SpeedDemon.classSkills.Add(cs);

            // Acrobat (additive)
            cs = new ClassSkill
            {
                name = "Acrobat",
                baseMultipliers = new ItemDatabase.Multipliers
                {
                    shieldRegen = 0.20f,
                    thrust = 0.25f,
                    inertialDampening = -0.33f
                },
                shipMultipliers = new(),
                itemSlots = null,
                IsAdditive = false
            };
            SpeedDemon.classSkills.Add(cs);

            // Speedy Firing (additive)
            cs = new ClassSkill
            {
                name = "Speedy Firing",
                baseMultipliers = new ItemDatabase.Multipliers
                {
                    damage = 0.225f,
                    firingCooldownDivider = 0.75f,
                    critChance = 0.21f
                },
                shipMultipliers = new(),
                itemSlots = null,
                IsAdditive = false
            };
            SpeedDemon.classSkills.Add(cs);

            // Dogfighting (additive)
            cs = new ClassSkill
            {
                name = "Dogfighting",
                baseMultipliers = new ItemDatabase.Multipliers
                {
                    damage = 0.72f,
                    tracking = 0.45f,
                    turning = 0.45f
                },
                shipMultipliers = new(),
                itemSlots = null,
                IsAdditive = false
            };
            SpeedDemon.classSkills.Add(cs);

            // Fighter Ace (additive)
            cs = new ClassSkill
            {
                name = "Fighter Ace",
                baseMultipliers = new ItemDatabase.Multipliers
                {
                    firingCooldownDivider = 0.15f,
                    range = -0.20f
                },
                shipMultipliers = new(),
                itemSlots = null,
                IsAdditive = false
            };
            SpeedDemon.classSkills.Add(cs);

            // Speedy Movement (additive)
            cs = new ClassSkill
            {
                name = "Speedy Movement",
                baseMultipliers = new ItemDatabase.Multipliers
                {
                    speed = 0.36f,
                    thrust = 0.60f
                },
                shipMultipliers = new(),
                itemSlots = null,
                IsAdditive = false
            };
            SpeedDemon.classSkills.Add(cs);

            // Lucky Devil (additive)
            cs = new ClassSkill
            {
                name = "Lucky Devil",
                baseMultipliers = new ItemDatabase.Multipliers { critChance = 0.05f },
                shipMultipliers = new(),
                itemSlots = null,
                IsAdditive = false
            };
            SpeedDemon.classSkills.Add(cs);

            SpeedDemon.SetupClass();

            // Register classes
            All[CharacterClass.Ranger] = Ranger;
            All[CharacterClass.SpeedDemon] = SpeedDemon;
        }

        // Static entries
        public static ClassData Ranger;
        public static ClassData SpeedDemon;
    }
}