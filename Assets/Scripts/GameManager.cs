using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts
{
    public class GameManager : SingletonNotPersistent<GameManager>
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private GameObject pointPrefab;
        [SerializeField] private PlayerData playerData;
        [SerializeField] private UIManager uiManager;
        public UnityEvent OnRestartGame;

        public GameObject PointPrefab
        {
            get
            {
                return pointPrefab;
            }
        }

        public PlayerData PlayerData
        {
            get
            {
                return playerData;
            }
        }

        private void Start()
        {
            StartGame();
            GeneratePoints();
        }

        public void GeneratePoints()
        {
            Vector2 randomPos = new Vector2(Random.Range(-8, 8), Random.Range(-4, 4));
            Instantiate(pointPrefab, randomPos, Quaternion.identity);
        }

        public void RestartGame()
        {
            OnRestartGame?.Invoke();
            player.DeleteAllSegments();
            Vector2 randomPos = new Vector2(Random.Range(-8, 8), Random.Range(-4, 4));
            player.transform.position = randomPos;
            uiManager.HideButton(0);
            uiManager.ShowButton(1);
            uiManager.UpdateHighScore(playerData.HighScore);
        }

        public void GameOver()
        {
            Time.timeScale = 0;
            uiManager.ShowButton(0);
        }

        public void StartGame()
        {
            Time.timeScale = 1;
            uiManager.HideButton(1);
        }
    }
}