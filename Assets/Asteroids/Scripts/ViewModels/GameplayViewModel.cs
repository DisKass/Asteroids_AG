using UniRx;

namespace Asteroids.ViewModels
{
    public class GameplayViewModel
    {
        public ReactiveProperty<int> Score { get; } = new ReactiveProperty<int>(0);
        public ReactiveProperty<int> Lives { get; } = new ReactiveProperty<int>(3);
        public ReactiveProperty<bool> IsGameOver { get; } = new ReactiveProperty<bool>(false);

        public ReactiveCommand RestartGameCommand { get; } = new ReactiveCommand();

        public void Reset()
        {
            Score.Value = 0;
            Lives.Value = 3;
            IsGameOver.Value = false;
        }
    }
}
