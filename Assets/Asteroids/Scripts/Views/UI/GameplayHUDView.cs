using UnityEngine;
using TMPro;
using UniRx;
using Asteroids.ViewModels;

namespace Asteroids.Views.UI
{
    public class GameplayHUDView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI livesText;
        [SerializeField] private GameObject gameOverPanel;

        private GameplayViewModel viewModel;

        public void Bind(GameplayViewModel viewModel)
        {
            this.viewModel = viewModel;

            // Bind Score
            viewModel.Score
                .Subscribe(score => scoreText.text = $"Score: {score}")
                .AddTo(this);

            // Bind Lives
            viewModel.Lives
                .Subscribe(lives => livesText.text = $"Lives: {lives}")
                .AddTo(this);

            // Bind Game Over state
            viewModel.IsGameOver
                .Subscribe(isGameOver => gameOverPanel.SetActive(isGameOver))
                .AddTo(this);
        }
    }
}
