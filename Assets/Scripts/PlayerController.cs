using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float velocity;
        private Vector2 _direction = Vector2.right;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private GameObject segmentPrefab;
        [SerializeField] private Segment lastSegment;
        private List<Segment> allSegments = new List<Segment>();

        private void Update()
        {
            Movement();
        }

        public void ValidateMovement(InputAction.CallbackContext context)
        {
            if (context.performed == true)
            {
                Vector2 input = context.ReadValue<Vector2>();
                Vector2 newDir = _direction;

                if (input.y > 0)
                {
                    newDir = Vector2.up;
                }
                else if (input.y < 0)
                {
                    newDir = Vector2.down;
                }
                else if (input.x < 0)
                {
                    newDir = Vector2.left;
                }
                else if (input.x > 0)
                {
                    newDir = Vector2.right;
                }

                // Aqui verifico que la nueva direccion no sea opuesta a la dirección actual
                if (newDir != -_direction)
                {
                    _direction = newDir;
                }

                SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();

                if (spriteRenderer != null)
                {
                    if (_direction == Vector2.up)
                    {
                        transform.rotation = Quaternion.Euler(0, 0, 90);
                        spriteRenderer.flipX = false;
                    }
                    else if (_direction == Vector2.down)
                    {
                        transform.rotation = Quaternion.Euler(0, 0, -90); 
                        spriteRenderer.flipX = false;
                    }
                    else 
                    {
                        transform.rotation = Quaternion.identity;
                        if (_direction == Vector2.left)
                        {
                            spriteRenderer.flipX = true;
                        }
                        else
                        {
                            spriteRenderer.flipX = false;
                        }
                    }
                }
            }
        }

        private void Movement()
        {
            transform.position = transform.position + (Vector3)(_direction * velocity * Time.deltaTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            CheckCollisions(other);
        }

        private void CheckCollisions(Collider2D other)
        {
            if (other.gameObject.tag == "Point")
            {
                Destroy(other.gameObject);
                Apple apple = other.gameObject.GetComponent<Apple>();
                scoreManager.UpdateScore(apple.Score);
                AddSegments();
                GameManager.Instance.GeneratePoints();
            }
            else if (other.gameObject.tag == "Segment")
            {
                GameManager.Instance.GameOver();
            }
            else if (other.gameObject.tag == "Limits")
            {
                GameManager.Instance.GameOver();
            }
        }

        private void AddSegments()
        {
            GameObject newSegment = Instantiate(segmentPrefab, new Vector3(100,100,1), Quaternion.identity);

            Segment segmentComponent = newSegment.GetComponent<Segment>();

            if (lastSegment != null)
            {
                segmentComponent.Target = lastSegment.gameObject;
            }
            else
            {
                segmentComponent.Target = gameObject;
            }

            lastSegment = segmentComponent;
            allSegments.Add(segmentComponent);
        }

        public void DeleteAllSegments()
        {
            for (int i = 0; i < allSegments.Count; ++i)
            {
                Segment segment = allSegments[i];
                Destroy(segment.gameObject);
            }

            allSegments.Clear();
            lastSegment = null;
        }
    }
}