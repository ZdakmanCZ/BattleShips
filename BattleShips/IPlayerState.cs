using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShips
{
    internal interface IPlayerState
    {
        bool Play(PlayingField field, Button[,] buttons, int j, int i);
        //void ChangeState(IPlayerState from, IPlayerState to);
    }
}
