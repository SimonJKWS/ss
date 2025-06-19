using System;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ssbot_6_cs
{
    internal static class FileCacheHelper
    {
        private static readonly string CacheDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Weapon Data");

        static FileCacheHelper()
        {
            if (!Directory.Exists(CacheDirectory))
            {
                Directory.CreateDirectory(CacheDirectory);
            }
        }

        public static void WriteWeaponsToFile(string selectedCharacter, List<Weapon> weapons)
        {
            var filePath = GetCacheFilePath(selectedCharacter);
            var options = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var json = JsonSerializer.Serialize(weapons, options);
            File.WriteAllText(filePath, json);
        }

        // Change the method signature to ReadWeaponsFromFile to indicate it returns a list
        public static List<Weapon> ReadWeaponsFromFile(string selectedCharacter)
        {
            try
            {
                var filePath = GetCacheFilePath(selectedCharacter);
                if (File.Exists(filePath))
                {
                    var json = File.ReadAllText(filePath);
                    var weapons = JsonSerializer.Deserialize<List<Weapon>>(json) ?? new List<Weapon>();
                    // Log each weapon's details for verification
                    foreach (var weapon in weapons)
                    {
                        //Program.Log($"Weapon: {weapon.name}, DPS: {weapon.dps}, Range: {weapon.range}");
                    }
                    return weapons;
                }
                Program.Log($"No weapon file exists for {selectedCharacter}, returning an empty list.");
                return new List<Weapon>();
            }
            catch (Exception e)
            {
                Program.Log($"Error reading weapon data for {selectedCharacter}: {e.Message}");
                Program.LogException(e);
                return new List<Weapon>(); // Return an empty list or handle accordingly
            }
        }
        // Helper method to construct the file path
        private static string GetCacheFilePath(string selectedCharacter)
            {
                return Path.Combine(CacheDirectory, $"{selectedCharacter}.json");
            }

        
    }
internal class Weapon
    {
        // Private fields are capitalized
        private int Id;
        private string Name;
        private float Range;
        private float Dps;

        // Public properties to expose fields with lowercase names
        public int id { get => Id; set => Id = value; }
        public string name { get => Name; set => Name = value; }
        public float range { get => Range; set => Range = value; }
        public float dps { get => Dps; set => Dps = value; }

        // Compiled regex for performance
        private static readonly Regex namePattern = new Regex(@"^\d+x\s+", RegexOptions.Compiled);
        private static readonly Regex trimPattern = new Regex(@"\((s|h)\)$", RegexOptions.Compiled);

        public Weapon() { }

        //public Weapon(int id, string name, float range, float dps)
        //{
        //    this.Id = id;
        //    this.Name = name;
        //    this.Range = range;
        //    this.Dps = dps;
        //}

        //public void Update(Memory memory, string selectedCharacter)
        //{
                //Use clientName to identify cache
        //        Weapon cachedWeapon = FileCacheHelper.ReadWeaponFromFile(selectedCharacter);
        //        if (cachedWeapon != null)
        //    {
                // Use cached data
        //       this.Id = cachedWeapon.id;
        //       this.Name = cachedWeapon.name;
        //        this.Range = cachedWeapon.range;
        //        this.Dps = cachedWeapon.dps;
        //    }
        //        else
        //    {
         //           Id = memory.Read<int>(memory.selectedWeaponID.finalAddress);
        //            Name = "UNDEFINED NAME"; // Placeholder, assuming you'll implement this
         //           Range = memory.Read<float>(memory.selectedWeaponRange.finalAddress);
               // Implement DPS update logic if necessary

                    //After updating, save to cache
         //           FileCacheHelper.WriteWeaponToFile(selectedCharacter, this);
          //  }
        //}

        public void ReadFromGUI(BotInstance bot, nint address)
        {
            try
            {
                string rawName = bot.memory.ReadWString(address + 0x40);
                if (rawName.Contains("Anti-Transmographic Decombulator(s)"))
                {
                    bot.Log("Ignored weapon 'Anti-Transmographic Decombulator(s)'");
                    return; // Exit the method early if this weapon should be ignored
                }
                // Process the weapon name, DPS, and range from the GUI data
                Name = ProcessName(rawName);
                Dps = ProcessDps(bot.memory.ReadWString(address + 0x80));
                Range = ProcessRange(bot.memory.ReadWString(address + 0x180));
                bot.Log($"Equipped Weapons: '{Name}' DPS: '{Dps}' Range: '{Range}'");
                // The weapon object is now populated and can be added to the weapons list managed by BotInstance
            }
            catch (Exception e)
            {
                Program.LogException(e);
            }
        }

        private string ProcessName(string rawName)
        {
            // 1) Remove any trailing " x<digit+>" (e.g. " Sword x2")
            string noCount = Regex.Replace(rawName, @"\s*x\d+$", "");

            // 2) Your existing cleansers
            var processed = namePattern.Replace(noCount, "");
            processed = trimPattern.Replace(processed, "").Trim();

            return processed;
        }

        private float ProcessDps(string rawDps)
        {
            if (float.TryParse(rawDps, out float parsedDps))
            {
                return parsedDps;
            }
            else
            {
                Program.LogError($"Failed to parse DPS from '{rawDps}'");
                return 0f; // Default or error value
            }
        }

        public float ProcessRange(string rawRange)
        {
            //Program.Log($"Raw range input: '{rawRange}'"); // Log the raw input for debugging
            if (float.TryParse(rawRange, out float parsedRange))
            {
                //Program.Log($"Parsed range: {parsedRange}"); // Log the parsed value for debugging
                return parsedRange;
            }
            else
            {
                //Program.LogError($"Failed to parse range from '{rawRange}'"); // Log the error for debugging
                return 0f; // Return a default or error value
            }
        }


    }
}