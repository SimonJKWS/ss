using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal static class Utils {
        public static string GenerateTradeImport(long sellprice, long buyprice, long maxbuy, long maxsell, long maxmake, string name) {
            return sellprice + " | " + buyprice + " | " + maxbuy + " | " + maxsell + " | " + maxmake + " | " + name;
        }

        public static Dictionary<string, long> itemPriceData = new();

        public static void SaveItemPriceData() {
            lock(Utils.itemPriceData) {
                using(var file = File.CreateText("extracted_itemPrices.json")) {
                    var json = JsonConvert.SerializeObject(Utils.itemPriceData, Formatting.Indented);
                    file.Write(json.ToString());
                    file.Close();
                }
            }
        }
        public static void LoadItemPriceData() {
            lock(Utils.itemPriceData) {
                itemPriceData.Clear();
                if(File.Exists("extracted_itemPrices.json")) {
                    using(var file = File.OpenText("extracted_itemPrices.json")) {
                        var json = file.ReadToEnd();
                        Utils.itemPriceData = JsonConvert.DeserializeObject<Dictionary<string, long>>(json);
                        file.Close();
                    }
                }
            }
        }

        public static string GenerateLootDumpString(ref List<Inventory.Item> items, BotInstance bot) {
            if(items.Count == 0) return "";
            // Create dump string
            string str = $"===== {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")} - {bot.playerEntity?.name ?? "-"} =====\r\n";
            long estimatedGain = 0;
            foreach(var item in items) {
                long thisItemPrice = 0;
                string gainStr = "?";
                if(Utils.itemPriceData.TryGetValue(item.name.Trim('*'), out thisItemPrice)) {
                    long gain = thisItemPrice * item.quantity;
                    estimatedGain += gain;
                    gainStr = ShortenNumber(gain);
                }
                str += $"{item.name} x{item.quantity}: {gainStr}\r\n";
            }
            str += $"Total estimated gain: {ShortenNumber(estimatedGain)}";
            return str;
        }

        public static string ShortenNumber(long number) {
            if(number < 1000) return number.ToString();
            if(number < 1000000) return (number / 1000) + "K";
            if(number < 1000000000) return (number / 1000000) + "M";
            if(number < 1000000000000) return (number / 1000000000) + "B";
            return (number / 1000000000000) + "T";
        }
    }
}
