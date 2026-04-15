namespace BattleShips
{
    /// <summary>
    /// Reprezentuje loï v herním poli
    /// </summary>
    internal class Ship
    {
        public ShipType Type { get; set; }
        public List<(int j, int i)> Positions { get; set; } = new();
        public HashSet<(int j, int i)> HitPositions { get; set; } = new();

        public Ship(ShipType type)
        {
            Type = type;
        }

        /// <summary>
        /// Vrací délku lodì
        /// </summary>
        public int Length => (int)Type;

        /// <summary>
        /// Vrací true, pokud je loï potopena
        /// </summary>
        public bool IsSunk => HitPositions.Count == Length;

        /// <summary>
        /// Vrací true, pokud je pozice souèástí této lodì
        /// </summary>
        public bool ContainsPosition(int j, int i)
        {
            return Positions.Contains((j, i));
        }

        /// <summary>
        /// Vrací true, pokud je pozice již zasažena
        /// </summary>
        public bool IsHit(int j, int i)
        {
            return HitPositions.Contains((j, i));
        }

        /// <summary>
        /// Zaznamenává zásah na loï
        /// </summary>
        public void RegisterHit(int j, int i)
        {
            if (ContainsPosition(j, i))
            {
                HitPositions.Add((j, i));
            }
        }
    }
}