using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Assets.Scripts
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private TMP_Text actualScoreText;
        [SerializeField] private TMP_Text highScoreText;
        [SerializeField] private Button[] buttons;

        public void UpdateActualScore(int actualScore)
        {
            actualScoreText.text = "Score: " + actualScore;
        }
        public void UpdateHighScore(int highScore)
        {
            highScoreText.text = "High Score: " + highScore;
        }
        public void HideButton(int buttonIndex)
        {
            buttons[buttonIndex].gameObject.SetActive(false);
        }
        public void ShowButton(int buttonIndex) 
        {
            buttons[buttonIndex].gameObject.SetActive(true);
        }
    }
}