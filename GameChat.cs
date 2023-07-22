namespace ssbot_6_cs {
    internal class GameChat {
        public struct ChatMessage {
            public string message;
            public string sender;
            public string tab;

            public ChatMessage(nint address, Memory memory) {
                try {
                    this.tab = memory.ReadString(address + Memory.Offsets.chat_tab);
                    nint addr = memory.Read<int>(address + Memory.Offsets.chat_message);
                    string buffer = memory.ReadWString(addr);
                    if(buffer == null) {
                        message = "INVALID MESSAGE";
                        sender = "";
                        tab = "";
                        return;
                    }
                    // Extract sender name from buffer
                    this.message = buffer;
                    if(tab != "Event") {
                        int start = buffer.IndexOf("(");
                        int end = buffer.IndexOf(")");
                        if(start != -1 && end != -1 && end > start) {
                            this.sender = buffer.Substring(start + 1, end - start - 1);
                        } else {
                            this.sender = "";
                        }
                        // Remove sender from message
                        this.message = this.message.Substring(end + 1);
                    } else this.sender = "";
                } catch(Exception e) {
                    Program.LogError(e.Message);
                }
            }

            public override string ToString() {
                return $"[{tab}] ({sender}): {message}";
            }
        }

        public System.Action<ChatMessage>? onNewChatMessage;
        public Memory memory;
        public List<ChatMessage> newMessages = new();
        public int totalMessages { get; private set; }

        public void Initialize(Memory memory) {
            this.memory = memory;
            onNewChatMessage = null;
            Update(true);
        }

        private object updateLock = new();
        public void Update(bool discard = false) {
            lock(updateLock) {
                this.newMessages.Clear();
                nint start = memory.Read<int>(memory.chatMessageListBegin.finalAddress);
                nint end = memory.Read<int>(memory.chatMessageListEnd.finalAddress);
                start += (this.totalMessages * Memory.Offsets.chat_messageSize);

                int totalToRead = (int)((end - start) / Memory.Offsets.chat_messageSize);
                if(totalToRead > 1e6) {
                    Program.Log("Too many messages to read: " + totalToRead.ToString());
                    return;
                }
                if(totalToRead > 0) {
                    // For loop, read each message
                    for(int i = 0; i < totalToRead; i++) {
                        ChatMessage message = new ChatMessage(start + (i * Memory.Offsets.chat_messageSize), memory);
                        if(message.message == null) continue;
                        this.newMessages.Add(message);
                        // Call callbacks
                        if(!discard) {
                            onNewChatMessage?.Invoke(message);
                        }
                    }
                    this.totalMessages += totalToRead;
                }
            }
        }
        public void Invalidate() {
            totalMessages = 0;
            newMessages.Clear();
        }

        public void ReReadForDebug() {
            Invalidate();
            Update(false);
        }
    }
}
