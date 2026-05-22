using System.Collections.Generic;
using UnityEngine;

namespace DeadlineDescent
{
    public class RoomManager : MonoBehaviour
    {
        public string roomName = "Room";
        public string clearObjective = "Clear the room";
        public string unlockedObjective = "Enter the unlocked door";
        public string roomClearMessage = "Room clear! Door unlocked.";
        public bool isFinalRoom;
        public Vector2 playerSpawnPosition;
        public Vector2 playerBoundsCenter;
        public Vector2 playerBoundsSize = new Vector2(14f, 7f);
        public Vector2 cameraBoundsCenter;
        public Vector2 cameraBoundsSize = new Vector2(16f, 9f);
        public DoorController[] doors;
        public EnemyController[] enemies;

        private readonly HashSet<EnemyController> aliveEnemies = new HashSet<EnemyController>();
        private bool cleared;

        public Rect PlayerBounds => new Rect(
            playerBoundsCenter.x - playerBoundsSize.x * 0.5f,
            playerBoundsCenter.y - playerBoundsSize.y * 0.5f,
            playerBoundsSize.x,
            playerBoundsSize.y);

        public Rect CameraBounds => new Rect(
            cameraBoundsCenter.x - cameraBoundsSize.x * 0.5f,
            cameraBoundsCenter.y - cameraBoundsSize.y * 0.5f,
            cameraBoundsSize.x,
            cameraBoundsSize.y);

        public string CurrentObjective => cleared ? unlockedObjective : clearObjective;

        public void ActivateRoom()
        {
            gameObject.SetActive(true);
            Debug.Log($"Entered {roomName}.");

            if (cleared)
            {
                foreach (DoorController door in doors)
                {
                    door?.SetLocked(false);
                }

                return;
            }

            aliveEnemies.Clear();

            foreach (EnemyController enemy in enemies)
            {
                if (enemy != null && enemy.IsAlive)
                {
                    enemy.roomManager = this;
                    aliveEnemies.Add(enemy);
                }
            }

            if (aliveEnemies.Count == 0)
            {
                ClearRoom();
            }
            else
            {
                foreach (DoorController door in doors)
                {
                    door?.SetLocked(true);
                }
            }
        }

        public void NotifyEnemyDefeated(EnemyController enemy)
        {
            if (enemy != null)
            {
                aliveEnemies.Remove(enemy);
            }

            if (!cleared && aliveEnemies.Count == 0)
            {
                ClearRoom();
            }
        }

        private void ClearRoom()
        {
            if (cleared)
            {
                return;
            }

            cleared = true;

            foreach (DoorController door in doors)
            {
                door?.SetLocked(false);
            }

            Debug.Log($"{roomName} cleared. Doors unlocked.");
            AudioManager.Instance?.Play(FeedbackCue.DoorUnlock);
            UIManager.Instance?.ShowFeedback(roomClearMessage);
            GameManager.Instance?.NotifyRoomCleared(this);
        }
    }
}
