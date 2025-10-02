using System;
using FF7_Temporary.Persistence;

namespace GameConsole.MenusSystem
{
    public sealed class MenuLoad : Menus
    {
        private int _selectedSlot = 1;
        private string _info = "";

        public MenuLoad(MenuManager manager) : base(manager) { }

        public override void Activate()
        {
            base.Activate();
            _selectedSlot = 1;
            _info = "";
            Draw();
        }

        public override void Draw()
        {
            Console.Clear();
            WriteCentered("=== CHARGER ===", 1);

            int y = 3;
            foreach (var slot in SaveSystem.EnumerateSlots())
            {
                var marker = (slot.Index == _selectedSlot) ? ">" : " ";
                var right = slot.Exists && slot.SavedAt.HasValue
                    ? $"{slot.SavedAt.Value.ToLocalTime():yyyy-MM-dd HH:mm}"
                    : "";
                WriteLineWithRightJustify(2, y++, $"{marker} [{slot.Index}] {slot.DisplayName}", right);
            }

            y++;
            if (!string.IsNullOrEmpty(_info))
                WriteAt(2, y++, _info);

            WriteAt(2, y++, "                      Entrée: Charger  |  Echap: Retour");
        }

        public override void HandleInput(ConsoleKeyInfo key)
        {
            if (key.Key == ConsoleKey.Escape)
            {
                Console.Clear();
                Manager.SwitchTo(MenuManager.IndexMenu.Parametre);
                return;
            }

            if (key.Key == ConsoleKey.UpArrow) { _selectedSlot = Math.Max(1, _selectedSlot - 1); Draw(); return; }
            if (key.Key == ConsoleKey.DownArrow) { _selectedSlot = Math.Min(9, _selectedSlot + 1); Draw(); return; }

            if (key.Key >= ConsoleKey.D1 && key.Key <= ConsoleKey.D9)
            {
                _selectedSlot = (int)key.Key - (int)ConsoleKey.D0;
                Draw();
                return;
            }

            if (key.Key == ConsoleKey.Enter)
            {
                bool ok = SaveSystem.TryLoad(_selectedSlot, FF7_Temporary.GameManager.GetInstance());
                _info = ok ? "Chargement réussi." : "Échec du chargement.";
                Draw();
            }
        }
    }
}
