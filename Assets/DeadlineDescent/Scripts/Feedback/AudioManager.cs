using UnityEngine;

namespace DeadlineDescent
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        public AudioSource audioSource;
        public AudioSource musicSource;
        public AudioClip shootClip;
        public AudioClip enemyHitClip;
        public AudioClip playerHitClip;
        public AudioClip enemyDefeatedClip;
        public AudioClip doorUnlockClip;
        public AudioClip winClip;
        public AudioClip gameOverClip;
        public AudioClip backgroundMusicClip;
        [Range(0f, 1f)] public float backgroundMusicVolume = 0.12f;

        private void Awake()
        {
            Instance = this;
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }

            if (musicSource != null && backgroundMusicClip != null)
            {
                musicSource.clip = backgroundMusicClip;
                musicSource.loop = true;
                musicSource.playOnAwake = false;
                musicSource.volume = backgroundMusicVolume;
                musicSource.Play();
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
