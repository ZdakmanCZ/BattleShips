using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShips
{
    public class ComputerPlayer
    {
        private readonly HashSet<(int j, int i)> _alreadyShot = new();
        private readonly Queue<(int j, int i)> _targetQueue = new();
        private readonly Random _rnd;
        private readonly int _width;
        private readonly int _height;

        public ComputerPlayer(int width, int height, Random rnd)
        {
            _width = width;
            _height = height;
            _rnd = rnd;
        }

        public (int j, int i) GetNextShot()
        {
            while (_targetQueue.Count > 0)
            {
                var candidate = _targetQueue.Dequeue();
                if (!_alreadyShot.Contains(candidate) && IsInBounds(candidate))
                    return candidate;
            }

            int j, i;
            do
            {
                j = _rnd.Next(_width);
                i = _rnd.Next(_height);
            } while (_alreadyShot.Contains((j, i)));

            return (j, i);
        }

        public void RegisterShot(int j, int i, bool wasHit)
        {
            _alreadyShot.Add((j, i));

            if (wasHit)
            {
                EnqueueIfValid(j - 1, i);
                EnqueueIfValid(j + 1, i);
                EnqueueIfValid(j, i - 1);
                EnqueueIfValid(j, i + 1);
            }
        }

        private void EnqueueIfValid(int j, int i)
        {
            if (IsInBounds((j, i)) && !_alreadyShot.Contains((j, i)))
                _targetQueue.Enqueue((j, i));
        }

        private bool IsInBounds((int j, int i) pos) =>
            pos.j >= 0 && pos.j < _width && pos.i >= 0 && pos.i < _height;
    }
}
