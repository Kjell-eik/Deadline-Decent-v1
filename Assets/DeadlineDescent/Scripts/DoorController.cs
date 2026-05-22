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

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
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
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PlayerController>() == null)
            {
                return;
            }

            if (locked)
            {
                UIManager.Instance?.SetObjective("Defeat the professors before leaving");
                return;
            }

            if (finalExit)
            {
                GameManager.Instance?.TriggerWin();
                return;
            }

            if (targetRoom != null)
            {
                Vector2 spawn = targetSpawnPosition == Vector2.zero
                    ? targetRoom.playerSpawnPosition
                    : targetSpawnPosition;
                GameManager.Instance?.EnterRoom(targetRoom, spawn);
            }
        }
    }
}
