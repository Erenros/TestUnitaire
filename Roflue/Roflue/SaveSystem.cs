using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Roflue;

namespace Roflue.Persistence
{
    //Memo JSON:
    //Write : File.WriteAllText(path, JsonSerializer.Serialize(obj))
    //Read : var obj = JsonSerializer.Deserialize<T>(File.ReadAllText(path))

    internal sealed class SaveData
    {
        public string SaveName { get; set; } = "Save";
        public DateTime SavedAt { get; set; } = DateTime.UtcNow;

        public Dictionary<string, int> InventoryByName { get; set; } = new();
        //Here later: same thing for map position, team, member, stats, skill, etc.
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

        //Save folder path
        public static string RootFolder =>
            Path.Combine(AppContext.BaseDirectory, "Saves");

        //Savefile path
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

            var inv = gm.GetInventoryRef();
            var data = new SaveData
            {
                SaveName = string.IsNullOrWhiteSpace(saveName) ? $"Slot {slotIndex}" : saveName,
                SavedAt = DateTime.UtcNow,
                InventoryByName = inv.SnapshotQuantitiesByName()
                //Here later: same thing for map position, team, member, stats, skill, etc.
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

                //Apply to the game
                gm.GetInventoryRef().RestoreQuantitiesByName(data.InventoryByName);
                //Here later: same thing for map position, team, member, stats, skill, etc.
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
