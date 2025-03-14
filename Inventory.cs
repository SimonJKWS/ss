using System.Xml.Linq;
using Microsoft.VisualBasic.Logging;

namespace ssbot_6_cs {
    internal class Inventory {
        private const long updateInterval = 1000;
        public BotInstance? bot;
        public List<Item> items = new();
        public object mtx { get; private set; } = new();
        public nint inventoryAddress { get; private set; }

        private long updateCooldown = -updateInterval;

        public void Update() {
            if(Program.time < updateCooldown) return;
            lock(mtx) {
                updateCooldown = Program.time + updateInterval;

                inventoryAddress = (nint)bot!.memory.Read<uint>(bot.playerEntity.baseAddress + Memory.Offsets.entity_inventory);
                var allItems = bot.memory.ReadList(inventoryAddress);
                items.Clear();
                foreach(var item in allItems) {
                    var newItem = new Item();
                    newItem.Read(item, bot);
                    items.Add(newItem);
                }
            }
        }

        public Item? GetItem(string name) {
            return items.FirstOrDefault(x => x.name == name && x.durability > 0);
        }
        public Item? GetItem(string name, bool acceptDestroyed) {
            return items.FirstOrDefault(x => x.name == name);
        }
        public Item? GetDestroyedItem(string name) {
            return items.FirstOrDefault(x => x.name == name && x.durability == 0);
        }

        public Item GetItem(string[] names) {
            foreach(var name in names) {
                var item = GetItem(name);
                if(item != null) return item;
            }
            return null;
        }
        public Item GetItem(string[] names, bool acceptDestroyed) {
            foreach(var name in names) {
                var item = GetItem(name, true);
                if(item != null) return item;
            }
            return null;
        }
        public Item GetItemNoCooldown(string[] names) {
            foreach(var name in names) {
                var item = GetItem(name);
                if(item != null && item.charge >= 1) return item;
            }
            return null;
        }

        public Item GetItem(nint id1) {
            return items.FirstOrDefault(x => x.id1 == id1);
        }

        public void UpdateItem(Item item) {
            item.Read(item.address, bot);
        }

        private bool mtxUseItem;
        public async void UseItem(Item? item) {
            if(mtxUseItem) return;
            mtxUseItem = true;
            if(item == null) {
                bot!.LogError("Tried to use null item");
                mtxUseItem = false;
                return;
            }
            
            item.Read(item.address, bot);
            if(item.charge < 1) {
                mtxUseItem = false;
                return;
            }
            bot!.memory.Write(item.id2, bot.memory.hotkey0itemID2);
            bot!.memory.Write(item.id1, bot.memory.hotkey0itemID1);
            Task.Delay(200);
            await bot!.SendKey('0');
            mtxUseItem = false;
        }

        public List<Item> GetRemovedItems(List<Item> snapshot) {
            var ret = new List<Item>();
            // Get items by id that exist in snapshot but not in inventory
            foreach(var item in items) {
                if(snapshot.FirstOrDefault(x => x.id1 == item.id1) == null) {
                    ret.Add(item);
                }
            }
            return ret;
        }
        public List<Item> GetAddedItems(List<Item> snapshot) {
            var ret = new List<Item>();
            // Get items by id that exist in snapshot but not in inventory
            foreach(var item in snapshot) {
                if(items.FirstOrDefault(x => x.id1 == item.id1) == null) {
                    ret.Add(item);
                }
            }
            return ret;
        }

        public class Item {
            public nint address;
            public string? name;
            public nint id1;
            public short id2;
            public bool isEquipped;
            public int size;
            public int quantity;
            public short tech;
            public double chargeRequired;
            public double chargeProgress;
            public int currentDurability;
            public int maxDurability;
            public float durability => (maxDurability == 0) ? 1 : ((float)currentDurability / (float)maxDurability);

            public float charge => (chargeRequired == -1) ? 1 : (float)chargeProgress / (float)chargeRequired;

            public void Read(nint address, BotInstance? bot)
            {
                this.address = address;
                name = bot!.memory.ReadString(address + 0x10);
                id1 = bot!.memory.Read<int>(address + 0x68);
                id2 = bot!.memory.Read<short>(address + 0x6C);
                int bitset = bot!.memory.Read<int>(address + 0x94);
                isEquipped = (bitset & 0x8) != 0;
                size = bot!.memory.Read<int>(address + 0x50);
                quantity = bot!.memory.Read<int>(address + 0x98);
                tech = bot!.memory.Read<short>(address + 0x48);
                chargeRequired = bot!.memory.Read<double>(address + 0xE0);
                chargeProgress = bot!.memory.Read<double>(address + 0xF0);
                currentDurability = bot!.memory.Read<int>(address + 0xC0);
                maxDurability = bot!.memory.Read<int>(address + 0xC4);
            }

            public override string ToString() {
                var str = $"{name} - {address:X}, {id1:X}, {id2:X}\r\n";
                str += $"Equipped: {isEquipped}\r\n";
                str += $"Size: {size}\r\n";
                str += $"Quantity: {quantity}\r\n";
                str += $"Tech: {tech}\r\n";
                str += $"Charge: {chargeProgress}/{chargeRequired} ({charge.ToString("F2")})\r\n";
                str += $"Durability: {currentDurability}/{maxDurability} ({durability.ToString("F2")})\r\n";
                return str;
            }
        }
    }
}
