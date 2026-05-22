using UnityEngine;
using UnityEngine.InputSystem;

namespace DeadlineDescent
{
    public class PlayerShooting : MonoBehaviour
    {
        public Projectile projectilePrefab;
        public Transform firePoint;
        public PlayerController playerController;
        public float fireCooldown = 0.25f;

        private float nextFireTime;

        private void Awake()
        {
            if (playerController == null)
            {
                playerController = GetComponent<PlayerController>();
            }
        }

        private void Update()
        {
            if (!GameManager.IsPlaying || Time.time < nextFireTime)
            {
                return;
            }

            bool shootPressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
            shootPressed |= Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

            if (!shootPressed)
            {
                return;
            }

            Fire(GetAimDirection());
        }

        private Vector2 GetAimDirection()
        {
            if (Mouse.current != null && Camera.main != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                Vector2 mouseDirection = mouseWorld - transform.position;
                if (mouseDirection.sqrMagnitude > 0.01f)
                {
                    return mouseDirection.normalized;
                }
            }

            return playerController != null ? playerController.FacingDirection : Vector2.right;
        }

        private void Fire(Vector2 direction)
        {
            if (projectilePrefab == null)
            {
                return;
            }

            Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;
            Projectile projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
            projectile.Initialize(direction, ProjectileTeam.Player);
            nextFireTime = Time.time + fireCooldown;
            Debug.Log("Player fired a projectile.");
            AudioManager.Instance?.Play(FeedbackCue.Shoot);
        }
    }
}
