using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DeadlineDescent
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        public float speed = 5f;
        public SpriteRenderer spriteRenderer;
        public Vector2 FacingDirection { get; private set; } = Vector2.right;
        public Vector2 MoveInput => moveInput;
        public bool IsMoving => moveInput.sqrMagnitude > 0.01f;

        private Rigidbody2D rb;
        private Vector2 moveInput;
        private Rect moveBounds = new Rect(-7f, -4f, 14f, 8f);
        private Coroutine flashRoutine;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }
        }

        private void Update()
        {
            if (!GameManager.IsPlaying || Keyboard.current == null)
            {
                moveInput = Vector2.zero;
                return;
            }

            float x = 0f;
            float y = 0f;

            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                x -= 1f;
            }

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                x += 1f;
            }

            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            {
                y -= 1f;
            }

            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            {
                y += 1f;
            }

            moveInput = new Vector2(x, y);
            if (moveInput.sqrMagnitude > 1f)
            {
                moveInput.Normalize();
            }

            if (moveInput.sqrMagnitude > 0.01f)
            {
                FacingDirection = moveInput.normalized;
            }
        }

        private void FixedUpdate()
        {
            Vector2 nextPosition = rb.position + moveInput * speed * Time.fixedDeltaTime;
            nextPosition.x = Mathf.Clamp(nextPosition.x, moveBounds.xMin, moveBounds.xMax);
            nextPosition.y = Mathf.Clamp(nextPosition.y, moveBounds.yMin, moveBounds.yMax);
            rb.MovePosition(nextPosition);
        }

        public void SetMoveBounds(Rect bounds)
        {
            moveBounds = bounds;
        }

        public void PlayDamageFeedback()
        {
            if (flashRoutine != null)
            {
                StopCoroutine(flashRoutine);
            }

            flashRoutine = StartCoroutine(FlashDamage());
        }

        private IEnumerator FlashDamage()
        {
            if (spriteRenderer == null)
            {
                yield break;
            }

            Color originalColor = spriteRenderer.color;
            spriteRenderer.color = new Color(1f, 0.35f, 0.35f, 1f);
            yield return new WaitForSeconds(0.12f);
            spriteRenderer.color = originalColor;
            flashRoutine = null;
        }
    }
}
