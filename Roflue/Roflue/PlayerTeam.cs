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
            _playerFighters = new List<Fighter>();
            numberOfFighter = 2;

            for (int i = 0; i < numberOfFighter; i++)
            {
                _playerFighters.Add(new Fighter(0, "fighter " + i, new Vector2(2, 2), new Vector2(1, 1), entityType.PLAYER, ElementType.FIRE));
            }
        }
        
        private int numberOfFighter;
        public List<Fighter> _playerFighters { get; private set; }

        public void SpawnCharacter()
        {
            throw new NotImplementedException();
        }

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
