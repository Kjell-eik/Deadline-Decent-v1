using UnityEngine;

namespace DeadlineDescent
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        public AudioSource audioSource;
        public AudioClip shootClip;
        public AudioClip enemyHitClip;
        public AudioClip playerHitClip;
        public AudioClip enemyDefeatedClip;
        public AudioClip doorUnlockClip;
        public AudioClip winClip;
        public AudioClip gameOverClip;

        private void Awake()
        {
            Instance = this;
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }
        }

        public void Play(FeedbackCue cue)
        {
            AudioClip clip = cue switch
            {
                FeedbackCue.Shoot => shootClip,
                FeedbackCue.EnemyHit => enemyHitClip,
                FeedbackCue.PlayerHit => playerHitClip,
                FeedbackCue.EnemyDefeated => enemyDefeatedClip,
                FeedbackCue.DoorUnlock => doorUnlockClip,
                FeedbackCue.Win => winClip,
                FeedbackCue.GameOver => gameOverClip,
                _ => null
            };

            if (clip != null && audioSource != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
    }
}
