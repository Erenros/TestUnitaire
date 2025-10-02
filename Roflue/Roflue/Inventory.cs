using System;
using System.Collections.Generic;
using System.Linq;

namespace FF7_Temporary
{
    // Inventaire qui connaît tous les items dés le lancement du jeu.
    // MenuInventaire n’affichera que ceux avec quantité > 0
    public sealed class Inventory
    {
        private readonly Dictionary<int, Item> _itemsByIndex = new();           // index logique -> Item
        private readonly Dictionary<string, int> _indexByName = new(StringComparer.OrdinalIgnoreCase);
        private int[] _quantities = Array.Empty<int>();

        public int CountKnownItems => _itemsByIndex.Count;

        public Inventory() { }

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

        public bool TryGetIndex(string itemName, out int index) =>
            _indexByName.TryGetValue(itemName, out index);

        public Item GetItem(int index) => _itemsByIndex[index];

        public int GetQuantity(int index) =>
            (index >= 0 && index < _quantities.Length) ? _quantities[index] : 0;

        public int GetQuantity(string itemName) =>
            _indexByName.TryGetValue(itemName, out var idx) ? GetQuantity(idx) : 0;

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

        // Retire une quantité. Le minimum est 0.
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

        // Toutes les entrées triées par nom
        public List<(int index, Item item, int quantity)> GetEntriesSortedByName()
        {
            return _itemsByIndex
                .OrderBy(kv => kv.Value.Name, StringComparer.OrdinalIgnoreCase)
                .Select(kv => (kv.Key, kv.Value, GetQuantity(kv.Key)))
                .ToList();
        }

        // Uniquement celles avec quantité > 0
        public List<(int index, Item item, int quantity)> GetEntriesWithStockSortedByName()
        {
            return _itemsByIndex
                .OrderBy(kv => kv.Value.Name, StringComparer.OrdinalIgnoreCase)
                .Select(kv => (kv.Key, kv.Value, GetQuantity(kv.Key)))
                .Where(t => t.Item3 > 0)
                .ToList();
        }

        // Accès lecture/écriture pour la sauvegarde/chargement.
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
    }
}
