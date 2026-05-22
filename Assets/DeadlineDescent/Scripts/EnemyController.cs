using System.Collections;
using UnityEngine;

namespace DeadlineDescent
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class EnemyController : MonoBehaviour, IDamageable
    {
        public int maxHealth = 2;
        public float speed = 2.2f;
        public int contactDamage = 1;
        public float contactDamageCooldown = 1f;
        public RoomManager roomManager;

        public bool IsAlive => currentHealth > 0;

        private int currentHealth;
        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;
        private Transform target;
        private float nextContactDamageTime;
        private Coroutine flashRoutine;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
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
                return;
            }

            Vector2 direction = ((Vector2)target.position - rb.position).normalized;
            rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);
        }

        public void TakeDamage(int amount, Vector2 hitDirection)
        {
            if (!IsAlive)
            {
                return;
            }

            currentHealth -= Mathf.Max(1, amount);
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
            AudioManager.Instance?.Play(FeedbackCue.EnemyDefeated);
            roomManager?.NotifyEnemyDefeated(this);
            Destroy(gameObject);
        }

        private IEnumerator FlashHit()
        {
            Color originalColor = spriteRenderer.color;
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.08f);
            spriteRenderer.color = originalColor;
            flashRoutine = null;
        }
    }
}
