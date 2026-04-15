using BattleShips;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battleship
{
    internal class ShipPlacingState : IPlayerState
    {
        // vytvorim pole vsech hodnot ve vyctovem typu ShipType
        // tim dostanu vsechny lode k umisteni
        private int _shipIndex = 0;
        public bool _isHorizontal = true; // výchozí orientace: vodorovně
        public ShipType[] Ships { get; set; } = Enum.GetValues<ShipType>();

        private Ship _currentShip; // Pomocná proměnná pro uchování aktuální lodě

        //public void ChangeState(IPlayerState from, IPlayerState to)
        //{
        //    throw new NotImplementedException();
        //}

        public bool Play(PlayingField field, Button[,] buttons, int j, int i)
        {
            var ship = Ships[_shipIndex];
            PlacePlayerShip(ship, buttons, field, new Point(j, i), _isHorizontal);

            if (_shipIndex >= Ships.Length)
            {
                // dosly lode => vracim true
                return true;
            }

            return false;
        }

        private void PlacePlayerShip(ShipType ship, Button[,] buttons, PlayingField field,
            Point point, bool horizontalPlacement)
        {
            var length = (int)ship;

            // 1) podivam se, jestli se lod vleze
            /// delka lodi se musi vlezt na herni pole
            /// sirku herniho pole najdeme v  HumanPlayerField.Width, vysku v HumanPlayerField.Height
            /// indexy radkove, sloupcove mame ulozene v point.X, point.Y
            /// pokud se lod nevleze smerem doprava, podivam se jeste smerem doleva

            if (horizontalPlacement)
            {
                var xMaxIndex = point.X + length - 1;
                if (xMaxIndex >= field.Width)
                {
                    var overflow = field.Width - xMaxIndex - 1;
                    if (overflow < 0 && (point.X + overflow) > 0)
                    {
                        point = new Point(point.X + overflow, point.Y);
                    }
                    else
                    {
                        return;
                    }
                }

                /// vsechna pole na ktera davam lod musi byt prazdna
                for (int i = 0; i < length; i++)
                {
                    if (field.Tiles[point.X + i, point.Y] != TileType.Empty)
                        return;
                }

                // 2) vytvorim a zapisu data
                _currentShip = new Ship(ship);
                for (int i = 0; i < length; i++)
                {
                    field.Tiles[point.X + i, point.Y] = TileType.Ship;
                    _currentShip.Positions.Add((point.X + i, point.Y));
                    // 3) zvizualizuju lod na tlacitkach
                    buttons[point.X + i, point.Y].BackColor = Color.Black;
                }
                field.Ships.Add(_currentShip);
            }
            else
            {
                var yMaxIndex = point.Y + length - 1;
                if (yMaxIndex >= field.Height)
                {
                    var overflow = field.Height - yMaxIndex - 1;
                    if (overflow < 0 && (point.Y + overflow) > 0)
                    {
                        point = new Point(point.X, point.Y + overflow);
                    }
                    else
                    {
                        return;
                    }
                }

                /// vsechna pole na ktera davam lod musi byt prazdna
                for (int i = 0; i < length; i++)
                {
                    if (field.Tiles[point.X, point.Y + i] != TileType.Empty)
                        return;
                }

                // 2) vytvorim a zapisu data
                _currentShip = new Ship(ship);
                for (int i = 0; i < length; i++)
                {
                    field.Tiles[point.X, point.Y + i] = TileType.Ship;
                    _currentShip.Positions.Add((point.X, point.Y + i));
                    // 3) zvizualizuju lod na tlacitkach
                    buttons[point.X, point.Y + i].BackColor = Color.Black;
                }
                field.Ships.Add(_currentShip);
            }
            _shipIndex++;
        }
    }
}
