using System;
using System.Collections.Generic;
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
    /// Renamed from CharacterClass to avoid enum/class conflict.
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

            public ItemDatabase.Multipliers GetMultipliers(ItemDatabase.ShipType shipType)
            {
                if (shipMultipliers.TryGetValue(shipType, out var shipMultiplier))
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

                // Default itemSlots from first matching skill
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
        /// Creates and configures the static class data instances.
        /// </summary>
        public static void Setup()
        {
            ClassSkill cs;

            // === Ranger ===
            Ranger = new ClassData();
            Ranger.name = nameof(Ranger);
            Ranger.classSkills = new List<ClassSkill>();

            cs = new ClassSkill();
            cs.name = "Dmg";
            cs.baseMultipliers = new ItemDatabase.Multipliers
            {
                shield = 0.04f,
                damage = 0.2f
            };
            cs.shipMultipliers = new Dictionary<ItemDatabase.ShipType, ItemDatabase.Multipliers>
            {
                { ItemDatabase.ShipType.HeavyFighter, new ItemDatabase.Multipliers { damage = 0.2f } }
            };
            cs.itemSlots = null; // no special slots for Ranger beyond GA logic

            Ranger.classSkills.Add(cs);
            Ranger.SetupClass();

            // TODO: repeat for other classes
        }

        /// <summary>
        /// Static entry for Ranger class data.
        /// (Add more static fields for other classes if needed.)
        /// </summary>
        public static ClassData Ranger;
    }
}
