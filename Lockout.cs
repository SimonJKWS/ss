using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssbot_6_cs {
    internal class Lockouts {
        internal class Lockout {
            public string? lockoutGalaxy;
            public long lockoutStart;
            public long lockoutTime;
        }

        public List<Lockout> list = new();
        private object mtx = new();

        /// <summary>
        /// Automatically converts time to seconds
        /// </summary>
        public Lockout SetLockout(string galaxy, long time, bool _override = false) {
            lock(mtx) {
                time *= 1000;
                var lockout = list.Find(e => e.lockoutGalaxy == galaxy);
                if(lockout == null) {
                    lockout = new();
                    lockout.lockoutGalaxy = galaxy;
                    list.Add(lockout);
                }
                var oldEndAt = lockout.lockoutStart + lockout.lockoutTime;
                var newEndAt = Program.time + time;
                if(newEndAt > oldEndAt || _override) {
                    lockout.lockoutStart = Program.time;
                    lockout.lockoutTime = time;
                }
                return lockout;
            }
        }

        public bool IsLockedOut(string galaxy) {
            lock(mtx) {
                var lockout = list.Find(e => e.lockoutGalaxy == galaxy);
                if(lockout == null) return false;
                return Program.time < lockout.lockoutStart + lockout.lockoutTime;
            }
        }

        public void ClearOld() {
            list.RemoveAll(e => Program.time > e.lockoutStart + e.lockoutTime);
        }
    }
}
