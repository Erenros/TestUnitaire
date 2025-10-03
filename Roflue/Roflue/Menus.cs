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
        public abstract void HandleInput(ConsoleKey key);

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

        protected void WriteLineWithRightJustify(int leftX, int y, string leftText, string rightText,
            ConsoleColor? fg = null, ConsoleColor? bg = null)
        {
            leftText ??= string.Empty;
            rightText ??= string.Empty;

            WriteAt(leftX, y, leftText, fg, bg);

            int rightStart = Math.Max(0, Console.WindowWidth - 2 - rightText.Length);

            //Prevents visible overlap
            rightStart = Math.Max(rightStart, leftX + leftText.Length + 1);

            if (rightText.Length > 0 && rightStart < Console.WindowWidth)
                WriteAt(rightStart, y, rightText, fg, bg);
        }

        protected void FillMenuArea(ConsoleColor border, ConsoleColor fill)
        {
            var oldFg = Console.ForegroundColor;
            var oldBg = Console.BackgroundColor;

            Console.ForegroundColor = border;
            Console.BackgroundColor = fill;

            Console.SetCursorPosition(0, Top +1);
            Console.Write("╔═════════════════════════════════════════════════════════╗║                                                         ║║                                                         ║║                                                         ║║                                                         ║║                                                         ║║                                                         ║╚═════════════════════════════════════════════════════════╝");

            Console.ForegroundColor = oldFg;
            Console.BackgroundColor = oldBg;


        }

        protected void WriteCenteredFull(string text, int rowY,
            ConsoleColor? foreground = null, ConsoleColor? background = null)
        {
            int windowWidth = Console.WindowWidth;
            int startX = Math.Max(1, (windowWidth - (text?.Length ?? 0)) / 2);
            WriteAt(startX, rowY, text ?? string.Empty, foreground, background);
        }
    }
}
