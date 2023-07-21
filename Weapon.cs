namespace ssbot_6_cs {
    internal class Weapon {
        public int id;
        public string? name;
        public float range;

        public void Update(Memory memory) {
            id = memory.Read<int>(memory.selectedWeaponID.finalAddress);
            name = "UNDEFINED NAME";
            range = memory.Read<float>(memory.selectedWeaponRange.finalAddress);
        }
    }
}
