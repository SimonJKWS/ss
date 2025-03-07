using Newtonsoft.Json;
using System.Diagnostics;
using System.Runtime.InteropServices;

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
        public static readonly string[] DoNotAttackTeams = new string[] { "Kalthi Armada" };

        public static readonly string[] MainWeapons = new string[] {
            "Advanced Red Photon Asteroid Drill", "Capital Armageddon Laser Core", "Capital Armageddon Laser Prototype", "Hermes Fire Starter"
        };
        public static readonly string[] FighterNames = new string[] {
            "Delquad Spawn", "Ayudhin Fighter",  "Nightfury Hatchling", "Pax Cosmologica Fighter",  "Kidd's Henchman",  "Hawk Hatchling", "Harrier Hatchling", "Zeus Chair", "Qokuji'qii", "Panther Kitten Fighter", "Cerberus Fighter", "Honey Striker", "Twisted Striker" 
        };
        public static readonly string[] TorchNames = new string[] { "Radish Torch", "Twisted Torch", "Nectar Torch" };
        public static readonly string[] DPEAuraNames = new string[] { "Commander's Enlightenment" };
        public static readonly string[] TravelAuraNames = new string[] { "Capital Ship Traveling Field 6" };
        public static readonly string[] FieldAmplifierNames = new string[] { "Amplified Field Amplification Device" };
        public static readonly string[] GroupTranswarpNames = new string[] { "Blue Photon Armada Transwarp" };
        public static readonly string[] SelfTranswarpNames = new string[] { "?" };
        public static readonly string[] ShieldRegenTweakGenNames = new string[] { "Super Shield Service", "Shield Salvation Device" };
        public static readonly string[] AfterburnerTweakGenNames = new string[] { "Oilheart's Best Supersonic Afterburner" };
        public static readonly string[] ElecTractors = new string[] { "Twisted Energizing Beam", "Zeus' Energizing Beam" };
        public static readonly string[] PullTractors = new string[] { "Flaming Snow Reign" };
        public static readonly string[] MissileNames = new string[] { "Visphotakapad Ksaravis'ayu", "Ksaravis'ayu", "Large MIRV Rocket", "Large Paxian Missile", "Medium Paxian Missile", "Large Disintergrator Missile" };
        public static readonly string[] MissileCrateNames = new string[] { "Visphotakapad Ksaravis'ayu Pod", "Ksaravis'ayu Pod", "Ammo Crate - Large MIRV Rocket", "Ammo Crate - Large Paxian Missile", "Ammo Crate - Medium Paxian Missile", "Ammo Crate - Large Disintergrator Missile" };

        // Prospecting (Temp: ,"Perilous Space", "Kalthi Depths", "Subspace Dimension"
        public static readonly string[] ProspectableLayers = new string[] { 
            "EarthForce Space", "Wild Space","Perilous Space",
        };

        public static readonly string[] SystemScanners = new string[] { "EDVAC Intensive Prospecting Scanner", "Test Prospect Scanner" };
        public static readonly string[] SurfaceScanners = new string[] { "Assayer's Scanner", "Test Scanner" };
        public static readonly string[] ProspectorBeams = new string[] { "Drilling Beam", "Deeper Core Drilling Beam", "Precision Drilling Beam", "Sensitive Drilling Beam" };
        public static readonly string[] IgnoredProspectableNodes = new string[] { "Silicon", "Metals", "Nuclear Waste", "Xeno Isotope", "Pyrite", "Tin" };

        public const long ProspectingCooldown = 48 * 60 * 60 * 1000; // 48 hours

        // Bases
        public static readonly string[] PlanetScanners = new string[] { "Armada Planet Scanner" };
        // Base
        public static string homeGalaxy = "Mizar"; //  "Lychee" "Suyoto"
        public static string dumpBase = "Dump";
        public static string team = "Trawlers";     // "Eminence Front"  "Trawlers"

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

            using(Process.GetCurrentProcess())
            using(ProcessModule module = Process.GetCurrentProcess().MainModule) {
                _hookId = SetWindowsHookEx(WH_KEYBOARD_LL, HookCallback, GetModuleHandle(module.ModuleName), 0);
            }

            Application.Run(new BotWindow());
            UnhookWindowsHookEx(_hookId);
        }

        public static void Log(string str) {
            ThreadHelperClass.AppendText(BotWindow.instance, BotWindow.instance?.consoleText, str + "\r\n");
            ThreadHelperClass.ScrollToCaret(BotWindow.instance, BotWindow.instance?.consoleText);
        }
        public static void LogError(string str, bool stackTrace = true) {
            var text = $"{str}\r\n";
            // Get stacktrace line
            //if(stackTrace) {
            //    var stackTraceLine = new StackTrace().GetFrame(1).ToString();
            //    text += $" l{stackTraceLine}\r\n";
            //}
            ThreadHelperClass.AppendText(BotWindow.instance, BotWindow.instance?.consoleText, text, Color.Red);
            ThreadHelperClass.ScrollToCaret(BotWindow.instance, BotWindow.instance?.consoleText);
        }
        public static void LogSpecial(string str) {
            ThreadHelperClass.AppendText(BotWindow.instance, BotWindow.instance?.consoleText, $"{str}\r\n", Color.LightBlue);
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


        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam) {
            if(nCode >= 0 && wParam == (IntPtr)WM_KEYDOWN) {
                int vkCode = Marshal.ReadInt32(lParam);
                try {
                    if((Keys)vkCode == Keys.F1) { // Ap to leader in the same location
                        var leader = AI_Assist.GetLeaderBot();
                        if(leader == null) {
                            Program.LogSpecial("Leader not found");
                            goto ret;
                            
                        }
                        lock(Program.bots) {
                            foreach(var bot in Program.bots) {
                                if(bot == leader || bot.IsDead) continue;
                                if(bot.currentLocation != leader.currentLocation) continue;
                                if(bot.ai is AI_Assist) {
                                    bot.Autopilot(leader.playerEntity.position);
                                }
                            }
                        }
                    } else if((Keys)vkCode == Keys.F2) { // Ap to leader's target in the same location
                        var leader = AI_Assist.GetLeaderBot();
                        lock(Program.bots) {
                            if(leader == null) {
                                Program.LogSpecial("Leader not found");
                                goto ret;
                            }
                            var leadersTarget = leader.entityList.GetEntityByID(leader.GetSelectedTargetID());
                            if(leadersTarget == null) {
                                Program.LogSpecial("Leader's target not found");
                                goto ret;
                            }

                            foreach(var bot in Program.bots) {
                                if(bot == leader || bot.IsDead) continue;
                                if(bot.currentLocation != leader.currentLocation) continue;
                                if(bot.ai is AI_Assist) bot.Autopilot(leadersTarget.position);
                            }
                        }
                    } else if((Keys)vkCode == Keys.F3) { // Set as priority target
                        var leader = AI_Assist.GetLeaderBot();
                        if(leader == null) {
                            Program.LogSpecial("Leader not found");
                            goto ret;
                        }
                        var targetId = leader.GetSelectedTargetID();
                        if(targetId == 0) {
                            Program.LogSpecial("Leader's target not found");
                            goto ret;
                        }
                        lock(bots) {
                            foreach(var bot in bots) {
                                if(bot.ai is not AI_Assist assistAI) continue;
                                assistAI.priorityTargetId = targetId;
                            }
                        }
                    } else if((Keys)vkCode == Keys.F5) { // Warp all except leader
                        var leaderBot = AI_Assist.GetLeaderBot();
                        lock(bots) {
                            foreach(var bot in bots) {
                                if(bot == leaderBot || bot.IsDead) continue;
                                bot.SendKey((char)Keys.F);
                            }
                        }
                    } else if ((Keys)vkCode == Keys.F4) { // Ap to leader's target in the same location
                        var leader = AI_Assist.GetLeaderBot();
                        lock (Program.bots)
                        {
                            if (leader == null)
                            {
                                Program.LogSpecial("Leader not found");
                                goto ret;
                            }
                            var leadersTarget = leader.entityList.GetEntityByID(leader.GetSelectedTargetID());
                            if (leadersTarget == null)
                            {
                                Program.LogSpecial("Leader's target not found");
                                goto ret;
                            }

                            foreach (var bot in Program.bots)
                            {
                                if (bot == leader || bot.IsDead) continue;
                                if (bot.currentLocation != leader.currentLocation) continue;
                                if (bot.ai is AI_Assist) bot.Autopilot(leadersTarget.position);
                                bot.TryUseSpeedUp(leadersTarget.position);
                                
                            }
                        }

                        //else if((Keys)vkCode == Keys.F5) { // Lock to position
                        //var selectedBot = GetForegroundWindowBot();
                        //if(selectedBot == null) goto ret;
                        //selectedBot.LockCharacterPosition();

                    } else if((Keys)vkCode == Keys.F6) { // Unset priority target
                        lock(bots) {
                            foreach(var bot in bots) {
                                if(bot.ai is not AI_Assist assistAI) continue;
                                assistAI.priorityTargetId = 0;
                            }
                        }
                    } else if((Keys)vkCode == Keys.F7) { // Unset forced galaxy on selected bot
                        var selectedBot = GetForegroundWindowBot();
                        if(selectedBot == null) goto ret;
                        selectedBot.forceMoveToGalaxy = "";

                    } else if((Keys)vkCode == Keys.F8) {

                    } else if((Keys)vkCode == Keys.F9) {

                    } else if((Keys)vkCode == Keys.F10) { // Stop all ships in the same gal as leader
                        var leader = AI_Assist.GetLeaderBot();
                        if(leader == null) {
                            Program.LogSpecial("Leader not found");
                            goto ret;
                        }
                        lock(Program.bots) {
                            foreach(var bot in bots) {
                                if(bot == leader) continue;
                                if(bot.currentLocation != leader.currentLocation) continue;
                                bot.StopShip();
                                bot.forceMoveToGalaxy = "";
                            }
                        }
                    } else if((Keys)vkCode == Keys.F11) { // Get to leader's gal
                        var leader = AI_Assist.GetLeaderBot();
                        if(leader == null) {
                            Program.LogSpecial("Leader not found");
                            goto ret;
                        }
                        var leaderGalaxy = leader.currentLocation;
                        if(leaderGalaxy == null) {
                            Program.LogSpecial("Leader's galaxy not found");
                            goto ret;
                        }
                        lock(Program.bots) {
                            foreach(var bot in bots) {
                                if(bot == leader) continue;
                                bot.forceMoveToGalaxy = leaderGalaxy;
                            }
                        }
                    } else if((Keys)vkCode == Keys.F12) { // Set leader
                        var bot = GetForegroundWindowBot();
                        if(bot == null) {
                            LogSpecial("Can't set leader: no bot is in focus");
                            goto ret;
                        }
                        var character = bot.playerEntity?.name;
                        if(character == null) {
                            LogSpecial("Can't set leader: no character is selected");
                            goto ret;
                        }
                        AI_Assist.leaderName = character;
                        LogSpecial($"Set leader to {character}");
                    }
                } catch(System.Exception e) {
                    LogException(e);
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