using UnityEngine;

namespace Assets.Scripts
{
    public class Apple : MonoBehaviour
    {
        [SerializeField] private int score = 10;
        public int Score
        {
            get
            {
                return score;
            }
        }
    }
}