using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using FF7_Temporary;

namespace FF7_Temporary.Persistence
{
    //Memo JSON:
    //Écrire : File.WriteAllText(path, JsonSerializer.Serialize(obj))
    //Lire : var obj = JsonSerializer.Deserialize<T>(File.ReadAllText(path))

    public sealed class SaveData
    {
        public string SaveName { get; set; } = "Sauvegarde";
        public DateTime SavedAt { get; set; } = DateTime.UtcNow;

        public Dictionary<string, int> InventoryByName { get; set; } = new();
        // Plus tard: position de la map, équipe, membre, statsn, skill etc.
    }


    // init = propriété en lecture seule après l'initialisation
    public sealed class SaveSlotInfo
    {
        public int Index { get; init; }
        public string FilePath { get; init; } = "";
        public string DisplayName { get; init; } = "";
        public DateTime? SavedAt { get; init; }
        public bool Exists { get; init; }
    }

    public static class SaveSystem
    {
        private static readonly JsonSerializerOptions s_jsonOptions = new()
        {
            WriteIndented = true
        };

        //Chemin du dossier de sauvegarde
        public static string RootFolder =>
            Path.Combine(AppContext.BaseDirectory, "Saves");

        // Chemin du fichier des saves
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
                        DisplayName = "(vide)",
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
                            DisplayName = "(corrompu)",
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
                //Ici plus tard: même chose pour position de la map, équipe, membre, stats, skill etc.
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

                // Appliquer au jeu
                gm.GetInventoryRef().RestoreQuantitiesByName(data.InventoryByName);
                //Ici plus tard: même chose pour position de la map, équipe, membre, stats, skill etc.
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
