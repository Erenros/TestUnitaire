using System;
using FF7_Temporary.Persistence;

namespace GameConsole.MenusSystem
{
    public sealed class MenuSave : Menus
    {
        private int _selectedSlot = 1;
        private string _typedName = "";

        public MenuSave(MenuManager manager) : base(manager) { }

        public override void Activate()
        {
            base.Activate();
            _selectedSlot = 1;
            _typedName = "";
            Draw();
        }

        public override void Draw()
        {
            Console.Clear();
            WriteCentered("=== SAUVEGARDER ===", 1);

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
            WriteAt(2, y++, $"Nom de la sauvegarde: {_typedName}");
            WriteAt(2, y++, "Entrée: Sauver | Backspace: Effacer nom | Echap: Retour  ");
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
                SaveSystem.Save(_selectedSlot, _typedName, FF7_Temporary.GameManager.GetInstance());
                Manager.SwitchTo(MenuManager.IndexMenu.Parametre);
                return;
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                // [..^1] reprend la chaine de caracteres sauf le dernier
                // [^1] donne le dernier caractère
                //[1..^1] → enleve le premier caractère et affiche jusqu'au dernier-1 caractere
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
