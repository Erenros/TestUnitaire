using System;

namespace GameConsole.MenusSystem
{
    public abstract class Menus
    {
        protected readonly MenuManager Manager;
        public bool IsActive { get; private set; }
        protected int MenuHeight => Manager.MenuHeight;
        protected int Top => Math.Max(0, Console.WindowHeight - MenuHeight);

        protected Menus(MenuManager manager) => Manager = manager;

        public virtual void Activate() => IsActive = true;
        public virtual void Deactivate() => IsActive = false;
        public abstract void Draw();
        public abstract void HandleInput(ConsoleKeyInfo key);



        // ===== Fonction d'affichage réutilisables par tous les menus =====

        // Écrit du texte aux coordonnées (x,y)
        protected void WriteAt(int x, int y, string text,
            ConsoleColor? fg = null, ConsoleColor? bg = null)
        {
            if (y < 0 || y >= Console.WindowHeight) return;

            var oldFg = Console.ForegroundColor;
            var oldBg = Console.BackgroundColor;

            if (fg.HasValue) Console.ForegroundColor = fg.Value;
            if (bg.HasValue) Console.BackgroundColor = bg.Value;

            if (x < 0) x = 0;
            if (x >= Console.WindowWidth) x = Console.WindowWidth - 1;

            text ??= string.Empty;
            int maxLen = Math.Max(0, Console.WindowWidth - x);
            if (text.Length > maxLen) text = text[..maxLen];

            Console.SetCursorPosition(x, y);
            Console.Write(text);

            Console.ForegroundColor = oldFg;
            Console.BackgroundColor = oldBg;
        }

        // Centre une ligne dans la zone du menu
        protected void WriteCentered(string text, int lineFromTopInMenu,
            ConsoleColor? fg = null, ConsoleColor? bg = null)
        {
            int areaLeft = 1;
            int areaRight = Console.WindowWidth - 2;
            int areaWidth = Math.Max(0, areaRight - areaLeft + 1);

            int y = Top + Math.Max(0, lineFromTopInMenu);
            int x = areaLeft + Math.Max(0, (areaWidth - (text?.Length ?? 0)) / 2);
            WriteAt(x, y, text ?? string.Empty, fg, bg);
        }

        // Affiche leftText à gauche et rightText aligné à droite sur la même ligne
        protected void WriteLineWithRightJustify(int leftX, int y, string leftText, string rightText,
            ConsoleColor? fg = null, ConsoleColor? bg = null)
        {
            leftText ??= string.Empty;
            rightText ??= string.Empty;

            // Écrit la partie gauche
            WriteAt(leftX, y, leftText, fg, bg);

            // Calcule le début de la partie droite (fenêtre - 2 pour laisser un petit bord)
            int rightStart = Math.Max(0, Console.WindowWidth - 2 - rightText.Length);

            // Empêche le chevauchement visible
            rightStart = Math.Max(rightStart, leftX + leftText.Length + 1);

            if (rightText.Length > 0 && rightStart < Console.WindowWidth)
                WriteAt(rightStart, y, rightText, fg, bg);
        }

        // Remplit toute la zone du menu avec les couleurs données
        protected void FillMenuArea(ConsoleColor border, ConsoleColor fill)
        {
            var oldFg = Console.ForegroundColor;
            var oldBg = Console.BackgroundColor;

            Console.ForegroundColor = border;
            Console.BackgroundColor = fill;

            for (int y = Top; y < Top + MenuHeight; y++)
            {
                Console.SetCursorPosition(0, y);
                Console.Write(new string(' ', Console.WindowWidth));
            }

            Console.ForegroundColor = oldFg;
            Console.BackgroundColor = oldBg;
        }
    }
}
