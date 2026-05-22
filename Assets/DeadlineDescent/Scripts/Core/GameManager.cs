using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace DeadlineDescent
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState CurrentState { get; private set; } = GameState.Playing;
        public static bool IsPlaying => Instance == null || Instance.CurrentState == GameState.Playing;

        public int maxHealth = 3;
        public UIManager uiManager;
        public AudioManager audioManager;
        public PlayerController player;
        public CameraController cameraController;
        public RoomManager startingRoom;

        private int currentHealth;
        private RoomManager currentRoom;

        private void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;
        }

        private void Start()
        {
            currentHealth = maxHealth;

            if (uiManager == null)
            {
                uiManager = UIManager.Instance;
            }

            if (audioManager == null)
            {
                audioManager = AudioManager.Instance;
            }

            uiManager?.SetHealth(currentHealth, maxHealth);
            uiManager?.ShowPlaying();

            if (startingRoom != null)
            {
                EnterRoom(startingRoom, startingRoom.playerSpawnPosition);
            }

            Debug.Log("Deadline Descent gameplay started.");
        }

        private void Update()
        {
            if ((CurrentState == GameState.GameOver || CurrentState == GameState.Win)
                && Keyboard.current != null
                && Keyboard.current.rKey.wasPressedThisFrame)
            {
                RestartGame();
            }
        }

        public void EnterRoom(RoomManager room, Vector2 spawnPosition)
        {
            if (room == null)
            {
                return;
            }

            currentRoom = room;
            currentRoom.ActivateRoom();

            if (player != null)
            {
                player.transform.position = spawnPosition;
                player.SetMoveBounds(room.PlayerBounds);
            }

            if (cameraController != null)
            {
                cameraController.SetBounds(room.CameraBounds);
                cameraController.SnapToTarget();
            }

            uiManager?.SetObjective(room.CurrentObjective);
            uiManager?.ShowFeedback($"{room.roomName}: {room.CurrentObjective}");
            Debug.Log($"Objective updated: {room.CurrentObjective}");
        }

        public void NotifyRoomCleared(RoomManager room)
        {
            if (room != currentRoom)
            {
                return;
            }

            uiManager?.SetObjective(room.CurrentObjective);
        }

        public void DamagePlayer(int amount)
        {
            if (CurrentState != GameState.Playing)
            {
                return;
            }

            currentHealth = Mathf.Max(0, currentHealth - Mathf.Max(1, amount));
            Debug.Log($"Player damaged by {amount}. Health now {currentHealth}/{maxHealth}.");
            uiManager?.SetHealth(currentHealth, maxHealth);
            audioManager?.Play(FeedbackCue.PlayerHit);
            player?.PlayDamageFeedback();

            if (currentHealth <= 0)
            {
                TriggerGameOver();
            }
        }

        public void TriggerWin()
        {
            if (CurrentState != GameState.Playing)
            {
                return;
            }

            CurrentState = GameState.Win;
            Debug.Log("Win state reached.");
            audioManager?.Play(FeedbackCue.Win);
            uiManager?.ShowStateMessage("Deadline Survived", "You cleared the final room.\nPress R or click Restart to play again.");
        }

        public void TriggerGameOver()
        {
            if (CurrentState == GameState.GameOver)
            {
                return;
            }

            CurrentState = GameState.GameOver;
            Debug.Log("Game over state reached.");
            audioManager?.Play(FeedbackCue.GameOver);
            uiManager?.ShowStateMessage("Game Over", "Health reached 0.\nPress R or click Restart to try again.");
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            Debug.Log("Restarting GameScene.");
            SceneManager.LoadScene("GameScene");
        }

        public void ReturnToMenu()
        {
            Time.timeScale = 1f;
            Debug.Log("Returning to MainMenu.");
            SceneManager.LoadScene("MainMenu");
        }
    }
}
