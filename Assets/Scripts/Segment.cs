using UnityEngine;

namespace Assets.Scripts
{
    public class Segment : MonoBehaviour
    {
        [SerializeField] private GameObject target;

        public GameObject Target
        {
            set
            {
                target = value;
            }
        }

        private void Update()
        {
            FollowTarget();
        }

        public void FollowTarget()
        {
            if (target != null)
            {
                Vector3 targetDirection = (target.transform.position - transform.position).normalized;
                float spriteSize = 1;
                transform.position = target.transform.position - targetDirection * spriteSize;
            }
        }
    }
}