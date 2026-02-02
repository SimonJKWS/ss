using Newtonsoft.Json;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms.VisualStyles;
using System.Linq;

namespace ssbot_6_cs {
    internal static class Program {
        public static List<BotInstance> bots = new();
        public const string DATA_FOLDER = "data/";
        public const string SAVES_FOLDER = "saves/";
        public const string STATS_FOLDER = "stats/";
        public static long time => DateTimeOffset.Now.ToUnixTimeMilliseconds();
        public static float startTime { get; private set; }
        public static float elapsedTime => time - startTime;

        public static Lockouts globalLockouts = new();

        public static bool allBotsPaused;
        public enum ClientRenderMode { Fast, Slow, VerySlow }
        public static ClientRenderMode clientRenderMode;

        public static string gameExecutablePath = "";

        #region ===== Semi constants

        public static List<SuperItem> superItems = new() {
            new() { itemName = "Forerunner's Shelling Focus" },
            new() { itemName = "Voulge Charge Drone Device" },
            new() { itemName = "Coordinator Gemini Support Platform" },
            new() { itemName = "Bunkered Offense Protocol" },
            new() { itemName = "Armored Deployer Platform Device" },
            new() { itemName = "Kalthi Capital Repulsion Blast" },
            new() { itemName = "Inferior Foundaries" },
            new() { itemName = "Temporal Field Emitter" },
            new() { itemName = "Chelonic Call" },
            new() { itemName = "Crystalline Shell" },
            new() { itemName = "Fallen Shelling Focus" },
            new() { itemName = "Ruined Shujaa Cannon" },
            //new() { itemName = "Nanotech Enhancing Beam" },
            new() { itemName = "Heavy Repair Rejigger Drone Device" },
            new() { itemName = "Heavy Thunder Drone Device" },
            new() { itemName = "Skilled Spotter Device" },
            //new() { itemName = "Skilled Sniper Blind Device" },
            new() { itemName = "Amplified Field Amplification Device", useConditions = (BotInstance bot) => { return bot.energyPercent > 0.5f; }  },
            new() { itemName = "Captain's Offensive Protocol", useConditions = (BotInstance bot) => { return bot.energyPercent > 0.5f; }   },
            new() { itemName = "Captain's Aggressive Protocol", useConditions = (BotInstance bot) => { return bot.energyPercent > 0.5f; }   },
            //new() { itemName = "Hull Regeneration", },
            //new() { itemName = "Nest Drone Device" },
            new() { itemName = "Large Field Hospital", useConditions = (BotInstance bot) => { return bot.shieldPercent < 0.9f; } },
            new() { itemName = "Large Shield Battery", useConditions = (BotInstance bot) => { return bot.shieldPercent < 0.8f; } },
            //new() { itemName = "Wrathful Commander's Fabricated Armada" }, //useConditions = (BotInstance bot) => {
                //return bot.combatai != null && bot.GetSelectedTargetID() == bot.combatai.targetId;
            //} }
        };
        public const string EarthforceLayerName = "EarthForce Space";
        public static readonly string[] P2PLayers = new string[] {
            "Perilous Space", "Kalthi Depths", "Subspace Dimension"
        };
        public static readonly string[] DoNotAttackTeams = new string[] { "Kalthi Armada", "Kalthi Admiralty", "Star Revolution X" };

        public static readonly string[] DoNotAttackPlayerTeams = new string[] { "Star Revolution X", "Eminence Front" };

        public static readonly string[] MainWeapons = new string[] {
            "Advanced Red Photon Asteroid Drill", "Capital Armageddon Laser Core", "Capital Armageddon Laser Prototype", "Hermes Fire Starter"
        };


        public static readonly string[] GreenTrackers = new string[]
        {
            "Temporal Tracker"
        };

        public static readonly string[] BlueTrackers = new string[]
        {
            "Tuned Temporal Tracker"
        };
        public static readonly string[] TorchNames = new string[] { "Radish Torch", "Twisted Torch", "Nectar Torch" };
        public static readonly string[] DPEAuraNames = new string[] { "Celestial Offensive Order", "Celestial Devastation Order","Commander's Elevation", "Commander's Enlightenment" };
        public static readonly string[] HealingWeapons = new string[] { "Anti-Transmographic Decombulator" };
       
        public static readonly string[] ShellSpeedBoost = new string[] { "Matriarchal Blessing" };
        
        public static readonly string[] ShieldRegenTweakGenNames = new string[] { "Super Shield Service", "Shield Salvation Device", "Large Shield Battery" };
        public static readonly string[] AfterburnerTweakGenNames = new string[] { "Oilheart's Best Supersonic Afterburner" };
        
        public static readonly string[] Scoops = new string[] { "Twisted Vortex Scoop" };
        public static readonly string[] PullTractors = new string[] { "Flaming Snow Reign", "Blasphemous Fervor" };

        // Engi
        public static readonly string[] HPSDrones = new string[] { "Red Medic", "Twisted Extensive Charge Drone", "Samgrahaka Bhisajvar", "Celestial Siege Drone" };       
        public static readonly string[] ElecTractors = new string[] { "Twisted Energizing Beam", "Zeus' Energizing Beam" };

        // Ranger
        public static readonly string[] RangerDevice = new string[] { "Ranger Quick Scope" };

        // GUNNER
        public static readonly string[] GunnerDB = new string[] { "Gunner Targeting Computer" };
        public static readonly string[] GunnerTweaks = new string[] { "Fallen Shelling Focus", "Ruined Shujaa Cannon" };

        // FC
        public static readonly string[] TravelAuraNames = new string[] { "Capital Ship Traveling Field 6", "Capital Ship Traveling Field 7", "Capital Ship Traveling Field 8" };
        public static readonly string[] FieldAmplifierNames = new string[] { "Amplified Field Amplification Device" };
        public static readonly string[] GroupTranswarpNames = new string[] { "Blue Photon Armada Transwarp" };
        public static readonly string[] SelfTranswarpNames = new string[] { "?" };
        public static readonly string[] MissileNames = new string[] { "Red Piercing Missile", "Visphotakapad Ksaravis'ayu", "Ksaravis'ayu", "Large MIRV Rocket", "Large Paxian Missile", "Medium Paxian Missile", "Large Disintergrator Missile" };
        public static readonly string[] MissileCrateNames = new string[] { "Ammo Crate - Red Piercing Missile", "Visphotakapad Ksaravis'ayu Pod", "Ksaravis'ayu Pod", "Ammo Crate - Large MIRV Rocket", "Ammo Crate - Large Paxian Missile", "Ammo Crate - Medium Paxian Missile", "Ammo Crate - Large Disintergrator Missile" };
        public static readonly string[] FighterNames = new string[] {
            "Korbolko the Barbarous", "Delquad Spawn", "Ayudhin Fighter",  "Nightfury Hatchling", "Pax Cosmologica Fighter",  "Kidd's Henchman",  "Hawk Hatchling", "Harrier Hatchling", "Zeus Chair", "Qokuji'qii", "Panther Kitten Fighter", "Cerberus Fighter", "Honey Striker", "Twisted Striker"
        };
        //SD
        public static readonly string[] SDTracker = new string[] { "Speed Demon Target Tracker" };
        public static readonly string[] SDTweak = new string[] { "Fallen Shelling Focus", "Ruined Shelling Focus" };
        public static readonly string[] SDDevice = new string[] { "Speed Demon Overdrive Device" };
        public static readonly string[] SDWeapon = new string[] { "Slice and Dice" };

        // Anatolia Related
        public static readonly string[] Crests = new string[] { "Cache of Anatolian Crests" };

        // JY TWEAKS
        public static readonly string[] JYTweaks = new string[] { "Junkyard Defensive Aggression Pill", "Junkyard Quickened Abilities Pill", "Junkyard Regenerative Powershot Pill", "Junkyard Marksman's Aim Pill" };

        public static readonly string[] BlockerDevices = new string[] { "Advanced Blockade" };

        // WARP DEVICES
        public static readonly string[] WarperDevices = new string[] { "Peacekeeper's Displacer", "Fallen Rapid Relocator"};
        public static readonly string[] WarperDevices2 = new string[] { "Hyperdrive Propulsion Systems 1000", "Hyperdrive Propulsion Systems 5000", "Peacekeeper's Displacer" };
        // SHM RELATED
        public static readonly string[] MatriachHPS = new string[] { "Matriarchal Overwhelming Fury", "Large Field Hospital" };

        //Fueled Banks:
        public static readonly string[] ENMEngeryBanks = new string[] { "Empyreal Inferno Core", "Red Photon Power Matrix", "Gargantuan Yallow" };
        public static readonly string[] EnergonEngeryBanks = new string[] { "Energon Vigor" };
        public static readonly string[] PromEnergyBanks = new string[] { "HBT-900 Energy", "Celestial Stellar Battery" };
        // Prospecting (Temp: ,"Perilous Space", "Kalthi Depths", "Subspace Dimension"
        public static readonly string[] ProspectableLayers = new string[] { 
            "EarthForce Space", "Wild Space", 
            //"Kalthi Depths" 
            //"Perilous Space"
        };

        public static readonly string[] SystemScanners = new string[] { "EDVAC Intensive Prospecting Scanner", "Test Prospect Scanner" };
        public static readonly string[] SurfaceScanners = new string[] { "Assayer's Scanner", "Test Scanner" };
        public static readonly string[] ProspectorBeams = new string[] { "Drilling Beam", "Deeper Core Drilling Beam", "Precision Drilling Beam", "Sensitive Drilling Beam" };
        public static readonly string[] IgnoredProspectableNodes = new string[] 
        { "Silicon", "Metals", "Nuclear Waste", "Xeno Isotope", "Pyrite", 
          //"Tin", "Jelly Beans", "Copper", "Titanium", "Rubicite", "Laconia", "Diamond", "Gold", "Alien Bacteria", "Bacta", "Frozen Blob", "Promethium Crystals", "Platinum"

        };

        public const long ProspectingCooldown = 48 * 60 * 60 * 1000; // 48 hours

        // Bases
        public static readonly string[] PlanetScanners = new string[] { "Armada Planet Scanner" };
        // Base
        public static string homeGalaxy = "Lewis"; //  "Lychee" "Suyoto"
        public static string dumpBase = "Dump";
        public static string team = "Trawlers";     // "Eminence Front"  "Trawlers"
        public static string homeAIBase = "Zoimer";     //AI Base in HomeGalaxy (Where ships are docked)

        public static string homeGalaxyEF = "Silence";
        public static string dumpBaseEF = "Dump";
        public static string teamEF = "Eminence Front";
        public static string homeAIBaseEF = "Malanje";

        public static readonly string[] AnatolianGalaxies = new[]
        {
            "Thrace",
            "Aeolis",
            "Galatia",
            "Caria",
            "Phyrgia",
            "Ionia",
            "Pisidia",
            "Troad",
            "Pamphylia",
            "Lydia",
            "Pontus",
            "Cilicia",
            "Doris",
            "Paphlagonia",
            "Lycaonia",
            "Bithynia",
            "Mysia",
            "Lycia"
        };

        public class Account
        {
            public string Username { get; set; }
            public string Character { get; set; }
            public int Index { get; set; }   // 1–5
        }
        public static List<Account> Accounts = new List<Account>
{
    new Account { Username = "panzer50",  Character = "Curse", Index = 3 },
    new Account { Username = "DeformedStar12",  Character = "Torment", Index = 1 },
    new Account { Username = "DeformedStar11",  Character = "Sedative", Index = 1 },
    new Account { Username = "itootall",  Character = "Methadone", Index = 1 },
    new Account { Username = "The White Wizard11",  Character = "Ion Cannon", Index = 1 },
    new Account { Username = "manunited",  Character = "Paracetamol", Index = 1 },
    new Account { Username = "third account",  Character = "Ice Lake", Index = 1 },
    new Account { Username = "AC1504",  Character = "Anaesthetic", Index = 1 },
    new Account { Username = "thyra",  Character = "Morphine", Index = 3 },
    new Account { Username = "ramuthra",  Character = "Suicidal Sid", Index = 1 },
    new Account { Username = "ohm",  Character = "GeorgOhm", Index = 1 },
    // …add one entry per alt
};
        public static List<string> forbiddenSystems = new();
        public static List<string> bossSystems = new();
        #endregion
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            ApplicationConfiguration.Initialize();
            
            startTime = time;
            ClassData.Setup();
            using (Process.GetCurrentProcess())
            using(ProcessModule module = Process.GetCurrentProcess().MainModule) {
                _hookId = SetWindowsHookEx(WH_KEYBOARD_LL, HookCallback, GetModuleHandle(module.ModuleName), 0);
            }
            ItemDatabase.FixMultiplierShittery();
            Application.Run(new BotWindow());
            UnhookWindowsHookEx(_hookId);
        }

        public static void Log(string str)
        {
            ThreadHelperClass.AppendText(BotWindow.instance, BotWindow.instance?.consoleText, str + "\r\n");
            ThreadHelperClass.ScrollToCaret(BotWindow.instance, BotWindow.instance?.consoleText);
        }
        public static void LogError(string str, bool stackTrace = true)
        {
            var text = $"{str}\r\n";
            // Get stacktrace line
            //if(stackTrace) {
            //    var stackTraceLine = new StackTrace().GetFrame(1).ToString();
            //    text += $" l{stackTraceLine}\r\n";
            //}
            ThreadHelperClass.AppendText(BotWindow.instance, BotWindow.instance?.consoleText, text, Color.Red);
            ThreadHelperClass.ScrollToCaret(BotWindow.instance, BotWindow.instance?.consoleText);
        }
        public static void LogSpecial(string str)
        {
            ThreadHelperClass.AppendText(BotWindow.instance, BotWindow.instance?.consoleText, $"{str}\r\n", Color.LightBlue);
            ThreadHelperClass.ScrollToCaret(BotWindow.instance, BotWindow.instance?.consoleText);
        }
        public static void LogBlue(string str)
        {
            ThreadHelperClass.AppendText(BotWindow.instance, BotWindow.instance?.consoleText, str + "\r\n", Color.LightBlue);
            ThreadHelperClass.ScrollToCaret(BotWindow.instance, BotWindow.instance?.consoleText);
        }
        public static void LogRed(string str)
        {
            ThreadHelperClass.AppendText(BotWindow.instance, BotWindow.instance?.consoleText, str + "\r\n", Color.IndianRed);
            ThreadHelperClass.ScrollToCaret(BotWindow.instance, BotWindow.instance?.consoleText);
        }
        public static void LogGreen(string str)
        {
            ThreadHelperClass.AppendText(BotWindow.instance, BotWindow.instance?.consoleText, str + "\r\n", Color.DarkGreen);
            ThreadHelperClass.ScrollToCaret(BotWindow.instance, BotWindow.instance?.consoleText);
        }
        public static void LogOrange(string str)
        {
            ThreadHelperClass.AppendText(BotWindow.instance, BotWindow.instance?.consoleText, str + "\r\n", Color.Orange);
            ThreadHelperClass.ScrollToCaret(BotWindow.instance, BotWindow.instance?.consoleText);
        }
        public static void LogBrown(string str)
        {
            ThreadHelperClass.AppendText(BotWindow.instance, BotWindow.instance?.consoleText, str + "\r\n", Color.Brown);
            ThreadHelperClass.ScrollToCaret(BotWindow.instance, BotWindow.instance?.consoleText);
        }
        public static void LogWhite(string str)
        {
            ThreadHelperClass.AppendText(BotWindow.instance, BotWindow.instance?.consoleText, str + "\r\n", Color.White);
            ThreadHelperClass.ScrollToCaret(BotWindow.instance, BotWindow.instance?.consoleText);
        }
        public static void LogPurple(string str)
        {
            ThreadHelperClass.AppendText(BotWindow.instance, BotWindow.instance?.consoleText, str + "\r\n", Color.Purple);
            ThreadHelperClass.ScrollToCaret(BotWindow.instance, BotWindow.instance?.consoleText);
        }
        public static void LogException(Exception e) {
            var text = $"[EXCEPTION]:{e.Message}\r\n";
            var stackTrace = e.StackTrace;
            text += stackTrace + "\r\n";

            ThreadHelperClass.AppendText(BotWindow.instance, BotWindow.instance?.consoleText, text, Color.Red);
            ThreadHelperClass.ScrollToCaret(BotWindow.instance, BotWindow.instance?.consoleText);
        }

        public static void LogToFile(string str, string filename) {
            lock(STATS_FOLDER) {
                if(!Directory.Exists(STATS_FOLDER)) {
                    Directory.CreateDirectory(STATS_FOLDER);
                }

                var path = $"{STATS_FOLDER}{filename}.txt";
                if(!File.Exists(path)) {
                    File.Create(path).Close();
                }
                File.AppendAllText(path, $"{str}\r\n");
            }
        }


        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && wParam == (IntPtr)WM_KEYDOWN)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                Keys pressedKey = (Keys)vkCode;
                try
                {
                    if (CommandRegistry.HotkeyCommands.ContainsKey(pressedKey))
                    {
                        CommandRegistry.HotkeyCommands[pressedKey].Invoke();
                        goto ret;
                    }
                }
                catch (Exception e)
                {
                    Program.LogException(e);
                }
            }
        ret:
            return CallNextHookEx(_hookId, nCode, wParam, lParam);
        }
        #region Import or related
        // Win32 API constants
        private const int LOGPIXELSX = 88;
        private const int LOGPIXELSY = 90;

        // Win32 API functions
        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("gdi32.dll")]
        private static extern int GetDeviceCaps(IntPtr hdc, int nIndex);

        // Helper function to get the DPI scaling factor
        public static float GetDPIScaling() {
            IntPtr hdc = GetDC(IntPtr.Zero);
            int dpiX = GetDeviceCaps(hdc, LOGPIXELSX);
            int dpiY = GetDeviceCaps(hdc, LOGPIXELSY);
            return dpiX / 96f; // Assuming that X and Y DPI are the same (96 DPI is 100% scaling)
        }

        private static IntPtr _hookId = IntPtr.Zero;

        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        public static BotInstance? GetForegroundWindowBot() {
            var foregroundWindow = GetForegroundWindow();
            lock(Program.bots) {
                foreach(var bot in Program.bots) {
                    if(bot.hWindow == foregroundWindow) {
                        return bot;
                    }
                }
            }
            return null;
        }

        #endregion
        #region GetProcessList
        [StructLayout(LayoutKind.Sequential)]
        public struct PROCESSENTRY32 {
            public uint dwSize;
            public uint cntUsage;
            public uint th32ProcessID;
            public IntPtr th32DefaultHeapID;
            public uint th32ModuleID;
            public uint cntThreads;
            public uint th32ParentProcessID;
            public int pcPriClassBase;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szExeFile;
        }
        [DllImport("kernel32.dll")]
        public static extern IntPtr CreateToolhelp32Snapshot(uint dwFlags, uint th32ProcessID);

        [DllImport("kernel32.dll")]
        public static extern bool Process32First(IntPtr hSnapshot, ref PROCESSENTRY32 lppe);

        [DllImport("kernel32.dll")]
        public static extern bool Process32Next(IntPtr hSnapshot, ref PROCESSENTRY32 lppe);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr hObject);

        public static void GetProcessList(string processName, ref List<uint> processList) {
            lock(processList) {
                processList.Clear();
                IntPtr hSnapshot = CreateToolhelp32Snapshot(0x2, 0); // TH32CS_SNAPPROCESS = 0x2
                if(hSnapshot == IntPtr.Zero) {
                    Console.WriteLine("CreateToolhelp32Snapshot: invalid handle");
                    return;
                }

                PROCESSENTRY32 pe32 = new PROCESSENTRY32();
                pe32.dwSize = (uint)Marshal.SizeOf(typeof(PROCESSENTRY32));

                if(!Process32First(hSnapshot, ref pe32)) {
                    Console.WriteLine("Process32First");
                    CloseHandle(hSnapshot);
                    return;
                }

                do {
                    string processNameW = pe32.szExeFile;
                    if(string.Equals(processNameW, processName, StringComparison.OrdinalIgnoreCase)) {
                        processList.Add(pe32.th32ProcessID);
                    }
                } while(Process32Next(hSnapshot, ref pe32));

                CloseHandle(hSnapshot);
            }
        }
        #endregion
        #region GetProcessWindow    
        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProcDelegate lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        private delegate bool EnumWindowsProcDelegate(IntPtr hWnd, IntPtr lParam);

        public static IntPtr GetProcessWindow(uint dwProcessId) {
            IntPtr result = 0;

            EnumWindows((hWnd, lParam) => {
                uint windowProcessId;
                GetWindowThreadProcessId(hWnd, out windowProcessId);
                if(windowProcessId == dwProcessId) {
                    result = hWnd;
                    return false;
                }
                return true;
            }, IntPtr.Zero);

            return result;
        }
        #endregion

        public static BotInstance CreateNewBotInstance(uint processId = 0) {
            var newBot = new BotInstance();
            newBot.CreateBot();
            Program.bots.Add(newBot);
            if(processId != 0) newBot.Attach(processId);
            return newBot;
        }

        public static void SaveData() {
            var lockoutsPath = "globalLockouts.json";
            globalLockouts.ClearOld();
            using(var file = File.CreateText(lockoutsPath)) {
                var json = JsonConvert.SerializeObject(globalLockouts, Formatting.Indented);
                file.Write(json.ToString());
                file.Close();
            }
        }



        public static void LoadData() {
            // Get game executable path
            gameExecutablePath = File.ReadAllText("settings/gameExecutablePath.txt");
            // Universe map
            UniverseMap.Load();
            // Lockouts
            var lockoutsPath = "globalLockouts.json";
            if(File.Exists(lockoutsPath)) {
                using(var file = File.OpenText(lockoutsPath)) {
                    var json = file.ReadToEnd();
                    globalLockouts = JsonConvert.DeserializeObject<Lockouts>(json);
                    file.Close();
                }
            }
            // Forbidden systems
            var path = "forbidden systems.txt";
            if(File.Exists(path)) {
                using(var file = File.OpenText(path)) {
                    string line;
                    while((line = file.ReadLine()) != null) {
                        forbiddenSystems.Add(line);
                    }
                    file.Close();
                }
            } else {
                Program.LogError("Did not find [forbidden systems.txt] file");
            }
            // Boss systems
            path = "boss systems.txt";
            if(File.Exists(path)) {
                using(var file = File.OpenText(path)) {
                    string line;
                    while((line = file.ReadLine()) != null) {
                        bossSystems.Add(line);
                    }
                    file.Close();
                }
            } else {
                Program.LogError("Did not find [boss systems.txt] file");
            }

            // Item price data
            Utils.LoadItemPriceData();
        }
    }
}