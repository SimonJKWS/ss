using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ssbot_6_cs.Entity;

namespace ssbot_6_cs {
    internal class Entity
    {
        public static class EntityTypes
        {
            public const ushort ship = 0x185C;
            public const ushort planet = 0xF7FC;
            public const ushort star = 0x1938;
            public const ushort moon = 0xF08C;
            public const ushort asteroid = 0xD800;
            public const ushort wormhole = 0x201C;
            public const ushort credits = 0xDCA8;
            public const ushort drone = 0xF5C0;
            public const ushort debris = 0xDCA0;
            public const ushort augmenter = 0xDCA1;
            public const ushort playerbase = 0x1CB8;
            public const ushort aibase = 0x06B8;
        }
        public static class DebrisTypes
        {
            public const uint cubeDebris = 0x001F001F;
            public const uint wasteDebris = 0x00160016;
            public const uint bindoDebris = 0x00280028;
            public const uint normalAsteroid = 0x001E001E;
        }

        public bool isValid;
        public nint baseAddress;
        public string? name;
        public string? teamname;
        public ushort type;
        public uint debrisType;
        public uint id;
        public string? shipname;
        public string? shiptype;
        public string? shipAlias;
        public byte stasisType;
        public int level;
        public int droneLevel;
        public string? owner;

        public int hullUsed;
        public int hullMax;

        public double shield;
        public double shieldRegen;
        public double shieldMax;
        public float shieldPercent => (float)(shield / shieldMax);

        public double energy;
        public double energyRegen;
        public double energyMax;
        public float energyPercent => (float)(energy / energyMax);

        public Vector2 position;
        public Vector2 position2;
        public Vector2 velocity;

        public Vector2 storedPosition;
        public Vector2 tempPosx;

        public double rotation;
        public double rotation2;
        public double speed;
        public double speedMax;

        public bool isVisible;
        public bool isCloaked;
        public bool isTractored;
        public byte relation;

        public short size;

        public int isGateLocked;

        public void Update(nint entityAddress, Memory memory) {
            this.baseAddress = entityAddress;
            if(entityAddress == 0) {
                isValid = false;
                return;
            }
            byte[] buffer = new byte[0x2000];

            memory.ReadMemoryChunk(entityAddress, ref buffer, out var bytesRead);
            if(bytesRead == 0)
            {
                type = (ushort)memory.Read<short>(entityAddress + Memory.Offsets.entity_type);
                debrisType = (uint)memory.Read<uint>(entityAddress + Memory.Offsets.entity_debrisType);
                id = memory.Read<uint>(entityAddress + Memory.Offsets.entity_id);
                name = memory.ReadString(entityAddress + Memory.Offsets.entity_name);
                if(type == EntityTypes.ship || type == EntityTypes.drone || type == EntityTypes.playerbase || type == EntityTypes.aibase) {
                    teamname = memory.ReadString(entityAddress + Memory.Offsets.entity_teamname);
                    if(type == EntityTypes.ship) {
                        shipname = memory.ReadString(entityAddress + Memory.Offsets.entity_shipname);
                        shiptype = memory.ReadString(entityAddress + Memory.Offsets.entity_shiptype);
                        shipAlias = memory.ReadString(entityAddress + Memory.Offsets.entity_shipAlias);

                        stasisType = memory.Read<byte>(entityAddress + Memory.Offsets.entity_stasisType);
                    }
                    level = memory.Read<int>(entityAddress + Memory.Offsets.entity_level);
                    droneLevel = memory.Read<int>(entityAddress + Memory.Offsets.entity_droneLevel);

                    hullUsed = memory.Read<int>(entityAddress + Memory.Offsets.entity_hullUsed);
                    hullMax = memory.Read<int>(entityAddress + Memory.Offsets.entity_hullMax);

                    shield = memory.Read<double>(entityAddress + Memory.Offsets.entity_shield);
                    shieldRegen = memory.Read<double>(entityAddress + Memory.Offsets.entity_shieldRegen);
                    shieldMax = memory.Read<double>(entityAddress + Memory.Offsets.entity_shieldMax);

                    energy = memory.Read<double>(entityAddress + Memory.Offsets.entity_energy);
                    energyRegen = memory.Read<double>(entityAddress + Memory.Offsets.entity_energyRegen);
                    energyMax = memory.Read<int>(entityAddress + Memory.Offsets.entity_energyMax);
                }

                position.x = (float)memory.Read<double>(entityAddress + Memory.Offsets.entity_posx2);
                position.y = (float)memory.Read<double>(entityAddress + Memory.Offsets.entity_posy2);
                position2.x = (float)memory.Read<double>(entityAddress + Memory.Offsets.entity_posx);
                position2.y = (float)memory.Read<double>(entityAddress + Memory.Offsets.entity_posy);
                velocity.x = (float)memory.Read<double>(entityAddress + Memory.Offsets.entity_velocityx);
                velocity.y = (float)memory.Read<double>(entityAddress + Memory.Offsets.entity_velocityy);

                rotation = memory.Read<double>(entityAddress + Memory.Offsets.entity_rotation);
                rotation2 = memory.Read<double>(entityAddress + Memory.Offsets.entity_rotation2);
                speed = memory.Read<double>(entityAddress + Memory.Offsets.entity_speed);
                speedMax = memory.Read<double>(entityAddress + Memory.Offsets.entity_speedMax);

                var isVisibleFloat2 = memory.Read<int>(entityAddress + Memory.Offsets.entity_isVisible);
                isVisible = isVisibleFloat2 > 0;

                var isCloakedDouble2 = memory.Read<double>(entityAddress + Memory.Offsets.entity_isCloaked);
                isCloaked = isCloakedDouble2 > 0;

                int bitset2 = memory.Read<int>(entityAddress + Memory.Offsets.entity_isTractored);
                isTractored = (bitset2 & (1 << 2)) != 0;

                isGateLocked = memory.Read<int>(entityAddress + 0x318);

                size = memory.Read<short>(entityAddress + Memory.Offsets.entity_size);

                isValid = true;
                return;
            }

            type = (ushort)BitConverter.ToInt16(buffer, Memory.Offsets.entity_type);
            debrisType = (uint)BitConverter.ToInt32(buffer, Memory.Offsets.entity_debrisType);
            id = BitConverter.ToUInt32(buffer, Memory.Offsets.entity_id);
            name = memory.ReadString(entityAddress + Memory.Offsets.entity_name);

            if(type == EntityTypes.ship || type == EntityTypes.drone || type == EntityTypes.playerbase || type == EntityTypes.aibase) {
                teamname = memory.ReadString(entityAddress + Memory.Offsets.entity_teamname);
                if(type == EntityTypes.ship) {
                    shipname = memory.ReadString(entityAddress + Memory.Offsets.entity_shipname);
                    shiptype = memory.ReadString(entityAddress + Memory.Offsets.entity_shiptype);
                    shipAlias = memory.ReadString(entityAddress + Memory.Offsets.entity_shipAlias);
                    stasisType = buffer[Memory.Offsets.entity_stasisType];
                }
                level = BitConverter.ToInt32(buffer, Memory.Offsets.entity_level);
                droneLevel = BitConverter.ToInt32(buffer, Memory.Offsets.entity_droneLevel);
                if(type == EntityTypes.ship || type == EntityTypes.drone || type == EntityTypes.playerbase) owner = memory.ReadString(entityAddress + Memory.Offsets.entity_owner);

                hullUsed = BitConverter.ToInt32(buffer, Memory.Offsets.entity_hullUsed);
                hullMax = BitConverter.ToInt32(buffer, Memory.Offsets.entity_hullMax);

                shield = BitConverter.ToDouble(buffer, Memory.Offsets.entity_shield);
                shieldRegen = BitConverter.ToDouble(buffer, Memory.Offsets.entity_shieldRegen);
                shieldMax = BitConverter.ToDouble(buffer, Memory.Offsets.entity_shieldMax);

                energy = BitConverter.ToDouble(buffer, Memory.Offsets.entity_energy);
                energyRegen = BitConverter.ToDouble(buffer, Memory.Offsets.entity_energyRegen);
                energyMax = BitConverter.ToInt32(buffer, Memory.Offsets.entity_energyMax);
                relation = buffer[Memory.Offsets.entity_relation];
            }

            position.x = (float)BitConverter.ToDouble(buffer, Memory.Offsets.entity_posx2);
            position.y = (float)BitConverter.ToDouble(buffer, Memory.Offsets.entity_posy2);
            position2.x = (float)BitConverter.ToDouble(buffer, Memory.Offsets.entity_posx);
            position2.y = (float)BitConverter.ToDouble(buffer, Memory.Offsets.entity_posy);
            velocity.x = (float)BitConverter.ToDouble(buffer, Memory.Offsets.entity_velocityx) * 1000;
            velocity.y = (float)BitConverter.ToDouble(buffer, Memory.Offsets.entity_velocityy) * 1000;
            rotation = BitConverter.ToDouble(buffer, Memory.Offsets.entity_rotation);
            rotation2 = BitConverter.ToDouble(buffer, Memory.Offsets.entity_rotation2);
            speed = BitConverter.ToDouble(buffer, Memory.Offsets.entity_speed) * 1000;
            speedMax = BitConverter.ToDouble(buffer, Memory.Offsets.entity_speedMax) * 1000;

            var isVisibleFloat = BitConverter.ToSingle(buffer, Memory.Offsets.entity_isVisible);
            isVisible = isVisibleFloat > 0;

            var isCloakedDouble = memory.Read<double>(entityAddress + Memory.Offsets.entity_isCloaked);
            isCloaked = isCloakedDouble > 0;

            var bitset = BitConverter.ToInt32(buffer, Memory.Offsets.entity_isTractored);
            // Extract first bit from bitset
            isTractored = (bitset & (1 << 2)) != 0;

            isGateLocked = BitConverter.ToInt32(buffer, 0x318);

            size = (short)(BitConverter.ToInt16(buffer, Memory.Offsets.entity_size) / 2);

            isValid = true;
        }

        public float Distance(Entity to) {
            return Vector2.Distance(position, to.position);
        }
        public float Distance(Vector2 to) {
            return Vector2.Distance(position, to);
        }


        public float DistanceToLine(Vector2 position, Vector2 pos2) {
            Vector2 dir = pos2 - position;
            float len = dir.magnitude;
            dir.Normalize();

            Vector2 posToEntity = position - this.position;
            float distToLine = (float)Math.Abs(Vector2.Cross(posToEntity, dir));

            return distToLine - size;
        }

        public bool IsBetweenPoints(Vector2 position, Vector2 pos2) {
            Vector2 dir = pos2 - position;
            float len = dir.magnitude;
            dir.Normalize();

            Vector2 posToEntity = this.position - position;

            // Compute normal of the line
            Vector2 normal = new Vector2(-dir.y, dir.x);

            float projection = (float)Vector2.Dot(posToEntity, dir);
            float perpProjection = (float)Vector2.Dot(posToEntity, normal);
            if(projection < -size * 2 || projection > len + size * 2 ||
                Math.Abs(perpProjection) > size) {
                return false;
            }

            return true;
        }

        public Vector2 Forward() {
            float angle = (float)((rotation - Math.PI) * (2 * Math.PI / 6.28)); // convert rotation to radians
            angle += (float)Math.PI / 2; // add 90 degrees
            Vector2 dir = new Vector2(-(float)Math.Sin(angle), -(float)Math.Cos(angle));
            return dir;
        }

        public bool IsGateLocked => (isGateLocked & (1 << 6)) == 0;

        public bool IsIrradiated => name == "SpaceShip" || level == 0 ||shield == 0;

        public bool IsFriend => relation == 2 || relation == 3;
        public bool IsHostile => relation == 1;

        public override string ToString() {
            return $"{name} ({baseAddress.ToString("X")})";
        }
    }

    internal class EntityList {
        private List<Entity> allRawEntities = new();
        public List<Entity> allEntities = new();
        public List<Entity> allShips = new();
        public List<Entity> irradiatedShips = new();
        public List<Entity> hostile = new();
        public List<Entity> friendly = new();
        public List<Entity> viableTargets = new();
        public List<Entity> viableAndVisibleTargets = new();

        public List<Entity> augmenters = new();
        public List<Entity> debris = new();
        public List<Entity> loot = new();

        public List<Entity> solarbodies = new();
        public List<Entity> asteroids = new();
        public List<Entity> moons = new();
        public List<Entity> planets = new();
        public List<Entity> stars = new();
        public List<Entity> wormholes = new();
        public List<Entity> bases = new();
        public List<Entity> aibases = new();
        public List<Entity> playerbases = new();

        public List<Entity> drones = new();

        public List<Entity> lastFrameAsteroids = new();

        public object entityListLock = new();
        private Entity? playerEntity;

        public delegate bool EntityFilter(Entity entity);

        public void Update(Memory fromMemory, BotInstance bot) {
            lock(entityListLock) {
                this.playerEntity = bot.playerEntity;
                nint first = (nint)fromMemory.Read<uint>(fromMemory.object_list_first.finalAddress);
                nint last = (nint)fromMemory.Read<uint>(fromMemory.object_list_last.finalAddress);

                nint size = last - first;
                if(size > 0x100000) {
                    Program.Log("Entity list size is too big, aborting update");
                    return;
                }
                int totalEntities = (int)(size / sizeof(uint));

                allRawEntities.Clear();
                allEntities.Clear();
                allShips.Clear();
                drones.Clear();
                irradiatedShips.Clear();
                viableTargets.Clear();
                viableAndVisibleTargets.Clear();
                solarbodies.Clear();

                friendly.Clear();
                hostile.Clear();

                augmenters.Clear();
                debris.Clear();
                loot.Clear();

                stars.Clear();
                planets.Clear();
                moons.Clear();
                wormholes.Clear();
                bases.Clear();
                aibases.Clear();
                playerbases.Clear();

                lastFrameAsteroids = new(asteroids);
                asteroids.Clear();

                int i = 0;
                nint current = first;
                do {
                    nint entityAddress = (nint)fromMemory.Read<uint>(current);
                    allRawEntities.Add(new Entity());
                    if(entityAddress == 0 || entityAddress == playerEntity.baseAddress) {
                        allRawEntities[i].isValid = false;
                        current += sizeof(uint);
                        i++;
                        continue;
                    }
                    allRawEntities[i].Update(entityAddress, fromMemory);
                    if(allRawEntities[i].isValid) {
                        allEntities.Add(allRawEntities[i]);
                    } else {
                        current += sizeof(uint);
                        i++;
                        continue;
                    }
                    switch(allRawEntities[i].type) {
                        case Entity.EntityTypes.ship:
                            allShips.Add(allRawEntities[i]);
                            if(allRawEntities[i].IsFriend) friendly.Add(allRawEntities[i]);

                            if(allRawEntities[i].stasisType != 0) break;
                            if(bot.isInDungeon) {
                                if(allRawEntities[i].teamname.StartsWith("DX") || allRawEntities[i].IsHostile) viableTargets.Add(allRawEntities[i]);
                            } else {
                                bool ok = true;
                                if(allRawEntities[i].IsFriend || (playerEntity.teamname != "" && allRawEntities[i].teamname == playerEntity.teamname)) ok = false;
                                if(Program.DoNotAttackTeams.Contains(allRawEntities[i].teamname) && !allRawEntities[i].IsHostile) ok = false;
                                if(allRawEntities[i].shipname == "Wasp Fighter") ok = false;

                                if(ok) {
                                    viableTargets.Add(allRawEntities[i]);
                                    if(allRawEntities[i].isVisible) viableAndVisibleTargets.Add(allRawEntities[i]);
                                }
                            }

                            // Handle irradiated ships
                            if(allRawEntities[i].IsIrradiated) irradiatedShips.Add(allRawEntities[i]);
                            break;

                        case Entity.EntityTypes.drone:
                            drones.Add(allRawEntities[i]);
                            break;
                        case Entity.EntityTypes.playerbase:
                            bases.Add(allRawEntities[i]);
                            playerbases.Add(allRawEntities[i]);
                            break;
                        case Entity.EntityTypes.aibase:
                            bases.Add(allRawEntities[i]);
                            aibases.Add(allRawEntities[i]);
                            break;

                        case Entity.EntityTypes.asteroid:
                            asteroids.Add(allRawEntities[i]);
                            solarbodies.Add(allRawEntities[i]);
                            break;
                        case Entity.EntityTypes.moon:
                        case Entity.EntityTypes.planet:
                        case Entity.EntityTypes.star:
                            solarbodies.Add(allRawEntities[i]);
                            if(allRawEntities[i].type == Entity.EntityTypes.star) {
                                stars.Add(allRawEntities[i]);
                            }
                            if(allRawEntities[i].type == Entity.EntityTypes.planet) {
                                planets.Add(allRawEntities[i]);
                            }
                            if(allRawEntities[i].type == Entity.EntityTypes.moon) {
                                moons.Add(allRawEntities[i]);
                            }
                            break;
                        case Entity.EntityTypes.wormhole:
                            wormholes.Add(allRawEntities[i]);
                            break;
                        case Entity.EntityTypes.augmenter:
                            if(!allRawEntities[i].isVisible) break;
                            augmenters.Add(allRawEntities[i]);
                            loot.Add(allRawEntities[i]);
                            break;
                        case Entity.EntityTypes.debris:
                            if(!allRawEntities[i].isVisible) break;
                            if(IsAsteroidLoot(allRawEntities[i])) break;
                            debris.Add(allRawEntities[i]);
                            loot.Add(allRawEntities[i]);
                            break;
                    }

                    current += sizeof(uint);
                    i++;
                } while(current < last && i < totalEntities);
            }
        }

        public Entity GetWeakest(List<Entity> fromList, float maxDistance, EntityFilter filter = null) {
            lock(entityListLock) {
                Entity weakest = null;
                foreach(Entity entity in fromList) {
                    if(!entity.isValid)
                        continue;
                    if(!filter?.Invoke(entity) ?? false) continue;
                    if(playerEntity?.Distance(entity) > maxDistance)
                        continue;
                    if(weakest == null) {
                        weakest = entity;
                    } else {
                        if(entity.shield < weakest.shield) {
                            weakest = entity;
                        }
                    }
                }
                return weakest;
            }
        }

        public List<Entity> FindAdmins() {
            var ret = new List<Entity>();
            foreach(var ship in allShips) {
                if(ship!.shipname!.Contains("Developer") || ship.shipname.Contains("Admin") || ship.shipname.Contains("developer")
                    || ship.shipname.Contains("admin") || ship.shipname.Contains("Admins")
                    || ship.name == "JeffL"  || ship.name == "Jey" || ship.name == "Blue Dwarf" || ship.name == "The SI" || ship.name == "Kilando" || ship.name == "The Voomy One"
                    || ship.name == "yclept" || ship.name == "AdminPip" || ship.name == "Anaconda" || ship.name == "MissBageese" || ship.name == "Enkelin"
                    || ship.name == "MicroCapacitor" || ship.name == "MrDNA" || ship.name == "s m w" || ship.name == "tcPoet" || ship.name == "urza") {
                    ret.Add(ship);
                }
            }
            return ret;
        }
        public Entity FindByName(string name) {
            lock(entityListLock) {
                return allEntities!.FirstOrDefault(e => e.name == name)!;
            }
        }
        public Entity FindByName(string name, ref List<Entity> fromList) {
            lock(entityListLock) {
                return fromList!.FirstOrDefault(e => e.name == name)!;
            }
        }

        public Entity FindByNameHealer(string name, ref List<Entity> fromList)
        {
            lock (entityListLock)
            {
                return fromList!.FirstOrDefault(e => e.name == name && e.shieldMax > 1)!;
            }
        }

        public List<Entity> FindTraders()
    => allShips.Where(e =>
        string.Equals(e.teamname, "Traders", StringComparison.OrdinalIgnoreCase)
        && !e.name.StartsWith("WB", StringComparison.OrdinalIgnoreCase)
        && !e.name.StartsWith("TB", StringComparison.OrdinalIgnoreCase)
        && !e.name.StartsWith("CB", StringComparison.OrdinalIgnoreCase)
    ).ToList();

        public Entity FindWormhole(string name) {
            lock(entityListLock) {
                var ret = wormholes.FirstOrDefault(e => e.name == "Gate to " + name);
                if(ret == null) ret = wormholes.FirstOrDefault(e => e.name == "Wormhole to " + name);
                if(ret == null) ret = wormholes.FirstOrDefault(e => e.name == "Rift to " + name);
                if(ret == null) ret = wormholes.FirstOrDefault(e => e.name == "Gateway to " + name);
                if(ret == null) ret = wormholes.FirstOrDefault(e => e.name == name);
                return ret;
            }
        }
        public Entity GetEntityByID(uint id) {
            lock(entityListLock) {
                return allEntities.FirstOrDefault(e => e.id == id);
            }
        }
        
        public Entity GetNearest(List<Entity> list, Vector2 position, double maxDistance) {
            lock(entityListLock) {
                Entity nearest = null;
                double nearestDistance = double.MaxValue;
                foreach(Entity entity in list) {
                    double distance = entity.Distance(position);
                    if(distance > maxDistance) continue;
                    if(distance < nearestDistance) {
                        nearest = entity;
                        nearestDistance = distance;
                    }
                }
                return nearest;
            }
        }
        public delegate bool LootFilterCallback(Entity e);
        public Entity? GetNearestLoot(Vector2 position, Dictionary<uint, long> ignoredDebris, LootFilterCallback? lootFilter = null) {
            lock(entityListLock) {
                Entity? nearest = null;
                double nearestDistance = double.MaxValue;
                foreach(Entity entity in allEntities) {
                    if(ignoredDebris.ContainsKey(entity.id)) continue;
                    if(!lootFilter?.Invoke(entity) ?? false) continue;
                    if(entity.type == Entity.EntityTypes.debris || entity.type == Entity.EntityTypes.augmenter) {
                        double distance = entity.Distance(position);
                        if(distance < nearestDistance) {
                            nearest = entity;
                            nearestDistance = distance;
                        }
                    }
                }
                return nearest;
            }
        }
        public List<Entity> GetLootInRange(Vector2 position, float range) {
            lock(entityListLock) {
                var ret = new List<Entity>();
                foreach(Entity entity in allEntities) {
                    if(entity.type == Entity.EntityTypes.debris || entity.type == Entity.EntityTypes.augmenter) {
                        double distance = entity.Distance(position);
                        if(distance < range) {
                            ret.Add(entity);
                        }
                    }
                }
                return ret;
            }
        }
        public int CountDebrisInRange(float range) {
            lock(entityListLock) {
                return allEntities.Count(e => (e.type == Entity.EntityTypes.debris || e.type == Entity.EntityTypes.augmenter) && e.Distance(playerEntity) <= range);
            }
        }
        public bool IsAsteroidLoot(Entity entity) {
            float a = 50 * 50;
            foreach(var asteroid in lastFrameAsteroids) {
                if(Vector2.SqrDistance(entity.position, asteroid.position) <= a && asteroids.Find(e => e == asteroid) == null) return true;
            }
            return false;
        }
        public void FilterByRange(ref List<Entity> fromList, Vector2 position, double maxDistance) {
            lock(entityListLock) {
                fromList = fromList.Where(e => e.Distance(position) <= maxDistance).ToList();
            }
        }
        public int CountByType(ushort type) {
            lock(entityListLock) {
                return allEntities.Count(e => e.type == type);
            }
        }



        public string Dump(Entity entity) {
            // Convert the entity to a string representation
            return $"===== {entity.baseAddress:X} =====\n" +
                $"Name: {entity.name}\n" +
                $"Team: {entity.teamname}\n" +
                $"Type: {entity.type:X}\n" +
                $"Debris Type: {entity.debrisType:X}\n" +
                $"Ship: {entity.shipname:X}\n" +
                $"ID: {entity.id:X}\n" +
                $"Position: {entity.position}\n" +
                $"Distance: {entity.Distance(playerEntity!)}\n" +
                $"Visible: {entity.isVisible}\n" +
                $"Tractored: {entity.isTractored}\n" +
                $"Irradiated: {entity.IsIrradiated}";
        }

        public void DumpListToFile(string fileName) {
            string filePath = fileName+".txt";

            lock(entityListLock) {
                using(StreamWriter writer = new StreamWriter(filePath)) {
                    foreach(Entity entity in allEntities) {
                        writer.WriteLine(Dump(entity));
                    }
                }
            }
        }

        public delegate bool EnumerateCallback(Entity entity);
        public void Enumerate(EnumerateCallback callback, params List<Entity>[] lists) {
            lock(entityListLock) {
                foreach(var list in lists) {
                    foreach(var entity in list) {
                        if(!callback(entity)) return;
                    }
                }
            }
        }
    }
}
