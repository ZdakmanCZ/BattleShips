
using BattleShips;

namespace Battleship
{
    internal class BattleState : IPlayerState
    {
        //public void ChangeState(IPlayerState from, IPlayerState to)
        //{
        //    throw new NotImplementedException();
        //}

        public bool Play(PlayingField field, Button[,] buttons, int j, int i)
        {
            // mam souradnice pole
            // podivam se jestli na danem policku je lod nebo neco jineho
            //TileType tileType = field.Tiles[j, i];
            Button button = buttons[j, i];

            switch (field.Tiles[j, i])
            {
                case TileType.Empty:
                    // netrefil jsem policko
                    field.Tiles[j, i] = TileType.Missed;
                    // dodelat: vizualizace trefeneho policka
                    button.BackColor = Color.Salmon;
                    // koncim tah
                    return true;

                case TileType.Hit:
                    // kliknul jsem na trefene policko: hraju dal
                    return false;

                case TileType.Ship:
                    // trefil jsem lod
                    field.Tiles[j, i] = TileType.Hit;
                    field.RegisterHitToShip(j, i);
                    // vizualizace
                    button.BackColor = Color.Orange;
                    // hraju dal
                    return false;

                case TileType.Missed:
                    return false;

                default:
                    throw new Exception($"Unhandled TileType {field.Tiles[j, i]} in BattleState.");
            }
        }
    }
}