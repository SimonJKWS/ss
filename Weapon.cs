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
        public void ReadFromGUI(Memory memory, nint address) {
            try {
                name = memory.ReadWString(address + 0x40); 
                string pattern = @"^\d+x\s+";
                name = Regex.Replace(name, pattern, "");

                var weaponDps = memory.ReadWString(address + 0x80);
                dps = float.Parse(weaponDps);
                var weaponRange = memory.ReadWString(address + 0x180);
                range = float.Parse(weaponRange);
            } catch(System.Exception e) {
                Program.LogException(e);
            }
        }
    }
}
