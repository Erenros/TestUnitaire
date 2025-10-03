using GameConsole.MenusSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Roflue
{
    internal class InputManager
    {

        public Vector2 moveInputs = new Vector2();
        public ConsoleKey FightKey;

        public void HandleInput(GameState.GState gameState, MenuManager menumanager)
        {

            ConsoleKey key = ConsoleKey.None;
            FightKey = ConsoleKey.None;
            moveInputs = Vector2.Zero;

            if (!Console.KeyAvailable)
            { 
                return;
            }

            key = Console.ReadKey(true).Key;

            switch (gameState)
            {
                case GameState.GState.EXPLORATION:
                    ReadMoveInput(key);
                    break;
                case GameState.GState.MENU:
                    break;
                case GameState.GState.FIGHT:
                    ReadFightInput(key);
                    break;
            }

            menumanager.HandleActiveMenuInput(key);
        }

        private void ReadMoveInput(ConsoleKey key)
        {
            if (key == ConsoleKey.RightArrow) //R_arrow
            {
                moveInputs.X = 1;
            }
            else if (key == ConsoleKey.LeftArrow) //L_arrow
            {
                moveInputs.X = -1;
            }

            if (key == ConsoleKey.DownArrow) //Down_arrow
            {
                moveInputs.Y = 1;
            }
            else if (key == ConsoleKey.UpArrow) //Up_arrow
            {
                moveInputs.Y = -1;
            }
        }
        private void ReadFightInput(ConsoleKey key)
        {
            FightKey = key;
        }
    }
}
