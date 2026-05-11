
namespace CasinoGame.CasinoGames
{
    public abstract class CasinoGameBase
    {
        public event Action OnWin;
        public event Action OnLoose;
        public event Action OnDraw;

        public abstract void PlayGame();

        protected abstract void FactoryMethod();

        protected void OnWinInvoke() => OnWin();

        protected void OnLooseInvoke() => OnLoose();

        protected void OnDrawInvoke() => OnDraw();
    }
}
