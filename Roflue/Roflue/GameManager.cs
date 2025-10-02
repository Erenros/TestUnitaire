using ConsoleApp2;
using Roflue;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static Roflue.EntityManager;
using static System.Net.Mime.MediaTypeNames;

using GameConsole.MenusSystem;

namespace Roflue
{
    internal sealed class GameManager
    {
        public GameManager() { }

        private EntityManager _entityManager;
        private GameState _gameState;
        public int NumberOfDeath { get; private set; }

        public bool IsPlayerTurn { get; private set; }

        private Fighter _sorcerer;
        private Fighter _knight;
        private Fighter _ennemy;

        private Map _gamemap;
        private ImageParser _imageParser;
        private MapRenderer _maprenderer;
        private InputManager _inputManager;
        private MenuManager _menu;
        private Inventory _inventory;

        public Inventory GetInventoryRef() => _inventory;


        private static GameManager _instance;
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new GameManager();
                }
                return _instance;
            }
        }

        public void InitGame()
        {
            _entityManager = new EntityManager();
            _gameState = new GameState();
            _inventory = new Inventory();

            IsPlayerTurn = true;

            _sorcerer = _entityManager.GetSorcerer();
            _knight = _entityManager.GetKnight();
            _ennemy = _entityManager.GetEnnemy();

            _imageParser = new ImageParser();
            _inputManager = new InputManager();
            _gamemap = _imageParser.Parse(@"\..\..\..\Src\MapTest.png");

            int WindowWidth = 60;
            int WindowHeight = 30;

            _maprenderer = new MapRenderer(WindowWidth, WindowHeight, _gamemap, WindowWidth/4, WindowHeight/2);
            Console.SetWindowSize(WindowWidth, WindowHeight);
            Console.SetBufferSize(WindowWidth, WindowHeight);
            
            _menu = new MenuManager(menuHeight: 8);
            _menu.Open();
        }

        public void GameLoop()
        {
            _entityManager.CreateEntity(EntityManager.entityType.PLAYER, "a",
                _maprenderer.GetPlayerSpawnPoint(), new Vector2(1, 1));

            _entityManager.GetKnight().StatsManager.Heal(10f);

            _menu?.Open();

            while (_gameState.ActualGameState != GameState.GState.EXIT)
            {
                switch (_gameState.ActualGameState)
                {
                    case GameState.GState.EXPLORATION:
                        if (_menu == null || _menu.CurrentIndex == MenuManager.IndexMenu.MAIN)
                        {
                            Vector2 playerPos = _entityManager.GetPlayer().Pos;
                            _maprenderer.printgame(playerPos.X, playerPos.Y);
                        }
                        break;

                    case GameState.GState.MENU:
                        break;

                    case GameState.GState.FIGHT:
                        break;
                }
                _menu?.PumpOnce();

                if (_menu != null && _menu.IsOpen)
                {
                    if (_menu.CurrentIndex == MenuManager.IndexMenu.MAIN &&
                        _gameState.ActualGameState != GameState.GState.EXPLORATION)
                    {
                        _gameState.ChangeState(GameState.GState.EXPLORATION);
                    }
                    else if (_menu.CurrentIndex != MenuManager.IndexMenu.MAIN &&
                             _gameState.ActualGameState != GameState.GState.MENU)
                    {
                        _gameState.ChangeState(GameState.GState.MENU);
                    }
                }
                else
                {
                    if (_gameState.ActualGameState == GameState.GState.MENU)
                        _gameState.ChangeState(GameState.GState.EXPLORATION);
                }

                if (_menu == null || !_menu.IsOpen)
                {
                    string inputPlayer = Console.ReadLine();
                    if (_gameState.ActualGameState == GameState.GState.EXPLORATION)
                    {
                        //input exploration
                    }
                    else if (_gameState.ActualGameState == GameState.GState.FIGHT)
                    {
                        //input fight
                    }
                }
                else
                {
                    System.Threading.Thread.Sleep(10);
                }
            }
        }


        public void FinishTurn()
        {
            IsPlayerTurn = !IsPlayerTurn;
        }

        public void AddDeath()
        {
            NumberOfDeath++;

            if (NumberOfDeath >= EntityManager.GetInstance().FighterOnEntityDictionary)
                GameOver();
        }

        public void QuitGame()
        {
            _gameState.ChangeState(GameState.GState.EXIT);
        }

        public void GameOver()
        {
            _gameState.ChangeState(GameState.GState.EXPLORATION);
            _menu?.Open();
        }


        public void PlayerWin()
        {
            //_entityManager.GetSorcerer().StatsManager.AddStat(ActualStat.ACTUAL_HP, 10);
            //_entityManager.GetSorcerer().StatsManager.LevelUp();

            //sorcerer.SkillManager.UseSkill(sorcerer, _entityManager.GetEnnemy(), 0);
            //_sorcerer.SkillManager.LearnNewSkill(_sorcerer, 1);
            //_sorcerer.SkillManager.LearnNewSkill(_sorcerer, 2);
            //_sorcerer.SkillManager.LearnNewSkill(_sorcerer, 0);
            //_sorcerer.SkillManager.LearnNewSkill(_sorcerer, 3);
            //Console.WriteLine(_entityManager.GetEnnemy().StatsManager.GetActualStat(ActualStat.ACTUAL_HP));
            //_sorcerer.SkillManager.UseSkill(_sorcerer, _entityManager.GetEnnemy(), 3);
            //Console.WriteLine(_entityManager.GetEnnemy().StatsManager.GetActualStat(ActualStat.ACTUAL_HP));

            //_entityManager.GetSorcerer().StatsManager.Heal(10);
            //_gameState.ChangeState(GameState.GState.DUNGEON);
        }

        public void ResetGame()
        {
            IsPlayerTurn = true;

            _entityManager = new EntityManager();
            _sorcerer = _entityManager.GetSorcerer();
            _knight = _entityManager.GetKnight();
            _ennemy = _entityManager.GetEnnemy();

            var spawn = _maprenderer.GetPlayerSpawnPoint();
            _entityManager.CreateEntity(EntityManager.entityType.PLAYER, "a", spawn, new Vector2(1, 1));

            _inventory.InitInventoryAndItems();

            _gameState = new GameState();
            _menu?.SwitchMenu(MenuManager.IndexMenu.MAIN);
            _menu?.Open();

            Console.Clear();
        }

    }
}
