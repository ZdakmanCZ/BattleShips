using BattleShips;
using System.Collections.Generic;

namespace Battleship
{
    /// <summary>
    /// Logika pro poèítaèového hráèe
    /// </summary>
    internal class ComputerAI
    {
        private readonly PlayingField _opponentField;
        private readonly int _width;
        private readonly int _height;

        // Smìry: (j, i) - nahoru, dolù, vlevo, vpravo
        private static readonly (int, int)[] Directions = new[]
        {
            (-1, 0),  // nahoru
            (1, 0),   // dolù
            (0, -1),  // vlevo
            (0, 1)    // vpravo
        };

        // Poslední trefné políèko
        private (int j, int i)? _lastHit;

        // Pokud máme dva zásahy za sebou, pamatujeme si smìr
        private (int j, int i)? _firstHit;
        private int _currentDirection = -1; // index do Directions pole

        public ComputerAI(PlayingField opponentField)
        {
            _opponentField = opponentField;
            _width = opponentField.Width;
            _height = opponentField.Height;
        }

        /// <summary>
        /// Vrací souøadnice [j, i] pro další tah poèítaèe
        /// </summary>
        public (int j, int i) GetNextMove()
        {
            // Pokud jsme zasáhli loï a máme ??????lení, pokraèujeme v øadì
            if (_firstHit.HasValue && _currentDirection >= 0)
            {
                var nextMove = TryExtendInDirection();
                if (nextMove.HasValue)
                    return nextMove.Value;
            }

            // Pokud jsme zasáhli jedno políèko, zkusíme sousední
            if (_lastHit.HasValue && !_firstHit.HasValue)
            {
                var nextMove = TryHitAdjacent();
                if (nextMove.HasValue)
                    return nextMove.Value;
            }

            // Jinak tipujeme náhodnì
            return GetRandomMove();
        }

        /// <summary>
        /// Zaznamenává výsledek posledního tahu
        /// </summary>
        public void RegisterMove(int j, int i, bool isHit)
        {
            if (isHit)
            {
                // Pokud jsme již mìli zásah a nyní máme druhý za sebou
                if (_lastHit.HasValue && _firstHit == null)
                {
                    _firstHit = _lastHit;
                    // Zjistíme smìr mezi prvním a druhým zásahem
                    var (j1, i1) = _firstHit.Value;
                    _currentDirection = DetermineDirection(j1, i1, j, i);
                }

                _lastHit = (j, i);
            }
            // Když mineme, nic neresettujeme - AI si pamatuje poslední zásah
            // a bude se snažit zkusit okolní políèka
        }

        /// <summary>
        /// Resetuje stav AI (napø. když je loï potopena)
        /// </summary>
        public void ResetOnShipSunk()
        {
            _lastHit = null;
            _firstHit = null;
            _currentDirection = -1;
        }

        private (int j, int i)? TryExtendInDirection()
        {
            if (!_lastHit.HasValue || _currentDirection < 0)
                return null;

            var (dj, di) = Directions[_currentDirection];
            var (j, i) = _lastHit.Value;

            // Pokusíme se jít v aktuálním smìru
            int nextJ = j + dj;
            int nextI = i + di;

            if (IsValidMove(nextJ, nextI))
                return (nextJ, nextI);

            // Jinak zkusíme opaèný smìr
            int oppositeJ = _firstHit.Value.j - dj;
            int oppositeI = _firstHit.Value.i - di;

            if (IsValidMove(oppositeJ, oppositeI))
                return (oppositeJ, oppositeI);

            return null;
        }

        private (int j, int i)? TryHitAdjacent()
        {
            if (!_lastHit.HasValue)
                return null;

            var (j, i) = _lastHit.Value;

            // Zkusíme všechny ètyøi sousední políèka
            foreach (var (dj, di) in Directions)
            {
                int nextJ = j + dj;
                int nextI = i + di;

                if (IsValidMove(nextJ, nextI))
                    return (nextJ, nextI);
            }

            return null;
        }

        private (int j, int i) GetRandomMove()
        {
            Random random = new Random();

            while (true)
            {
                int j = random.Next(_height);
                int i = random.Next(_width);

                if (IsValidMove(j, i))
                    return (j, i);
            }
        }

        private bool IsValidMove(int j, int i)
        {
            // Kontrola hranic
            if (j < 0 || j >= _height || i < 0 || i >= _width)
                return false;

            // Lze tipovat jen na políèka, která nebyla dosud zkoušena
            // (tj. nejsou Hit ani Missed)
            TileType tile = _opponentField.Tiles[j, i];
            return tile != TileType.Hit && tile != TileType.Missed;
        }

        private int DetermineDirection(int j1, int i1, int j2, int i2)
        {
            int dj = j2 - j1;
            int di = i2 - i1;

            for (int idx = 0; idx < Directions.Length; idx++)
            {
                if (Directions[idx].Item1 == dj && Directions[idx].Item2 == di)
                    return idx;
            }

            return -1;
        }
    }
}
