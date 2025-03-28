using System;
using System.Collections.Generic;

namespace ssbot_6_cs
{
    internal class Ship
    {
        public nint Address { get; set; }
        public string Name { get; set; }
        public string Alias { get; set; }

        public Ship(nint address, string alias)
        {
            Address = address;
            Alias = alias;
        }
    }

    internal static class Ships
    {
        public static async Task ChangeToShip(BotInstance bot, string shipAlias)
        {
            bot.LogAction($"[GUI] Attempting to switch to ship: {shipAlias}");

            var lowerDialogLayer = SSGuiElement.FindByName(bot.memory, "lowerDialogLayer", 1, true);
            lowerDialogLayer.GetChildren(bot.memory);
            
            var stationDialog = lowerDialogLayer.FindChildByName(bot.memory, "stationDialog", 1);
            stationDialog.GetChildren(bot.memory);
            
            // Step 3: Locate shipsDialog after clicking
            var shipsDialog = stationDialog.FindChildByName(bot.memory, "shipsDialog", 1);
            if (shipsDialog == null) return;

            Vector2 tabPos = shipsDialog.position;
            Vector2 clickPos = new Vector2(
                tabPos.x + 200,  // Offset: (1558 - 1357) based on UI analysis
                tabPos.y - 20    // Offset: 12 units upwards
            );

            clickPos *= Program.GetDPIScaling();  // Apply DPI scaling

            bot.MouseMove(clickPos);
            await Task.Delay(50);
            await bot.LeftClick(clickPos);
            await Task.Delay(400);  // Allow time for window to open
                                    // Step 4: Locate ship list inside shipsDialog
            shipsDialog.GetChildren(bot.memory);
            var shipsTableShipList = shipsDialog.FindChildByName(bot.memory, "shipsTableShipList", 1);
            if (shipsTableShipList == null) return;

            // Step 5: Read the list of ships at offset 0x894
            nint listAddress = (nint)bot.memory.Read<uint>(shipsTableShipList.address + 0x894);
            if (listAddress == 0) return;

            List<Ship> ships = new();
            int retryCount = 3;

            while (retryCount-- > 0)
            {
                var shipList = bot.memory.ReadList(listAddress);
                if (shipList.Count == 0)
                {
                    await Task.Delay(400);
                    continue;
                }

                ships.Clear();
                foreach (var shipAddress in shipList)
                {
                    if (shipAddress == 0) continue;
                    string alias = bot.memory.ReadWString(shipAddress + 0x80) ?? "[UNKNOWN]";
                    ships.Add(new Ship(shipAddress, alias));
                }

                if (ships.Count > 0) break;
            }

            // Step 6: Find the target ship
            int shipIndex = ships.FindIndex(s => s.Alias.Equals(shipAlias, StringComparison.OrdinalIgnoreCase));
            if (shipIndex == -1) return;

            // Step 7: Calculate click position for the ship row
            const int ROW_HEIGHT = 21;
            const int FIRST_ROW_OFFSET = 12;

            Vector2 listPosition = shipsTableShipList.position;
            float rowY = listPosition.y + FIRST_ROW_OFFSET + (shipIndex * ROW_HEIGHT) + (ROW_HEIGHT / 2);
            float columnOffset = shipsTableShipList.size.x * 0.25f;
            Vector2 rowPos = new Vector2(listPosition.x + columnOffset, rowY) * Program.GetDPIScaling();

            // Step 8: Click the ship row
            bot.MouseMove(rowPos);
            Task.Delay(20);
            await bot.LeftClick(rowPos);
            Task.Delay(20);
            await bot.LeftClick(rowPos); // Double-click
            await Task.Delay(400);
            bot.Undock();
        }
    }
}
