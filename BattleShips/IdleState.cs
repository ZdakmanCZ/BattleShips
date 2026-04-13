using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShips
{
    internal class IdleState : IPlayerState
    {
        //public void ChangeState(IPlayerState from, IPlayerState to)
        //{

        //}

        public bool Play(PlayingField field, Button[,] buttons, int j, int i) 
        {
            return true;
        }
    }
}
