using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static FF7_Temporary.EntityManager;

namespace FF7_Temporary
{
    internal class Entity
    {
        public Entity(int id, string name, Vector2 pos, Vector2 scale, entityType entityType)
        {
            ID = id;
            Name = name;
            Pos = pos;
            Scale = scale;
            EntityType = entityType;

            DefineSymbol(entityType);
        }

        
        public int ID { get; }             
        public string Name { get; }        
        public Vector2 Pos { get; set; } 
        public Vector2 Scale { get; set; } 
        public entityType EntityType { get; }
        private char _symbol;

        public char Symbol => _symbol;

        private void DefineSymbol(entityType entityType)
        {
            switch (entityType)
            {
                case (EntityManager.entityType.PLAYER):
                    _symbol = 'P';
                    break;
                case (EntityManager.entityType.ENNEMI):
                    _symbol = 'E';
                    break;
                case (EntityManager.entityType.ITEM):
                    _symbol = 'I';
                    break;
                case (EntityManager.entityType.PROPS):
                    _symbol = 'O';
                    break;
                case (EntityManager.entityType.PNJ):
                    _symbol = 'P';
                    break;
                default:
                    _symbol = ' ';
                    break;
            }
        }
    }
}
