using CasinoGame.SaveLoadService;
using CasinoGame.GameObject;
using CasinoGame.CasinoGames;

namespace CasinoGame
{
    public class Casino : IGame
    {
        private readonly ISaveLoadService<string> _saveLoadService;

        private Player _player;

        private readonly BlackJackGame _blackJackGame;

        private readonly DiceGame _diceGame;

        private int _bet;

        public Casino()
        {
            _saveLoadService =
                new FileSystemSaveLoadService("Saves");

            _blackJackGame = new BlackJackGame(36);
            _diceGame = new DiceGame(2, 1, 6);

            _blackJackGame.OnWin += Win;
            _blackJackGame.OnLoose += Loose;
            _blackJackGame.OnDraw += Draw;

            _diceGame.OnWin += Win;
            _diceGame.OnLoose += Loose;
            _diceGame.OnDraw += Draw;
        }

        public void StartGame()
        {
            Console.WriteLine("Welcome to casino!");

            LoadProfile();

            if (_player.Bank <= 0)
            {
                Console.WriteLine("No money? Kicked!");
                return;
            }

            ChooseGame();

            SaveProfile();

            Console.WriteLine("Goodbye!");
        }

        private void LoadProfile()
        {
            string data =
                _saveLoadService.LoadData("player");

            if (string.IsNullOrWhiteSpace(data))
            {
                Console.Write("Enter player name: ");

                string name = Console.ReadLine()!;

                _player = new Player(name, 1000);

                return;
            }

            string[] split = data.Split(';');

            _player = new Player(
                split[0],
                int.Parse(split[1]));

            Console.WriteLine($"Welcome back, {_player.Name}");
        }

        private void SaveProfile()
        {
            string data =
                $"{_player.Name};{_player.Bank}";

            _saveLoadService.SaveData(data, "player");
        }

        private void ChooseGame()
        {
            Console.WriteLine("Choose game:");
            Console.WriteLine("1 - BlackJack");
            Console.WriteLine("2 - Dice");

            string input = Console.ReadLine()!;

            MakeBet();

            switch (input)
            {
                case "1":
                    _blackJackGame.PlayGame();
                    break;

                case "2":
                    _diceGame.PlayGame();
                    break;

                default:
                    Console.WriteLine("Wrong input");
                    break;
            }
        }

        private void MakeBet()
        {
            Console.WriteLine($"Your bank: {_player.Bank}");

            Console.Write("Enter bet: ");

            int bet = int.Parse(Console.ReadLine()!);

            while (bet > _player.Bank || bet <= 0)
            {
                Console.WriteLine("Wrong bet!");

                bet = int.Parse(Console.ReadLine()!);
            }

            _bet = bet;
        }

        private void Win()
        {
            long result = (long)_player.Bank + _bet;

            if (result > int.MaxValue)
            {
                Console.WriteLine(
                    "You broke the casino! New casino will be built.");

                Console.WriteLine(
                    $"Extra money: {result - int.MaxValue}");

                _player.Bank = int.MaxValue;
            }
            else
            {
                _player.Bank += _bet;
            }

            CheckBankOverflow();

            Console.WriteLine($"Bank: {_player.Bank}");
        }

        private void Loose()
        {
            _player.Bank -= _bet;

            Console.WriteLine($"Bank: {_player.Bank}");
        }

        private void Draw()
        {
            Console.WriteLine("Bet returned");
        }

        private void CheckBankOverflow()
        {
            if (_player.Bank > int.MaxValue)
            {
                _player.Bank /= 2;

                Console.WriteLine(
                    "You wasted half of your bank money in casino's bar");
            }
        }
    }
}
