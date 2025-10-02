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
            _entityManager = new EntityManager();
            _gameState = new GameState();
            IsPlayerTurn = true;

            _sorcerer = _entityManager.GetSorcerer();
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

        private void InitInventoryAndItems()
        {
            _inventory = new Inventory();

            var allItems = new List<Item>
            {
                new Item(
                    id: 100,
                    name: "Potion de Soin",
                    pos: new Vector2(0, 0),
                    valeur: 20,
                    type: ItemUsageType.BONUS,
                    description: "Récupère 20 HP"
                ),
                new Item(
                    id: 101,
                    name: "Potion de Force",
                    pos: new Vector2(0, 0),
                    valeur: 20,
                    type: ItemUsageType.BONUS,
                    description: "Gagne 20 de Force"
                ),
                new Item(
                    id: 102,
                    name: "Potion de Ralentissement",
                    pos: new Vector2(0, 0),
                    valeur: 20,
                    type: ItemUsageType.MALUS,
                    description: "Perd 20 Vitesse (ennemis)"
                ),
                new Item(
                    id: 103,
                    name: "Artefact Maudit",
                    pos: new Vector2(0, 0),
                    valeur: 0,
                    type: ItemUsageType.CONSOMMABLE,
                    description: "Met les HP de l’adversaire à 0"
                ),
                new Item(
                    id: 104,
                    name: "Clef en Fer",
                    pos: new Vector2(0, 0),
                    valeur: 0,
                    type: ItemUsageType.RESSOURCE,
                    description: "Ouvre une porte"
                ),
            };

            _inventory.RegisterAllItems(allItems);

            _inventory.RestoreQuantitiesByName(new Dictionary<string, int>
            {
                ["Potion de Soin"] = 20,
                ["Potion de Force"] = 5,
                ["Potion de Ralentissement"] = 5,
                ["Artefact Maudit"] = 1,
                ["Clef en Fer"] = 3,
            });
        }

        public void ResetGame()
        {
            IsPlayerTurn = true;

            _entityManager = new EntityManager();
            _sorcerer = _entityManager.GetSorcerer();
            _knight = _entityManager.GetKnight();
            _ennemy = _entityManager.GetEnnemy();

            var spawn = _mapmanager.GetPlayerSpawnPoint();
            _entityManager.CreateEntity(EntityManager.entityType.PLAYER, "a", spawn, new Vector2(1, 1));


            InitInventoryAndItems();

            _gameState = new GameState();
            _menuManager?.SwitchMenu(MenuManager.IndexMenu.MAIN);
            _menuManager?.Open();

            Console.Clear();
        }

    }
}
