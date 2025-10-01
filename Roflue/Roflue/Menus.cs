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
    }
}
