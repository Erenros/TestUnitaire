using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FF7_Temporary
{
    internal class GameState
    {
        public GameState()
        {
            _actualGameState = GState.MAINMENU;
        }
        public enum GState
        {
            MAINMENU,
            TEAMMENU,
            DUNGEON,
            FIGHT,
            EXIT
        }
        public GState _actualGameState
        {
            get; private set;
        }

        private readonly bool[,] _stateTransitions =
        {
                 // To: MAINMENU, TEAMMENU, DUNGEON, FIGHT, EXIT
    /* From MAINMENU */ { false,  false,     true,   false, true  },
    /* From TEAMMENU */ { true,  false,    true,    false,  true  },
    /* From DUNGEON */  { false,   true,     false,   true,  false  },
    /* From FIGHT */    { false,  true,     true,    false, false  },
    /* From EXIT */     { false,   false,     false,   false, false  }

        };
        public void ChangeState(GState toState)
        {
            if (toState == _actualGameState) return;

            //if (_stateTransitions[(int)_actualGameState, (int)toState] == false) throw new ArgumentException("Not expected behavior when changing state. Check _stateTransitions"); -> maybe too harsh ?
            if (_stateTransitions[(int)_actualGameState, (int)toState] == false) return;
            _actualGameState = toState;
        }
    }
}
