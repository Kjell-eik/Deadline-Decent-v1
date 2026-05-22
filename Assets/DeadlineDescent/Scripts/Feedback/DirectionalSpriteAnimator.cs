using UnityEngine;

namespace DeadlineDescent
{
    [DisallowMultipleComponent]
    public class DirectionalSpriteAnimator : MonoBehaviour
    {
        public Animator animator;
        public string statePrefix = "Player";
        public float movementSpeedThreshold = 0.05f;
        public Vector2 defaultDirection = Vector2.down;

        [Header("Animation Speed")]
        [Range(0.1f, 2f)]
        public float animationPlaybackSpeed = 1f;

        private Vector2 lastPosition;
        private Vector2 facingDirection;
        private string currentState;

        private void Awake()
        {
            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }

            if (animator != null)
            {
                animator.speed = animationPlaybackSpeed;
            }

            facingDirection = defaultDirection.sqrMagnitude > 0.01f
                ? Cardinal(defaultDirection)
                : Vector2.down;

            lastPosition = transform.position;
        }

        private void OnEnable()
        {
            lastPosition = transform.position;
            currentState = null;

            if (animator != null)
            {
                animator.speed = animationPlaybackSpeed;
            }

            PlayState(false);
        }

        private void Update()
        {
            if (animator != null)
            {
                animator.speed = animationPlaybackSpeed;
            }

            Vector2 currentPosition = transform.position;
            float deltaTime = Mathf.Max(Time.deltaTime, 0.0001f);
            Vector2 velocity = (currentPosition - lastPosition) / deltaTime;
            lastPosition = currentPosition;

            bool isMoving = GameManager.IsPlaying &&
                            velocity.sqrMagnitude > movementSpeedThreshold * movementSpeedThreshold;

            if (isMoving)
            {
                facingDirection = Cardinal(velocity);
            }

            PlayState(isMoving);
        }

        private void PlayState(bool isMoving)
        {
            if (animator == null || string.IsNullOrWhiteSpace(statePrefix))
            {
                return;
            }

            string stateName = $"{statePrefix}_{(isMoving ? "Walk" : "Idle")}_{DirectionName(facingDirection)}";

            if (stateName == currentState)
            {
                return;
            }

            currentState = stateName;
            animator.Play(stateName, 0, 0f);
        }

        private static Vector2 Cardinal(Vector2 direction)
        {
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                return direction.x >= 0f ? Vector2.right : Vector2.left;
            }

            return direction.y >= 0f ? Vector2.up : Vector2.down;
        }

        private static string DirectionName(Vector2 direction)
        {
            if (direction == Vector2.left)
            {
                return "Left";
            }

            if (direction == Vector2.right)
            {
                return "Right";
            }

            if (direction == Vector2.up)
            {
                return "Up";
            }

            return "Down";
        }
    }
}
