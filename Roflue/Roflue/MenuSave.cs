using System;
using Roflue;
using Roflue.Persistence;

namespace GameConsole.MenusSystem
{
    public sealed class MenuSave : Menus
    {
        private int _selectedSlot;
        private string _typedName;

        public MenuSave(MenuManager manager) : base(manager) 
        {
            _selectedSlot = 1;
            _typedName = "";
        }

        public override void Activate()
        {
            _selectedSlot = 1;
            _typedName = "";
            
            base.Activate();
            Draw();
        }

        public override void Draw()
        {
            Console.Clear();
            WriteCentered("=== SAVE ===", 1);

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
            WriteAt(2, y++, $"Save name: {_typedName}");
            WriteAt(2, y++, "Enter: Save | Backspace: Delete name | Escape: Back  ");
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
                SaveSystem.Save(_selectedSlot, _typedName, GameManager.Instance);
                Manager.SwitchMenu(MenuManager.IndexMenu.PARAMETER);

                return;
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                // [..^1] retrieves the string except for the last character
                // [^1] returns the last character
                //[1..^1] removes the first character and displays up to the last-1 character
                if (_typedName.Length > 0) _typedName = _typedName[..^1];

                Draw();
                return;
            }

            if (!char.IsControl(key.KeyChar))
            {
                _typedName += key.KeyChar;
                Draw();
            }
        }
    }
}
