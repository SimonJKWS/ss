using System.Text.RegularExpressions;

namespace ssbot_6_cs {
    internal class Weapon {
        public int id;
        public string? name;
        public float range;
        public float dps;

        public void Update(Memory memory) {
            id = memory.Read<int>(memory.selectedWeaponID.finalAddress);
            name = "UNDEFINED NAME";
            range = memory.Read<float>(memory.selectedWeaponRange.finalAddress);
        }
        public void ReadFromGUI(BotInstance bot, nint address) {
            try {
                name = bot.memory.ReadWString(address + 0x40); 
                string pattern = @"^\d+x\s+";
                name = Regex.Replace(name, pattern, "");
                name = Regex.Replace(name, @"\((s|h)\)$", "").Trim();

                var weaponDps = bot.memory.ReadWString(address + 0x80);
                dps = float.Parse(weaponDps);
                var weaponRange = bot.memory.ReadWString(address + 0x180);
                range = float.Parse(weaponRange);
                bot.Log($"Equipped Weapons: '{name}'");
                //bot.Log($"Weapon DPS: '{dps}'");
                //bot.Log($"Weapon Range: '{range}'");

                var w = bot.inventory.GetItem(name);
                if(w == null) {
                    bot.LogError($"Weird error: failed to find weapon '{name}' in inventory");
                } else {
                    id = (int)w.id1;
                }
            } catch(System.Exception e) {
                Program.LogException(e);
            }
        }
    }
}
