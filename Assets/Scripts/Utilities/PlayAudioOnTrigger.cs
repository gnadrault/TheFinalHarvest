using Controllers;
using UnityEngine;

namespace Utilities
{
    public class PlayAudioOnTrigger : MonoBehaviour
    {
        [Header("SFX")]
        [SerializeField] private AudioClip clip;
    
        private AudioSource _audioSource;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            _audioSource.clip = clip;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out PlantController plantController))
            {
                _audioSource.Play();
            }
        }
    }
}
