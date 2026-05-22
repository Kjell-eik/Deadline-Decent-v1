using System.Collections;
using UnityEngine;

namespace DeadlineDescent
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class DoorController : MonoBehaviour
    {
        public RoomManager sourceRoom;
        public RoomManager targetRoom;
        public bool finalExit;
        public bool startsLocked = true;
        public Vector2 targetSpawnPosition;
        public Color lockedColor = new Color(0.85f, 0.15f, 0.15f, 1f);
        public Color unlockedColor = new Color(0.15f, 0.85f, 0.35f, 1f);

        private bool locked;
        private SpriteRenderer spriteRenderer;
        private Vector3 baseScale;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            baseScale = transform.localScale;
            SetLocked(startsLocked);
        }

        public void SetLocked(bool value)
        {
            locked = value;
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            spriteRenderer.color = locked ? lockedColor : unlockedColor;

            if (!locked && Application.isPlaying)
            {
                StopAllCoroutines();
                StartCoroutine(PlayUnlockPulse());
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PlayerController>() == null)
            {
                return;
            }

            if (locked)
            {
                Debug.Log("Locked door touched before room clear.");
                UIManager.Instance?.SetObjective("Defeat the professors before leaving");
                UIManager.Instance?.ShowFeedback("Door locked: clear the room first.");
                return;
            }

            if (finalExit)
            {
                Debug.Log("Final exit entered.");
                GameManager.Instance?.TriggerWin();
                return;
            }

            if (targetRoom != null)
            {
                Debug.Log($"Door entered. Moving to {targetRoom.roomName}.");
                Vector2 spawn = targetSpawnPosition == Vector2.zero
                    ? targetRoom.playerSpawnPosition
                    : targetSpawnPosition;
                GameManager.Instance?.EnterRoom(targetRoom, spawn);
            }
        }

        private IEnumerator PlayUnlockPulse()
        {
            float duration = 0.25f;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float pulse = 1f + Mathf.Sin(elapsed / duration * Mathf.PI) * 0.12f;
                transform.localScale = baseScale * pulse;
                yield return null;
            }

            transform.localScale = baseScale;
        }
    }
}
