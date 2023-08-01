using System.Runtime.InteropServices;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Newtonsoft.Json;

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

        #region ===== Semi constants
        public const string EarthforceLayerName = "EarthForce Space";

        public struct DPSSuperitem {
            public string name;
            public bool mustFaceTarget;
        }
        public static readonly string[] MainWeapons = new string[] {
            "Advanced Red Photon Asteroid Drill", "Capital Armageddon Laser Core", "Capital Armageddon Laser Prototype", "Hermes Fire Starter"
        };
        public static readonly string[] FighterNames = new string[] { 
            "Qokuji'qii", "Panther Kitten Fighter", "Cerberus Fighter", "Honey Striker", "Twisted Striker"
        };
        public static readonly DPSSuperitem[] DPSSuperitems = new DPSSuperitem[] {
            new(){ name = "Mini Mass Driver Device", mustFaceTarget = true },
        };
        public static readonly string[] TorchNames = new string[] { "Radish Torch" };
        public static readonly string[] DPEAuraNames = new string[] { "Commander's Enlightenment" };
        public static readonly string[] TravelAuraNames = new string[] { "Capital Ship Traveling Field 6" };
        public static readonly string[] FieldAmplifierNames = new string[] { "Amplified Field Amplification Device" };
        public static readonly string[] GroupTranswarpNames = new string[] { "Blue Photon Armada Transwarp" };
        public static readonly string[] SelfTranswarpNames = new string[] { "?" };
        public static readonly string[] ShieldRegenTweakGenNames = new string[] { "Super Shield Service", "Shield Salvation Device" };
        public static readonly string[] AfterburnerTweakGenNames = new string[] { "Oilheart's Best Supersonic Afterburner" };

        public static readonly string[] SystemScanners = new string[] { "EDVAC Intensive Prospecting Scanner" };
        public static readonly string[] SurfaceScanners = new string[] { "Assayer's Scanner" };
        public static readonly string[] ProspectorBeams = new string[] { "Drilling Beam", "Deeper Core Drilling Beam", "Precision Drilling Beam", "Sensitive Drilling Beam" };
        public static readonly string[] IgnoredProspectableNodes = new string[] { "Silicon", "Metals", "Nuclear Waste", "Xeno Isotope", "Pyrite" };

        public static string homeGalaxy = "Checkmark";
        public static string dumpBase = "Dump";
        public static string team = "Trawlers";

        public static List<string> forbiddenSystems = new();
        public static List<string> bossSystems = new();
        public const long ProspectingCooldown = 48 * 60 * 60 * 1000; // 48 hours
        #endregion
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            startTime = time;

            Application.Run(new BotWindow());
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
            var text = $"{e.Message}\r\n";
            var stackTrace = e.StackTrace;
            text += stackTrace+"\r\n";
            // Get stack trace
            //StackFrame frame = stackTrace.GetFrame(0);

            //// Extract information from the frame
            //string fileName = frame.GetFileName();
            //int lineNumber = frame.GetFileLineNumber();
            //string methodName = frame.GetMethod().Name;
            //text += $"{fileName} l{lineNumber} {methodName}\r\n";
            //text += new StackTrace().ToString();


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