

using BattleShips;

namespace Battleship
{
    internal class Player
    {
        public IPlayerState PlayerState { get; set; }

        public Player(IPlayerState playerState)
        {
            PlayerState = playerState;
        }

        internal void ChangeState(IPlayerState newState)
        {
            PlayerState = newState;
        }

        internal bool Play(PlayingField PlayerField, Button[,] PlayerButtons, int j, int i)
        {
            var finished = PlayerState.Play(PlayerField, PlayerButtons, j, i);
            return finished;
        }
    }
}