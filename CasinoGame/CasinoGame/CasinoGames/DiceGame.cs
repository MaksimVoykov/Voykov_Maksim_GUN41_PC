using CasinoGame.GameObject;

namespace CasinoGame.CasinoGames
{
    public sealed class DiceGame : CasinoGameBase
    {
        private int _diceCount;
        private int _min;
        private int _max;
        private List<Dice> _dicelist = new();

        public DiceGame(int  diceCount, int min, int max)
        {
            if (diceCount <= 0)
            {
                throw new Exception("Dice count must be greater than zero");
            }
            _diceCount = diceCount;
            _min = min;
            _max = max;
            FactoryMethod();
        }

        protected override void FactoryMethod()
        {
            for (int i = 0; i < _diceCount; i++)
            {
                _dicelist.Add(new Dice(_min, _max));
            }
        }

        public override void PlayGame()
        {
            int playerPoints = RollTheDice();
            Console.WriteLine($"Player points: {playerPoints}");
            
            int computerPoints = RollTheDice();
            Console.WriteLine($"Computer points: {computerPoints}");

            if (playerPoints > computerPoints)
            {
                OnWinInvoke();
            }
            else if (playerPoints < computerPoints)
            {
                OnLooseInvoke();
            }
            else
            {
                OnDrawInvoke();
            }
        }

        private int RollTheDice()
        {
            int sum = 0;

            foreach (Dice dice in _dicelist)
            {
                sum += dice.Number;
            }

            return sum;
        }

    }
}
