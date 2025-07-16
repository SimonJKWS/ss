using Microsoft.VisualBasic.Devices;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms; 

namespace ssbot_6_cs {
    internal class BotInstance {

        public Inventory inventory; // Each bot now has its own inventory instance
        
        public BotInstance()
        {
            inventory = new Inventory(this); // Create a new inventory instance for this bot
        }

        public override string ToString() {
            return name + ((playerEntity != null) ? " " + playerEntity?.name : "");
        }

        #region ===== Imports
        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(ProcessAccessFlags processAccess, bool bInheritHandle, int processId);

        [DllImport("kernel32.dll")]
        public static extern uint SuspendThread(IntPtr hThread);
        [DllImport("kernel32.dll")]
        public static extern int ResumeThread(IntPtr hThread);

        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr hObject);
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool SetWindowText(IntPtr hWnd, string lpString);

        // Constants for Windows messages
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int WM_SYSKEYUP = 0x0105;
        private const int VK_MENU = 0x12;
        private const int VK_CONTROL = 0x11;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONUP = 0x0202;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_RBUTTONUP = 0x0205;
        private const int WM_MOUSEMOVE = 0x0200;

        // Import the PostMessage function from user32.dll
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool PostMessage(IntPtr hWnd, int Msg, IntPtr wParam, uint lParam);

        [System.Flags]
        public enum ProcessAccessFlags: uint {
            All = 0x1F0FFF, // Equivalent to PROCESS_ALL_ACCESS
            Terminate = 0x0001,
            CreateThread = 0x0002,
            VMOperation = 0x0008,
            VMRead = 0x0010,
            VMWrite = 0x0020,
            DupHandle = 0x0040,
            SetInformation = 0x0200,
            QueryInformation = 0x0400,
            Synchronize = 0x100000
        }


        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FlashWindowEx(ref FLASHWINFO pwfi);

        [StructLayout(LayoutKind.Sequential)]
        public struct FLASHWINFO {
            public uint cbSize;
            public IntPtr hwnd;
            public uint dwFlags;
            public uint uCount;
            public uint dwTimeout;
        }

        public const uint FLASHW_ALL = 3;
        #endregion
        #region ===== Instance core
        public string? name { get; private set; }
        public IntPtr hProcess { get; private set; }
        public uint processID { get; private set; }
        public IntPtr hWindow { get; private set; }

        // ===== Thread
        public bool running = true;
        public bool hasExited { get; private set; } = false;
        public Thread? thread { get; private set; }
        // ===== GUI
        public Label? statusLabel { get; private set; }
        #endregion
        #region ===== Bot data
        public Memory memory { get; private set; } = new();
        public Entity playerEntity { get; private set; } = new();
        public EntityList entityList { get; private set; } = new();
        public GameChat gameChat { get; private set; } = new();
        public List<Weapon> weapons { get; private set; } = new();
        public List<string> actionStack { get; private set; } = new();
        public string ReadActionStack() => string.Join(", ", actionStack);
        public void LogAction(string action) {
            actionStack?.Add(action);
        }

        public AI? ai { get; private set; }
        public CombatAI? combatai { get; private set; }
        private System.Type? nextAIType;

        public bool isMapping { get; private set; }
        public bool isCurrentSystemLoaded { get; private set; }
        public string? lastLocationName;
        public Galaxy? currentLocation = null;
        public string? currentLocationOwnedBy { get; private set; }
        public Galaxy? previousLocation = null;
        public bool isShipStopped { get; private set; }
        public bool isShooting { get; private set; }
        public uint shootAtTargetID { get; private set; }
        public bool isScooping { get; set; }

        public List<string> inaccessibleGalaxies = new();
        public Lockouts lockouts = new();
        public string insideDungeon = "";
        public bool tractorUsedThisFrame;

        public bool weaponUsedThisFrame;
        public GalaxyPath? currentPath;
        public bool hasWarp4 = true;
        public bool isp2p = true;
        public string lastTargetWormhole = "";
        public bool paused { get; private set; }

        private bool wasDockedLastFrame;
        public bool dumpLoots;
        public bool pauseAfterDumpingLoots;
        public bool needRepair;
        public GalaxyClaim? galaxyClaim;

        public enum BotTask
        {
            None,
            SwitchToProspector,
            SwitchToMainShip,
            
        }

        public BotTask currentTask = BotTask.None;
        private bool mtxTaskExecution = false;

        public bool autoRunBosses;
        public List<BossScript> bossScripts = new();
        public BossScript? currentBossScript;
        public long bossScriptRescanCooldown;
        private long adminScanCooldown;
        private long nextFuelCheckTime = 0;
        private double traderScanCooldown = 0;


        public enum LoginState { NotLoggedIn, CharacterSelection, InGame }
        public LoginState loginState { get; private set; } = LoginState.NotLoggedIn;
        public LoginState lastLoginState { get; private set; } = LoginState.NotLoggedIn;
        public string selectedAccount = "";
        public string selectedCharacter = "";

        public bool lockToPositionToggle;
        public Vector2 lockToPosition;

        public string forceMoveToGalaxy = "";
        public bool movementBlocked;

        public bool scoopDrones;
        public bool updateMcPrices;
        #endregion
        #region ===== Bot settings
        public bool doUniverseMapping = true;
        public float prospectorTractorRange = 1180;
        public float surfaceScannerRange = 500;
        public BotSettings botSettings = new();
        #endregion
        #region ===== Bot core stuff
        public void CreateBot() {
            try {
                running = true;
                statusLabel = BotWindow.instance?.AddStatusLabel(this);
                name = new string(Enumerable.Repeat("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789", 6).Select(s => s[new Random().Next(s.Length)]).ToArray());
                inventory.bot = this;
                gameChat.onNewChatMessage += ProcessNewChatMessage;

                thread = new Thread(Update);
                thread.Name = "BotInstance - " + name;

                BossScript.FillList(ref bossScripts, this);
                botSettings.bot = this;
            } catch(System.Exception e) {
                LogError(e.Message);
            }
        }

        public void Attach(uint processID, bool silent = false)
        {
            try
            {
                this.processID = processID;
                hProcess = OpenProcess(ProcessAccessFlags.All, false, (int)processID);
                hWindow = Program.GetProcessWindow(processID);
                memory.Attach(hProcess, processID);
                gameChat.Initialize(this);

                if (!silent)
                {
                    Program.Log($"Attached {name} to process {processID:X}");
                    UpdateWindowText();
                }

                if (thread != null && thread.ThreadState == System.Threading.ThreadState.Unstarted)
                    thread.Start();

                // AOB PATCH FOR CLIENT FOCUS
                var addr3 = memory.AoBScan("39 05 ?? ?? ?? ?? 0F 94 05");
                if (addr3 != 0)
                    for (int i = 0; i < 6; i++)
                    {
                        memory.Write<byte>(0x90, addr3 + i);
                    }
                nint addrNative = memory.AoBScan("C3 C7 05 ?? ?? ?? ?? 02 00 00 00");
                if (addrNative != 0)
                {
                    // cast once up‐front
                    int addr = (int)addrNative;

                    // start 1 byte past C3 (at the C7) and NOP 10 bytes
                    int start = addr + 1;
                    for (int i = 0; i < 10; i++)
                    {
                        memory.Write<byte>(0x90, start + i);
                    }
                }
                memory.Write<byte>(1, memory.clientFocused);
                byte clientFocusedValue = memory.Read<byte>(memory.clientFocused); // Verify the clientFocused value
                if (clientFocusedValue == 1)
                {
                    //Program.Log("clientFocused set successfully.");
                }
                else
                {
                    Program.Log($"Failed to set clientFocused, found {clientFocusedValue} instead.");
                }
            }
            catch (System.Exception e)
            {
                LogError($"Error in Attach: {e.Message}");
            }
        }

        public void UpdateWindowText() {
            SetWindowText(hWindow, name);
        }

        public int Random(int min, int max) {
            return new Random().Next(min, max);
        }
        public float Random(float min, float max) {
            return (float)(new Random().NextDouble() * (max - min) + min);
        }
        public void Pause() {
            paused = true;
            statusLabel.ForeColor = Color.Orange;
        }

        public void Unpause(Color color) {
            paused = false;
            statusLabel.ForeColor = color;
            var lastCharacter = playerEntity.name;
            memory.UpdateAddresses();
            UpdatePlayerData();
            if(lastCharacter != playerEntity.name) {
                loginState = LoginState.NotLoggedIn;
            }
        }

        public T SetCombatAI<T>() where T : CombatAI {
            combatai = (CombatAI)Activator.CreateInstance(typeof(T));
            combatai.Start(this);
            return (T)combatai;
        }

        public T SetAI<T>(bool forceImmediateChange = false) where T : AI {
            if(ai != null) {
                var result = UnsetAI();
                if(!result && !forceImmediateChange) {
                    nextAIType = typeof(T);
                    return default;
                }
            }
            ai = (AI)Activator.CreateInstance(typeof(T));
            ai.Start(this);
            return (T)ai;
        }

        /// <summary>
        /// Returns true if AI was unset immediately
        /// </summary>
        public bool UnsetAI() {
            if(ai == null) return true;
            ai = null;
            return true;
        }
        public void UnsetCombatAI() {
            combatai = null;
        }

        internal void AIReadyForCleanup() {
            ai = (AI)Activator.CreateInstance(nextAIType);
            ai.Start(this);
        }

        public void FlashWindow() {
            FLASHWINFO flashInfo = new FLASHWINFO {
                cbSize = Convert.ToUInt32(Marshal.SizeOf(typeof(FLASHWINFO))),
                hwnd = hWindow,
                dwFlags = FLASHW_ALL,
                uCount = 1,
                dwTimeout = 0
            };

            FlashWindowEx(ref flashInfo);
        }

        public void LockCharacterPosition() {
            if(lockToPositionToggle) {
                lockToPositionToggle = false;
                return;
            }
            if(loginState != LoginState.InGame || playerEntity == null) return;

            lockToPositionToggle = true;
            lockToPosition = playerEntity.position;
        }

        public void Log(string msg) => Program.Log($"[{playerEntity.name}] {msg}");
        public void LogBlue(string msg) => Program.LogBlue($"[{playerEntity.name}] {msg}");
        public void LogYellow(string msg) => Program.LogBlue($"[{playerEntity.name}] {msg}");
        public void LogPurple(string msg) => Program.LogBlue($"[{playerEntity.name}] {msg}");

        public void LogError(string msg, bool stackTrace = true) => Program.LogError($"[{playerEntity.name}] {msg}", stackTrace);
        public void LogSpecial(string msg) => Program.LogSpecial($"[{playerEntity.name}] {msg}");
        #endregion
        #region ===== Events
        public event System.Action? onSystemChanged;
        public event System.Action? onSystemChangedAndLoaded;
        public event System.Action<Lockouts.Lockout>? onLockoutAdded;
        public event System.Action<string, string>? onCannotJump;
        public event System.Action<string>? onWormholeLinkFixed;
        public event System.Action? onUndock, onDock;
        public event System.Action<List<Inventory.Item>>? onLootDumped;
        public event System.Action? onRepaired;
        public event System.Action? onLoggedIn;
        public event System.Action? onLoggedOff;
        #endregion

        #region ===== Data grabbers
        public void UpdateLoginState() {
            var loggedIn = memory.Read<bool>(memory.isLoggedOn);
            var charSelected = memory.Read<bool>(memory.isCharacterSelected);
            if(!loggedIn) {
                loginState = LoginState.NotLoggedIn;
            } else if(!charSelected) {
                loginState = LoginState.CharacterSelection;
            } else {
                loginState = LoginState.InGame;
            }
            selectedCharacter = memory.ReadString(memory.selectedCharacter);
        }
        public void UpdatePlayerData() {
            var playerAddress = (nint)memory.Read<uint>(memory.playerData.finalAddress);
            playerEntity.Update(playerAddress, memory);
        }
        public void InitializeWeaponsData()
        {
            // Attempt to load existing weapon data from file
            weapons = FileCacheHelper.ReadWeaponsFromFile(selectedCharacter);
            //Log($"Initialized weapons data for '{selectedCharacter}', loaded {weapons.Count} weapons.");

            // If the weapon list is empty, it means either there is no file or it's empty; update weapon data
            if (!weapons.Any())
            {
                Log($"No weapon data found for '{selectedCharacter}', updating weapon data.");
                UpdateWeaponData(); // Your method that updates weapon data
                                    // Save the new weapon data to file
                FileCacheHelper.WriteWeaponsToFile(selectedCharacter, weapons);
            }
            else
            {
                Log($"Using cached weapon data for '{selectedCharacter}', loaded {weapons.Count} weapons.");
            }
        }

        public async Task UpdateWeaponData()
        {
            weapons.Clear(); // Clear existing weapons
            try
            {
                bool shipInfoOpen = memory.Read<bool>(memory.shipInfoToggle.finalAddress);

                if (!shipInfoOpen)
                {
                    await SendKey((char)Keys.L);
                    await Task.Delay(500);
                    memory.UpdateAddresses();
                }

                var shipInfoDialog = SSGuiElement.FindByName(memory, "shipInfoDialog", 3, true);
                if (shipInfoDialog == null)
                {
                    LogError("Could not find shipInfoDialog");
                    return;
                }

                shipInfoDialog.GetChildren(memory);
                var weaponStatList = shipInfoDialog.FindChildByName(memory, "weaponStatList", 3);
                nint listAddress = (nint)memory.Read<uint>(weaponStatList.address + 0x894);

                inventory.Update();
                var weaponList = memory.ReadList(listAddress);

                foreach (var weaponAddress in weaponList)
                {
                    if (weaponAddress == 0) continue;
                    var newWeapon = new Weapon();
                    newWeapon.ReadFromGUI(this, weaponAddress);
                    weapons.Add(newWeapon);
                }

                FileCacheHelper.WriteWeaponsToFile(selectedCharacter, weapons);
                Log($"Weapon data updated and saved for '{selectedCharacter}'.");

                shipInfoDialog.Toggle(memory, false);
            }
            catch (Exception e)
            {
                LogError($"Error updating weapon data: {e.Message}");
            }
        }

        public async void ResetAndUpdateWeaponData()
        {
            Log($"Weapon data reset requested for '{selectedCharacter}'.");
            await UpdateWeaponData();
        }

        public void LogCurrentWeaponData()
        {
            try
            {
                // Ensure we always read from the cached file
                var cachedWeapons = FileCacheHelper.ReadWeaponsFromFile(selectedCharacter);

                if (cachedWeapons == null || cachedWeapons.Count == 0)
                {
                    Log($"No cached weapon data available for '{selectedCharacter}'.");
                    return;
                }

                Log($"Current cached weapons for '{selectedCharacter}':");
                foreach (var weapon in cachedWeapons)
                {
                    Log($"Weapon: {weapon.name}, DPS: {weapon.dps}, Range: {weapon.range}");
                }
            }
            catch (Exception e)
            {
                LogError($"Error logging current weapon data: {e.Message}");
            }
        }

        public string GetSelectedWeaponName()
        {
            return memory.ReadWString(memory.selectedWeaponName.finalAddress);
        }

        public uint GetSelectedTargetID() {
            return memory.Read<uint>(memory.selectedTarget1.finalAddress);
        }
        public Entity? GetSelectedTargetEntity() {
            uint id = GetSelectedTargetID();
            if(id == 0xFFFF) return null;
            return entityList.GetEntityByID(id);
        }
        public int GetDeployedFighters()
        {
        return entityList.allEntities
                    .Count(entity => entity.name != null 
                      && Program.FighterNames.Contains(entity.name) 
                      && entity.teamname == playerEntity.teamname); // Ensures it's the bot's own fighter
        }
        public int GetCurrentSystemID() {
            return memory.Read<int>(memory.currentSystemID.finalAddress);
        }
        public string GetCurrentSystemName() {
            return memory.ReadString(memory.currentSystemName.finalAddress);
        }
        public float GetCurrentSystemDF() {
            return (float)memory.Read<double>(memory.currentSystemDF.finalAddress);
        }
        public string GetCurrentSystemLayer() {
            return memory.ReadWString(memory.currentSystemLayer.finalAddress);
        }
        public long GetCredits() {
            return memory.Read<long>(memory.credits);
        }
        public float shieldPercent => (float)(playerEntity.shield / playerEntity.shieldMax);

        public float energyPercent => (float)(playerEntity.energy / playerEntity.energyMax);
        public string DockedAt() {
            return memory.ReadWString(memory.dockedAt);
        }
        // ===== Geometric
        public Entity Raycast(Vector2 position, Vector2 pos2, List<int> typeMask, uint ignore) {
            Entity closestEntity = null;
            float closestDist = float.PositiveInfinity;

            foreach(Entity entity in entityList.allEntities) {
                if(!entity.isValid) continue;
                if(entity.id == ignore) continue;
                // If typeMask is not null, only search for entities with the specified types
                if(typeMask != null && !typeMask.Contains(entity.type)) {
                    continue;
                }

                float dist = entity.DistanceToLine(position, pos2);
                bool isBetween = entity.IsBetweenPoints(position, pos2);
                bool distCheck = dist <= entity.size * 2;

                if(dist <= entity.size * 2 && entity.IsBetweenPoints(position, pos2)) {
                    // Check if the entity is the closest so far
                    if(entity.Distance(position) < closestDist) {
                        closestEntity = entity;
                        closestDist = entity.Distance(position);
                    }
                }
            }

            return closestEntity;
        }
        public float AngleTo(Vector2 pos) {
            float dy = pos.x - playerEntity.position.x;
            float dx = pos.y - playerEntity.position.y;
            return (float)Math.Atan2(dx, -dy);
        }

        public float AngleTo(Entity entity) {
            return AngleTo(entity.position);
        }
        public bool IsCharacterSelected => !string.IsNullOrEmpty(selectedCharacter);
        public bool IsDead => IsCharacterSelected && (playerEntity.shipname.Contains("Spirit") || playerEntity.shipname.Contains("Escape") || playerEntity.shipname == "Pod" || playerEntity.hullMax == 0);
        public bool IsDocked() {
            return memory.Read<bool>(memory.isDocked.finalAddress);
        }
        #endregion
        #region ===== Data processing
        private long tractorCheckCooldown;
        private void ProcessNewChatMessage(GameChat.ChatMessage msg) {
            if(msg.tab == "Event" && msg.message.Contains("The owners of") && msg.message.Contains("prevent you from entering")) {
                string startMarker = "owners of";
                string endMarker = "have set up";

                int startIndex = msg.message.IndexOf(startMarker) + startMarker.Length;
                int endIndex = msg.message.IndexOf(endMarker, startIndex);

                string extractedLocation = msg.message.Substring(startIndex, endIndex - startIndex).Trim();

                int duration = ExtractDurationFromString(msg.message);

                var lockout = SetLockout(extractedLocation, duration);
                onLockoutAdded?.Invoke(lockout);
            } else if(msg.tab == "Event" && msg.message.Contains("You are now locked out")) {
                string startMarker = "You are now locked out of";
                string endMarker = "for";

                int startIndex = msg.message.IndexOf(startMarker) + startMarker.Length;
                int endIndex = msg.message.IndexOf(endMarker, startIndex);

                string extractedLocation = msg.message.Substring(startIndex, endIndex - startIndex).Trim();

                int duration = ExtractDurationFromString(msg.message);

                var lockout = SetLockout(extractedLocation, duration);
                onLockoutAdded?.Invoke(lockout);
            } else if(msg.tab == "Event" && msg.message.Contains("Entering ")) {
                var isOwned = msg.message.Contains("Galaxy owned by");
                if(!isOwned) currentLocationOwnedBy = "";
                else {
                    string startMarker = "Galaxy owned by ";
                    string endMarker = ".";

                    int startIndex = msg.message.IndexOf(startMarker) + startMarker.Length;
                    int endIndex = msg.message.IndexOf(endMarker, startIndex);

                    string extractedString = msg.message.Substring(startIndex, endIndex - startIndex).Trim();
                    currentLocationOwnedBy = extractedString;
                }
            } else if(msg.tab == "Event" &&
                (msg.message.Contains("Insufficient skill in Warp Navigation") || msg.message.Contains("cannot be entered"))
                || msg.message.Contains("You must upgrade your account") || msg.message.Contains("This wormhole requires a key")
                || msg.message.Contains("will remain locked until nearby enemies") || msg.message.Contains("This wormhole has no gate")
                || msg.message.Contains("not yet fully formed") || msg.message.Contains("is currently blocked")) {
                var w4 = msg.message.Contains("Insufficient skill in Warp Navigation");
                if(hasWarp4 && w4) hasWarp4 = false;
                var p2p = msg.message.Contains("You must upgrade your account");
                if(isp2p && p2p) isp2p = false;
                var targetEntity = GetSelectedTargetEntity();
                if(targetEntity != null) {
                    var dist = Vector2.Distance(playerEntity.position, targetEntity!.position);
                    if(targetEntity.type == Entity.EntityTypes.wormhole && dist < 1000) {
                        var galName = UniverseMap.GetGalaxyNameFromWormhole(targetEntity!.name!);
                        if(!inaccessibleGalaxies.Contains(galName)) {
                            inaccessibleGalaxies.Add(galName);
                        } else {
                            LogError("Possible error with pathing");
                        }
                        var targetGal = UniverseMap.GetGalaxyByName(galName);
                        if(targetGal != null && !w4 && targetGal.requirements == "") {
                            targetGal.requirements = msg.message;
                            UniverseMap.Save();
                        }
                        // Repath
                        if(currentPath?.isValid ?? false) {
                            currentPath = UniverseMap.GetPath(currentLocation!, currentPath.GetLastNode(), inaccessibleGalaxies);
                        }
                        onCannotJump?.Invoke(targetEntity?.name ?? "", msg.message);
                    }
                }
            } else if(Program.time > tractorCheckCooldown && msg.tab == "Event" && ai is not AI_Assist && msg.message.Contains("equip your tractor")) {
                tractorCheckCooldown = Program.time + 30000;
                var tractorItem = inventory.GetItem(Program.PullTractors);
                if(tractorItem != null) {
                    inventory.UseItem(tractorItem);
                }
            }else if(msg.message.Contains("Not enough credits to do the repairs")) {
                Program.LogError("Not enough credits for repair");
                paused = true;
            }
        }

        public int ExtractDurationFromString(string str) {
            string[] words = str.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int days = 0;
            int hours = 0;
            int minutes = 0;
            int seconds = 0;

            for(int i = 0; i < words.Length - 1; i++) {
                if(int.TryParse(words[i], out int value)) {
                    if(i + 1 < words.Length) {
                        string unit = words[i + 1].ToLower();
                        if(unit.Contains("day"))
                            days = value;
                        else if(unit.Contains("hour"))
                            hours = value;
                        else if(unit.Contains("minute"))
                            minutes = value;
                        else if(unit.Contains("second"))
                            seconds = value;
                    }
                }
            }

            int totalSeconds = days * 24 * 60 * 60 + hours * 60 * 60 + minutes * 60 + seconds;
            return totalSeconds;
        }

        public bool isInDungeon => GetCurrentSystemName().StartsWith("DG ");
        public bool IsLockedOut(string galaxy) => lockouts.IsLockedOut(galaxy) || Program.globalLockouts.IsLockedOut(galaxy);
        public Lockouts.Lockout SetLockout(string galaxy, long time, bool _override = false) {
            var ret = lockouts.SetLockout(galaxy, time, _override);
            SaveData();
            return ret;
        }



        // Modify TryUseSpeedUp to set the flag appropriately.
        public bool isUsingSpeedUp = false;

        /*
         * This method attempts to use a speed-up mechanism (like torches or warp devices) based on the distance to a target.
         * It checks if the player is far enough from the target and if the player is moving fast enough to warrant using speed-ups.
         * If conditions are met, it uses the appropriate item from the inventory.

        public async void TryUseSpeedUp(Vector2 target, float maxTorchDist = 200)
        {
            if (maxTorchDist == 0) maxTorchDist = playerEntity.size;
            var dist = playerEntity.Distance(target);
            bool useVelocity = playerEntity.velocity.magnitude > 10f;
            Vector2 forward = playerEntity.Forward();

            var direction = (target - playerEntity.position).normalized;
            var forwardDot = Vector2.Dot(forward, direction);
            bool useTorches = false;
            var velocityDot = (!useVelocity) ? 1 : Vector2.Dot(direction, playerEntity.velocity.normalized);
            // If very far from wormhole, use OBA
            if (dist > 1500)
            {
                if (forwardDot > 0.9f 
                    && velocityDot > 0.99f
                    && ai is AI_Assist
                    && AI_Assist.useWarpers)
                {
                    var item = inventory.GetItem(Program.WarperDevices);
                    var item2 = inventory.GetItem(Program.WarperDevices2);
                    if (item != null) inventory.UseItem(item);
                    if (item2 != null) inventory.UseItem(item2);
                }
            }
            if (dist > 1100)
            {
                if (forwardDot > 0.9f
                    && velocityDot > 0.99f
                    && ai is AI_Assist
                    && AI_Assist.useWarpers)
                {
                    
                    var item2 = inventory.GetItem(Program.WarperDevices2);
                    if (item2 != null) inventory.UseItem(item2);
                }
            }
            // If far from wormhole, use radish torches
            if (!weaponUsedThisFrame && dist > maxTorchDist && playerEntity.energyPercent > 0.5f)
            {
                var aboveMaxSpeed = playerEntity.speed > (playerEntity.speedMax*0.85f);
                if (!aboveMaxSpeed && forwardDot > 0f)
                    useTorches = true;
                if (useTorches)
                {
                    // Set the flag indicating that torches (speed-up) are being used.
                    isUsingSpeedUp = true;

                    var torchNamesCopy = Program.TorchNames.ToArray();
                    var torchItem = inventory.GetItem(torchNamesCopy);
                    if (torchItem != null)
                    {
                        var selectedWeapon = GetSelectedWeaponName(); // Check currently selected weapon

                        if (selectedWeapon != torchItem.name) // Only switch if incorrect weapon is selected
                        {
                            if (playerEntity.speed < 1) SendKey((char)Keys.W);
                            inventory.UseWeapon(torchItem);
                            memory.Write(0, memory.selectedTarget1.finalAddress);
                            memory.Write(0, memory.selectedTarget2.finalAddress);
                            Shoot(true);
                            //LogAction($"[DEBUG] Using Speed-Up Weapon: {torchItem.name}");
                        }
                        else
                        {
                            memory.Write(0, memory.selectedTarget1.finalAddress);
                            memory.Write(0, memory.selectedTarget2.finalAddress);
                            Shoot(true);
                            //LogAction($"[DEBUG] Speed-Up Weapon '{torchItem.name}' is already selected.");
                        }
                    }
                }
            }

            // Clear the flag if we are not using torches.
            if (!useTorches)
            {
                isUsingSpeedUp = false;
            }
        }
        */
        public async void TryUseSpeedUp(Vector2 target, float maxTorchDist = 200)
        {
            if (maxTorchDist == 0) maxTorchDist = playerEntity.size;
            var dist = playerEntity.Distance(target);
            bool useVelocity = playerEntity.velocity.magnitude > 10f;
            Vector2 forward = playerEntity.Forward();

            var direction = (target - playerEntity.position).normalized;
            var forwardDot = Vector2.Dot(forward, direction);
            bool useTorches = false;
            var velocityDot = (!useVelocity) ? 1 : Vector2.Dot(direction, playerEntity.velocity.normalized);
            // If very far from wormhole, use OBA
            if (dist > 1500)
            {
                if (forwardDot > 0.9f
                    && velocityDot > 0.99f
                    && ai is AI_Assist 
                    && AI_Assist.useWarpers)
                {
                    var item = inventory.GetItem(Program.WarperDevices);
                    var item2 = inventory.GetItem(Program.WarperDevices2);
                    if (item != null) inventory.UseItem(item);
                    if (item2 != null) inventory.UseItem(item2);
                }
            }
            if (dist > 1100)
            {
                if (forwardDot > 0.9f
                    && velocityDot > 0.99f
                    && ai is AI_Assist
                    && AI_Assist.useWarpers)
                {

                    var item2 = inventory.GetItem(Program.WarperDevices2);
                    if (item2 != null) inventory.UseItem(item2);
                }
            }
        }

        public void TryUseSpeedUp(Entity target) => TryUseSpeedUp(target.position);

        public bool TraversePath() {
            if(currentPath == null) return false;
            currentPath.UpdateCurrentNode(currentLocation);
            // If path is completed or invalid, or the length is 0, or next node is null, return true
            if(currentPath.isCompleted || !currentPath.isValid || currentPath.Length() == 0 || currentPath.GetNextNode() == null) {
                LogAction("Path invalid");
                if (ai is AI_DG) ai.CancelCurrentTarget(); // LINE OUT WHEN NOT USING AI_DG
                return true;
            }

            // Else, find the wormhole to the next node
            Entity wormhole = entityList.FindWormhole(currentPath.GetNextNode().name);
            if(wormhole == null && currentLocation != null) {
                // Find special wormholes
                var currentGalaxy = UniverseMap.GetGalaxyByName(currentLocation.name);
                if(currentGalaxy == null) {
                    LogError("Failed to find current galaxy in TraversePath");
                    return false;
                } else {
                    // Search through wormholes and find one that leads to next node
                    foreach(var w in currentGalaxy.wormholes) {
                        if(w.leadsTo == currentPath.GetNextNode().name) {
                            wormhole = entityList.FindByName(w);
                            break;
                        }
                    }
                }
            }
            if (wormhole == null)
            {
                var target = currentPath.GetNextNode().name;
                LogAction("Can't find wormhole to " + target);

                // Try to update current node
                if (!currentPath.UpdateCurrentNode(currentLocation))
                {
                    LogAction("Can't update current node");

                    // Try to repath
                    currentPath = UniverseMap.GetPath(currentLocation, currentPath.GetLastNode());
                    if (!currentPath.isValid)
                    {
                        LogAction("Can't repath");
                        Thread.Sleep(1000);
                        return false;
                    }
                    return false;
                }

                if (playerEntity.speed > 0) StopShip();
                else Unstop();
                return false;
            }            
            TryUseSpeedUp(wormhole);
            WarpThrough(wormhole);

            return false;
        }
        public void SetPathTo(Galaxy galaxy) {
            if(currentPath == null || currentPath.Length() == 0 || currentPath.GetLastNode() != galaxy) {
                currentPath = UniverseMap.GetPath(currentLocation, galaxy, inaccessibleGalaxies, hasWarp4);
            }
        }
        public bool SetPathTo(string destination) {
            if(currentPath != null && currentPath.isValid && currentPath.Length() > 0 && currentPath.GetLastNode().name == destination) return true;
            var targetGal = UniverseMap.GetGalaxyByName(destination);
            if(targetGal == null) {
                LogError("Can't find galaxy " + destination);
                return false;
            }
            SetPathTo(targetGal);
            return true;
        }


        public void GetAvailableBossScript() {
            foreach(var bossScript in bossScripts) {
                if(bossScript.IsAvailable()) {
                    currentBossScript = bossScript;
                    currentBossScript.Start();
                    LogSpecial("Target boss script set to " + currentBossScript.name);
                    break;
                }
            }
        }
        #endregion
        #region ===== Client interactions
        public void CloseClient() {
            PostMessage(hWindow, 0x10, 0, 0);
        }
        public void RefreshRenderState() {
            //if(Program.GetForegroundWindowBot() == this) return;
            memory.Write<byte>((byte)Program.clientRenderMode, memory.renderState.finalAddress);
        }
        private HashSet<char> mtxKeys = new();
        private bool mtxSendKey;
        public async Task SendKey(char key) 
        
        {
            if(mtxSendKey) return;
            mtxSendKey = true;
            lock(mtxKeys) {
                if(mtxKeys.Contains(key)) {
                    mtxSendKey = false;
                    return;
                }

                try {
                    mtxKeys.Add(key);
                } catch(System.Exception e) {
                    Program.LogException(e);
                }
            }
            PostMessage(hWindow, WM_KEYDOWN, key, 0);
            await Task.Delay(100);
            PostMessage(hWindow, WM_KEYUP, key, 0);
            await Task.Delay(50);
            mtxSendKey = false;
            lock(mtxKeys) {
                mtxKeys.Remove(key);
            }
        }
        public void SendKeyWithAlt(char key)
        {
            PostMessage(hWindow, WM_SYSKEYDOWN, VK_MENU, 0x20380001);
            Thread.Sleep(100);
            PostMessage(hWindow, WM_SYSKEYDOWN, key, 0x200B0001);
            Thread.Sleep(100);
            PostMessage(hWindow, WM_SYSKEYUP, key, 0xE00B0001);
            Thread.Sleep(100);
            PostMessage(hWindow, WM_KEYUP, VK_MENU, 0xC0380001);
        }

        public void SendKeyWithCtrl(char key)
        {
            const int WM_KEYDOWN = 0x0100;
            const int WM_KEYUP = 0x0101;
            const int VK_CONTROL = 0x11;

            PostMessage(hWindow, WM_KEYDOWN, (IntPtr)VK_CONTROL, (uint)0x001D0001); // Ctrl down
            Thread.Sleep(50);
            PostMessage(hWindow, WM_KEYDOWN, (IntPtr)key, (uint)0x001E0001);        // A down
            Thread.Sleep(50);
            PostMessage(hWindow, WM_KEYUP, (IntPtr)key, (uint)0xC01E0001);          // A up
            Thread.Sleep(50);
            PostMessage(hWindow, WM_KEYUP, (IntPtr)VK_CONTROL, (uint)0xC01D0001);   // Ctrl up
            Thread.Sleep(50);
        }

        private bool mtxLeftClick;
        public async Task LeftClick(Vector2 pos) {
            if(mtxLeftClick) return;
            mtxLeftClick = true;
            uint lParam = (uint)(((int)pos.y << 16) | ((int)pos.x & 0xFFFF));

            PostMessage(hWindow, WM_LBUTTONDOWN, 0x01, lParam);

            await Task.Delay(200);

            PostMessage(hWindow, WM_LBUTTONUP, IntPtr.Zero, lParam);

            mtxLeftClick = false;
        }
        private bool mtxRightClick;
        public async Task RightClick(Vector2 pos) {
            if(mtxRightClick) return;
            mtxRightClick = true;

            uint lParam = (uint)(((int)pos.y << 16) | ((int)pos.x & 0xFFFF));

            PostMessage(hWindow, WM_RBUTTONDOWN, 0x01, lParam);

            await Task.Delay(200);

            //PostMessage(hWindow, WM_RBUTTONUP, IntPtr.Zero, lParam);

            mtxRightClick = false;
        }
        public void MouseMove(Vector2 pos) {
            uint lParam = (uint)(((int)pos.y << 16) | (int)pos.x);
            PostMessage(hWindow, WM_MOUSEMOVE, IntPtr.Zero, lParam);
        }

        public void SlowDown(float maxSpeed) {
            if(playerEntity.velocity.magnitude > maxSpeed) {
                PostMessage(hWindow, WM_KEYDOWN, 0x53, 0);
            } else {
                PostMessage(hWindow, WM_KEYUP, 0x53, 0);
            }
        }

        public void StopSilent() {
            if(playerEntity.speed > 0) StopShip();
            else Unstop();
        }
        public void StopShip() {
            isShipStopped = true;
            memory.Write<bool>(true, memory.input_shipStopped.finalAddress);
            PostMessage(hWindow, WM_KEYDOWN, 0x53, 0);
        }
        public async void Unstop() {
            
            memory.Write<bool>(false, memory.input_shipStopped.finalAddress);
            if (playerEntity.speed <= 0.04)
            {
                //SendKeyWithAlt('S');
                PostMessage(hWindow, WM_KEYUP, 0x53, 0);
                //PostMessage(hWindow, WM_KEYDOWN, 0x53, 0);
                PostMessage(hWindow, WM_KEYUP, 0x53, 0);
                //await SendKey((char)Keys.S);
                //SendKey((char)Keys.S); SendKey((char)Keys.S);
            }
            isShipStopped = false;
        }

        private bool mtxShoot;
        private float shootCooldown;

        public async void Shoot(bool state)
        {
            const int VK_SPACE = 0x20;

            // Always allow immediate stopping, regardless of cooldown or mutex state.
            if (!state)
            {
                PostMessage(hWindow, WM_KEYUP, VK_SPACE, 0);
                shootCooldown = 0;
                shootAtTargetID = 0;
                isShooting = false;
                mtxShoot = false;
                return;
            }

            // Only gate starting shooting by cooldown or mutex
            if (mtxShoot || Program.time < shootCooldown) return;

            mtxShoot = true;
            if (hWindow == IntPtr.Zero)
            {
                mtxShoot = false;
                return;
            }

            weaponUsedThisFrame = true;

            if (isShooting && GetSelectedTargetID() != shootAtTargetID)
            {
                PostMessage(hWindow, WM_KEYUP, VK_SPACE, 0);
                await Task.Delay(50);
                isShooting = false;
            }

            PostMessage(hWindow, WM_KEYDOWN, VK_SPACE, 0);
            await Task.Delay(50);
            PostMessage(hWindow, WM_KEYUP, VK_SPACE, 0);

            isShooting = true;
            shootAtTargetID = GetSelectedTargetID();
            shootCooldown = Program.time + 100;  // (100ms cooldown example, adjust as needed)
            mtxShoot = false;
        }
        private Vector2 currentTarget;
        private Vector2 lastAutopilotTarget;  // New field to store the active target for the current autopilot command.

        public bool IsAutopilotOn()
        {
            return memory.Read<byte>(memory.autopilotOn) != 0;
        }
        public void Autopilot(bool state)
        {
            
            memory.Write<bool>(state, memory.autopilotOn.finalOffset);
            memory.Write<byte>(1, memory.autopilotOn);
            Unstop();
            ReleaseRotation();

        }
        public void Autopilot(Vector2 position)
        {
            // Store the target into both variables.
            currentTarget = position;
            lastAutopilotTarget = position; // This preserves the target for the current autopilot command.
            
            memory.Write<int>((int)position.x, memory.autopilotPosX.finalAddress);
            memory.Write<int>((int)position.y, memory.autopilotPosY.finalAddress);
            Autopilot(true);

            var direction = (position - playerEntity.position).normalized;
            var dot = Vector2.Dot(direction, playerEntity.velocity.normalized);
            
                if (playerEntity.speed > playerEntity.speedMax + 2)
                {
                if (dot <= 0)
                    
                    StopShip();
                else
                    Unstop();
                }
        }

        public void AutopilotOff()
        {
            StopShip();
            memory.Write<byte>(0, memory.autopilotOn.finalAddress);
            isUsingSpeedUp = false;
        }

        // Update method to monitor progress toward the active autopilot target.
        public void UpdateAutopilot()
        {
            if (!IsAutopilotOn())
            {
                // If autopilot is off, ensure the speed-up flag is cleared.
                isUsingSpeedUp = false;
                return;
            }

            float distance = Vector2.Distance(playerEntity.position, lastAutopilotTarget);
            if (distance <= 30f)
            {
                AutopilotOff(); // This call now clears the flag.
            }
            TryUseSpeedUp(lastAutopilotTarget);
        }

        public void Autopilot(ref Entity entity)
        {
            Autopilot(entity.position);
        }

        public void Autopilot(Entity entity)
        {
            Autopilot(entity.position);
        }
        public void SetRotation(float rotation) {
            memory.Write<float>(rotation, playerEntity.baseAddress + Memory.Offsets.entity_rotation);
            // Hold S
            PostMessage(hWindow, WM_KEYDOWN, 0x53, 0);
            Thread.Sleep(100);
            // Release S
            PostMessage(hWindow, WM_KEYUP, 0x53, 0);
        }
        private bool mtxRotateTowards;
        public async void RotateTowards(Vector2 position) 
        {
            if(mtxRotateTowards) return;
            mtxRotateTowards = true;
            float targetAngle = (float)(AngleTo(position) + Math.PI);

            var playerRotation = memory.Read<double>(playerEntity.baseAddress + Memory.Offsets.entity_rotation);
            float angleDiff = MathF.Abs(targetAngle - (float)playerRotation);

            if(angleDiff > 0.3f) {
                nint addr = playerEntity.baseAddress + Memory.Offsets.entity_rotation2;
                memory.Write((double)targetAngle, addr);

                PostMessage(hWindow, WM_KEYUP, 0x44, 0); // Release D
                PostMessage(hWindow, WM_KEYUP, 0x41, 0); // Release A
                await Task.Delay(100);
                PostMessage(hWindow, WM_KEYDOWN, 0x53, 0); // Hold S
                await Task.Delay(10);
                PostMessage(hWindow, WM_KEYUP, 0x53, 0);
            }
            mtxRotateTowards = false;
        }
        public void RotateTowards(ref Entity entity) {
            RotateTowards(entity.position);
        }
        void ReleaseRotation() {
            PostMessage(hWindow, WM_KEYUP, 0x44, 0); // Release D
            PostMessage(hWindow, WM_KEYUP, 0x41, 0); // Release A
        }
        private long setTargetCooldown;
        public void SelectTarget(uint id, bool ignoreCooldown = false) {
            if(!ignoreCooldown && Program.time < setTargetCooldown && id != 0) return;
            setTargetCooldown = Program.time + 500;
            memory.Write(id, memory.selectedTarget1.finalAddress);
            memory.Write(id, memory.selectedTarget2.finalAddress);
        }
        public void SelectTarget(ref Entity entity, bool ignoreCooldown = false) {
            SelectTarget(entity.id, ignoreCooldown);
        }
        private float lastJump;
        public void Jump() {
            if(Program.time < lastJump + 1f) return;
            PostMessage(hWindow, WM_KEYDOWN, 0x46, 0); // Press F
            Thread.Sleep(100);
            PostMessage(hWindow, WM_KEYUP, 0x46, 0); // Release F
            lastJump = Program.time;
        }

        public void ScoopHold() {
            PostMessage(hWindow, WM_KEYDOWN, 0x43, 0);
        }

        public void ScoopUnhold() {
            PostMessage(hWindow, WM_KEYUP, 0x43, 0);
        }

        private bool mtxScoop;
        public async void Scoop() {
            if(mtxScoop) return;
            mtxScoop = true;
            ScoopHold();
            await Task.Delay(100);
            ScoopUnhold();
            await Task.Delay(100);
            mtxScoop = false;
        }

        private bool mtxTractor;
        public async void Tractor(Entity target)
        {
            if (mtxTractor) return;
            mtxTractor = true;
            tractorUsedThisFrame = true;
            SelectTarget(target.id);
            if (!target.isTractored || !playerEntity.isTractored)
            {
                SendKey((char)0x47); // G
                await Task.Delay(1500);
            }
            mtxTractor = false;
        }
        private bool mtxUntractor;

        // Call this to “release” a tractored target
        public async void Untractor(Entity target)
        {
            if (mtxUntractor) return;
            mtxUntractor = true;

            // Make sure the correct entity is selected
            SelectTarget(target.id);

            // Only send the key if the target or yourself is currently tractored
            if (target.isTractored || playerEntity.isTractored)
            {
                SendKey((char)0x47); // G toggles tractor beam off
                await Task.Delay(1500);
            }

            mtxUntractor = false;
        }


        // Tasks and other related items
        public async Task<bool> TaskSwitchToShip(string shipAlias)
        {
            if (mtxTaskExecution) return false;
            mtxTaskExecution = true;

            try
            {
                memory.UpdateAddresses();

                if (!GoToAndDockAtHomeBase())
                    return false;

                if (playerEntity.shipAlias == shipAlias)
                {
                    LogAction($"[Task] Already in ship: {shipAlias}");
                    currentTask = BotTask.None;
                    return true;
                }

                // ✅ Await the ChangeToShip method
                await Ships.ChangeToShip(this, shipAlias);

                currentTask = BotTask.None;
                return true;
            }
            finally
            {
                mtxTaskExecution = false;
            }
        }

        public bool GoToAndDockAtHomeBase()
        {
            string galaxyName = playerEntity.teamname == "Eminence Front" ? Program.homeGalaxyEF : Program.homeGalaxy;
            string baseName = playerEntity.teamname == "Eminence Front" ? Program.homeAIBaseEF : Program.homeAIBase;

            var homeGalaxy = UniverseMap.GetGalaxyByName(galaxyName);
            if (currentLocation != homeGalaxy)
            {
                LogAction($"[Task] Navigating to home galaxy: {galaxyName}");
                SetPathTo(homeGalaxy);
                TraversePath();
                return false;
            }

            var baseEntity = entityList.FindByName(baseName, ref entityList.aibases);
            if (baseEntity == null)
            {
                LogAction($"[Task] Home base '{baseName}' not found.");
                return false;
            }

            if (IsDocked())
            {
                if (DockedAt() != baseName)
                {
                    LogAction($"[Task] Docked at wrong base: {DockedAt()}, undocking...");
                    _ = Undock(); // non-blocking fire-and-forget is fine here
                    return false;
                }
                return true;
            }

            LogAction($"[Task] Docking at base: {baseName}");
            DockAt(baseEntity);
            return false;
        }

        private long lastSpeedHackUpdate = 0;

        private void UpdateSpeedHack()
        {

            bool shipInfoOpen = memory.Read<bool>(memory.shipInfoToggle.finalAddress);

            if (shipInfoOpen)
            {
                return;
            }

            if (Program.time < lastSpeedHackUpdate + 50) return; // Check every 0.25s
            lastSpeedHackUpdate = Program.time;

            if (playerEntity?.baseAddress == IntPtr.Zero) return;

            var maxSpeedAddr = playerEntity.baseAddress + Memory.Offsets.entity_speedMax;
            var currentSpeedAddr = playerEntity.baseAddress + Memory.Offsets.entity_speed;
            var guiSpeedAddr = memory.GUIMaxSpeed;
            if (guiSpeedAddr == IntPtr.Zero) return;

            // FIX: Read it as a Unicode string, then parse
            string guiSpeedText = memory.ReadWString(guiSpeedAddr);
            if (string.IsNullOrWhiteSpace(guiSpeedText)) return;

            if (!int.TryParse(guiSpeedText.Trim(), out int guiSpeed)) return;

            if (guiSpeed <= 0) return; // No valid speed

            // calculate and cap at 1010
            double desiredSpeed = (guiSpeed / 1000.0) * 2.0;
            double newMaxSpeed = Math.Min(desiredSpeed, 1.01);
            if (playerEntity.name == "Ion Cannon" && newMaxSpeed > 0.4 && playerEntity.shipname == "Resplendent Nullifier Edge")
            {
                newMaxSpeed = 0.44;
            }
            double currentMaxSpeed = memory.Read<double>(maxSpeedAddr);

            if (Math.Abs(currentMaxSpeed - newMaxSpeed) > 0.001)
            {
                memory.Write(newMaxSpeed, maxSpeedAddr);
            }
        }

        private double baseAcceleration = 0;
        private double baseTurning = 0;
        private bool hacksInitialized = false;
        private const double hackMultiplier = 1.45;

        private void InitializeHacks()
        {
            if (playerEntity?.baseAddress == IntPtr.Zero) return;

            // Cache the game’s original values exactly once
            var accelAddr = playerEntity.baseAddress + Memory.Offsets.entity_acceleration;
            var turningAddr = playerEntity.baseAddress + Memory.Offsets.entity_turning;

            baseAcceleration = memory.Read<double>(accelAddr);
            baseTurning = memory.Read<double>(turningAddr);      
            hacksInitialized = true;
        }

        private void ApplyAccelerationHack()
        {
            if (!hacksInitialized) InitializeHacks();
            if (!hacksInitialized) return;

            var accelAddr = playerEntity.baseAddress + Memory.Offsets.entity_acceleration;
            double boosted = baseAcceleration * hackMultiplier;
            // clamp so we never go below 0.0033
            if (boosted < 0.001045)
                boosted = 0.001045;
            if (playerEntity.shipname == "Ruined Haraka")
                boosted = 0.005;
            memory.Write(boosted, accelAddr);
        }

        private void ApplyTurningHack()
        {
            if (!hacksInitialized) InitializeHacks();
            if (!hacksInitialized) return;

            var turningAddr = playerEntity.baseAddress + 0x968;
            double boosted = baseTurning * hackMultiplier;

            // clamp so we never go below 0.0033
            if (boosted < 0.0053)
            {
                boosted = 0.0053;
            }
            if (boosted > 0.009)
            {
                boosted = 0.009;
            }

            memory.Write(boosted, turningAddr);

        }

        private void PatchVision()
        {
            if (playerEntity?.baseAddress == IntPtr.Zero) return;
            double desiredVision = 27609.582714;
            double desiredDetection = 804490.44584;
            var PlayerVision = playerEntity.baseAddress + Memory.Offsets.entity_vision;
            var PlayerDetection = playerEntity.baseAddress + Memory.Offsets.entity_detection;
            memory.Write<double>(desiredVision, PlayerVision);
            memory.Write<double>(desiredDetection, PlayerDetection);
        }

        private void CheckEnergyBankFuel()
        {
            var energyBank = inventory.GetItem(Program.ENMEngeryBanks);
            string fuelName = "Enriched Nuclear Material";
            string crateName = "ENM Cube";

            if (energyBank == null)
            {
                energyBank = inventory.GetItem(Program.EnergonEngeryBanks);
                fuelName = "Energon";
                crateName = "Energon Ball";
            }

            if (energyBank == null)
            {
                energyBank = inventory.GetItem(Program.PromEnergyBanks);
                fuelName = "Promethium";
                crateName = "Promethium Crystals";
            }


            if (energyBank != null && energyBank.isEquipped)
            {
                var fuel = inventory.GetItem(fuelName);
                if (fuel == null || fuel.quantity < 20)
                {
                    var crate = inventory.GetItem(crateName);
                    if (crate != null)
                    {
                        //Log($"Fuel is low, but crate found: {crateName} ({crate.quantity})");
                        inventory.UseItem(crate);
                    }
                    else
                    {
                        LogError("Out of fuel");
                    }
                }
            }
        }


        public DateTime lastTweakUseTime = DateTime.MinValue; // Initial value
        public readonly TimeSpan tweakCooldown = TimeSpan.FromMinutes(55);
        private bool isUsingTweaks = false;
        private async Task UseJYTweaks()
        {
            isUsingTweaks = true;

            foreach (var tweak in Program.JYTweaks)
            {
                var item = inventory.GetItem(tweak);
                if (item != null)
                {
                    inventory.UseItem(item);
                    await Task.Delay(1000); // 1 second delay between each item use
                }
            }

            lastTweakUseTime = DateTime.Now;
            isUsingTweaks = false;
        }

        public bool ShouldUseJYTweaks()
        {
            // Check cooldown and condition
            return (DateTime.Now - lastTweakUseTime >= tweakCooldown);
        }

        public async Task HandleSquadInviteAsync()
        {
            // 1) Check for an invite
            bool invited = memory.Read<byte>(memory.squadInviteToggle.finalAddress) == 1;
            if (!invited)
            {
                Log("Not invited, TO BE FIXED");
                //return;
            }

            // 2) read & parse out the inviter name
            string inviteText = memory.ReadWString(memory.squadInviteHost.finalAddress);
            string inviter = inviteText.Contains(" invites")
                ? inviteText.Substring(0, inviteText.IndexOf(" invites", StringComparison.Ordinal))
                : inviteText;

            // 3) whitelist check
            if (!new[] { "Torment", "starbot" }
                    .Any(n => inviter.Equals(n, StringComparison.OrdinalIgnoreCase)))
            {
                Log($"Invite from '{inviter}' ignored. TO BE FIXED");
                //return;
            }

            // 4) give the UI a moment to draw
            await Task.Delay(100);

            var squadPos = memory.ReadGUIPos(memory.squadInvitePos);
            if (squadPos == Vector2.zero)
            {
                //return;
            }
            // 5) click the “Join” button at your measured offset (+35, +150)
            await LeftClick(new Vector2(126, 246));

            Log($"Joined squad invite from {inviter}");
        }

        public void WarpThrough(Entity wormhole, bool slowDown = false) {
            var dist = playerEntity.Distance(wormhole);
            if(dist > playerEntity.size * 0.9f + wormhole.size * 0.8f) {
                if(!slowDown) {
                    var direction = (wormhole.position - playerEntity.position).normalized;
                    var dot = Vector2.Dot(direction, playerEntity.velocity.normalized);
                    if(dot >= 0.99f && playerEntity.speed > playerEntity.speedMax * 0.99f) {
                        Autopilot(false);
                    } else {
                        if(!weaponUsedThisFrame) TryUseSpeedUp(wormhole);
                        Unstop();
                        Autopilot(ref wormhole);
                    }
                } else {
                    if(!weaponUsedThisFrame) TryUseSpeedUp(wormhole);
                    Unstop();
                    Autopilot(ref wormhole);
                }
            } else {
                Autopilot(false);
            }
            if(dist < playerEntity.size * 0.9f + wormhole.size * 0.9) {
                lastTargetWormhole = wormhole.name;
                SelectTarget(ref wormhole, true);
                Jump();
                Thread.Sleep(100);
                UpdatePlayerData();
                entityList.Update(memory, this);
            }
        }
        public void MarkAsEnemy() {
            SendKey((char)Keys.T);
        }

        public void DockAt(Entity e) {
            if(IsDocked()) return;
            var dist = Vector2.Distance(playerEntity.position, e.position);
            if(dist > playerEntity.size) {
                Autopilot(ref e);
            } else {
                SelectTarget(ref e);
                SendKey((char)0x52);
                StopShip();
            }
        }

        private bool mtxDock;
        public async Task Undock()
        {
            if (mtxDock) return;
            mtxDock = true;

            if (!IsDocked())
            {
                mtxDock = false;
                return;
            }

            var undockPos = memory.ReadGUIPos(memory.undockButtonPos);
            if (undockPos == Vector2.zero)
            {
                mtxDock = false;
                return;
            }

            await Task.Delay(200);
            await LeftClick(undockPos + new Vector2(5, 5)); // Offset click to avoid missing
            await Task.Delay(200);

            mtxDock = false;
        }

        private bool mtxDumpLoots;
        public async Task<bool> BringLootsHome() {
            if(mtxDumpLoots) return false;
            mtxDumpLoots = true;
            try {
                memory.UpdateAddresses();
                string selectedHomeGalaxy = Program.homeGalaxy;
                if (playerEntity.teamname == "Eminence Front")
                {
                    selectedHomeGalaxy = Program.homeGalaxyEF;
                }
                var targetGal = UniverseMap.GetGalaxyByName(selectedHomeGalaxy);
                if(targetGal == null) {
                    ai?.LogAction("Home galaxy not found");
                    mtxDumpLoots = false;
                    return false;
                }

                if (combatai is CombatAI_FC)
                {
                    var TravelAura = inventory.GetItem(Program.TravelAuraNames);
                    if (TravelAura == null)
                    {
                        return true;
                    }
                    if (!TravelAura.isEquipped && !isInDungeon)
                    {
                        SendKey('7');
                        Thread.Sleep(1000);// Allow status update
                                           // If the aura is still not equipped, then UseItem() is toggling it
                        if (!TravelAura.isEquipped)
                        {
                            return false; // Prevent looping
                        }
                    }

                }
                // Check location
                if(currentLocation != targetGal) {
                    ai?.LogAction("Going home to dump loots");
                    SetPathTo(targetGal);
                    TraversePath();
                    mtxDumpLoots = false;
                    return false;
                }                
                Vector2 pos;
                // Check docked station
                if(IsDocked()) {
                    string selectedDumpBase = Program.dumpBase;
                    if (playerEntity.teamname == "Eminence Front")
                    {
                        selectedDumpBase = Program.dumpBaseEF;
                    }
                    if (DockedAt() != selectedDumpBase) {
                        ai?.LogAction("Docked at wrong station, undocking");
                        Undock();
                        mtxDumpLoots = false;
                        return false;
                    } else {
                        ai?.LogAction("Transferring items");
                        // At correct station
                        // Toggle inventory window on
                        await Task.Delay(3000);
                        if (!memory.Read<bool>(memory.inventoryToggle)) {

                            ai?.LogAction("Opening Inventory Window");
                            memory.Write(true, memory.inventoryToggle);
                            await Task.Delay(100);
                        }
                        // Check if itemoptions is open
                        bool v = memory.Read<bool>(memory.itemOptionsToggle);
                        long timer = 0;
                        if(!v) {
                            pos = memory.ReadVector2Int(memory.inventoryWindowPosition);
                            pos += new Vector2(50, Random(50, 150));
                            pos *= Program.GetDPIScaling();
                            MouseMove(new Vector2(0, 0));
                            await RightClick(pos);
                            timer = Program.time + 1000;
                            ai?.LogAction("Opening Item Options");
                            while (!memory.Read<bool>(memory.itemOptionsToggle) && Program.time < timer) {
                                await Task.Delay(100);
                            }
                            if(!memory.Read<bool>(memory.itemOptionsToggle)) {
                                ai?.LogAction("Failed to open item options");
                                mtxDumpLoots = false;
                                await Task.Delay(500);
                                return false;
                            }
                        }
                        // Read the list of item‐options and find the “Transfer all…” index
                        var itemOptions = memory.ReadWString(memory.itemOptionsList).Split("|");
                        var indexOfAll = Array.FindIndex(itemOptions, x => x.Contains("Transfer all..."));
                        if (indexOfAll == -1)
                        {
                            ai?.LogAction("Failed to find 'Transfer all' option");
                            await Task.Delay(1000);
                            mtxDumpLoots = false;
                            return false;
                        }

                        // Calculate the on‐screen hover position (middle of that menu bar)
                        int barHeight = 13;  // you can read this from memory if available
                        pos = memory.ReadVector2Int(memory.itemOptionsPosition);
                        pos += new Vector2(10, indexOfAll * barHeight + barHeight / 2);
                        pos *= Program.GetDPIScaling();

                        // Hover + small delay to let the UI highlight the item
                        ai?.LogAction($"Hovering over 'Transfer all...' at {pos}");
                        MouseMove(pos);
                        await Task.Delay(2000);


                        // Wait up to 1 s for the submenu‐open flag
                        timer = Program.time + 1000;
                        while (!memory.Read<bool>(memory.itemTransferAllOptionsToggle) && Program.time < timer)
                        {
                            await Task.Delay(50);
                        }
                        if (!memory.Read<bool>(memory.itemTransferAllOptionsToggle))
                        {
                            ai?.LogAction("Failed to open 'Transfer all' submenu after click");
                            mtxDumpLoots = false;
                            return false;
                        }

                        // Compute and click the “Transfer all to base” entry inside that submenu
                        pos = memory.ReadVector2Int(memory.itemTransferAllOptionsPosition);
                        pos += new Vector2(25, 10);
                        pos *= Program.GetDPIScaling();

                        ai?.LogAction($"Clicking 'Transfer all to base' at {pos}");
                        MouseMove(pos);
                        await Task.Delay(100);
                        await LeftClick(pos);

                        // Copy inventory, wait for the count to drop, etc.
                        List<Inventory.Item> itemsBefore = new List<Inventory.Item>(inventory.items);
                        var timeMax = Program.time + 5000;
                        while (inventory.items.Count == itemsBefore.Count && Program.time < timeMax)
                        {
                            await Task.Delay(100);
                            inventory.Update();
                        }
                        await Task.Delay(100);
                        inventory.Update();
                        mtxDumpLoots = false;

                        var dumped = itemsBefore.Count != inventory.items.Count;
                        if(dumped) {
                            List<Inventory.Item> delta = new();
                            lock(inventory.mtx) {
                                foreach(var item in itemsBefore) {
                                    if(inventory.items.Find(e => e.id2 == item.id2) == null) {
                                        delta.Add(item);
                                    }
                                }
                            }


                            Log("unloaded loots into dump base");
                            string str = Utils.GenerateLootDumpString(ref delta, this);
                            Program.LogToFile(str, "dg_loot_dump");

                            onLootDumped?.Invoke(delta);
                        }
                        memory.Write(false, memory.inventoryToggle);
                        dumpLoots = false;
                        //if(pauseAfterDumpingLoots) paused = true;

                        return dumped;
                    }
                }

                // Dock at dump station
                string selectedTargetBase = Program.dumpBase;
                if (playerEntity.teamname == "Eminence Front")
                {
                    selectedTargetBase = Program.dumpBaseEF;
                }
                var targetBase = entityList.FindByName(selectedTargetBase, ref entityList.bases);
                if(targetBase == null) {
                    ai?.LogAction("Dump base not found");
                    mtxDumpLoots = false;
                    return false;
                }
                ai?.LogAction("Docking at dump base");
                DockAt(targetBase);
                mtxDumpLoots = false;
                return false;
            } finally {
                mtxDumpLoots = false;
            }
        }
        private string repairAt = "";
        private SSGuiElement repairButton;
        public bool Repair() {
            LogAction("Repairing");
            try {
                if(repairAt == "") {
                    UniverseMap.AstarSearch(currentLocation, gal => {
                        if(gal.aistations > 0) {
                            repairAt = gal.name;
                            return false;
                        }
                        return true;
                    }, inaccessibleGalaxies);
                }

                if(currentLocation.name != repairAt) {
                    SetPathTo(repairAt);
                    TraversePath();
                    return false;
                } else {
                    if(!IsDocked()) {
                        var targetBase = entityList.GetNearest(entityList.aibases, playerEntity.position, 99999999);
                        if(targetBase == null) {
                            LogAction("Target AI base not found");
                            return false;
                        }
                        LogAction("Docking at AI base for repair");
                        DockAt(targetBase);
                        return false;
                    } else {
                        if(GetCredits() < 1e8) {
                            LogAction("Not enough credits for repair");
                            FlashWindow();
                        }
                        // Find item in inventory with lowest durability
                        var item = inventory.items.Find(x => x.durability < 1);
                        if(item == null) {
                            LogAction("No items to repair");
                            needRepair = false;
                            repairAt = "";
                            Undock();
                            Thread.Sleep(500);
                            return true;
                        } else {
                            if(repairButton == null) {
                                repairButton = SSGuiElement.FindByName(memory, "generalButtonRepairAll", 4);
                            } else {
                                repairButton.Refresh(memory);
                                SSGuiElement.Click(repairButton, this);
                                Thread.Sleep(500);
                                SendKey((char)0x0D);
                                Thread.Sleep(500);
                                //return true;
                            }
                        }
                    }
                }
            } catch(System.Exception e) {
                Program.LogException(e);
            }
            return false;
        }
        private int selectedWeaponId = -1;
        public void SelectWeapon(int weaponId) {
            if(selectedWeaponId == weaponId || Program.time < shootCooldown + 500) return;
            selectedWeaponId = weaponId;
            memory.Write(weaponId, memory.selectedWeaponID);
            shootCooldown = Program.time + 1000;
        }



        public void LogIn() {
            if(selectedCharacter == "") return;
            LogAction("Logging in");
            switch (loginState) {
                case LoginState.NotLoggedIn:
                    SendKey((char)0x0D);
                    Thread.Sleep(8000);
                    break;
                case LoginState.CharacterSelection:
                    var window = new SSGuiElement();
                    nint addr = (nint)memory.Read<uint>(memory.characterSelectionWindow);
                    window.Read(memory, addr);

                    window.GetChildren(memory);

                    //if(window.children[10].text.Contains("subscription expires")) isp2p = true;
                    List<string> characters = new();
                    for (int i = 17; i <= 25; i += 2) {
                        if (i > window.children.Count) break;
                        // Extract text from start to \n
                        var text = window.children[i].text;
                        var index = text.IndexOf('\n');
                        if (index != -1) text = text.Substring(0, index);
                        characters.Add(text);
                    }

                    int characterIndex = characters.IndexOf(selectedCharacter);
                    if (characterIndex == -1) {
                        LogAction($"Character {selectedCharacter} not found");
                        return;
                    }
                    if (IsCharacterSelected) { 
                    // send key where if characterIndex is 0 then key is 1 etc
                    SendKey((char)(characterIndex + 1 + '0'));
                    Thread.Sleep(500);
                    }

                    break;
                case LoginState.InGame:
                    break;
                default:
                    break;
            }
        }

        #endregion
        #region ===== Data dumps
        public delegate bool DumpEntitiesCallback(Entity entity);
        public void DumpEntities(DumpEntitiesCallback callback = null) {
            if(callback == null) {
                entityList.DumpListToFile("entityDump");
                return;
            }
            string filePath = $"entityDump_{(playerEntity?.name ?? "")}.txt";

            using(StreamWriter writer = new StreamWriter(filePath)) {
                foreach(Entity entity in entityList.allEntities) {
                    if(!callback(entity)) continue;
                    writer.WriteLine(entityList.Dump(entity));
                }
                writer.Close();
            }
        }
        public void DumpInventory() {
            string filePath = $"inventoryDump_{(playerEntity?.name ?? "")}.txt";

            using(StreamWriter writer = new StreamWriter(filePath)) {
                foreach(var item in inventory.items) {
                    writer.WriteLine(item.ToString());
                }
                writer.Close();
            }
        }
        #endregion
        #region ===== Scooping
        protected Entity? targetDebris;
        public uint targetDebrisId;
        protected long lastTargetDebrisSetAt;
        protected long lastScoopHoldStartTime;

        protected Dictionary<uint, long> ignoredDebris = new();


        public bool ScoopLoot(float maxDistance, out bool moved, bool allowMovement = false, EntityList.LootFilterCallback? lootFilter = null, Vector2 anchorPosition = default)
        {
            moved = false;
            if (targetDebris == null) targetDebris = null;
            if (this.targetDebris != null)
            {
                this.targetDebris = entityList.GetEntityByID(targetDebris.id);
                if (this.targetDebris == null)
                {
                    this.targetDebris = null;
                }
            }
            if (anchorPosition == default) anchorPosition = playerEntity.position;
            // See if can get new target debris
            if (targetDebris == null || Program.time > lastTargetDebrisSetAt + 2000)
            {
                var nearestDebris = entityList.GetNearestLoot(anchorPosition, ignoredDebris, lootFilter);
                if (nearestDebris != null && Vector2.Distance(nearestDebris.position, anchorPosition) < maxDistance)
                {
                    targetDebris = nearestDebris;
                    if (targetDebris.id != targetDebrisId) lastTargetDebrisSetAt = Program.time;
                    targetDebrisId = targetDebris.id;
                }
            }
            if (targetDebris == null) targetDebrisId = 0;
            if (targetDebrisId != 0 && Program.time > lastTargetDebrisSetAt + 30000)
            {
                if (!ignoredDebris.ContainsKey(targetDebrisId))
                    ignoredDebris.Add(targetDebrisId, Program.time + 5 * 60 * 1000);
            }
            // Scoop target debris
            if (targetDebris == null) return false;

            var filtered = entityList.GetLootInRange(targetDebris.position, 2000);
            if (allowMovement && (filtered.Count > 1 || Program.time > lastTargetDebrisSetAt + 10000 || (targetDebris.speed < 10 && Program.time > lastTargetDebrisSetAt + 1000))
                || Vector2.Distance(targetDebris.position, playerEntity.position) > 1000)
            { // Replace 1000 with tractor range
                moved = true;
                //TryUseSpeedUp(targetDebris);
                Autopilot(ref targetDebris);
            }
            if (Program.time > lastScoopHoldStartTime + 500 && isScooping)
            {
                ScoopUnhold();
                Thread.Sleep(50);
            }
            if (!tractorUsedThisFrame)
            {
                if (playerEntity.speed > 350 && combatai is CombatAI_FC) StopShip();
                else Unstop();
                if (targetDebris != null)
                {
                    SelectTarget(ref targetDebris);
                    if (combatai is not CombatAI_SpeedDemon) Tractor(targetDebris);
                }
            }
            //bot.SelectTarget(0);
            isScooping = true;
            if (Program.time > lastScoopHoldStartTime + 800 && Vector2.Distance(playerEntity.position, targetDebris.position) < 500)
            {
                ScoopHold();
                lastScoopHoldStartTime = Program.time;
            }
            LogAction("Scooping loot");
            return true;
        }
        #endregion
        // ===== Update
        private void UpdateLabel(string str = "") {
            if(statusLabel != null) {
                if(ai != null) str += " " + ai.name + "/";
                if(combatai != null) str += combatai.name + "/";
                if(paused || Program.allBotsPaused) str += " (paused)";
                if(ai is AI_Assist assist) str += botSettings.squadRole.ToString();
                str += " " + ReadActionStack();
                ThreadHelperClass.QueueSetText(this, BotWindow.instance, statusLabel, $"{name} ({playerEntity?.name}) {str}");
            }
            UpdateWindowName();
        }
        private long updateWindowNameCooldown;
        private void UpdateWindowName() {
            if(Program.time < updateWindowNameCooldown) return;
            updateWindowNameCooldown = Program.time + 1000;
            string str = (loginState == LoginState.InGame) ? playerEntity.name : name;
            if(lockToPositionToggle) str += " [P]";
            if(scoopDrones) str += " [SD]";

            SetWindowText(hWindow, str);
        }

        private long entityListUpdateCooldown;
        internal Inventory.Item? selectedWeaponName;
        private long lastUpdateTime = Program.time;

        public void Update() {
            while(running) {
                try {
                    actionStack.Clear();
                    galaxyClaim?.RefreshClaim();
                    if(processID == 0) {
                        LogAction("No client process attached");
                        UpdateLabel();
                        Thread.Sleep(50);
                        continue;
                    }
                    if(hWindow == 0) {
                        LogAction("No client window attached");
                        UpdateLabel();
                        Thread.Sleep(50);
                        continue;
                    }
                    if(!memory.isReady || Program.allBotsPaused || paused) {
                        Thread.Sleep(50);
                        UpdateLabel();
                        continue;
                    }
                    RefreshRenderState();
                    // Check login state
                    UpdateLoginState();
                    if(lastLoginState == LoginState.InGame && loginState != LoginState.InGame) {
                        onLoggedOff?.Invoke();
                        Log("Logged off");
                        SetWindowText(hWindow, name);
                    } else if(lastLoginState != LoginState.InGame && loginState == LoginState.InGame) {
                        Thread.Sleep(2000);
                        memory.UpdateAddresses();
                        onLoggedIn?.Invoke();
                        SetWindowText(hWindow, playerEntity.name);
                        isp2p = memory.Read<bool>(memory.isp2p);

                        if(!botSettings.HasSettings()) {
                            Log($"Generated bot settings for [{selectedCharacter}]");
                            botSettings.Generate();
                            botSettings = new();
                            botSettings.bot = this;
                        } else {
                            botSettings.Load();
                        }
                        InitializeWeaponsData();
                        //Log("Logged in");
                    }
                    lastLoginState = loginState;

                    if(loginState != LoginState.InGame) {
                        LogAction("Not logged in");
                        LogIn();
                        UpdateLabel();
                        Thread.Sleep(50);
                        continue;
                    }                    
                    // Reset frame states
                    tractorUsedThisFrame = false;
                    weaponUsedThisFrame = false;
                    movementBlocked = false;
                    // Start update stuff
                    Stopwatch stopwatch = new Stopwatch();
                    stopwatch.Start();
                    // Handle docking
                    var docked = IsDocked();
                    if(wasDockedLastFrame && !docked) {
                        onUndock?.Invoke();
                        memory.UpdateAddresses();
                    } else if(!wasDockedLastFrame && docked) {
                        onDock?.Invoke();
                        memory.UpdateAddresses();
                    }


                    // Update data
                    UpdatePlayerData();



                    if (Program.time > entityListUpdateCooldown) {
                        entityList.Update(memory, this);
                        entityListUpdateCooldown = Program.time + 200;
                    }
                    gameChat.Update();
                    inventory.Update();
                    
                    // Scan for admins
                    if(Program.time > adminScanCooldown) {
                        adminScanCooldown = Program.time + 10000;
                        var admins = entityList.FindAdmins();
                        if(admins.Count > 0) {
                            LogSpecial("!!! Detected an admin, pausing this bot !!!");
                            paused = true;
                            StopShip();
                            LogSpecial("Detected admins: " + string.Join(", ", admins.Select(a => a.name)));
                        }
                    }
                    // Trader Scan
                    if (Program.time > traderScanCooldown)
                    {
                        traderScanCooldown = Program.time + 5000; // 10-second cooldown
                                                                  // find all ships whose teamname is exactly "Traders"
                        var traders = entityList.FindTraders();

                        if (traders.Count > 0)
                        {
                            LogYellow("!!! Tarder In Gal !!!");
                            LogYellow("Detected traders: " + string.Join(", ", traders.Select(t => t.name)));
                            LogYellow("!!! Tarder In Gal !!!");
                        }
                    }

                    // Handle system change
                    var sysName = GetCurrentSystemName();
                    if (sysName != lastLocationName)
                    {
                        SystemChanged();
                        lastLocationName = sysName;
                    }

                    // Megic
                    UpdateSpeedHack();


                    ApplyAccelerationHack();
                    ApplyTurningHack();

                    PatchVision();


                    // Check Fuel
                    if (Program.time >= nextFuelCheckTime)
                    {
                        nextFuelCheckTime = Program.time + 5 * 60 * 1000; // 5 minutes

                        CheckEnergyBankFuel();
                    }

                    if (!playerEntity.isCloaked && !IsDead && !docked)
                    {
                        SendKey((char)Keys.K);

                    }

                    if (!isUsingTweaks && combatai is CombatAI_SpeedDemon && (DateTime.Now - lastTweakUseTime >= TimeSpan.FromMinutes(55)))
                    {
                        _ = UseJYTweaks(); // Fire-and-forget async task
                    }

                    // Handle updating prices
                    if (updateMcPrices) {
                        if(MCDataExtractor.HasFinished) {
                            updateMcPrices = false;
                            MCDataExtractor.GenerateOutputFiles();
                            MCDataExtractor.Reset();
                        } else {
                            MCDataExtractor.UpdateMCPrices(this);
                        }
                        UpdateLabel();
                        Thread.Sleep(50);
                        continue;
                    }

                    if (IsDead)
                    {
                        LogAction("Dead");
                        ai?.Update();
                        Entity? OwnShip = entityList.allEntities.FirstOrDefault(
                            e => e.name == playerEntity.name && e.id != playerEntity.id && e.type == Entity.EntityTypes.ship);
                        if (OwnShip != null)
                        {
                            SelectTarget(ref OwnShip);
                            float distance = Vector2.Distance(playerEntity.position, OwnShip.position);
                            if (OwnShip.stasisType == 2)
                            {
                                if (distance > 50f && !IsAutopilotOn())
                                {
                                    Autopilot(OwnShip);
                                }
                                else
                                {
                                    //SendKey((char)Keys.R);
                                }
                            }
                            else if (OwnShip.stasisType == 1 && !IsAutopilotOn() || distance > 50f && !IsAutopilotOn())
                            {
                                Autopilot(OwnShip.position);
                            }
                            UpdateLabel();
                            Thread.Sleep(50);
                            continue;
                        }
                    }
                    // Handle position lock
                    if (lockToPositionToggle) {
                        if(Vector2.Distance(playerEntity.position, lockToPosition) > 100) {
                            Autopilot(lockToPosition);
                        } else {
                            StopShip();
                        }
                    }
                    // Handle forced autopilot
                    if(forceMoveToGalaxy != "" && !IsDead) {
                        if(currentLocation.name != forceMoveToGalaxy) {
                            LogAction("Forcing move to " + forceMoveToGalaxy);
                            SetPathTo(forceMoveToGalaxy);
                            TraversePath();
                            //combatai?.Update(false);
                            Thread.Sleep(10);
                            continue;
                        } else {
                            forceMoveToGalaxy = "";
                            StopShip();
                        }
                    }

                    // Handle scooping/debris
                    var toRemove = new List<uint>();
                    foreach(var item in ignoredDebris) {
                        if(item.Value < Program.time) toRemove.Add(item.Key);
                    }
                    foreach(var item in toRemove) {
                        ignoredDebris.Remove(item);
                    }

                    // Handle bosses
                    if(autoRunBosses && bossScriptRescanCooldown < Program.time) {
                        bossScriptRescanCooldown = Program.time + 2 * 60 * 1000;
                        GetAvailableBossScript();
                    }


                    // Do tasks/AI
                    try
                    {
                        if (dumpLoots)
                        {
                            LogAction("Going to dump loots");
                            BringLootsHome();
                        }
                        else if (combatai != null && autoRunBosses && currentBossScript != null)
                        {
                            LogAction("Doing boss [" + currentBossScript.name + "]");
                            if (currentBossScript.Update())
                            {
                                GetAvailableBossScript();
                                LogSpecial("Finished boss script " + currentBossScript.name);
                                currentBossScript = null;
                            }
                        }
                        else if (ai != null)
                        {
                            ai.Update();
                        }
                        else if (needRepair)
                        {
                            Repair();
                        }
                    }
                    catch (System.Exception e)
                    {
                        Program.LogException(e);
                    }

                    // End
                    stopwatch.Stop();
                    UpdateLabel($"{stopwatch.ElapsedMilliseconds}ms");
                    Thread.Sleep(20);
                } 
                catch(System.Exception e) {
                    Program.LogException(e);
                }

            }
            hasExited = true;
            CloseHandle(hProcess);
        }
        #region == mapping
        private async Task MappingTask(int systemID) {
            await Task.Delay(100);
            entityList.Update(memory, this);
            Galaxy gal = new Galaxy();
            gal.id = systemID;
            gal.name = GetCurrentSystemName();
            gal.dangerFactor = GetCurrentSystemDF();
            gal.layer = GetCurrentSystemLayer();
            gal.isDungeon = isInDungeon;
            // Get entities
            gal.aistations = entityList.CountByType(Entity.EntityTypes.aibase);
            gal.playerstations = entityList.CountByType(Entity.EntityTypes.playerbase);
            gal.asteroids = entityList.CountByType(Entity.EntityTypes.asteroid);
            gal.moons = entityList.CountByType(Entity.EntityTypes.moon);
            gal.planets = entityList.CountByType(Entity.EntityTypes.planet);
            gal.stars = entityList.CountByType(Entity.EntityTypes.star);
            gal.ownedBy = currentLocationOwnedBy;
            gal.wormholes = new();

            lock(entityList.entityListLock) {
                for(int i = 0; i < entityList.wormholes.Count; i++) {
                    var entity = entityList.wormholes[i];
                    if(entity.name == "") {
                        Log("Wormhole with no name in system " + gal.name);
                        continue;
                    }
                    gal.wormholes.Add(new Wormhole(entity.name));
                    if(UniverseMap.IsDungeon(entity.name)) {
                        gal.dungeons++;
                    }
                }
            }

            if(previousLocation != null && lastTargetWormhole != "") {
                var wh = previousLocation.wormholes.Find(e => e.name == lastTargetWormhole);
                if(wh != null && wh.leadsTo != gal.name) {
                    var previousLead = wh.leadsTo;
                    wh.leadsTo = gal.name;
                    LogSpecial($"Fixed wormhole {lastTargetWormhole} link from {previousLead} to {gal.name}");

                    var expectedGalaxyName = UniverseMap.GetGalaxyNameFromWormhole(lastTargetWormhole);
                    var galaxy = UniverseMap.GetGalaxyByName(expectedGalaxyName);
                    if(galaxy != null && !galaxy.explored) {
                        UniverseMap.RemoveGalaxy(galaxy);
                        UniverseMap.Save();
                        LogSpecial("Removed non existing galaxy \"" + galaxy.name + "\" from map");
                    }
                    UniverseMap.AddSpecialWormhole(wh);
                    onWormholeLinkFixed?.Invoke(lastTargetWormhole);
                }

                if(lastTargetWormhole.StartsWith("Rift to ")) gal.isInstance = true;
            }

            Log("Mapping " + gal.name + " (" + systemID.ToString("X") + ")");
            // Add to map
            UniverseMap.AddGalaxy(gal);
            DungeonMapping(gal);
            isMapping = false;
            if(this.currentLocation == null) this.currentLocation = UniverseMap.GetGalaxyByID(systemID);
        }

        private async Task DungeonMapping(Galaxy gal) {
            await Task.Delay(100);
            if(isInDungeon && insideDungeon != "") {
                var rootDungeon = UniverseMap.GetDungeonByName(insideDungeon);
                if(rootDungeon == null) {
                    LogError("Could not find dungeon " + insideDungeon);
                } else {
                    Dungeon.DungeonLevel dungeonLevel = UniverseMap.GetDungeonLevelByName(gal.name);
                    bool overwrite = dungeonLevel != null;
                    if(dungeonLevel == null) {
                        dungeonLevel = new();
                    }
                    // Count mobs
                    int totalMobs = 0;
                    Dictionary<string, Dungeon.Mob> mobs = new();
                    foreach(var entity in entityList.allShips) {
                        if(entity == null) continue;
                        if(!entity.teamname.StartsWith("DX")) continue;
                        totalMobs++;
                        if(!mobs.ContainsKey(entity.shipname)) {
                            mobs.Add(entity.shipname, new Dungeon.Mob(entity.name, entity.shipname, entity.level, 1));
                        } else {
                            mobs[entity.shipname].amount++;
                        }
                    }
                    // Check if should update dungeon data
                    if(overwrite) {
                        var oldMobs = 0;
                        foreach(var mob in dungeonLevel.mobs) {
                            oldMobs += mob.amount;
                        }
                        if(oldMobs < totalMobs) {
                            dungeonLevel.mobs = mobs.Values.ToList();
                            Log("Updated dungeon mobs for " + gal.name + " from " + oldMobs + " to " + totalMobs);
                            UniverseMap.Save();
                        }
                    } else {
                        // Set dungeon data
                        dungeonLevel.galaxy = gal.name;
                        dungeonLevel.mobs = mobs.Values.ToList();
                        //if(UniverseMap.GetDungeonDepthLevel(gal.name) == 0) {
                        //    // Find a mob that has only one of amount
                        //    var mob = mobs.Values.Where(x => x.amount == 1).FirstOrDefault();
                        //    if(mob == null) {
                        //        LogError("Failed to find dungeon boss?");
                        //    } else {
                        //        rootDungeon.bosses.Add(mob);
                        //    }
                        //}
                        rootDungeon.levels.Add(dungeonLevel);
                        Log("Added dungeon level " + gal.name + " to " + rootDungeon.name + " with " + totalMobs + " mobs");
                        UniverseMap.Save();
                    }
                }
            }
        }

        private async Task SystemChangedTask() {
            previousLocation = currentLocation;
            string previousOwnership = currentLocation?.ownedBy ?? "";
            DateTime startTime = DateTime.Now;
            int systemIDWhenEntered = GetCurrentSystemID();
            while(entityList.CountByType(Entity.EntityTypes.wormhole) == 0 && (DateTime.Now - startTime).TotalMilliseconds < 10000) {
                await Task.Delay(100);
            }
            int systemID = GetCurrentSystemID();
            if(systemID != 0 && systemID == systemIDWhenEntered && !isMapping) {
                isMapping = true;
                // Check if can map and system is not mapped
                Galaxy galaxy = UniverseMap.GetGalaxyByID(systemID);
                if(galaxy != null) DungeonMapping(galaxy);
                if(doUniverseMapping && (galaxy == null || galaxy.scheduledForRemap || !galaxy.explored)) {
                    // Create new thread
                    //Thread mappingThread = new Thread(() => MappingTask(systemID));
                    //mappingThread.Start(); // Start the thread
                    await MappingTask(systemID);
                } else {
                    isMapping = false;
                    //Program.Log($"system {galaxy.name}({systemID:X}) is already mapped");
                }
            } // End mapping
            this.currentLocation = UniverseMap.GetGalaxyByID(systemID);
            if(this.currentLocation == null) {
                Program.LogError(this.name + ": could not find current location");
            }
            this.isCurrentSystemLoaded = true;
            // Update entity list
            entityList.Update(memory, this);
            // Update galaxy ownership
            currentLocation.ownedBy = currentLocationOwnedBy;
            if(previousOwnership != currentLocation.ownedBy) {
                UniverseMap.Save();
            }
            // Invoke events
            onSystemChangedAndLoaded?.Invoke();
        }

        public void SystemChanged() {
            isCurrentSystemLoaded = false;
            if(isInDungeon) {
                // If this is level 0 then not valid entrance
                var thisDgLevel = UniverseMap.GetDungeonDepthLevel(GetCurrentSystemName());
                // Or if there's no gate to root galaxy then not valid entrance
                var foundRootGate = false;
                foreach(var item in entityList.wormholes) {
                    var thisGateLevel = UniverseMap.GetDungeonDepthLevel(item.name);
                    if(thisGateLevel == -1) {
                        foundRootGate = true;
                        break;
                    }
                }
                if(foundRootGate && thisDgLevel != 0 && insideDungeon == "") {
                    insideDungeon = GetCurrentSystemName();
                    Log("Entering dungeon " + insideDungeon);
                }
            } else {
                insideDungeon = "";
            }
            //Thread systemChangedThread = new Thread(SystemChangedThread);
            //systemChangedThread.Start();
            SystemChangedTask();
            var gal = UniverseMap.GetGalaxyByID(GetCurrentSystemID());
            if(gal != null) this.currentLocation = gal;
            onSystemChanged?.Invoke();
        }
        #endregion
        public void SaveData(string characterName = "") {
            if(characterName == "") {
                if(playerEntity != null && playerEntity.name != "") characterName = playerEntity.name;
            }
            if(characterName == "") {
                LogError("Could not save data, character name is empty");
                return;
            }
            var filePath = Path.Combine(Program.SAVES_FOLDER, characterName + "_lockouts.json");
            if(!Directory.Exists(Program.SAVES_FOLDER)) {
                Directory.CreateDirectory(Program.SAVES_FOLDER);
            }

            lockouts.ClearOld();

            using(StreamWriter file = File.CreateText(filePath)) {
                var j = JsonConvert.SerializeObject(lockouts, Formatting.Indented);
                file.Write(j.ToString());
                file.Close();
            }
        }
        public void LoadData(string characterName = "") {
            if(characterName == "") {
                if(playerEntity != null && playerEntity.name != "") characterName = playerEntity.name;
            }
            if(characterName == "") {
                LogError("Could not load data, character name is empty");
                return;
            }
            var filePath = Path.Combine(Program.SAVES_FOLDER, characterName + "_lockouts.json");
            if(!File.Exists(filePath)) {
                return;
            }
            using(StreamReader file = File.OpenText(filePath)) {
                var j = file.ReadToEnd();
                lockouts = JsonConvert.DeserializeObject<Lockouts>(j);
                file.Close();
            }
        }
    }
}
