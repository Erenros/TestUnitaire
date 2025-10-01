using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static Roflue.EntityManager;

namespace Roflue
{
    internal sealed class EntityManager
    {
        public enum entityType
        {
            PLAYER,
            SORCERER,
            KNIGHT,
            ENNEMI,
            PNJ,
            ITEM,
            PROPS
                //other object
        }

        private static EntityManager _instance;
        public static EntityManager GetInstance()
        {
            if (_instance == null)
            {
                _instance = new EntityManager();
            }
            return _instance;
        }

        private entityType _entityType;
        public entityType GetEntityType() => _entityType;
        public int _fighterOnEntityDictionary { get; set; }

        public EntityManager() 
        {
            _entityList = new Dictionary<entityType, Entity>();

            CreateKnight("cheval lier", new Vector2(5, 5), new Vector2(1, 1), ElementType.FIRE);
            CreateSorcerer("magichien", new Vector2(10, 5), new Vector2(2, 2), ElementType.GROUND);
        }

        private Dictionary<entityType, Entity> _entityList;

        public void CreateEntity(entityType entityTypeEnum, string name, Vector2 pos, Vector2 scale)
        {
            Entity newEntity = new Entity(_entityList.Count, name, pos, scale, entityTypeEnum);
            _entityList.Add(entityTypeEnum, newEntity);
            Console.WriteLine(newEntity.EntityType);
        }

        

        public void CreateKnight(string name, Vector2 pos, Vector2 scale, ElementType elementType)
        {
            entityType entityTypeEnum = entityType.KNIGHT;
            Entity newEntity = new Fighter(_entityList.Count, name, pos, scale, entityTypeEnum, elementType);

            _entityList.Add(entityTypeEnum, newEntity);
        }

        public void CreateSorcerer(string name, Vector2 pos, Vector2 scale, ElementType elementType)
        {
            entityType entityTypeEnum = entityType.SORCERER;
            Entity newEntity = new Fighter(_entityList.Count, name, pos, scale, entityTypeEnum, elementType);

            _entityList.Add(entityTypeEnum, newEntity);
        }

        public Dictionary<entityType, Entity> GetEntityDictionary() { return _entityList; }

        public Entity GetPlayer()
        {
            if (_entityList.TryGetValue(entityType.PLAYER, out var player))
            {
                return player;
            }
            return null;
        }

        public Fighter GetKnight()
        {
            if (_entityList.TryGetValue(entityType.KNIGHT, out var knight))
            {
                return (Fighter)knight;
            }
            return null;
        }

        public Fighter GetSorcerer()
        {
            if (_entityList.TryGetValue(entityType.SORCERER, out var sorcerer))
            {
                return (Fighter)sorcerer;
            }
            return null;
        }
    }
}
