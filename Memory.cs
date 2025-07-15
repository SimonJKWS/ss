using Newtonsoft.Json.Linq;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;


namespace ssbot_6_cs {
    internal class Memory {
        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, [Out] byte[] lpBuffer, uint nSize, out int lpNumberOfBytesRead);
        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out int lpNumberOfBytesWritten);

        // Handles whether memory has been initialized
        public bool isReady { get; private set; }

        public int processBaseAddress;
        public IntPtr hProcess { get; private set; }
        public uint processId { get; private set; }

        public const nint NullPtr = (nint)0;

        public void Attach(IntPtr hProcess, uint processId) {
            isReady = false;
            this.hProcess = hProcess;
            this.processId = processId;
            ResolveModuleBaseAddress();
            UpdateAddresses();
            isReady = true;
        }

        #region POINTERS and OFFSETS
        public const int GUI_BASE = 0x00885398;
        public const int INVENTORY_WINDOW_BASE = 0x008DA954;
        // == Main ==
        public MemoryAddress playerData = new(0x885440, 0x0);
        public MemoryAddress credits = new(0x8854D0, 0x0);
        public MemoryAddress renderState = new(0x8852D0, 0x0); //Render State in CE
        public MemoryAddress clientFocused = new(0x16F7F0, 0x0); // This is the address that gets NOP'd -> Purpose is to NOP code that amends and then set this to 1 to trick game into thinking it's focused
        public MemoryAddress clientFocused2 = new(0x16F7F0, 0x0);
        public MemoryAddress isDocked = new(0x8D865C, 0x0);
        public MemoryAddress dockedAt = new(0x0085A704, new List<int> { 0x0, 0x8, 0x4, 0x9C }, 0x0);
        public MemoryAddress guiStart = new(GUI_BASE, new List<int> { 0x38, 0x20 }, 0x0);
        public MemoryAddress gui2Start = new(GUI_BASE, new List<int> { 0x40, 0x8, 0x14 }, 0x0);
        public MemoryAddress gui3Start = new(GUI_BASE, new List<int> { 0x38, 0x4 }, 0x0);
        public MemoryAddress isLoggedOn = new(0x85AE6C, 0x0);
        public MemoryAddress isCharacterSelected = new(0x8DAA20, 0x0);
        public MemoryAddress selectedCharacter = new(0x859768, 0x0);
        public MemoryAddress isp2p = new(0x855700, 0x0);
        // == Objects ==
        public MemoryAddress object_list_first = new(0x8DA920, 0x0);
        public MemoryAddress object_list_last = new(0x8DA920 + 0x4, 0x0);
        // == Target ==
        public MemoryAddress selectedTarget1 = new(0x8854C4, 0x0);
        public MemoryAddress selectedTarget2 = new(0x8854C4, 0x0);
        // == Weapon ==
        public MemoryAddress selectedWeaponRange = new(GUI_BASE, new List<int> { 0x38, 0x4, 0x0, 0x4, 0x20, 0xC, 0xC, 0x640 }, 0x0);
        public MemoryAddress selectedWeaponID = new(0x8854A4, 0x0);
        public MemoryAddress selectedWeaponName = new(0x85A524, new List<int> { 0x4, 0x8, 0x4, 0x24, 0xC, 0x18, 0x0 }, 0x9C);
        // == Autopilot ==

        public const int AUTO_PILOT = 0x88545C;
        public MemoryAddress autopilotOn = new(AUTO_PILOT, 0x0);
        public MemoryAddress autopilotPosX = new(AUTO_PILOT + 0x10, 0x0);
        public MemoryAddress autopilotPosY = new(AUTO_PILOT + 0xC, 0x0);
        public MemoryAddress autopilotTargetEntityID = new(AUTO_PILOT + 0x68, 0x0);
        // == Input ==
        public MemoryAddress hotkey0itemID1 = new(0x008DA9FC, new List<int> { 0x4, 0x0, 0x8, 0x0, 0x1C }, 0x0);
        public MemoryAddress hotkey0itemID2 = new(0x008DA9FC, new List<int> { 0x4, 0x0, 0x8, 0x0, 0x18 }, 0x0);
        public MemoryAddress input_spacebar = new(0x885520, 0x0);
        public MemoryAddress input_shipStopped = new(0x885538, 0x0);
        public MemoryAddress loginInput = new(0x0000885320, new List<int> { 0x40, 0x0, 0x0, 0x4, 0x1C, 0x1CC }, 0x0);
        // == Chat ==
        public MemoryAddress chatMessageListBegin = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0x8, 0xC, 0, 0x570, 0x10 }, 0);
        public MemoryAddress chatMessageListEnd = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0x8, 0xC, 0, 0x570, 0x14 }, 0);
        public MemoryAddress chatInput = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0x8, 0xC, 0, 0x57C, 0 }, 0);
        public MemoryAddress chatTabs = new(0x88531C, new List<int> { 0x0 }, 0x0); // also named "chat base"
        // == Location ==
        public MemoryAddress currentSystemID = new(0x85A808, 0x0);
        public MemoryAddress currentSystemName = new(0x85A808 + 0x4, 0x0);
        public MemoryAddress currentSystemDF = new(0x85A838, 0x0);
        public MemoryAddress currentSystemLayer = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0x4, 0xC, 0x8, 0xC, 0x28, 0xC, 0x4, 0x0 }, 0x9C);
        //public MemoryAddress currentSystemLayer = new(GUI_BASE, new List<int> { 0x38, 0x0, 0x20, 0x24, 0xC, 0x8, 0xC, 0x28, 0x608, 0x0 }, 0x9C); // OLD
        // == GUI ==
        public MemoryAddress inventoryWindowPosition = new(INVENTORY_WINDOW_BASE, new List<int> { 0x48, 0x0, 0x8, 0xC, 0x38 }, 0x0);
        public MemoryAddress stationWindowPosition = new(GUI_BASE, new List<int> { 0x38, 0x4, 0x4, 0x4, 0x20, 0x24, 0xC, 0x30, 0x24, 0x38}, 0x0);
        public MemoryAddress itemOptionsPosition = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0x20, 0xC, 0x10, 0x38 }, 0x0);
        public MemoryAddress itemOptionsList = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0x20, 0xC, 0x10, 0x9C }, 0x0);
        public MemoryAddress itemTransferOptionsList = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0x20, 0xC, 0x10, 0xC, 0xC, 0x9C }, 0x0);
        public MemoryAddress itemTransferAllOptionsPosition = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0x20, 0xC, 0x10, 0xC, 0xC, 0x38 }, 0x0);
        public MemoryAddress undockButtonPos = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0x4, 0xC, 0x8, 0xC, 0x2C, 0x38 }, 0x0);
        public MemoryAddress characterSelection = new(GUI_BASE, new List<int> { 0x40, 0x8, 0x59C, 0xC, 0x18, 0xC }, 0x0);

        public MemoryAddress squadInviteHost = new(GUI_BASE, new List<int> { 0x40, 0x8, 0x5A0, 0xC, 0x10, 0x0 }, 0x9C);
        public MemoryAddress squadInviteToggle = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0x1C, 0xC, 0x4, 0x98 }, 0x0);
        public MemoryAddress squadInvitePos = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0x1C, 0xC, 0x4, 0x38 }, 0x0);
        public MemoryAddress inventoryToggle = new(INVENTORY_WINDOW_BASE, new List<int> { 0x48, 0x0, 0x8, 0xC, 0x98 }, 0x0);
        public MemoryAddress stationTradeToggle = new(GUI_BASE, new List<int> { 0x38, 0x4, 0x4, 0x4, 0x20, 0x98 }, 0x0);
        public MemoryAddress itemOptionsToggle = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0x20, 0xC, 0x10, 0x98 }, 0x0);
        public MemoryAddress itemTransferAllOptionsToggle = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0x20, 0xC, 0x10, 0xC, 0xC, 0x98 }, 0x0);
        public MemoryAddress inventorySelectedItem = new(0x00859E00, new List<int> { 0x30, 0x1B0, 0x1A0, 0x74, 0xC, 0x0, 0x0 }, 0x9C);
        public MemoryAddress inventoryItemListPosition = new(INVENTORY_WINDOW_BASE, new List<int> { 0x48, 0x0, 0x8, 0xC, 0xC, 0x28, 0x38 }, 0x0);


        public MemoryAddress tradeTableTradeItems = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0xC, 0xC, 0x40, 0xC, 0x4C, 0xC, 0x18 }, 0x0);
        public MemoryAddress weaponStatList = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0xC, 0xC, 0x40, 0xC, 0xB4, }, 0x0);
        public MemoryAddress shipsTableShipList = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0xC, 0xC, 0x40, 0xC, 0x4C, 0xC, 0x18 }, 0x0);
        //public MemoryAddress weaponStatList = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0xC, 0xC, 0x3C, 0xC, 0xB4, }, 0x0); // OLD
        public MemoryAddress shipInfoToggle = new(GUI_BASE, new List<int> { 0x38, 0x4, 0x20, 0x0 }, 0x98);
        public MemoryAddress shipDialogToggle = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0xC, 0xC, 0x40, 0xC, 0x24, 0x0 }, 0x98);
        public MemoryAddress shipBonusToggle = new(GUI_BASE, new List<int> { 0x38, 0x4, 0x20, 0x0 }, 0x98);
        public MemoryAddress stationShipWindowToggle = new(GUI_BASE, new List<int> { 0x38, 0x4, 0x4, 0x0, 0x0, 0x4, 0x20, 0x0 }, 0x98);
        public MemoryAddress ReclaimDialogToggle = new(GUI_BASE, new List<int> { 0x38, 0x20, 0xC, 0x1C, 0xC, 0x4, 0x0 }, 0x98);
        public MemoryAddress characterSelectionWindow = new(GUI_BASE, new List<int> { 0x40, 0x8, 0x14, 0x18 }, 0x0);
        public MemoryAddress blackBoxStaticText = new(GUI_BASE, new List<int> { 0xC, 0xC, 0xC, 0x30, 0xC, 0x14 }, 0x0);
        public MemoryAddress GUIMaxSpeed = new(GUI_BASE, new List<int> { 0x38, 0x4, 0x20, 0xC, 0x2C, 0x9C }, 0x0);

        // Misc
        public MemoryAddress CameraUnlock = new(0x7A3004, 0x0); // Camera Unlock in CE


        // REMEMBER ENTITY LIST


        public static class Offsets {
            // === Entity
            public const int entity_type = 0x8;
            public const int entity_id = 0x1C;
            public const int entity_name = 0x26C;
            public const int entity_debrisType = 0x318;

            public const int entity_teamname = 0x4A0;
            public const int entity_shipname = 0x8C4;
            public const int entity_shiptype = 0x8DC;
            public const int entity_shipAlias = 0x874;
            public const int entity_relation = 0x438;
            public const int entity_isSquadded = 0x98;

            public const int entity_posx = 0x290;
            public const int entity_posx2 = 0x2E0;
            public const int entity_posy = 0x298;
            public const int entity_posy2 = 0x2E8;
            public const int entity_velocityx = 0x2F0;
            public const int entity_velocityy = 0x2F0 + 0x8;
            public const int entity_rotation = 0x308;
            public const int entity_rotation2 = 0x110;
            public const int entity_speed = 0x300;
            public const int entity_speedMax = 0x948;
            public const int entity_acceleration = 0x970;
            public const int entity_turning = 0x968;
            public const int entity_posxStored = 0x68;
            public const int entity_posyStored = 0x70;
            public const int entity_posxStored2 = 0x360;
            public const int entity_posyStored2 = 0x368;

            public const int entity_tempPosx = 0xF8;
            public const int entity_tempPosy = 0x100;

            public const int entity_isVisible = 0xE8;
            public const int entity_isTractored = 0x198;
            public const int entity_isCloaked = 0x5C0;
            public const int entity_stasisType = 0x4F3;


            public const int entity_vision = 0x5B0;
            public const int entity_detection = 0x5B8;





            public const int entity_inventory = 0x460;
            public const int entity_size = 0x31A;
            public const int entity_hullUsed = 0x468;
            public const int entity_hullMax = 0x5A0;

            public const int entity_level = 0x8B4;
            public const int entity_droneLevel = 0x930;
            public const int entity_owner = 0x934;

            public const int entity_shield = 0x550;
            public const int entity_shieldRegen = 0x498;
            public const int entity_shieldMax = 0x598;

            public const int entity_energy = 0x558;
            public const int entity_energyRegen = 0x490;
            public const int entity_energyMax = 0x5A4;
            // === Chat
            public const int chat_tab = 0x0;
            public const int chat_message = 0x18;
            public const int chat_messageSize = 0x28;

        }
        #endregion
        public void UpdateAddresses() {
            playerData.ResolveAddress(this);
            credits.ResolveAddress(this);
            renderState.ResolveAddress(this);
            clientFocused.ResolveAddress(this);
            clientFocused2.ResolveAddress(this);
            isDocked.ResolveAddress(this);
            dockedAt.ResolveAddress(this);
            guiStart.ResolveAddress(this);
            gui2Start.ResolveAddress(this);
            gui3Start.ResolveAddress(this);
            loginInput.ResolveAddress(this);
            isp2p.ResolveAddress(this);

            isLoggedOn.ResolveAddress(this);
            isCharacterSelected.ResolveAddress(this);
            selectedCharacter.ResolveAddress(this);

            object_list_first.ResolveAddress(this);
            object_list_last.ResolveAddress(this);
            selectedTarget1.ResolveAddress(this);
            selectedTarget2.ResolveAddress(this);
            selectedWeaponRange.ResolveAddress(this);
            selectedWeaponID.ResolveAddress(this);
            selectedWeaponName.ResolveAddress(this);
            autopilotOn.ResolveAddress(this);
            autopilotPosX.ResolveAddress(this);
            autopilotPosY.ResolveAddress(this);
            autopilotTargetEntityID.ResolveAddress(this);
            hotkey0itemID1.ResolveAddress(this);
            hotkey0itemID2.ResolveAddress(this);
            input_spacebar.ResolveAddress(this);
            input_shipStopped.ResolveAddress(this);
            chatMessageListBegin.ResolveAddress(this);
            chatMessageListEnd.ResolveAddress(this);
            chatInput.ResolveAddress(this);
            chatTabs.ResolveAddress(this);
            currentSystemID.ResolveAddress(this);
            currentSystemName.ResolveAddress(this);
            currentSystemDF.ResolveAddress(this);
            currentSystemLayer.ResolveAddress(this);

            inventoryWindowPosition.ResolveAddress(this);
            stationWindowPosition.ResolveAddress(this);
            itemOptionsPosition.ResolveAddress(this);
            itemOptionsList.ResolveAddress(this);
            itemTransferOptionsList.ResolveAddress(this);
            itemTransferAllOptionsPosition.ResolveAddress(this);
            undockButtonPos.ResolveAddress(this);
            characterSelection.ResolveAddress(this);

            inventoryToggle.ResolveAddress(this);
            stationTradeToggle.ResolveAddress(this);
            itemOptionsToggle.ResolveAddress(this);
            itemTransferAllOptionsToggle.ResolveAddress(this);
            inventoryItemListPosition.ResolveAddress(this);

            tradeTableTradeItems.ResolveAddress(this);
            weaponStatList.ResolveAddress(this);
            shipsTableShipList.ResolveAddress(this);
            shipInfoToggle.ResolveAddress(this);
            ReclaimDialogToggle.ResolveAddress(this);
            shipBonusToggle.ResolveAddress(this);
            shipDialogToggle.ResolveAddress(this);
            stationShipWindowToggle.ResolveAddress(this);
            characterSelectionWindow.ResolveAddress(this);
            GUIMaxSpeed.ResolveAddress(this);
            squadInviteHost.ResolveAddress(this);
            squadInviteToggle.ResolveAddress(this);
            squadInvitePos.ResolveAddress(this);
            CameraUnlock.ResolveAddress(this);

        }

        private void ResolveModuleBaseAddress() {
            // Get the process modules
            Process process = Process.GetProcessById((int)processId);
            ProcessModuleCollection modules = process.Modules;

            // Iterate through the modules
            foreach(ProcessModule module in modules) {
                if(module.ModuleName == "Star Sonata.exe") {
                    processBaseAddress = (int)module.BaseAddress.ToInt64();
                    //Program.Log($"Base Address: 0x{module.BaseAddress.ToInt64()}");
                }
            }
        }
        public nint AoBScan(string strPattern)
        {
            var process = Process.GetProcessById((int)processId);
            IntPtr baseAddress = process.MainModule.BaseAddress;
            IntPtr endAddress = IntPtr.Add(baseAddress, process.MainModule.ModuleMemorySize);

            (byte[] pattern, byte[] mask) = ParsePatternWithMask(strPattern);
            uint patternLength = (uint)pattern.Length;
            uint chunkSize = 0x4096; // Adjust the chunk size as appropriate for your use case.

            // Calculate the maximum readable chunk, taking into account the pattern length.
            byte[] buffer = new byte[chunkSize + patternLength - 1];

            for (IntPtr currentAddress = baseAddress; currentAddress.ToInt64() < endAddress.ToInt64() - patternLength + 1; currentAddress = IntPtr.Add(currentAddress, (int)chunkSize))
            {
                // Read memory in blocks (chunks) rather than byte by byte.
                uint bytesToRead = (uint)Math.Min(buffer.Length, endAddress.ToInt64() - currentAddress.ToInt64());
                ReadProcessMemory(process.Handle, currentAddress, buffer, bytesToRead, out _);

                for (int i = 0; i < bytesToRead - patternLength + 1; i++)
                {
                    if (CompareByteArrays(buffer, i, pattern, mask))
                    {
                        return (nint)(currentAddress + i);
                    }
                }
            }

            return IntPtr.Zero;
        }

        // This assumes CompareByteArrays is a method that compares a section of 'buffer' with 'pattern' starting from 'index'
        private bool CompareByteArrays(byte[] buffer, int index, byte[] pattern, byte[] mask)
        {
            for (int i = 0; i < pattern.Length; i++)
            {
                // mask[i] == 0xFF means this byte must match the pattern
                if (mask[i] == 0xFF && buffer[index + i] != pattern[i])
                {
                    return false;
                }
            }
            return true;
        }

        public nint ResolvePointerChain(nint baseAddr, List<int> offsets)
        {
            nint current = baseAddr;

            foreach (var offset in offsets)
            {
                if (current == IntPtr.Zero)
                    return IntPtr.Zero;

                current = ReadAddress(current);
                current += offset;
            }

            return current;
        }

        static (byte[] pattern, byte[] mask) ParsePatternWithMask(string hexPattern)
        {
            var parts = hexPattern.Split(' ');
            byte[] pattern = new byte[parts.Length];
            byte[] mask = new byte[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i] == "??")
                {
                    pattern[i] = 0x00; // Placeholder for '??' as its value is ignored
                    mask[i] = 0x00; // 0x00 in mask means ignore this byte
                }
                else
                {
                    pattern[i] = Convert.ToByte(parts[i], 16);
                    mask[i] = 0xFF; // 0xFF in mask means this byte must match
                }
            }

            return (pattern, mask);
        }

        public void ReadMemoryChunk(nint address, ref byte[] receiver, out int bytesRead) {
            ReadProcessMemory(hProcess, address, receiver, (uint)receiver.Length, out bytesRead);
        }
        public string ReadString(nint address) {
            byte[] buffer = new byte[256];
            int stringLength;
            int maxStringLength;

            // String size offset is +10 from address
            ReadProcessMemory(hProcess, (IntPtr)(address + 0x10), buffer, sizeof(int), out _);
            stringLength = BitConverter.ToInt32(buffer, 0);
            ReadProcessMemory(hProcess, (IntPtr)(address + 0x14), buffer, sizeof(int), out _);
            maxStringLength = BitConverter.ToInt32(buffer, 0);

            if(maxStringLength == 0) return "";

            if(maxStringLength < 0) {
                //Program.Log($"FAILED TO READ STRING, returned length: {stringLength} at address: 0x{address:X}");
                return "";
            }

            if(maxStringLength > 4096) {
                //Program.Log($"FAILED TO READ STRING (above 4096), returned length: {stringLength} at address: 0x{address:X}");
                return "";
            }

            if(maxStringLength > 15) {
                byte[] addressBuffer = new byte[sizeof(uint)];
                ReadProcessMemory(hProcess, (IntPtr)address, addressBuffer, sizeof(uint), out _);
                nint addr = (nint)BitConverter.ToUInt32(addressBuffer, 0);
                ReadProcessMemory(hProcess, addr, buffer, (uint)stringLength, out _);
            } else {
                ReadProcessMemory(hProcess, (IntPtr)address, buffer, (uint)stringLength, out _);
            }

            // Convert byte array to string
            string result = Encoding.ASCII.GetString(buffer, 0, stringLength);
            return result;
        }
        public string ReadWString(nint address) {
            int stringLength = Read<int>(address + 0x8);
            if(stringLength == 0) return "";
            if(stringLength < 0) {
                //Program.Log($"FAILED TO READ STRING , returned length: {stringLength} at address: {address:X}");
                return string.Empty;
            }
            if(stringLength > 1e4) {
                //Program.LogError($"Unusually long string: {stringLength} at address: {address:X}");
                return string.Empty;
            }
            stringLength *= 2;
            byte[] buffer = new byte[(int)MathF.Max(4, stringLength)];
            nint addressBuffer;
            ReadProcessMemory(hProcess, address, buffer, sizeof(uint), out var _);
            addressBuffer = (nint)BitConverter.ToUInt32(buffer, 0);
            ReadProcessMemory(hProcess, addressBuffer, buffer, (uint)stringLength, out var _);
            string ret = Encoding.Unicode.GetString(buffer, 0, stringLength - 2);
            return ret;
        }
        public string ReadControlName(nint address)
        {
            byte[] buffer = new byte[512];
            int stringLength = 0;

            // Step 1: Read string length
            ReadProcessMemory(hProcess, address + 0x8, buffer, sizeof(int), out var _);
            stringLength = BitConverter.ToInt32(buffer, 0);

            if (stringLength <= 0)
            {
                if (stringLength < 0)
                    Program.Log($"FAILED TO READ STRING, returned length: {stringLength} at address: {address:X}");
                return string.Empty;
            }

            if (stringLength > 1e4)
            {
                Program.LogError($"Unusually long string: {stringLength} at address: {address:X}");
                return string.Empty;
            }

            if (stringLength > buffer.Length)
            {
                Program.LogError($"String length {stringLength} exceeds buffer size at address: {address:X}");
                return string.Empty;
            }

            // Step 2: Read pointer to string buffer
            ReadProcessMemory(hProcess, address, buffer, sizeof(uint), out var _);
            nint addressBuffer = (nint)BitConverter.ToUInt32(buffer, 0);

            // Step 3: Read actual string data
            ReadProcessMemory(hProcess, addressBuffer, buffer, (uint)stringLength, out var _);

            // Step 4: Safely decode the string
            string ret = Encoding.ASCII.GetString(buffer, 0, stringLength - 1); // -1 to skip null terminator
            return ret;
        }
        public string ReadStrangeWString(nint address) {
            byte[] buffer = new byte[512];
            ReadProcessMemory(hProcess, address, buffer, sizeof(uint), out var _);
            var addressBuffer = (nint)BitConverter.ToUInt32(buffer, 0);
            ReadProcessMemory(hProcess, addressBuffer, buffer, (uint)30, out var _);
            string ret = Encoding.Unicode.GetString(buffer, 0, 30);
            try {
                int nullIndex = ret.IndexOf('\0');
                if (nullIndex != -1)
                {
                    ret = ret.Substring(0, ret.IndexOf('\0'));
                }
                else
                {
                }
                }catch(System.Exception e) {
                Program.LogException(e);
            }
            return ret;
        }
        public byte[] ReadBytes(nint address, int length)
        {
            byte[] buffer = new byte[length];
            ReadProcessMemory(hProcess, address, buffer, (uint)length, out _);
            return buffer;
        }

        public nint ReadAddress(nint at) {
            return (nint)Read<uint>(at);
        }

        public T Read<T>(nint address) {
            byte[] buffer;
            if(typeof(T) == typeof(bool)) buffer = new byte[1];
            else buffer = new byte[Marshal.SizeOf<T>()];
            int bytesRead;

            ReadProcessMemory(hProcess, (IntPtr)address, buffer, (uint)buffer.Length, out bytesRead);

            //if(!success) {
            //    int errorCode = Marshal.GetLastWin32Error();
            //    Program.Log($"ReadProcessMemory failed with error code: {errorCode}");
            //}

            GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
            T value = (T)Marshal.PtrToStructure(handle.AddrOfPinnedObject(), typeof(T));
            handle.Free();

            return value;
        }

        public void WriteBytes(nint address, byte[] bytes)
        {
            WriteProcessMemory(hProcess, (IntPtr)address, bytes, (uint)bytes.Length, out _);
        }

        public void Write<T>(T value, nint address) {
            byte[] buffer = new byte[Marshal.SizeOf<T>()];
            GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
            Marshal.StructureToPtr(value, handle.AddrOfPinnedObject(), false);
            handle.Free();

            WriteProcessMemory(hProcess, (IntPtr)address, buffer, (uint)buffer.Length, out _);
        }

        public void WriteWString(string str, nint address) {
            str += '\0';
            Write<int>(str.Length + 1, address + 0x8);

            var targetAddress = ReadAddress(address);
            byte[] buffer = Encoding.Unicode.GetBytes(str);
            WriteProcessMemory(hProcess, targetAddress, buffer, (uint)buffer.Length, out _);
        }

        public Vector2 ReadVector2Int(nint address) {
            var yAddr = address + 0x4;
            var ret = new Vector2();
            ret.x = Read<int>(address);
            ret.y = Read<int>(yAddr);
            return ret;
        }
        public Vector2 ReadGUIPos(nint address) {
            var x = (float)Read<int>(address);
            var y = (float)Read<int>(address + 0x4);
            return new Vector2(x, y) * Program.GetDPIScaling();
        }
        /// <summary>
        /// This assumes that listAddress address containing pointer to the first item, and 0x4 from that address is the last item in list<br/>
        /// It also assumes that the desired value is at offset 0x8 from the pointer<br/>
        /// Returns list of "desired value"
        /// </summary>
        /// <param name="listAddress"></param>
        /// <returns></returns>
        public List<nint> ReadList(nint listAddress) {
            nint listStart = (nint)Read<uint>(listAddress);
            nint listEnd = (nint)Read<uint>(listAddress + 0x4);
            nint endingItem = (nint)Read<uint>(listAddress + 0x8);
            if(listStart == 0 || listEnd == 0) {
                throw new System.Exception($"Invalid list address when trying to read from {listAddress.ToString("X")}: " + listAddress.ToString("X"));
                return new();
            }
            List<nint> ret = new();

            var currentItem = listStart;
            while(currentItem != 0) {
                var item = (nint)Read<uint>(currentItem + 0x8);
                if(item == endingItem) break;
                ret.Add(item);
                currentItem = (nint)Read<uint>(currentItem + 0x0);
                if(currentItem == listStart) break;
            }

            return ret;
        }
        public List<nint> ReadList2(nint listAddress) { // For some weird ass list like chat tabs
            nint listStart = (nint)Read<uint>(listAddress);
            nint listEnd = (nint)Read<uint>(listAddress + 0x4);
            if(listStart == 0 || listEnd == 0) {
                throw new System.Exception($"Invalid list address when trying to read from {listAddress.ToString("X")}: " + listAddress.ToString("X"));
                return new();
            }
            List<nint> ret = new();

            var currentItem = listStart;
            while(currentItem != 0) {
                var item = (nint)Read<uint>(currentItem);
                ret.Add(item);
                currentItem = (nint)Read<uint>(currentItem + 0x0);
                if(currentItem == listStart || currentItem == listAddress) break;
            }

            return ret;
        }

        /// <summary>
        /// Assumes the length of vector is at 0x4 of address
        /// </summary>
        /// <param name="vectorAddress"></param>
        /// <returns></returns>
        public List<nint> ReadVector(nint vectorAddress) {
            int size = Read<int>(vectorAddress + 0x8);
            if(size > 100000) {
                return new();
            }
            byte[] buffer = new byte[size * 4];
            nint address = (nint)Read<uint>(vectorAddress);
            ReadMemoryChunk(address, ref buffer, out var _);
            List<nint> ret = new();
            for(int i = 0; i < size; i++) {
                ret.Add(BitConverter.ToInt32(buffer, i * 4));
            }
            return ret;
        }

        public struct MemoryAddress {
            public int baseAddress;
            public List<int> pointers;
            public int finalOffset;
            public int finalAddress { get; private set; }

            public MemoryAddress(int baseAddress, int finalOffset) {
                this.baseAddress = baseAddress;
                this.pointers = new();
                this.finalOffset = finalOffset;
                finalAddress = 0;
            }
            public MemoryAddress(int baseAddress, List<int> pointers, int finalOffset) {
                this.baseAddress = baseAddress;
                this.pointers = pointers;
                this.finalOffset = finalOffset;
                finalAddress = 0;
            }

            public static implicit operator int(MemoryAddress memoryAddress) {
                return memoryAddress.finalAddress;
            }

            public void ResolveAddress(Memory memory) {
                if(baseAddress == 0) {
                    Program.Log("Base address is 0");
                    return;
                }

                finalAddress = memory.processBaseAddress + baseAddress;

                if(pointers.Count > 0) {
                    foreach(int pointer in pointers) {
                        byte[] buffer = new byte[sizeof(int)];
                        ReadProcessMemory(memory.hProcess, (IntPtr)finalAddress, buffer, (uint)buffer.Length, out _);
                        finalAddress = BitConverter.ToInt32(buffer, 0);
                        finalAddress += pointer;
                    }
                }

                finalAddress += finalOffset;
            }

            public override string ToString() {
                return finalAddress.ToString("X");
            }
        }
    }
}
