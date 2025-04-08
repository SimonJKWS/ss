namespace ssbot_6_cs
{
    internal class CharacterClass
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
                    ItemDatabase.Multipliers ret = new();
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

        public void SetupClass()
        {
            multipliersPerShipType = new();
            itemSlotsPerShipType = new();
            foreach (var shipType in Enum.GetValues(typeof(ItemDatabase.ShipType)).Cast<ItemDatabase.ShipType>())
            {
                multipliersPerShipType[shipType] = new();
                foreach (var skill in classSkills)
                {
                    var multipliers = skill.GetMultipliers(shipType);
                    multipliersPerShipType[shipType].Add(multipliers);
                }
                itemSlotsPerShipType[shipType] = new();
                foreach (var skill in classSkills)
                {
                    if (skill.itemSlots == null) continue;
                    if (skill.itemSlots.TryGetValue(shipType, out var itemSlots))
                    {
                        itemSlotsPerShipType[shipType] = itemSlots;
                    }
                }
            }
        }

        public static void Setup()
        {
            ClassSkill cs;
            // Set up ranger class
            ranger = new();
            ranger.classSkills = new();
            // Declare new class skill
            cs = new();
            cs.name = "Dmg";
            cs.baseMultipliers = new ItemDatabase.Multipliers {
                shield = 0.04f,
                damage = 0.2f
            };
            cs.shipMultipliers = new Dictionary<ItemDatabase.ShipType, ItemDatabase.Multipliers> {
                {
                    ItemDatabase.ShipType.HeavyFighter,
                    new ItemDatabase.Multipliers { damage = .2f
                    }
                }
            };
            // Add skill to list
            ranger.classSkills.Add(cs);
            // If all skills are added then call setup
            ranger.SetupClass();
            // continue the rest
            cs = new();
        }
        public static CharacterClass ranger;
    }
}
