using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasinoGame.Exceptions
{
    public class WrongDiceNumberException : Exception
    {
        public WrongDiceNumberException(int min, int max) : base($"Invaled dice range min {min}-{max}. Allowed range {1}-{int.MaxValue}") { }

    }
}
