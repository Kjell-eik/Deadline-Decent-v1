using System.Collections;
using UnityEngine;

namespace DeadlineDescent
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyController : MonoBehaviour, IDamageable
    {
        public int maxHealth = 2;
        public float speed = 2f;
        public int contactDamage = 1;
        public float contactDamageCooldown = 1f;
        public RoomManager roomManager;
        public SpriteRenderer spriteRenderer;

        public bool IsAlive => currentHealth > 0;
        public Vector2 MoveDirection { get; private set; } = Vector2.down;
        public bool IsMoving => IsAlive && MoveDirection.sqrMagnitude > 0.01f;

        private int currentHealth;
        private Rigidbody2D rb;
        private Transform target;
        private float nextContactDamageTime;
        private Coroutine flashRoutine;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }

            currentHealth = maxHealth;
        }

        private void Start()
        {
            PlayerController player = FindAnyObjectByType<PlayerController>();
            if (player != null)
            {
                target = player.transform;
            }
        }

        private void FixedUpdate()
        {
            if (!GameManager.IsPlaying || !IsAlive || target == null)
            {
                MoveDirection = Vector2.zero;
                return;
            }

            Vector2 direction = ((Vector2)target.position - rb.position).normalized;
            MoveDirection = direction;
            rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);
        }

        public void TakeDamage(int amount, Vector2 hitDirection)
        {
            if (!IsAlive)
            {
                return;
            }

            currentHealth -= Mathf.Max(1, amount);
            Debug.Log($"{name} took {amount} damage. Health now {Mathf.Max(0, currentHealth)}.");
            AudioManager.Instance?.Play(FeedbackCue.EnemyHit);

            if (currentHealth <= 0)
            {
                Defeat();
                return;
            }

            if (flashRoutine != null)
            {
                StopCoroutine(flashRoutine);
            }

            flashRoutine = StartCoroutine(FlashHit());
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (!GameManager.IsPlaying || Time.time < nextContactDamageTime)
            {
                return;
            }

            if (collision.collider.GetComponent<PlayerController>() == null)
            {
                return;
            }

            nextContactDamageTime = Time.time + contactDamageCooldown;
            GameManager.Instance?.DamagePlayer(contactDamage);
        }

        private void Defeat()
        {
            Debug.Log($"{name} defeated.");
            AudioManager.Instance?.Play(FeedbackCue.EnemyDefeated);
            roomManager?.NotifyEnemyDefeated(this);
            Destroy(gameObject);
        }

        private IEnumerator FlashHit()
        {
            if (spriteRenderer == null)
            {
                yield break;
            }

            Color originalColor = spriteRenderer.color;
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.08f);
            spriteRenderer.color = originalColor;
            flashRoutine = null;
        }
    }
}
