using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static FF7_Temporary.EntityManager;

namespace FF7_Temporary
{
    internal sealed class GameManager
    {
        
        public GameManager(){}

        EntityManager _entityManager;
        Grid _grid;
        GameState _gameState;

        private static GameManager _instance;
        public static GameManager GetInstance()
        {
            if (_instance == null)
            {
                _instance = new GameManager();
            }
            return _instance;
        }
        
        public void InitGame()
        {
            _entityManager = new EntityManager();
            _gameState = new GameState();
        }

        public void GameLoop()
        {
            _entityManager.CreateEntity(EntityManager.entityType.PLAYER, "a", new Vector2(0, 0), new Vector2(1, 1));
            _entityManager.CreateEntity(EntityManager.entityType.ENNEMI, "b", new Vector2(1, 1), new Vector2(2, 2));
            _grid = new Grid(7, 3);

            //foreach (var entity in _entityManager.GetEntityList().Values)
            //{
            //    int gx = (int)entity.Pos.X;
            //    int gy = (int)entity.Pos.Y;

            //    _grid.PlaceEntity(gx, gy, entity.Symbol);
            //}
            string inputPlayer;

            while (_gameState._actualGameState != GameState.GState.EXIT)
            {
                _gameState.ChangeState(GameState.GState.EXIT);
                switch (_gameState._actualGameState)
                {
                    case GameState.GState.MAINMENU:
                        break;
                    case GameState.GState.TEAMMENU:
                        break;
                    case GameState.GState.DUNGEON:
                        break;
                    case GameState.GState.FIGHT:
                        break;
                    case GameState.GState.EXIT:
                        break;
                }
                _grid.UpdateGrid(_entityManager.GetEntityDictionary());
                Console.WriteLine("a to quit game");
                Console.WriteLine("zqsd to move");
                inputPlayer = Console.ReadLine();
                if (inputPlayer == "a") break;
                if (inputPlayer == "d")
                    _entityManager.GetPlayer().Pos = new Vector2(2,2);
            }
        }

        public void QuitGame()
        {
        }

        //public void GameOver()
        //{
        //    //change this magic number
        //    if (OnDead?.Invoke())
        //    {

        //    }
        //}

        //public event Action OnDead;

    }
}
