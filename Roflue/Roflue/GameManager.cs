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
using static FF7_Temporary.EntityManager;
using static System.Net.Mime.MediaTypeNames;

using GameConsole.MenusSystem;


namespace FF7_Temporary
{
    public sealed class GameManager
    {
        
        public GameManager()
        {
            if (_instance != null)
            {
                //destroy this
            }
        }

        EntityManager _entityManager;
        Grid _grid;
        GameState _gameState;
        Map _gamemap;
        ImageParser _imageParser;
        MapRenderer _maprenderer;
        InputManager _inputManager;

        //Modif Julien
        MenuManager _menu;
        Inventory _inventory;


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
            _imageParser = new ImageParser();
            _inputManager = new InputManager();
            _gamemap = _imageParser.Parse(@"\..\..\..\Src\MapTest.png");

            int WindowWidth = 60;
            int WindowHeight = 30;

            _maprenderer = new MapRenderer(WindowWidth, WindowHeight, _gamemap, WindowWidth/4, WindowHeight/2);
            Console.SetWindowSize(WindowWidth, WindowHeight);
            Console.SetBufferSize(WindowWidth, WindowHeight);


            //Modif Julien
            // --- MENU (9 lignes en bas) ---
            _menu = new MenuManager(menuHeight: 8);
            _menu.Open();
            InitInventoryAndItems();


        }


        // Julien: Modification du GameLoop pour intégrer le Menu
        public void GameLoop()
        {
            _entityManager.CreateEntity(EntityManager.entityType.PLAYER, "a", _maprenderer.GetPlayerSpawnPoint(), new Vector2(1, 1));
            _entityManager.CreateEntity(EntityManager.entityType.ENNEMI, "b", new Vector2(1, 1), new Vector2(2, 2));

            string inputPlayer;

            while (_gameState._actualGameState != GameState.GState.EXIT)
            {
                // Map visible uniquement si le Menu PRINCIPAL est actif.
                if (_menu == null || _menu.CurrentIndex == MenuManager.IndexMenu.Principal)
                {
                    Vector2 playerPos = _entityManager.GetPlayer().Pos;
                    _maprenderer.printgame(playerPos.X, playerPos.Y);
                }

                // --- INPUT MENU (non bloquant) ---
                _menu?.PumpOnce();

                if (_menu == null || !_menu.IsOpen)
                {
                    inputPlayer = Console.ReadLine();
                }
                else
                {
                    System.Threading.Thread.Sleep(10);
                }
            }
        }



        public void QuitGame()
        {
        }

        public void GameOver()
        {
        }


        //Ajout Julien: Initialisation de l'inventaire et des items
        private void InitInventoryAndItems()
        {
            _inventory = new Inventory();

            // Construction de la liste des items connus du jeu (BD des items)
            var allItems = new List<Item>
    {
        new Item(
            id: 100,
            name: "Potion de Soin",
            pos: new Vector2(0, 0),
            valeur: 20,
            type: ItemUsageType.Bonus,
            description: "Récupère 20 HP"
        ),
        new Item(
            id: 101,
            name: "Potion de Force",
            pos: new Vector2(0, 0),
            valeur: 20,
            type: ItemUsageType.Bonus,
            description: "Gagne 20 de Force"
        ),
        new Item(
            id: 102,
            name: "Potion de Ralentissement",
            pos: new Vector2(0, 0),
            valeur: 20,
            type: ItemUsageType.Malus,
            description: "Perd 20 Vitesse (ennemis)"
        ),
        new Item(
            id: 103,
            name: "Artefact Maudit",
            pos: new Vector2(0, 0),
            valeur: 0,
            type: ItemUsageType.Consommable,
            description: "Met les HP de l’adversaire à 0"
        ),
        new Item(
            id: 104,
            name: "Clef en Fer",
            pos: new Vector2(0, 0),
            valeur: 0,
            type: ItemUsageType.Ressource,
            description: "Ouvre une porte"
        ),
    };

            _inventory.RegisterAllItems(allItems);

            // Définir l'état de départ de l'inventaire (quantités initiales)
            _inventory.RestoreQuantitiesByName(new Dictionary<string, int>
            {
                ["Potion de Soin"] = 20,
                ["Potion de Force"] = 5,
                ["Potion de Ralentissement"] = 5,
                ["Artefact Maudit"] = 1,
                ["Clef en Fer"] = 3,
            });
        }

        public Inventory GetInventoryRef() => _inventory;

    }
}
