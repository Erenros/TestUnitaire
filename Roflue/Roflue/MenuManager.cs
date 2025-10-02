using Roflue;
using System;
using System.Collections.Generic;

namespace GameConsole.MenusSystem
{
    public sealed class MenuManager
    {
        public enum IndexMenu
        {
            MAIN = 0,
            INVENTORY = 1,
            TEAM = 2,
            PARAMETER = 3,
            SAVE = 4,
            LOAD = 5,
        }

        private readonly Dictionary<IndexMenu, string> _names = new()
        {
            { IndexMenu.MAIN,  "Main Menu" },
            { IndexMenu.INVENTORY, "Inventory"    },
            { IndexMenu.TEAM,     "Team"        },
            { IndexMenu.PARAMETER,  "Parameters"     },
            { IndexMenu.SAVE,       "Save"          },
            { IndexMenu.LOAD,       "Load"          },
        };

        private readonly Dictionary<IndexMenu, Menus> _menus;
        public int MenuHeight { get; }

        public IndexMenu CurrentIndex { get; private set; }
        public bool IsOpen { get; private set; }

        public MenuManager(int menuHeight = 9)
        {
            _menus = new Dictionary<IndexMenu, Menus>();
            CurrentIndex = IndexMenu.MAIN;

            MenuHeight = Math.Max(3, menuHeight);

            _menus[IndexMenu.MAIN] = new MenuPrincipal(this);
            _menus[IndexMenu.INVENTORY] = new MenuInventaire(this);
            _menus[IndexMenu.TEAM] = new MenuEquipe(this);
            _menus[IndexMenu.PARAMETER] = new MenuParametre(this);
            _menus[IndexMenu.SAVE] = new MenuSave(this);
            _menus[IndexMenu.LOAD] = new MenuLoad(this);
        }

        public void Open()
        {
            if (IsOpen) return;

            IsOpen = true;
            SwitchMenu(IndexMenu.MAIN);
        }

        public void Close()
        {
            if (!IsOpen) return;
            if (_menus.TryGetValue(CurrentIndex, out var m))
                m.Deactivate();

            IsOpen = false;
        }

        public void SwitchMenu(IndexMenu idx)
        {
            if (_menus.TryGetValue(CurrentIndex, out var previous))
                previous.Deactivate();

            CurrentIndex = idx;
            var next = _menus[idx];

            next.Activate();
        }

        public IndexMenu GetIndex(string name)
        {
            foreach (var kv in _names)
                if (string.Equals(kv.Value, name, StringComparison.OrdinalIgnoreCase))
                    return kv.Key;

            return IndexMenu.MAIN;
        }

        public void Run()
        {
            if (!IsOpen) Open();

            while (IsOpen)
            {
                if (_menus.TryGetValue(CurrentIndex, out var menu) && menu.IsActive)
                {
                    if (Console.KeyAvailable)
                    {
                        var key = Console.ReadKey(intercept: true);
                        menu.HandleInput(key);
                    }
                    else
                    {
                        System.Threading.Thread.Sleep(10);
                    }
                }
                else
                {
                    System.Threading.Thread.Sleep(10);
                }
            }
        }

        // Boucle d’attente d’input non bloquante.
        public void PumpOnce()
        {
            if (!IsOpen) return;
            if (!_menus.TryGetValue(CurrentIndex, out var menu) || !menu.IsActive) return;

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(intercept: true);
                menu.HandleInput(key);
            }
        }

        public string GetName(IndexMenu index) => _names.TryGetValue(index, out var n) ? n : index.ToString();
    }
}
