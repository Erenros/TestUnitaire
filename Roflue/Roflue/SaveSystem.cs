using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Roflue;
using System.Numerics;

namespace Roflue.Persistence
{
    internal sealed class EntitySnapshot
    {
        public string EntityType { get; set; } = "";
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public float PosX { get; set; }
        public float PosY { get; set; }
        public float ScaleX { get; set; }
        public float ScaleY { get; set; }

        public bool IsFighter { get; set; }
        public string ElemType { get; set; } = "";
        public Dictionary<string, float>? MaxStats { get; set; }
        public Dictionary<string, float>? ActualStats { get; set; }
        public List<string>? LearnedSkills { get; set; }
    }

    internal sealed class SaveData
    {
        public string SaveName { get; set; } = "Save";
        public DateTime SavedAt { get; set; } = DateTime.UtcNow;

        public Dictionary<string, int> InventoryByName { get; set; } = new();

        public List<EntitySnapshot> Entities { get; set; } = new();
    }

    internal sealed class SaveSlotInfo
    {
        public int Index { get; init; }
        public string FilePath { get; init; } = "";
        public string DisplayName { get; init; } = "";
        public DateTime? SavedAt { get; init; }
        public bool Exists { get; init; }
    }

    internal static class SaveSystem
    {
        private static readonly JsonSerializerOptions s_jsonOptions = new()
        {
            WriteIndented = true
        };

        public static string RootFolder =>
            Path.Combine(AppContext.BaseDirectory, "Saves");

        public static string SlotPath(int index) => Path.Combine(RootFolder, $"slot_{index}.json");

        public static List<SaveSlotInfo> EnumerateSlots(int max = 9)
        {
            Directory.CreateDirectory(RootFolder);
            var list = new List<SaveSlotInfo>();

            for (int i = 1; i <= max; i++)
            {
                var path = SlotPath(i);
                SaveSlotInfo info;

                if (!File.Exists(path))
                {
                    info = new SaveSlotInfo
                    {
                        Index = i,
                        FilePath = path,
                        DisplayName = "(empty)",
                        SavedAt = null,
                        Exists = false
                    };
                }
                else
                {
                    try
                    {
                        var json = File.ReadAllText(path);
                        var data = JsonSerializer.Deserialize<SaveData>(json, s_jsonOptions);
                        info = new SaveSlotInfo
                        {
                            Index = i,
                            FilePath = path,
                            DisplayName = data?.SaveName ?? $"Slot {i}",
                            SavedAt = data?.SavedAt,
                            Exists = true
                        };
                    }
                    catch
                    {
                        info = new SaveSlotInfo
                        {
                            Index = i,
                            FilePath = path,
                            DisplayName = "(corrupted)",
                            SavedAt = null,
                            Exists = true
                        };
                    }
                }

                list.Add(info);
            }

            return list;
        }

        public static void Save(int slotIndex, string saveName, GameManager gm)
        {
            Directory.CreateDirectory(RootFolder);

            // 1) Inventory
            var inv = gm.GetInventoryRef();

            // 2) Entity
            var entitySnapshots = BuildWorldSnapshot();

            var data = new SaveData
            {
                SaveName = string.IsNullOrWhiteSpace(saveName) ? $"Slot {slotIndex}" : saveName,
                SavedAt = DateTime.UtcNow,
                InventoryByName = inv.SnapshotQuantitiesByName(),
                Entities = entitySnapshots
            };

            File.WriteAllText(SlotPath(slotIndex), JsonSerializer.Serialize(data, s_jsonOptions));
        }

        public static bool TryLoad(int slotIndex, GameManager gm)
        {
            var path = SlotPath(slotIndex);
            if (!File.Exists(path)) return false;

            try
            {
                var json = File.ReadAllText(path);
                var data = JsonSerializer.Deserialize<SaveData>(json, s_jsonOptions);
                if (data == null) return false;

                // 1) Inventory
                gm.GetInventoryRef().RestoreQuantitiesByName(data.InventoryByName);

                // 2) Entity
                ApplyWorldSnapshot(data.Entities);

                return true;
            }
            catch
            {
                return false;
            }
        }


        private static List<EntitySnapshot> BuildWorldSnapshot()
        {
            var list = new List<EntitySnapshot>();

            var em = EntityManager.GetInstance();
            var dict = em.GetEntityDictionary();

            foreach (var kv in dict)
            {
                var entity = kv.Value;
                if (entity == null) continue;

                var snap = new EntitySnapshot
                {
                    EntityType = kv.Key.ToString(),
                    Id = entity.ID,
                    Name = entity.Name,
                    PosX = entity.Pos.X,
                    PosY = entity.Pos.Y,
                    ScaleX = entity.Scale.X,
                    ScaleY = entity.Scale.Y,
                    IsFighter = entity is Fighter
                };

                if (entity is Fighter f)
                {
                    snap.ElemType = f.ElemType.ToString();

                    // Stats max
                    var maxDict = new Dictionary<string, float>();
                    foreach (Roflue.MaxStatType s in Enum.GetValues(typeof(Roflue.MaxStatType)))
                        maxDict[s.ToString()] = f.StatsManager.GetMaxStat(s);
                    snap.MaxStats = maxDict;

                    // Stats current
                    var actDict = new Dictionary<string, float>();
                    foreach (Roflue.ActualStat s in Enum.GetValues(typeof(Roflue.ActualStat)))
                        actDict[s.ToString()] = f.StatsManager.GetActualStat(s);
                    snap.ActualStats = actDict;

                    // Skills
                    snap.LearnedSkills = f.ListLearnedSkill?
                        .Select(sk => sk.Name.ToString())
                        .ToList() ?? new List<string>();
                }

                list.Add(snap);
            }

            return list;
        }

        private static void ApplyWorldSnapshot(List<EntitySnapshot>? snapshots)
        {
            if (snapshots == null || snapshots.Count == 0) return;

            var em = EntityManager.GetInstance();
            var dict = em.GetEntityDictionary();

            foreach (var snap in snapshots)
            {
                if (!Enum.TryParse<EntityManager.entityType>(snap.EntityType, out var et))
                    continue;

                if (!dict.TryGetValue(et, out var entity) || entity == null)
                {
                    continue;
                }

                entity.Pos = new Vector2(snap.PosX, snap.PosY);
                entity.Scale = new Vector2(snap.ScaleX, snap.ScaleY);

                if (entity is Fighter f)
                {
                    if (snap.MaxStats != null)
                    {
                        foreach (var kv in snap.MaxStats)
                        {
                            if (Enum.TryParse<Roflue.MaxStatType>(kv.Key, out var s))
                                f.StatsManager.SetMaxStat(s, kv.Value);
                        }
                    }
                    if (snap.ActualStats != null)
                    {
                        foreach (var kv in snap.ActualStats)
                        {
                            if (Enum.TryParse<Roflue.ActualStat>(kv.Key, out var s))
                                f.StatsManager.SetActualStat(s, kv.Value);
                        }
                    }
                    if (snap.LearnedSkills != null)
                    {
                        f.ListLearnedSkill.Clear();

                        var lib = f.SkillManager.AllSkills;
                        foreach (var nameStr in snap.LearnedSkills)
                        {
                            if (Enum.TryParse<SkillManager.SkillName>(nameStr, out var enumName))
                            {
                                var skill = lib.FirstOrDefault(sk => sk.Name == enumName);
                                if (skill != null)
                                    f.ListLearnedSkill.Add(skill);
                            }
                        }
                    }
                }
            }
        }
    }
}
