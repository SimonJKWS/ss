using System.Globalization;
using System.Text.RegularExpressions;
using static ssbot_6_cs.MCDataExtractor.MCData;

namespace ssbot_6_cs {
    internal static class MCDataExtractor {
        public struct MCData {
            public string jumps { get; set; }
            public string priceStr { get; set; }
            public long price { get; set; }
            public long amount { get; set; }
            public string location { get; set; }
            public string shopName { get; set; }
            public long scrapValue { get; set; }

            public enum TierEnum { Minor = 0, Basic, Std, Good, Exc, Sup }

            public class TierPrice
            {
                public string BaseName { get; set; }
                public TierEnum Tier { get; set; }
                public long AvgBuy { get; set; }
                public long AvgSell { get; set; }
            }

            public class UpgradeReport
            {
                public string BaseName { get; set; }
                public TierEnum FromTier { get; set; }
                public TierEnum ToTier { get; set; }
                public long Cost { get; set; }
                public long Revenue { get; set; }
                public long Profit { get; set; }
            }

            public override string ToString() {
                return $"{jumps} | {priceStr} | price: {price} | amount: {amount} | {location} | {shopName}";
            }
            public static long ParsePrice(string priceStr) {
                if(priceStr.Contains(',')) {
                    priceStr = priceStr.Replace(",", CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);
                }

                Match match = Regex.Match(priceStr, @"([\d.,]+)", RegexOptions.RightToLeft);
                if(match.Success) {
                    string numberStr = match.Groups[1].Value;
                    numberStr = numberStr.Replace(",", CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);

                    double v = double.Parse(numberStr);
                    var lastLetter = priceStr[^1];

                    if(lastLetter == 'b') v *= 1e9;
                    else if(lastLetter == 'm') v *= 1e6;
                    else v *= 1e3;

                    return (long)v;
                }
                return long.MaxValue;
            }
            private static int attemptsForCurrentItem = 0;
        }
        public class ShopData {
            public string itemName = "";
            public long sellPrice; // What the base sells at
            public long buyPrice; // What the base buys at
            public int maxSellAmount;
            public int makeAmount;
            public int maxBuyAmount;

            public void ImportFromString(string str) {
                string[] parts = str.Split('|').Select(part => part.Trim()).ToArray();
                if(parts.Length == 6) {
                    if(long.TryParse(parts[0], out long parsedSellPrice) &&
                        long.TryParse(parts[1], out long parsedBuyPrice) &&
                        int.TryParse(parts[2], out int parsedMaxBuyAmount) &&
                        int.TryParse(parts[3], out int parsedMaxSellAmount) &&
                        int.TryParse(parts[4], out int parsedMakeAmount)) {
                        sellPrice = parsedSellPrice;
                        buyPrice = parsedBuyPrice;
                        maxBuyAmount = parsedMaxBuyAmount;
                        maxSellAmount = parsedMaxSellAmount;
                        makeAmount = parsedMakeAmount;
                        itemName = parts[5];
                    }
                }
            }
            public string GenerateExportString() {
                return $"{sellPrice} | {buyPrice} | {maxBuyAmount} | {maxSellAmount} | {makeAmount} | {itemName}";
            }

            public static ShopData Default(string itemname) {
                return new ShopData() {
                    itemName = itemname,
                    sellPrice = long.MaxValue,
                    buyPrice = 1,
                    maxBuyAmount = int.MaxValue,
                    maxSellAmount = 0,
                    makeAmount = int.MaxValue
                };
            }
        }

        public static List<ShopData> currentShopData = new();
        public static int currentProgressIndex = 0;
        public static string ownShopLocation = "";
        public static string ownShopName = "";
        public static List<string> ignoredItems = new();

        public static void ImportShopData(string data) {
            Reset();
            string[] lines = data.Split('\n');
            currentShopData.Clear();
            foreach(string line in lines) {
                if(line.StartsWith("sellprice")) continue;
                ShopData shopData = new();
                shopData.ImportFromString(line);
                if(shopData.itemName != null) {
                    currentShopData.Add(shopData);
                }
            }
        }
        public static void AddExtraItems(string multilineString) {
            var lines = multilineString.Split('\n');
            foreach(var line in lines) {
                ShopData shopData = ShopData.Default(line);
                currentShopData.Add(shopData);
            }
        }

        public static void ExtractShops(string data, out List<string> buyLines, out List<string> sellLines) {
            string[] lines = data.Split('\n');
            buyLines = new List<string>();
            sellLines = new List<string>();

            bool inCheapestLocations = false;
            bool inMostProfitableLocations = false;

            foreach(string line in lines) {
                if(line.Trim() == "") {
                    if(inCheapestLocations) {
                        inCheapestLocations = false;
                    } else if(inMostProfitableLocations) {
                        inMostProfitableLocations = false;
                    }
                }

                if(line.Contains("Cheapest locations")) {
                    inCheapestLocations = true;

                } else if(line.Contains("Most profitable locations")) {
                    inMostProfitableLocations = true;
                } else if(inCheapestLocations) {
                    buyLines.Add(line.Trim());
                } else if(inMostProfitableLocations) {
                    sellLines.Add(line.Trim());
                }
            }
        }

        public static void ExtractMCData(string rawText, out List<MCData> buyData, out List<MCData> sellData) {
            ExtractShops(rawText, out var buyLines, out var sellLines);
            buyData = new();
            sellData = new();

            int index1;

            MCData ParseLine(string line) {
                MCData ret = new();
                try {
                    string[] parts = line.Trim().Split(':');
                    if(parts.Length != 3) {
                        Program.LogError("MCDataExtractor: parts doesn't have length of 3");
                        return ret;
                    }

                    index1 = parts[0].IndexOf('[');
                    ret.jumps = parts[0].Substring(index1 + 1, parts[0].IndexOf(']') - index1 - 1).Trim();

                    index1 = parts[0].LastIndexOf(']');
                    ret.priceStr = parts[0].Substring(index1 + 1, parts[0].IndexOf('(') - index1 - 1).Trim();
                    ret.price = MCData.ParsePrice(ret.priceStr);
                    if(ret.price <= 0) ret.price = 1;

                    index1 = parts[0].IndexOf('(');
                    var parsedStr = parts[0].Substring(index1 + 1, parts[0].IndexOf(')') - index1 - 1).Trim();
                    if(parsedStr == "~~~") ret.amount = long.MaxValue;
                    else ret.amount = long.Parse(parsedStr);

                    ret.location = parts[1].Trim(':').Trim();
                    ret.shopName = parts[2].Trim();
                }catch(System.Exception e) {
                    Program.LogException(e);
                }
                return ret;
            }

            foreach(string line in buyLines) {
                MCData data = ParseLine(line);
                if(data.location != "") {
                    buyData.Add(data);
                }
            }
            foreach(string line in sellLines) {
                MCData data = ParseLine(line);
                if(data.location != "") {
                    sellData.Add(data);
                }
            }
        }
        public static long ExtractScrapValue(string rawText) {
            var lines = rawText.Split('\n');
            // Find line with "Scrap Value:"
            foreach(var line in lines) {
                if(line.Contains("Scrap Value:")) {
                    var parts = line.Split(':');
                    if(parts.Length == 2) {
                        var scrapValueStr = parts[1].Trim();
                        scrapValueStr = scrapValueStr.Replace(",", "");
                        if(long.TryParse(scrapValueStr, out long scrapValue)) {
                            return scrapValue;
                        }
                    }
                }
            }
            return long.MaxValue;
        }
        public static void Reset() {
            currentProgressIndex = 0;
            outputLog = "";
            currentItem = "";
        }

        private static string outputLog = "";
        private static string updatedLog = "";
        private static string currentItem = "";
        private static string scrapLog = "";
        private static SSGuiElement? blackBoxText;
        private static bool mtx;
        private static string lastAction = "";
        private static BotInstance? lastBot = null;
        private static long startTime;
        private static int attemptsForCurrentItem = 0;
        public static async void UpdateMCPrices(BotInstance bot) {
            bot.LogAction(lastAction);
            if(mtx || HasFinished) return;
            mtx = true;

            // Handle message errors
            static void GameChat_onNewChatMessage(GameChat.ChatMessage message) {
                if(message.message.Contains("was not found on the public market") && message.message.Contains(currentItem)) {
                    currentProgressIndex++;
                    mtx = false;
                    outputLog += "Item not found on public market due to chat: " + currentItem + "\n";
                    return;
                }
            }
            if(bot != lastBot) {
                if(lastBot != null) {
                    lastBot.gameChat.onNewChatMessage -= GameChat_onNewChatMessage;
                }
                if(bot != null) {
                    startTime = Program.time;
                    bot.gameChat.onNewChatMessage += GameChat_onNewChatMessage;
                }
                lastBot = bot;
            }

            // Get current item
            var progressPercent = ((float)((float)currentProgressIndex / (float)currentShopData.Count)).ToString("P2");
            var timeSinceStart = (Program.time - startTime)/1000f;
            var timePerItem = timeSinceStart / (currentProgressIndex + 1);
            var timeRemaining = timePerItem * (currentShopData.Count - currentProgressIndex);
            var timeRemainingStr = TimeSpan.FromSeconds(timeRemaining).ToString(@"hh\:mm\:ss");
            lastAction = $"Updating item prices: {progressPercent} {currentProgressIndex} / {currentShopData.Count} ({currentItem}) ETA {timeRemainingStr}";
            currentItem = currentShopData[currentProgressIndex].itemName.Trim();
            if(currentItem == "") {
                currentProgressIndex++;
                mtx = false;
                return;
            }
            if(currentItem.StartsWith("(")) {
                outputLog += "Skipping item due to ( in name: " + currentItem + "\n";
                currentProgressIndex++;
                mtx = false;
                return;
            }
            if(ignoredItems.Contains(currentItem)) {
                outputLog += "Skipping item due to ignored: " + currentItem + "\n";
                currentProgressIndex++;
                mtx = false;
                return;
            }
            // Validate black box
            if(blackBoxText == null) {
                blackBoxText = SSGuiElement.FindByName(bot.memory, "BlackBoxStaticText", 3, true);
                bot.gameChat.SendMessage("Event", "/mc Metals");
                if(blackBoxText == null) {
                    await Task.Delay(500);
                }
                blackBoxText = SSGuiElement.FindByName(bot.memory, "BlackBoxStaticText", 3, true);
                mtx = false;
                return;
            }

            // Update black box data
            blackBoxText.Read(bot.memory, blackBoxText.address);
            // Get first line from blackboxtext, see if it's the item we want
            // Get first line from blackboxtext, see if it's the item we want
            var thisItemName = blackBoxText.text.Split('\n')[0].Trim();
            if (!thisItemName.StartsWith(currentItem))
            {
                attemptsForCurrentItem++;  // Increment the attempt counter
                if (attemptsForCurrentItem > 3)
                {
                    outputLog += "Skipping item after 3 unsuccessful attempts: " + currentItem + "\n";
                    // Add the current item to ignored items if it's not already there
                    if (!ignoredItems.Contains(currentItem))
                    {
                        ignoredItems.Add(currentItem);
                    }
                    currentProgressIndex++;
                    attemptsForCurrentItem = 0; // Reset counter for the next item
                    mtx = false;
                    return;
                }
                bot.gameChat.SendMessage("Event", "/mc " + currentItem);
                await Task.Delay(500);
                mtx = false;
                return;
            }
            else
            {
                // Reset the counter if the expected item is found
                attemptsForCurrentItem = 0;
            }
            // See if it's a not found message
            if (blackBoxText.text.Contains("was not found on the public market")) {
                currentShopData[currentProgressIndex].sellPrice = ExtractScrapValue(blackBoxText.text) - 1;
                currentProgressIndex++;
                mtx = false;
                outputLog += "Item not found on public market: " + currentItem + "\n";
                return;
            }

            // Black box should be valid now, get data
            ExtractMCData(blackBoxText.text, out var buyData, out var sellData);
            var scrapValue = ExtractScrapValue(blackBoxText.text);
            long minimumPrice = scrapValue;
            scrapLog += $"{currentItem},{scrapValue}\n";
            if (sellData.Count > 0) minimumPrice = (long)(sellData[0].price * 1.1f);

            // If there's no buy data, continue because can't find price
            if(buyData.Count == 0) {
                currentProgressIndex++;
                mtx = false;
                outputLog += "Could not find item price: " + currentItem + "\n";
                return;
            }
            // If there's only one item then grab its price
            if(buyData.Count == 1 && buyData[0].shopName != ownShopName && buyData[0].location != ownShopLocation) {
                currentShopData[currentProgressIndex].sellPrice = buyData[0].price - 1;
                if(currentShopData[currentProgressIndex].sellPrice < scrapValue - 1) {
                    updatedLog += "Item price too low: " + currentItem + " " + currentShopData[currentProgressIndex].sellPrice + " < " + (scrapValue - 1) + "\n";
                    currentShopData[currentProgressIndex].sellPrice = minimumPrice - 1;
                }
                currentProgressIndex++;
                mtx = false;
                return;
            }
            // If there's more than one item, see if the first item has less than 10 quantity and the other has more than 10, if yes then grab the second's price else grab first's
            if(buyData.Count > 1) {
                var firstItemQuantity = buyData[0].amount;
                var secondItemQuantity = buyData[1].amount;

                var previousPrice = currentShopData[currentProgressIndex].sellPrice;
                if(firstItemQuantity < 10 && secondItemQuantity > 10) {
                    currentShopData[currentProgressIndex].sellPrice = buyData[1].price - 1;
                } else if(buyData[0].shopName != ownShopName && buyData[0].location != ownShopLocation) {
                    currentShopData[currentProgressIndex].sellPrice = buyData[0].price - 1;
                } else {
                    currentShopData[currentProgressIndex].sellPrice = buyData[1].price - 1;
                }

                if(minimumPrice != long.MaxValue && currentShopData[currentProgressIndex].sellPrice < minimumPrice - 1) {
                    currentShopData[currentProgressIndex].sellPrice = minimumPrice - 1;
                }

                if(previousPrice != currentShopData[currentProgressIndex].sellPrice) updatedLog += $"Updated price for {currentItem} from {previousPrice} to {currentShopData[currentProgressIndex].sellPrice}\n";

                currentProgressIndex++;
                mtx = false;
                return;
            }
            currentProgressIndex++;
            mtx = false;
        }

        public static bool HasFinished => currentProgressIndex >= currentShopData.Count;
        public static void GenerateOutputFiles()
        {
            if (!Directory.Exists("MCDataExtractor"))
            {
                Directory.CreateDirectory("MCDataExtractor");
            }
            File.WriteAllText("MCDataExtractor\\_output_log.txt", outputLog);

            var exportString = "";
            foreach (var item in currentShopData)
            {
                if (item.itemName == null || item.itemName == "") continue;
                exportString += item.GenerateExportString() + "\n";
            }
            File.WriteAllText("MCDataExtractor\\_output_changes.txt", updatedLog);
            File.WriteAllText("MCDataExtractor\\_output_export.txt", exportString);
            File.WriteAllText("MCDataExtractor\\_output_scrap_values.txt", scrapLog);
            ComputeUpgradeProfits(currentShopData);
        }
        /// <summary>
        /// For each base-item, compute profit = sell(SupTier) – 2×buy(prevTier),
        /// and dump all adjacent-tier profits to upgrade_report.csv.
        /// </summary>
        /// <summary>
        /// For each base-item whose name starts with Minor/Basic/Std/Good/Exc/Sup (with or without a trailing dot),
        /// compute profit = sell(next tier) – 2×buy(current tier),
        /// and dump all adjacent-tier profits to MCDataExtractor/upgrade_report.csv.
        /// </summary>
        /// <summary>
        /// Compute adjacent‐tier profits, emit:
        ///  • MCDataExtractor/upgrade_report.csv  ← all pairs
        ///  • MCDataExtractor/sup_upgrade_report.csv ← only those where ToTier==Sup and Profit>0
        /// </summary>
        private static void ComputeUpgradeProfits(List<ShopData> shopDataItems)
        {
            // 1) Prep valid tier names
            var validTiers = new HashSet<string>(
                Enum.GetNames(typeof(TierEnum)),
                StringComparer.OrdinalIgnoreCase
            );

            // 2) Build TierPrice list, sanitizing names and skipping invalid entries
            var tierPrices = shopDataItems
                .Select(item =>
                {
                    if (string.IsNullOrWhiteSpace(item.itemName))
                        return null;

                    // strip CR/LF, trim, split
                    var cleanName = item.itemName
                        .Replace("\r", "")
                        .Replace("\n", "")
                        .Trim();

                    var parts = cleanName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    var rawTier = parts[0].TrimEnd('.', ' ');   // handle "Std.", "Sup.", "Exc."

                    if (!validTiers.Contains(rawTier)) return null;
                    if (!Enum.TryParse<TierEnum>(rawTier, true, out var tier)) return null;

                    var baseName = string.Join(" ", parts.Skip(1)).Trim();

                    return new TierPrice
                    {
                        BaseName = baseName,
                        Tier = tier,
                        AvgBuy = item.buyPrice,
                        AvgSell = item.sellPrice
                    };
                })
                .Where(tp => tp != null)
                .ToList();

            // 3) Compute all adjacent-tier profits
            var reports = new List<UpgradeReport>();
            foreach (var grp in tierPrices.GroupBy(tp => tp.BaseName))
            {
                var ordered = grp.OrderBy(tp => tp.Tier).ToList();
                for (int i = 0; i < ordered.Count - 1; i++)
                {
                    var low = ordered[i];
                    var high = ordered[i + 1];
                    var cost = low.AvgBuy * 2;
                    var revenue = high.AvgSell;
                    var profit = revenue - cost;

                    reports.Add(new UpgradeReport
                    {
                        BaseName = low.BaseName,
                        FromTier = low.Tier,
                        ToTier = high.Tier,
                        Cost = cost,
                        Revenue = revenue,
                        Profit = profit
                    });
                }
            }

            // ensure output directory exists
            var dir = "MCDataExtractor";
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            //
            // 4A) Write full adjacent-tier report
            //
            using (var full = new StreamWriter(Path.Combine(dir, "upgrade_report.csv")))
            {
                full.WriteLine("BaseName,FromTier,ToTier,Cost,Revenue,Profit");
                foreach (var r in reports.OrderByDescending(r => r.Profit))
                {
                    var name = r.BaseName.Replace(",", " "); // avoid CSV issues
                    full.WriteLine($"{name},{r.FromTier},{r.ToTier},{r.Cost},{r.Revenue},{r.Profit}");
                }
            }

            //
            // 4B) Write sup-only report (only profitable Sup upgrades)
            //
            var supOnly = reports
                .Where(r => r.ToTier == TierEnum.Sup && r.Profit > 0)
                .OrderByDescending(r => r.Profit)
                .ToList();

            using (var sup = new StreamWriter(Path.Combine(dir, "sup_upgrade_report.csv")))
            {
                sup.WriteLine("BaseName,FromTier,Cost,Revenue,Profit");
                foreach (var r in supOnly)
                {
                    var name = r.BaseName.Replace(",", " ");
                    sup.WriteLine($"{name},{r.FromTier},{r.Cost},{r.Revenue},{r.Profit}");
                }
            }
        }
    }
}
