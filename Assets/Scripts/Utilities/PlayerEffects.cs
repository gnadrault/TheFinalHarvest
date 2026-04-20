using UnityEngine;

namespace Utilities
{
    public class PlayerEffects : MonoBehaviour
    {
        [Header("Particles")]
        [SerializeField] private ParticleSystem sprayAnimation;
    
        [Header("SFX")]
        [SerializeField] private AudioClip sprayClip;
        [SerializeField] private AudioClip rechargeClip;
        [SerializeField] private AudioClip magnetClip;
    
        private AudioSource _audioSource;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
        }

        private void Update()
        {
            switch (PlayerManager.Instance.ToolAction)
            {
                case ToolAction.Water:
                    if (!sprayAnimation.isPlaying) sprayAnimation.Play();
                    PlayLoop(sprayClip);
                    break;
                case ToolAction.Recharge:
                    PlayLoop(rechargeClip);
                    break;
                case ToolAction.Magnet:
                    PlayLoop(magnetClip);
                    break;
                default:
                    if (sprayAnimation.isPlaying) sprayAnimation.Stop();
                    StopLoop();
                    break;
            }
        }
    
        private void PlayLoop(AudioClip clip)
        {
            if (_audioSource.clip == clip && _audioSource.isPlaying) return;
            _audioSource.clip = clip;
            _audioSource.loop = true;
            _audioSource.Play();
        }
    
        private void StopLoop()
        {
            if (!_audioSource.isPlaying) return;
            _audioSource.Stop();
            _audioSource.loop = false;
        }
    }
}
