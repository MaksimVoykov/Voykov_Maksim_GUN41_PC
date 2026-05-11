using CasinoGame.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasinoGame.GameObject
{
    internal class Dice
    {
        public int Number => Random.Next(_Min, _Max);
        private readonly Random Random;
        private readonly int _Min;
        private readonly int _Max;

        public Dice(int min, int max)
        {
            _Min = min;
            _Max = max;
            Random = new Random();

            if (min < 1 || min > max)
            {
                throw new WrongDiceNumberException(min, max);
            }
        }
    }
}
