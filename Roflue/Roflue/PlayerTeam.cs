using FF7_Temporary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static FF7_Temporary.EntityManager;
using static System.Formats.Asn1.AsnWriter;

namespace Roflue
{
    internal class PlayerTeam
    {
        public PlayerTeam() 
        {
            _fighterOnEntityDictionary = 0;

            EntityManager.GetInstance().CreateFighter("cheval lier", new Vector2(5,5), new Vector2(1, 1), ElementType.FIRE);
            EntityManager.GetInstance().CreateFighter("magichien", new Vector2(10,5), new Vector2(2, 2), ElementType.GROUND);



            //foreach (var entities in entitiesDictionary)
            //{
            //    if (entities.Key == entityType.FIGHTER) _fighterOnEntityDictionary++;
            //}

            //if (numberOfFighter != _fighterOnEntityDictionary) throw new Exception("Not create the same number ");
        }
        
        private Dictionary<entityType, Entity> entitiesDictionary = EntityManager.GetInstance().GetEntityDictionary();
        private int _fighterOnEntityDictionary;
        
        public void ChooseMove(int selectedMove)
        {
            throw new NotImplementedException();
        }

        public void OnGameOver()
        {
            throw new NotImplementedException();

        }
    }
}
