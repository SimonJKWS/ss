using System.Collections.Generic;
using static ssbot_6_cs.ItemDatabase;

namespace ssbot_6_cs
{
    /// <summary>
    /// Any skills that apply to every character, regardless of class.
    /// </summary>
    internal static class GeneralSkills
    {
        public struct Skill
        {
            public string Name;
            public Multipliers Multipliers;
            public bool IsAdditive;    // ← new flag
        }

        public static readonly List<Skill> All = new List<Skill>
        {
            // multiplicative mastery‑style buffs
            new Skill {
                Name = "Shielding Wisdom",
                Multipliers = new Multipliers { shield = 0.150f },
                IsAdditive = false
            },
            new Skill {
                Name = "Zen of the Shield",
                Multipliers = new Multipliers { shield = 1.0f },
                IsAdditive = false
            },
            new Skill {
                Name = "Zen of the Energy",
                Multipliers = new Multipliers { energy = 1.0f },
                IsAdditive = false
            },
            new Skill {
                Name = "Zen of the Acceleration",
                Multipliers = new Multipliers { thrust = 0.52f },
                IsAdditive = false
            },
            new Skill {
                Name = "Zen of the Spin",
                Multipliers = new Multipliers { turning = 0.5f },
                IsAdditive = false
            },
            // true additive boosts
            new Skill {
                Name = "Lasting Will",
                Multipliers = new Multipliers { shieldRegen = 0.04f },
                IsAdditive = false
            },
            new Skill {
                Name = "Ion Conduit",
                Multipliers = new Multipliers { energyRegen = 0.10f },
                IsAdditive = false
            },
            new Skill {
                Name = "Titanium Foot",
                Multipliers = new Multipliers { thrust = 0.30f },
                IsAdditive = false
            },
            new Skill {
                Name = "Space Time Cornering",
                Multipliers = new Multipliers { turning = 0.54f },
                IsAdditive = false
            },
            new Skill {
                Name = "Cybernetic Targetting",
                Multipliers = new Multipliers
                {
                    critChance = 0.05f,
                    critDamage = 0.05f,
                },
                IsAdditive = false
            },
            new Skill {
                Name = "Pocket Universe",
                Multipliers = new Multipliers { capacity = 0.21f },
                IsAdditive = false
            },
            new Skill {
                Name = "Might of Atlas",
                Multipliers = new Multipliers { damage = 0.10f },
                IsAdditive = false
            },
            new Skill {
                Name = "Multiversal Leaking",
                Multipliers = new Multipliers { weight = -0.2f },
                IsAdditive = false
            },
            new Skill {
                Name = "Quantum Reach",
                Multipliers = new Multipliers { range = 0.10f },
                IsAdditive = false
            },
            new Skill {
                Name = "Bloodthirst",
                Multipliers = new Multipliers { firingCooldownDivider = 0.15f },
                IsAdditive = false
            },
            new Skill {
                Name = "Micro Warp Capabilities",
                Multipliers = new Multipliers { speed = 0.24f },
                IsAdditive = false
            },
            // add any other always‑on buffs here...
        };
    }
}