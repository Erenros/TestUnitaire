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
        private MapManager _mapmanager;
        private InputManager _inputManager;
        private MenuManager _menuManager;
        private Inventory _inventory;
        private MusicManager _musicManager;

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

        public void InitGame(bool testing)
        {
            _entityManager = EntityManager.GetInstance();
            _gameState = new GameState();
            _inventory = new Inventory();

            IsPlayerTurn = true;

            _sorcerer = _entityManager.GetSorcerer();

            //Exemple, test pour voir si les skills sont bien appris
            _sorcerer.SkillManager.LearnNewSkill(_sorcerer, 0);
            _sorcerer.SkillManager.LearnNewSkill(_sorcerer, 1);
            _sorcerer.SkillManager.LearnNewSkill(_sorcerer, 2);
            _sorcerer.SkillManager.LearnNewSkill(_sorcerer, 3);


            _knight = _entityManager.GetKnight();
            _ennemy = _entityManager.GetEnnemy();

            _imageParser = new ImageParser();
            _inputManager = new InputManager();

            _musicManager = new MusicManager();

            NumberOfDeath = 0;

            System.Console.OutputEncoding = System.Text.Encoding.UTF8;

            _gamemap = null;

            if (!testing)
            {
                _gamemap = _imageParser.Parse(@"\..\..\..\Src\MapTest.png");

                int WindowWidth = 60;
                int WindowHeight = 30;

                _mapmanager = new MapManager(WindowWidth, WindowHeight, _gamemap, WindowWidth / 4, WindowHeight / 2);
                Console.SetWindowSize(WindowWidth, WindowHeight);
                Console.SetBufferSize(WindowWidth, WindowHeight);


                Console.CursorVisible = false;



                _menuManager = new MenuManager(menuHeight: 8);
                _menuManager.Open();
                InitInventoryAndItems();
            }

            List<Vector2> ennemyspawnpoints = _mapmanager.GetEnnemySpawnPoints();
            _entityManager.GetEnnemy().Pos = ennemyspawnpoints[0];

            Fighter sorcerer = _entityManager.GetSorcerer();

            _entityManager.CreateEntity(EntityManager.entityType.PLAYER, "a", _mapmanager.GetPlayerSpawnPoint(), new Vector2(1, 1));

            _entityManager.GetKnight().StatsManager.Heal(10f);

            _gameState.ChangeState(GameState.GState.EXPLORATION);
        }

        public void GameLoop()
        {
            string inputPlayer;
            Entity Player = _entityManager.GetPlayer();
            Entity Ennemy = _entityManager.GetEnnemy();

            while (_gameState.ActualGameState != GameState.GState.EXIT)
            {
                _musicManager.LoopMusic();
                if (_menuManager != null && _menuManager.IsOpen)
                {
                    if (_menuManager.CurrentIndex == MenuManager.IndexMenu.MAIN && _gameState.ActualGameState != GameState.GState.EXPLORATION && _gameState.ActualGameState != GameState.GState.FIGHT)
                    {
                        _gameState.ChangeState(GameState.GState.EXPLORATION);
                    }
                    else if (_menuManager.CurrentIndex != MenuManager.IndexMenu.MAIN && _gameState.ActualGameState != GameState.GState.MENU)
                    {
                        _gameState.ChangeState(GameState.GState.MENU);
                    }
                }


                switch (_gameState.ActualGameState)
                {
                    case GameState.GState.EXPLORATION:

                        Player.Pos += _inputManager.moveInputs;
                        Ennemy.Pos = _entityManager.GetEnnemy().Pos; //Update ennmy pos
                        if (_mapmanager.HitWall(Player.Pos))
                        {
                            Player.Pos -= _inputManager.moveInputs;
                        }
                        if(Player.Pos == Ennemy.Pos)
                        {
                            _gameState.ChangeState(GameState.GState.FIGHT);
                            break;
                        }
                        _mapmanager.printmap(Player.Pos, Ennemy.Pos);

                        break;

                    case GameState.GState.MENU:
                        break;

                    case GameState.GState.FIGHT:

                        Console.Clear();
                        Console.Write("⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢀⣀⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢀⡠⠤⠒⠒⠈⠉⠉⠉⠉⠉⠐⠒⠢⠤⣀⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⢀⣤⠖⠊⠉⠉⠉⠉⠙⠲⣄⠂⠂⠂⠌⠂⠂⠂⠂⠂⠂⠂⠂⣠⠞⠉⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠙⠢⣄⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⢰⡟⠂⠂⠂⠂⠂⠂⠂⠂⠂⠸⣧⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣼⠁⠂⣀⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠘⣆⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⢻⡇⠂⠂⠂⠂⠂⠂⠂⠂⠂⢠⡿⠂⠂⠂⠂⠂⠂⠂⠂⠂⢸⡇⠂⠂⣴⣟⣷⣤⡀⠂⠂⠂⠂⠂⠂⠂⠂⠂⣀⣤⡄⠂⠂⢸⡆⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⢀⡼⠟⠂⠄⠂⠂⠂⠂⠂⠂⠂⠉⠻⢦⣀⠂⠂⠂⠂⠂⠂⠂⠘⣇⠂⠸⣟⣟⣟⣟⣟⣷⠂⠂⠂⠌⢤⣴⣾⣟⣟⣟⣟⠄⠂⣸⠁⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⣸⠋⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠉⠳⢦⣀⠂⠂⠂⠂⣴⠉⠂⠂⠉⠛⠛⠛⠛⠁⢠⣴⣧⡀⠘⠿⣟⣟⣟⠿⠛⠂⣰⠃⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⢿⡀⠂⠂⠂⠂⠂⠂⠂⠂⠂⡀⠂⠂⠂⠂⠂⠂⠂⠉⠳⢦⣄⠂⠙⠲⠤⣤⢤⡀⠂⠂⣀⠂⠉⠁⠙⠃⠂⠂⠂⠂⠂⠂⠂⠂⣸⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠈⠻⢦⣄⣀⣀⣀⣀⣤⡴⠿⠷⣦⣄⡀⠂⠂⠂⠂⠂⠂⠂⠉⠓⢦⣤⡒⢻⠂⢹⣴⣟⣤⣀⣠⣏⣉⣉⣼⣷⠂⡔⢒⣶⠚⠋⡹⠒⠤⠤⠤⢤⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠈⠉⠉⠁⠂⠂⠂⠂⠂⠈⠙⠳⢦⣄⡀⠂⠂⠂⠂⠂⠂⠈⠙⠿⣄⢸⣟⡿⢿⣟⣟⣟⣟⣟⣟⣟⡟⠂⡼⠉⡦⠚⠓⠒⢦⡠⠆⠈⢧⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠁⠂⠂⠂⠂⠂⣀⡤⠶⠒⠛⢛⣟⣟⣶⣤⣀⡀⠂⠂⠂⠂⣸⣇⣙⠠⠤⣁⣉⣉⣉⣇⠠⠋⢀⠜⣠⠜⣅⠂⠂⠂⠂⠐⠄⠂⠂⠳⡀⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠁⠂⠂⠂⠂⢀⣏⠂⠂⢠⡞⠉⠂⠈⠙⠛⠿⠿⢶⣤⣴⣞⠉⠂⠈⠻⣤⣤⣤⣤⣤⢤⣤⣶⠿⠟⠉⣠⠏⠂⠂⠂⣀⠠⠘⠂⠂⠂⠳⡀\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣾⠂⠂⠂⣺⠧⠂⠂⠂⠂⠂⠂⠂⠂⠈⡇⠈⣷⠌⠂⠐⣟⣀⣤⡇⠂⢠⢤⣤⣤⠴⠊⢹⠌⢀⣀⠸⠥⣤⠆⠂⡂⠂⠂⢣\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢿⡀⠂⢸⠂⠂⠂⠈⠉⠑⠒⠢⠤⢤⡾⠤⣶⠁⠂⠂⣰⣏⣁⠴⣀⣀⠮⣤⠤⢤⠤⠊⠉⠁⠂⠂⠂⢠⠷⣑⠤⣀⣂⠤⠚\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣟⢀⡞⠓⠂⠤⣀⣀⠂⠂⠂⠂⣠⠃⣀⠿⠛⠒⠻⢵⣺⡓⠂⠌⣺⠤⡺⠛⠁⠂⠂⠂⠂⠂⠂⢀⠎⠂⠂⠉⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⡀⠄⠂⠂⠂⠛⢾⣦⣀⠂⠂⠂⠂⠉⠉⠉⡿⢉⡽⢿⠂⠌⢰⣶⢤⣈⠠⠬⢤⠗⠊⠂⠂⠂⠂⠂⠂⠂⡠⠔⠁⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠁⢀⠠⠐⠂⠂⠂⠂⠈⠉⠙⠛⠲⠶⠶⠶⠞⠛⠋⡤⠋⠉⠢⢄⡉⠢⠬⡷⠒⠁⠂⠂⠂⠂⠂⠂⢀⢴⠈⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠌⠈⠂⠂⠂⠂⠂⠠⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⡤⠋⠂⢀⡴⠒⠙⢤⠝⠉⠂⠂⠂⠂⠂⠂⢀⠤⢮⡁⠂⠙⠢⣀⠂⠂⠂⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⡞⠉⠂⠂⢠⡋⠂⡠⠊⠁⠂⠂⠂⠂⠂⠂⡠⠐⠁⠂⠂⠙⢦⡀⠂⠈⠓⠢⢄⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢀⡄⠂⠂⠯⡑⠂⠒⡩⠟⠁⠂⠂⠂⠂⠂⠂⡀⠔⠁⠂⠂⠂⠂⠂⠂⣐⣅⡀⢀⢀⡀⢼⡄⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢰⠁⠘⢄⠂⠂⢈⠡⠊⠂⠂⠂⠂⠂⠂⢀⠄⠊⠂⠂⠂⠂⢰⡮⣷⣄⠘⣫⡮⣧⠂⠂⠂⠈⠁⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠑⢄⡀⠁⠲⣁⠤⠄⢠⠂⠂⢀⠠⠊⠂⠂⠂⠂⠰⣫⣶⣄⠻⡮⡮⣆⠘⣫⡮⣇⠂⣴⡮⣷⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣀⣤⣴⣶⣶⣮⣦⣄⠂⠑⠢⢇⡠⠐⠁⠂⠂⠂⠂⠂⣶⣦⣌⡛⢿⣫⣾⣟⣟⣷⡮⡮⣫⣶⣫⡮⡏⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣠⣾⡮⡮⡮⡮⣟⣫⡮⣫⣟⡖⠤⢀⠈⠐⠂⠠⡤⠂⠂⠂⠂⠙⠻⢿⣫⡮⡮⡮⡮⡮⣟⣫⡮⡮⡮⣫⠇⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⣠⣶⣾⣫⡮⣫⣫⡮⣫⣟⣟⣿⣫⠟⠁⠂⠂⠈⠁⠂⠁⠂⠂⠂⠂⠂⠂⠂⠂⠻⡮⡮⡮⡮⡮⠿⢟⣛⣛⣛⡣⠂⠂⠂⠂⠂⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⣀⣤⣴⣾⡮⡮⡮⡮⣟⣟⣟⣿⣟⡿⠛⠛⠁⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠈⠙⢻⢋⣠⣾⠋⠉⠁⢕⠙⢦⡀⠂⠂⠂⠂\r\n⠂⠂⠂⠂⢀⣤⣶⣭⣥⣤⣍⡉⠛⢿⡮⡮⣫⡿⠿⠋⠁⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠈⢿⣟⣫⣧⢕⢕⢕⢕⢕⠙⠢⡀⠂⠂\r\n⠂⠂⠂⠂⣤⣛⣉⣉⡉⠛⠻⢿⣷⣄⣼⡿⠋⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢿⣿⣟⠷⠶⣒⣋⣭⣭⣭⣭⣢⠂\r\n⠂⠂⢀⠔⠈⠂⠂⠂⠈⠙⠢⣄⢻⣿⣿⠇⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢻⡏⣠⣶⣟⣫⡮⡮⡮⡮⣫⣏⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⢀⠽⠚⠉⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠛⠻⣫⡿⠋⠉⠂⠂⠂⠈⠻⠂\r\n⠂⠂⠂⠂⠂⠂⠂⠂⢀⠔⠁⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠂⠉⢃⠂⠂⠂⠂⠂⠂⠂⠁");
                        
                        break;
                }

                _inputManager.HandleInput(_gameState.ActualGameState, _menuManager);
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
            _menuManager?.Open();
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
            _entityManager = EntityManager.GetInstance();

            var spawn = _mapmanager.GetPlayerSpawnPoint();
            var player = _entityManager.GetPlayer();
            if (player == null)
            {
                _entityManager.CreateEntity(EntityManager.entityType.PLAYER, "Player", spawn, new Vector2(1, 1));
            }
            else
            {
                player.Pos = spawn;
                player.Scale = new Vector2(1, 1);
            }

            _sorcerer = _entityManager.GetSorcerer();
            _knight = _entityManager.GetKnight();
            _ennemy = _entityManager.GetEnnemy();

            if (_sorcerer != null)
            {
                _sorcerer.StatsManager.InitStatByEntityType(EntityManager.entityType.SORCERER);
                _sorcerer.ListLearnedSkill.Clear();
                _sorcerer.SkillManager.LearnNewSkill(_sorcerer, 0);
            }
            if (_knight != null)
            {
                _knight.StatsManager.InitStatByEntityType(EntityManager.entityType.KNIGHT);
                _knight.ListLearnedSkill.Clear();

            }
            if (_ennemy != null)
            {
                _ennemy.StatsManager.InitStatByEntityType(EntityManager.entityType.ENNEMY);
                _ennemy.ListLearnedSkill.Clear();

            }

            _inventory.InitInventoryAndItems();

            _gameState = new GameState();
            IsPlayerTurn = true;

            _menuManager?.SwitchMenu(MenuManager.IndexMenu.MAIN);
            _menuManager?.Open();

            Console.Clear();
        }

    }
}
