using System;
using Roflue;
using Roflue.Persistence;

namespace GameConsole.MenusSystem
{
    public sealed class MenuLoad : Menus
    {
        private int _selectedSlot;
        private string _info;

        public MenuLoad(MenuManager manager) : base(manager) {}

        public override void Activate()
        {
            _selectedSlot = 1;
            _info = "";

            base.Activate();
            Draw();
        }

        public override void Draw()
        {
            Console.Clear();
            WriteCentered("=== Load ===", 1);

            int y = 3;
            foreach (var slot in SaveSystem.EnumerateSlots())
            {
                string marker = (slot.Index == _selectedSlot) ? ">" : " ";
                string right = slot.Exists && slot.SavedAt.HasValue
                    ? $"{slot.SavedAt.Value.ToLocalTime():yyyy-MM-dd HH:mm}"
                    : "";
                
                WriteLineWithRightJustify(2, y++, $"{marker} [{slot.Index}] {slot.DisplayName}", right);
            }
            
            y++;

            if (!string.IsNullOrEmpty(_info))
                WriteAt(2, y++, _info);

            WriteAt(2, y++, "                      Enter: Load  |  Escape: Back");
        }

        public override void HandleInput(ConsoleKeyInfo key)
        {
            if (key.Key == ConsoleKey.Escape)
            {
                Console.Clear();
                Manager.SwitchMenu(MenuManager.IndexMenu.PARAMETER);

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
                bool ok = SaveSystem.TryLoad(_selectedSlot, GameManager.Instance);
                _info = ok ? "Loading successful." : "Loading failed.";

                Draw();
            }
        }
    }
}
