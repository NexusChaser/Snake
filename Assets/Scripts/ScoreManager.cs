using JetBrains.Annotations;
using UnityEngine;

namespace Assets.Scripts
{
    public class ScoreManager : MonoBehaviour
    {
        private int _actualScore;
        [SerializeField] private UIManager uiManager;

        private void Start()
        {
            _actualScore = 0;
            PlayerData data = GameManager.Instance.PlayerData;
            uiManager.UpdateActualScore(_actualScore);
            uiManager.UpdateHighScore(data.HighScore);
        }
        public void UpdateScore(int score)
        {
            _actualScore = _actualScore + score;

            PlayerData data = GameManager.Instance.PlayerData;
            if (_actualScore > data.HighScore)
            {
                data.HighScore = _actualScore;
            }

            uiManager.UpdateActualScore(_actualScore);
            uiManager.UpdateHighScore(data.HighScore);
        }
        public void ResetActualScore()
        {
            _actualScore = 0;
            uiManager.UpdateActualScore(_actualScore);
        }
    }
}