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

            EntityManager.GetInstance().CreateKnight("cheval lier", new Vector2(5,5), new Vector2(1, 1), ElementType.FIRE);
            EntityManager.GetInstance().CreateSorcerer("magichien", new Vector2(10,5), new Vector2(2, 2), ElementType.GROUND);
        }
        
        private Dictionary<entityType, Entity> entitiesDictionary = EntityManager.GetInstance().GetEntityDictionary();
        private int _fighterOnEntityDictionary;
        
        public void ChooseMove(int selectedMove)
        {
            //an event on Menu call this function
            throw new NotImplementedException();
        }
    }
}
