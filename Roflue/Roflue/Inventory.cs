using System;
using System.Collections.Generic;
using System.Linq;

namespace FF7_Temporary
{
    public readonly struct IndexItem
    {
        public int Index { get; }
        public string Name { get; }

        public IndexItem(int index, string name)
        {
            Index = index;
            Name = name ?? string.Empty;
        }

        public override string ToString() => $"{Index}: {Name}";
    }

    internal sealed class Inventory
    {
        private const int MAX_UNIQUE_ITEMS = 9;
        private readonly Dictionary<int, Item> _items = new();
        private readonly Dictionary<int, int> _quantities = new();
        private readonly Dictionary<string, int> _indexByName = new(StringComparer.OrdinalIgnoreCase);

        private int _nextIndex = 1;

        public int GetIndexByName(string name)
            => string.IsNullOrWhiteSpace(name) ? -1 :
               (_indexByName.TryGetValue(name, out var idx) ? idx : -1);

        //Renvoie le nom à partir de l'index, ou null
        public string GetNameByIndex(int index)
            => _items.TryGetValue(index, out var it) ? it.Name : null;

        //Quantité possédée (0 si absent)
        public int GetQuantity(int index)
            => _quantities.TryGetValue(index, out var q) ? q : 0;

        // Ajoute un item. sans doublons par nom. Retourne false si on dépasse 9 types.

        public bool AddItem(Item item, int quantity = 1)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));

            if (_indexByName.TryGetValue(item.Name, out var idx))
            {
                _quantities[idx] = GetQuantity(idx) + quantity;
                return true;
            }

            if (_items.Count >= MAX_UNIQUE_ITEMS)
                return false; // refuse l'ajout : 9 types déjà présents

            int newIndex = _nextIndex++;
            _items[newIndex] = item;
            _quantities[newIndex] = quantity;
            _indexByName[item.Name] = newIndex;
            return true;
        }

        // Utilise un item par INDEX (si quantité > 0). Consomme 1 unité
        public bool UseItem(int index)
        {
            if (!_items.TryGetValue(index, out var item)) return false;
            if (!_quantities.TryGetValue(index, out var qty) || qty <= 0) return false;

            item.Use();

            qty -= 1;
            if (qty <= 0)
            {
                _quantities.Remove(index);
                var name = item.Name;
                _items.Remove(index);
                if (!string.IsNullOrEmpty(name))
                    _indexByName.Remove(name);
            }
            else
            {
                _quantities[index] = qty;
            }

            return true;
        }

        // Utilise un item par NOM
        public bool UseItem(string name)
        {
            var idx = GetIndexByName(name);
            return idx > 0 && UseItem(idx);
        }

        public Dictionary<int, (Item item, int quantity)> GetInventory()
        {
            var result = new Dictionary<int, (Item, int)>();
            foreach (var kv in _items)
            {
                int idx = kv.Key;
                var it = kv.Value;
                int q = GetQuantity(idx);
                result[idx] = (it, q);
            }
            return result;
        }

        // Variante: renvoie les entrées triées par nom (Index, Item, Quantité).
        public List<(int index, Item item, int quantity)> GetEntriesSortedByName()
        {
            return _items
                .OrderBy(p => p.Value.Name, StringComparer.OrdinalIgnoreCase)
                .Select(p => (p.Key, p.Value, GetQuantity(p.Key)))
                .ToList();
        }

        //Nombre d'item
        public int UniqueCount => _items.Count;

        //Capacité max
        public int MaxUnique => MAX_UNIQUE_ITEMS;
    }
}
