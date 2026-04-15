using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShips
{
    internal class PlayingField
    {
        public PlayingField(int width, int height, BoardOwner owner)
        {
            Width = width;
            Height = height;

            Tiles = new TileType[Width, Height];
            Owner = owner;
            Ships = new List<Ship>();
        }

        ///chceme reprezentovat 2D pole, chceme hodnoty 0-3
        ///0 - prázdné pole
        ///1 - zasazene pole
        ///2 - lod
        ///3 - tipovane prazdne pole
        ///

        public TileType[,] Tiles { get; init; }
        public BoardOwner Owner { get; init; }
        public int Width { get; set; }
        public int Height { get; set; }
        public List<Ship> Ships { get; set; }

        /// <summary>
        /// Vrací počet potopených lodí
        /// </summary>
        public int SunkenShipsCount => Ships.Count(s => s.IsSunk);

        /// <summary>
        /// Vrací true, pokud jsou všechny lodě potopeny
        /// </summary>
        public bool AllShipsSunk => Ships.All(s => s.IsSunk);

        /// <summary>
        /// Zaznamenává zásah na loď na daných souřadnicích
        /// </summary>
        public void RegisterHitToShip(int j, int i)
        {
            foreach (var ship in Ships)
            {
                if (ship.ContainsPosition(j, i))
                {
                    ship.RegisterHit(j, i);
                    break;
                }
            }
        }

        /// <summary>
        /// Zjistí, zda je loď na daných souřadnicích potopena
        /// </summary>
        public bool IsShipSunk(int j, int i)
        {
            foreach (var ship in Ships)
            {
                if (ship.ContainsPosition(j, i))
                {
                    return ship.IsSunk;
                }
            }
            return false;
        }
    }

    public enum TileType
    {
        Empty, Hit, Ship, Missed
    }

    public enum BoardOwner
    {
        Human, Computer
    }

    public enum ShipType
    {
        Destroyer = 2,
        Submarine = 3,
        Cruiser = 3,
        Battleship = 4,
        Carrier = 5
    }
}
