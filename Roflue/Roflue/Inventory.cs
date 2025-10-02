using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Roflue
{
    //MenuInventory will only display those with quantity > 0
    internal sealed class Inventory
    {
        private readonly Dictionary<int, Item> _itemsByIndex;           // index logic -> Item
        private readonly Dictionary<string, int> _indexByName;
        private int[] _quantities;

        public int CountKnownItems() => _itemsByIndex.Count;

        public Inventory()
        {
            _itemsByIndex = new Dictionary<int, Item>();
            _indexByName = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            _quantities = Array.Empty<int>();
            InitInventoryAndItems();
        }

        public void RegisterAllItems(IEnumerable<Item> allItems)
        {
            if (allItems is null) throw new ArgumentNullException(nameof(allItems));

            _itemsByIndex.Clear();
            _indexByName.Clear();

            int idx = 0;
            foreach (var it in allItems)
            {
                _itemsByIndex[idx] = it;
                _indexByName[it.Name] = idx;
                idx++;
            }

            _quantities = new int[_itemsByIndex.Count];
        }

        public bool Add(string itemName, int quantity = 1)
        {
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
            if (!_indexByName.TryGetValue(itemName, out var idx)) return false;

            _quantities[idx] = checked(_quantities[idx] + quantity);

            return true;
        }

        public bool Add(int index, int quantity = 1)
        {
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
            if (index < 0 || index >= _quantities.Length) return false;

            _quantities[index] = checked(_quantities[index] + quantity);

            return true;
        }

        public bool Remove(string itemName, int quantity = 1)
        {
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
            if (!_indexByName.TryGetValue(itemName, out var idx)) return false;

            _quantities[idx] = Math.Max(0, _quantities[idx] - quantity);

            return true;
        }

        public bool Remove(int index, int quantity = 1)
        {
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
            if (index < 0 || index >= _quantities.Length) return false;

            _quantities[index] = Math.Max(0, _quantities[index] - quantity);

            return true;
        }

        public List<(int index, Item item, int quantity)> GetEntriesSortedByName()
        {
            return _itemsByIndex
                .OrderBy(kv => kv.Value.Name, StringComparer.OrdinalIgnoreCase)
                .Select(kv => (kv.Key, kv.Value, GetQuantity(kv.Key)))
                .ToList();
        }

        //Only those with quantity > 0
        public List<(int index, Item item, int quantity)> GetEntriesWithStockSortedByName()
        {
            return _itemsByIndex
                .OrderBy(kv => kv.Value.Name, StringComparer.OrdinalIgnoreCase)
                .Select(kv => (kv.Key, kv.Value, GetQuantity(kv.Key)))
                .Where(t => t.Item3 > 0)
                .ToList();
        }

        //Read/write access for saving/loading.
        public Dictionary<string, int> SnapshotQuantitiesByName()
        {
            var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var (idx, item) in _itemsByIndex)
                dict[item.Name] = _quantities[idx];

            return dict;
        }

        public void RestoreQuantitiesByName(Dictionary<string, int> snapshot)
        {
            if (snapshot == null) return;
            foreach (var (name, qty) in snapshot)
                if (_indexByName.TryGetValue(name, out var idx))
                    _quantities[idx] = Math.Max(0, qty);
        }

        public bool TryGetIndex(string itemName, out int index) =>
            _indexByName.TryGetValue(itemName, out index);

        public Item GetItem(int index) => _itemsByIndex[index];

        public int GetQuantity(int index) =>
            (index >= 0 && index < _quantities.Length) ? _quantities[index] : 0;

        public int GetQuantity(string itemName) =>
            _indexByName.TryGetValue(itemName, out var idx) ? GetQuantity(idx) : 0;

        public void InitInventoryAndItems()
        {
            var allItems = new List<Item>
            {
                new Item(
                    id: 100,
                    name: "Potion de Soin",
                    pos: new Vector2(0, 0),
                    valeur: 20,
                    type: ItemUsageType.BONUS,
                    description: "Récupère 20 HP"
                ),
                new Item(
                    id: 101,
                    name: "Potion de Force",
                    pos: new Vector2(0, 0),
                    valeur: 20,
                    type: ItemUsageType.BONUS,
                    description: "Gagne 20 de Force"
                ),
                new Item(
                    id: 102,
                    name: "Potion de Ralentissement",
                    pos: new Vector2(0, 0),
                    valeur: 20,
                    type: ItemUsageType.MALUS,
                    description: "Perd 20 Vitesse (ennemis)"
                ),
                new Item(
                    id: 103,
                    name: "Artefact Maudit",
                    pos: new Vector2(0, 0),
                    valeur: 0,
                    type: ItemUsageType.CONSOMMABLE,
                    description: "Met les HP de l’adversaire à 0"
                ),
                new Item(
                    id: 104,
                    name: "Clef en Fer",
                    pos: new Vector2(0, 0),
                    valeur: 0,
                    type: ItemUsageType.RESSOURCE,
                    description: "Ouvre une porte"
                ),
            };

            RegisterAllItems(allItems);

            RestoreQuantitiesByName(new Dictionary<string, int>
            {
                ["Potion de Soin"] = 20,
                ["Potion de Force"] = 5,
                ["Potion de Ralentissement"] = 5,
                ["Artefact Maudit"] = 1,
                ["Clef en Fer"] = 3,
            });
        }
    }
}
