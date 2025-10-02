using FF7_Temporary;
using System;
using System.Collections.Generic;

namespace GameConsole.MenusSystem
{
    // Responsable de l'enregistrement des menus, du switch et de la boucle d'input.
    public sealed class MenuManager
    {
        public enum IndexMenu
        {
            Principal = 0,
            Inventaire = 1,
            Equipe = 2,
            Parametre = 3,
            Save = 4,
            Load = 5,
        }

        private readonly Dictionary<IndexMenu, string> _names = new()
        {
            { IndexMenu.Principal,  "MenuPrincipal" },
            { IndexMenu.Inventaire, "Inventaire"    },
            { IndexMenu.Equipe,     "Equipe"        },
            { IndexMenu.Parametre,  "Parametre"     },
            { IndexMenu.Save,       "Save"          },
            { IndexMenu.Load,       "Load"          },
        };

        private readonly Dictionary<IndexMenu, Menus> _menus = new();
        public int MenuHeight { get; }

        public IndexMenu CurrentIndex { get; private set; } = IndexMenu.Principal;
        public bool IsOpen { get; private set; }

        public MenuManager(int menuHeight = 9)
        {
            MenuHeight = Math.Max(3, menuHeight);

            // Enregistrement des menus
            _menus[IndexMenu.Principal] = new MenuPrincipal(this);
            _menus[IndexMenu.Inventaire] = new MenuInventaire(this);
            _menus[IndexMenu.Equipe] = new MenuEquipe(this);
            _menus[IndexMenu.Parametre] = new MenuParametre(this);
            _menus[IndexMenu.Save] = new MenuSave(this);
            _menus[IndexMenu.Load] = new MenuLoad(this);
        }

        //Ouvre le système de menu (active le principal par défaut)
        public void Open()
        {
            if (IsOpen) return;
            IsOpen = true;
            SwitchTo(IndexMenu.Principal);
        }

        public void Close()
        {
            if (!IsOpen) return;
            if (_menus.TryGetValue(CurrentIndex, out var m))
                m.Deactivate();

            IsOpen = false;
        }

        //Change le menu actif
        public void SwitchTo(IndexMenu idx)
        {
            if (_menus.TryGetValue(CurrentIndex, out var previous))
                previous.Deactivate();

            CurrentIndex = idx;

            var next = _menus[idx];
            next.Activate();
        }

        //Nom à partir de l’index
        public string GetName(IndexMenu index) => _names.TryGetValue(index, out var n) ? n : index.ToString();

        //Index à partir du nom
        public IndexMenu GetIndex(string name)
        {
            foreach (var kv in _names)
                if (string.Equals(kv.Value, name, StringComparison.OrdinalIgnoreCase))
                    return kv.Key;
            return IndexMenu.Principal;
        }

        // Boucle d’attente d’input (bloquante).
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
    }
}
