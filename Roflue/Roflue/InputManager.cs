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

        public void HandleInput(GameState.GState gameState, MenuManager menumanager)
        {
            
            ConsoleKey key = Console.ReadKey(true).Key;

            switch (gameState)
            {
                case GameState.GState.EXPLORATION:
                    ReadMoveInput(key);
                    break;
                case GameState.GState.MENU:
                    break;
                case GameState.GState.FIGHT:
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
            else
            {
                moveInputs.X = 0;
            }

            if (key == ConsoleKey.DownArrow) //Down_arrow
            {
                moveInputs.Y = 1;
            }
            else if (key == ConsoleKey.UpArrow) //Up_arrow
            {
                moveInputs.Y = -1;
            }
            else
            {
                moveInputs.Y = 0;
            }
        }
    }
}
