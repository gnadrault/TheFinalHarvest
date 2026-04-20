using Data;
using Interface;
using UnityEngine;
using Utilities;

namespace Controllers
{
    public class PlotController : MonoBehaviour, IInteractableObject
    {
        [SerializeField] private Transform plantSpawnPoint;
        
        [Header("References")]
        [SerializeField] private Renderer groundRenderer;
        [SerializeField] private GameObject water;
        [SerializeField] private  Color dryColor;
        [SerializeField] private  Color wetColor;
        
        [Header("SFX")]
        [SerializeField] private AudioClip plantClip;
        [SerializeField] private AudioClip popOutClip;
        [SerializeField] private AudioClip dieClip;
        
        private AudioSource _audioSource;
        private GameObject _currentPlantObject;
        private PlantController _currentPlantController;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
        }

        /**
         * Player interact into the plot
         */
        public void Interact()
        {
            if (!_currentPlantController)
            {
                Plant(PlantSelector.Instance.SelectedPlantData);
                _audioSource.clip = plantClip;
                _audioSource.Play();
            }
        }

        /**
         * Spray the plant if present in the plot
         */
        public void Spray(float amount)
        {
            if (_currentPlantController) _currentPlantController.ReceiveWater(amount);
        }
        
        /**
         * Instantiate new plant on the plot
         */
        private void Plant(PlantData plantData)
        {
            _currentPlantObject = Instantiate(plantData.prefab, plantSpawnPoint.position, Quaternion.identity);
            _currentPlantController = _currentPlantObject.GetComponent<PlantController>();
           _currentPlantController.InitPlant(plantData);
        }

        /**
         * Make the plot empty
         */
        private void EmptyPlot(bool plantMature)
        {
            _audioSource.clip = plantMature ? popOutClip : dieClip;
            _audioSource.Play();
            _currentPlantController = null;
            _currentPlantObject = null;
        }
        
        private void UpdateWetness(float wetValue)
        {
            groundRenderer.material.color = Color.Lerp(dryColor, wetColor, wetValue);
            water.SetActive(wetValue >= 1f);
        }

        private void Update()
        {
            if (!_currentPlantController) return;
            switch (_currentPlantController.CurrentPlantState)
            {
                case PlantState.Growing:
                    UpdateWetness(_currentPlantController.CalculateWetness());
                    break;
                case PlantState.Mature:
                    EmptyPlot(true);
                    break;
                case PlantState.Dead:
                    Destroy(_currentPlantObject);
                    EmptyPlot(false);
                    break;
            }
        }
    }
}