using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal class Dungeon {
        public string name = "";
        public string rootGalaxy;
        public int depth;
        public bool isFullyExplored;

        public List<DungeonLevel> levels = new();

        public class Mob {
            public string? name;
            public string? ship;
            public int level;
            public int amount;

            public Mob(string? name, string? ship, int level, int amount) {
                this.name = name;
                this.ship = ship;
                this.level = level;
                this.amount = amount;
            }
        }
        public class DungeonLevel {
            public string galaxy;
            public List<Mob> mobs = new();
        }
    }
}
