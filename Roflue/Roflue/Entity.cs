using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static Roflue.EntityManager;

namespace Roflue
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
        }

        
        public int ID { get; }             
        public string Name { get; }        
        public Vector2 Pos { get; set; } 
        public Vector2 Scale { get; set; } 
        public entityType EntityType { get; }

        public bool IsActive { get; private set; } = true;
        public void Deactivate() => IsActive = false;
        public void Activate() => IsActive = true;
    }
}
