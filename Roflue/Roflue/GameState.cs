using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Roflue
{
    internal class GameState
    {
        public GameState()
        {
            ActualGameState = GState.EXPLORATION;
        }
        public enum GState
        {
            EXPLORATION,
            MENU,
            FIGHT,
            EXIT
        }

        public GState ActualGameState
        {
            get; private set;
        }

        private static readonly bool[,] _allow =
        {
            // to:          EXPLORATION,     MENU,   FIGHT,   EXIT
            /* EXPLORATION */ { true,        true,   true,    true  },
            /* MENU        */ { true,        true,   true,    true  },
            /* FIGHT       */ { true,        true,   true,    true  },
            /* EXIT        */ { false,       false,  false,    true  }
    };

        public void ChangeState(GState toState)
        {
            if (toState == ActualGameState) return;
            if (_allow[(int)ActualGameState, (int)toState])
                ActualGameState = toState;
                
        }
    }
}
