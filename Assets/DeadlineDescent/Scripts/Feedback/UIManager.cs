using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace DeadlineDescent
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        public GameObject hudPanel;
        public GameObject messagePanel;
        public Text healthText;
        public Image[] heartImages;
        public Sprite fullHeartSprite;
        public Sprite emptyHeartSprite;
        public Color fullHeartColor = Color.white;
        public Color emptyHeartColor = new Color(1f, 1f, 1f, 0.35f);
        public Text objectiveText;
        public GameObject feedbackPanel;
        public Text feedbackText;
        public Text messageTitleText;
        public Text messageBodyText;
        public Button restartButton;
        public Button menuButton;

        private Coroutine feedbackRoutine;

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

            if (feedbackPanel != null)
            {
                feedbackPanel.SetActive(false);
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
            current = Mathf.Clamp(current, 0, max);
            if (healthText != null)
            {
                healthText.text = $"Health: {current} / {max}";
            }

            if ((heartImages == null || heartImages.Length == 0) && hudPanel != null)
            {
                Transform heartsRoot = hudPanel.transform.Find("HealthHearts");
                if (heartsRoot != null)
                {
                    heartImages = heartsRoot.GetComponentsInChildren<Image>(true);
                }
            }

            if (heartImages == null)
            {
                return;
            }

            for (int i = 0; i < heartImages.Length; i++)
            {
                Image heart = heartImages[i];
                if (heart == null)
                {
                    continue;
                }

                bool full = i < current;
                heart.enabled = i < max;
                heart.sprite = full ? fullHeartSprite : emptyHeartSprite;
                heart.color = full ? fullHeartColor : emptyHeartColor;
            }
        }

        public void SetObjective(string objective)
        {
            if (objectiveText != null)
            {
                objectiveText.text = $"Goal: {objective}";
            }
        }

        public void ShowFeedback(string message)
        {
            if (feedbackPanel == null || feedbackText == null)
            {
                return;
            }

            if (feedbackRoutine != null)
            {
                StopCoroutine(feedbackRoutine);
            }

            feedbackRoutine = StartCoroutine(ShowFeedbackRoutine(message));
        }

        private IEnumerator ShowFeedbackRoutine(string message)
        {
            feedbackText.text = message;
            feedbackPanel.SetActive(true);
            yield return new WaitForSeconds(2.2f);
            feedbackPanel.SetActive(false);
            feedbackRoutine = null;
        }
    }
}
