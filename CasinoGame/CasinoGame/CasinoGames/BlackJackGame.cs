using CasinoGame.GameObject;

namespace CasinoGame.CasinoGames
{
    public class BlackJackGame : CasinoGameBase
    {
        private readonly int _cardsCount;

        private readonly Queue<Card> Deck = new();

        public BlackJackGame(int cardsCount)
        {
            if (cardsCount <= 0)
            {
                throw new Exception("Cards count must be greater than zero");
            }

            _cardsCount = cardsCount;

            FactoryMethod();
        }

        protected override void FactoryMethod()
        {
            List<Card> cards = new();

            foreach (CardSuit suit in Enum.GetValues<CardSuit>())
            {
                foreach (CardValue value in Enum.GetValues<CardValue>())
                {
                    cards.Add(new Card(suit, value));
                }
            }

            Shuffle(cards);
        }

        private void Shuffle(List<Card> cards)
        {
            Random random = new();

            foreach (Card card in cards.OrderBy(x => random.Next()))
            {
                Deck.Enqueue(card);
            }
        }

        public override void PlayGame()
        {
            List<Card> playerCards = new();
            List<Card> computerCards = new();

            playerCards.Add(Deck.Dequeue());
            playerCards.Add(Deck.Dequeue());

            computerCards.Add(Deck.Dequeue());
            computerCards.Add(Deck.Dequeue());

            while (true)
            {
                int playerScore = CountPoints(playerCards);
                int computerScore = CountPoints(computerCards);

                PrintCards(playerCards, computerCards);

                if (playerScore == computerScore && playerScore < 21)
                {
                    playerCards.Add(Deck.Dequeue());
                    computerCards.Add(Deck.Dequeue());

                    continue;
                }

                if (playerScore <= 21 &&
                    (computerScore > 21 || playerScore > computerScore))
                {
                    OnWinInvoke();
                    return;
                }

                if (computerScore <= 21 &&
                    (playerScore > 21 || computerScore > playerScore))
                {
                    OnLooseInvoke();
                    return;
                }

                OnDrawInvoke();
                return;
            }
        }

        private int CountPoints(List<Card> cards)
        {
            return cards.Sum(x => (int)x.Value);
        }

        private void PrintCards(List<Card> player, List<Card> computer)
        {
            Console.WriteLine("\nPlayer cards:");

            foreach (Card card in player)
            {
                Console.WriteLine(card);
            }

            Console.WriteLine($"Score: {CountPoints(player)}");

            Console.WriteLine("\nComputer cards:");

            foreach (Card card in computer)
            {
                Console.WriteLine(card);
            }

            Console.WriteLine($"Score: {CountPoints(computer)}");
        }
    }
}
