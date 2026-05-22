using UnityEngine;
using UnityEngine.UI;

namespace DeadlineDescent
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        public GameObject hudPanel;
        public GameObject messagePanel;
        public Text healthText;
        public Text objectiveText;
        public Text messageTitleText;
        public Text messageBodyText;
        public Button restartButton;
        public Button menuButton;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (restartButton != null)
            {
                restartButton.onClick.AddListener(() => GameManager.Instance?.RestartGame());
            }

            if (menuButton != null)
            {
                menuButton.onClick.AddListener(() => GameManager.Instance?.ReturnToMenu());
            }
        }

        public void ShowPlaying()
        {
            if (hudPanel != null)
            {
                hudPanel.SetActive(true);
            }

            if (messagePanel != null)
            {
                messagePanel.SetActive(false);
            }
        }

        public void ShowStateMessage(string title, string body)
        {
            if (hudPanel != null)
            {
                hudPanel.SetActive(true);
            }

            if (messagePanel != null)
            {
                messagePanel.SetActive(true);
            }

            if (messageTitleText != null)
            {
                messageTitleText.text = title;
            }

            if (messageBodyText != null)
            {
                messageBodyText.text = body;
            }
        }

        public void SetHealth(int current, int max)
        {
            if (healthText == null)
            {
                return;
            }

            current = Mathf.Clamp(current, 0, max);
            healthText.text = $"Health: {current}/{max}";
        }

        public void SetObjective(string objective)
        {
            if (objectiveText != null)
            {
                objectiveText.text = objective;
            }
        }
    }
}
