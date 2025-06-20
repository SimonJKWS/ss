using System;
using System.Net;
using System.Xml.Linq;
using Microsoft.VisualBasic.Logging;
using Newtonsoft.Json;

namespace ssbot_6_cs
{
    internal class Inventory
    {
        private const long updateInterval = 1000;
        public BotInstance? bot;
        public List<Item> items = new();
        public object mtx { get; private set; } = new();
        public nint inventoryAddress { get; private set; }
        private long updateCooldown = -updateInterval;

        private Dictionary<string, long> itemCooldowns = new();  // Remove 'readonly' & make instance-based

        public Inventory(BotInstance botInstance)  // Pass bot instance
        {
            this.bot = botInstance;
            this.itemCooldowns = new Dictionary<string, long>();
        }


        private static readonly object useItemLock = new();

        public void Update()
        {
            if (Program.time < updateCooldown) return;
            lock (mtx)
            {
                updateCooldown = Program.time + updateInterval;
                inventoryAddress = (nint)bot!.memory.Read<uint>(bot.playerEntity.baseAddress + Memory.Offsets.entity_inventory);
                var allItems = bot.memory.ReadList(inventoryAddress);
                items.Clear();
                foreach (var item in allItems)
                {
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
        public async void UseItem(Item? item)
        {
            if (mtxUseItem) return;
            mtxUseItem = true;
            if (item == null)
            {
                bot!.LogError("Tried to use null item");
                mtxUseItem = false;
                return;
            }
            item.Read(item.address, bot);
            if (item.charge < 1)
            {
                mtxUseItem = false;
                return;
            }
            bot!.memory.Write(item.id2, bot.memory.hotkey0itemID2);
            bot!.memory.Write(item.id1, bot.memory.hotkey0itemID1);
            await bot!.SendKey('0');
            item.Read(item.address, bot);
            mtxUseItem = false;
            //bot.LogPurple($"Used Item: {item.name}");
        }
        public async void UseDrone(Item? item)
        {
            if (mtxUseItem) return;
            mtxUseItem = true;

            if (item == null)
            {
                bot!.LogError("UseDrone: tried to use null item");
                mtxUseItem = false;
                return;
            }

            // Refresh its current state:
            item.Read(item.address, bot);

            // If there’s none in the stack, bail:
            if (item.quantity <= 0)
            {
                mtxUseItem = false;
                return;
            }

            // Only deploy when we have at least one full‐drone’s charge:
            // charge is a 0–1 “progress” across the entire stack,
            // so threshold = 1.0 / quantity.
            float threshold = 1f / item.quantity;
            if (item.charge < threshold)
            {
                // Not enough built‐up charge yet
                mtxUseItem = false;
                return;
            }

            // Fire the hotkey like UseItem does:
            bot!.memory.Write(item.id2, bot.memory.hotkey0itemID2);
            bot!.memory.Write(item.id1, bot.memory.hotkey0itemID1);
            await bot.SendKey('0');

            // Re‐read so future calls see the updated charge/count
            item.Read(item.address, bot);

            mtxUseItem = false;
            bot.Log($"Deployed drone: {item.name}");
        }
        public async void UseFighterItem(Item? item)
        {
            if (mtxUseItem) return;
            mtxUseItem = true;

            if (item == null)
            {
                bot!.LogError("Tried to use null item");
                mtxUseItem = false;
                return;
            }
            item.Read(item.address, bot);
            bot!.memory.Write(item.id2, bot.memory.hotkey0itemID2);
            bot!.memory.Write(item.id1, bot.memory.hotkey0itemID1);
            await bot!.SendKey('0');

            mtxUseItem = false;
            //bot.Log($"Used Fighter Item: {item.name}");
        }

        public async void UseWeapon(Item? item)
        {
            if (mtxUseItem) return;
            mtxUseItem = true;

            if (item == null)
            {
                bot!.LogError("Tried to use null item");
                mtxUseItem = false;
                return;
            }
            item.Read(item.address, bot);
            bot!.memory.Write(item.id2, bot.memory.hotkey0itemID2);
            bot!.memory.Write(item.id1, bot.memory.hotkey0itemID1);
            await bot!.SendKey('0');

            mtxUseItem = false;
            //bot.Log($"Used Weapon: {item.name}");
        }

        // Get cooldown duration
        public bool IsItemOnCooldown(string itemName)
        {
            return itemCooldowns.ContainsKey(itemName) && itemCooldowns[itemName] > DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }

        public long GetItemCooldown(string itemName)
        {
            return itemCooldowns.ContainsKey(itemName) ? itemCooldowns[itemName] : 0;
        }

        public List<Item> GetRemovedItems(List<Item> snapshot)
        {
            var ret = new List<Item>();
            // Get items by id that exist in snapshot but not in inventory
            foreach (var item in items)
            {
                if (snapshot.FirstOrDefault(x => x.id1 == item.id1) == null)
                {
                    ret.Add(item);
                }
            }
            return ret;
        }

        public List<Item> GetAddedItems(List<Item> snapshot)
        {
            var ret = new List<Item>();
            // Get items by id that exist in snapshot but not in inventory
            foreach (var item in snapshot)
            {
                if (items.FirstOrDefault(x => x.id1 == item.id1) == null)
                {
                    ret.Add(item);
                }
            }
            return ret;
        }


        // ===================== NEW HELPERS ============================
        public void UseItemFromContext(string itemName, string option = "Use Some...")
        {

            var item = GetItem(itemName);
            if (item == null)
            {
                Program.Log($"[Inventory] Item '{itemName}' not found in inventory.");
                return;
            }

            RightClickItem(itemName); 
            Thread.Sleep(100);

            SelectItemOption(option);
            Thread.Sleep(100);

            ConfirmItemUse();
            Thread.Sleep(200);
        }
        public void TradeBuyMax(string itemName)
        {
            OpenTrade();
            Thread.Sleep(100);
            SelectTradeItem(itemName);
            Thread.Sleep(100);
            ClickTradeButton("Buy Max");
        }

        public void TradeSellMax(string itemName)
        {
            OpenTrade();
            Thread.Sleep(100);
            SelectTradeItem(itemName);
            Thread.Sleep(100);
            ClickTradeButton("Sell Max");
        }

        public void RightClickItem(string itemName)
        {
            var item = GetItem(itemName);
            if (item == null)
            {
                Program.Log($"[Inventory] Item '{itemName}' not found in inventory.");
                return;
            }

            Vector2 inventoryBase = bot.memory.ReadVector2Int(bot.memory.inventoryItemListPosition);
            bot.inventory.Update();
            int itemIndex = items.IndexOf(item);
            if (itemIndex < 0) return;

            // Visual list is reversed: last item appears at the top  
            int visualIndex = items.Count - itemIndex;
            int itemHeight = 20;
 
            Vector2 offset = inventoryBase + new Vector2(100, visualIndex * itemHeight + itemHeight / 2);

            Vector2 screenPos = offset * Program.GetDPIScaling();

            bot.MouseMove(screenPos);
            Thread.Sleep(100);
            bot.RightClick(screenPos);
        }

        public void SelectItemOption(string optionName)
        {
            var options = bot.memory.ReadWString(bot.memory.itemOptionsList).Split('|');
            int index = Array.FindIndex(options, x => x.Contains(optionName));
            if (index == -1)
            {
                Program.Log($"[Inventory] Option '{optionName}' not found.");
                return;
            }

            int barHeight = 13; // Adjust if needed
            Vector2 pos = bot.memory.ReadVector2Int(bot.memory.itemOptionsPosition);
            pos += new Vector2(10, index * barHeight + barHeight / 2);
            pos *= Program.GetDPIScaling();

            bot.MouseMove(pos);
            Thread.Sleep(200);
            bot.LeftClick(pos);
        }

        public void ConfirmItemUse()
        {
            Vector2 clickPos = new Vector2(1411, 745); // Adjust based on actual layout

            bot.MouseMove(clickPos);
            Thread.Sleep(100);
            bot.LeftClick(clickPos);
        }

        public void OpenTrade()
        {
            if (bot.memory.Read<bool>(bot.memory.stationTradeToggle))
            {
                return;
            }
            // Base position of station window (read from memory)
            Vector2 stationWindow = bot.memory.ReadVector2Int(bot.memory.stationWindowPosition); // e.g., (918, 416)

            // Offset from station window to Trade button 
            Vector2 tradeButtonOffset = new Vector2(98, 81);

            // Final click position
            Vector2 clickPos = (stationWindow + tradeButtonOffset) * Program.GetDPIScaling();

            bot.MouseMove(clickPos);
            Thread.Sleep(100);
            bot.LeftClick(clickPos);
        }

        private Vector2 GetTradeListBase()
        {
            Vector2 stationBase = bot.memory.ReadVector2Int(bot.memory.stationWindowPosition);
            Vector2 tradeListOffset = new Vector2(24, 182);
            return stationBase + tradeListOffset;
        }

        public void SelectTradeItem(string itemName)
        {
            try
            {
                var tradeTable = bot.memory.Read<int>(bot.memory.tradeTableTradeItems);
                var start = bot.memory.Read<int>(tradeTable + 0x894);
                var itemPtrs = bot.memory.ReadList(start);

                int index = -1;
                for (int i = 0; i < itemPtrs.Count; i++)
                {
                    string name = bot.memory.ReadWString(itemPtrs[i] + 0x80).Trim();
                    if (name.Equals(itemName, StringComparison.OrdinalIgnoreCase))
                    {
                        index = i;
                        break;
                    }
                }

                if (index == -1)
                {
                    Program.Log($"[Inventory] Trade item '{itemName}' not found in memory.");
                    return;
                }

                int lineHeight = 20;
                Vector2 listBase = GetTradeListBase();
                Vector2 offset = new Vector2(10, index * lineHeight + lineHeight / 2);
                Vector2 clickPos = (listBase + offset) * Program.GetDPIScaling();

                bot.MouseMove(clickPos);
                Thread.Sleep(100);
                bot.LeftClick(clickPos);
            }
            catch (Exception ex)
            {
                Program.LogException(ex);
            }
        }
        public void ClickTradeButton(string label)
        {
            Vector2 stationWindow = bot.memory.ReadVector2Int(bot.memory.stationWindowPosition);

            Dictionary<string, Vector2> buttonOffsets = new()
    {
        { "Buy Max", new Vector2(458, 496) },
        { "Sell Max", new Vector2(458, 524) }
    };

            if (!buttonOffsets.TryGetValue(label, out Vector2 offset))
            {
                Program.Log($"[Inventory] Unknown trade button: '{label}'");
                return;
            }

            Vector2 clickPos = (stationWindow + offset) * Program.GetDPIScaling();
            bot.MouseMove(clickPos);
            Thread.Sleep(100);
            bot.LeftClick(clickPos);
        }

        // ===================== NEW HELPERS ============================
        private static readonly Dictionary<string, long> itemCooldownsConfig = new() {
            { "Super Shield Service", 2 }
        };

        public class Item
        {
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

            public float durability => (maxDurability == 0) ? 1f : (float)currentDurability / maxDurability;
            public float charge => (chargeRequired <= 0) ? 1f : (float)(chargeProgress / chargeRequired);

            public void Read(nint address, BotInstance? bot)
            {
                if (bot?.memory == null) return;
                this.address = address;
                name = bot.memory.ReadString(address + 0x10) ?? "Unknown";
                id1 = bot.memory.Read<int>(address + 0x68);
                id2 = bot.memory.Read<short>(address + 0x6C);
                int bitset = bot.memory.Read<int>(address + 0x94);
                isEquipped = (bitset & 0x8) != 0;
                size = bot.memory.Read<int>(address + 0x50);
                quantity = bot.memory.Read<int>(address + 0x98);
                tech = bot.memory.Read<short>(address + 0x48);
                chargeRequired = bot.memory.Read<double>(address + 0xE0);
                chargeProgress = bot.memory.Read<double>(address + 0xF0);
                currentDurability = bot.memory.Read<int>(address + 0xC0);
                maxDurability = bot.memory.Read<int>(address + 0xC4);
            }
        }
    }
}
