using UnityEngine;

namespace DeadlineDescent
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Projectile : MonoBehaviour
    {
        public float speed = 8f;
        public int damage = 1;
        public float lifetime = 2f;
        public ProjectileTeam team = ProjectileTeam.Player;

        private Rigidbody2D rb;
        private Vector2 direction = Vector2.right;
        private float destroyAt;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            destroyAt = Time.time + lifetime;
        }

        private void FixedUpdate()
        {
            rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);

            if (Time.time >= destroyAt)
            {
                Destroy(gameObject);
            }
        }

        public void Initialize(Vector2 fireDirection, ProjectileTeam ownerTeam)
        {
            direction = fireDirection.sqrMagnitude > 0.01f ? fireDirection.normalized : Vector2.right;
            team = ownerTeam;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (team == ProjectileTeam.Player)
            {
                if (other.GetComponentInParent<PlayerController>() != null)
                {
                    return;
                }

                IDamageable damageable = other.GetComponentInParent<IDamageable>();
                if (damageable != null && damageable.IsAlive)
                {
                    Debug.Log($"Player projectile hit {other.name}.");
                    damageable.TakeDamage(damage, direction);
                    Destroy(gameObject);
                    return;
                }
            }

            if (!other.isTrigger)
            {
                Destroy(gameObject);
            }
        }
    }
}
