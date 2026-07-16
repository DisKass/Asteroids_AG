using UnityEngine;
using Asteroids.ECS;

namespace Asteroids.Infrastructure
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour, IAudioService
    {
        [Header("Audio Clips")]
        public AudioClip shootClip;
        public AudioClip asteroidExplosionClip;
        public AudioClip shipExplosionClip;

        private AudioSource audioSource;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
        }

        public void PlaySound(AudioEventType eventType)
        {
            AudioClip clipToPlay = eventType switch
            {
                AudioEventType.Shoot => shootClip,
                AudioEventType.AsteroidExplosion => asteroidExplosionClip,
                AudioEventType.ShipExplosion => shipExplosionClip,
                _ => null
            };

            if (clipToPlay != null)
            {
                audioSource.PlayOneShot(clipToPlay);
            }
        }
    }
}
