using Data;
using UnityEngine;
using Random = UnityEngine.Random;

public enum PlantState
{
    Seed,
    Growing,
    Mature,
    Dead
}

namespace Controllers
{
    public class PlantController : MonoBehaviour
    {
        
        private bool _isWatering;
        private float _currentTimeGrowing;
        private float _currentTimeDying;
        private float _currentWaterLevel;
        private float _currentSpeedWatering;
        private PlantData _currentPlant;
        private Rigidbody _rigidbody;
        
        private readonly float _popForce = 2f;
        
        public PlantState CurrentPlantState { get; private set; }
        public int NutritionalValue => _currentPlant.nutritionalValue;

        private void Awake()
        {
            _rigidbody = GetComponentInChildren<Rigidbody>();
        }

        /**
         * Initialize the plant with the model
         */
        public void InitPlant(PlantData plantData)
        {
            _currentPlant = plantData;
            CurrentPlantState = PlantState.Growing;
        }
        
        /**
         * Watering the plant
         */
        public void ReceiveWater(float amount)
        {
            _currentWaterLevel += amount;
        }

        private void Update()
        {
            switch (CurrentPlantState)
            {
                case PlantState.Growing:
                    HandlePlantGrowing();
                    break;
            }
        }

        /**
         * Handle the plant state during growing phase
         */
        private void HandlePlantGrowing()
        {
            // Check water gauge level, if in the middle growing else dying
            if (_currentWaterLevel >= _currentPlant.minWater && _currentWaterLevel <= _currentPlant.maxWater)
            {
                _currentTimeGrowing += Time.deltaTime;
            }
            else
            {
                _currentTimeDying += Time.deltaTime;
            }
            
            // Plant consume water
            _currentWaterLevel -= Time.deltaTime * _currentPlant.speedConsumeWater;
            if (_currentWaterLevel <= 0) _currentWaterLevel = 0;
            
            // Check end status
            if (_currentTimeGrowing >= _currentPlant.timeToHarvest)
            {
                CurrentPlantState = PlantState.Mature;
                PopPlant();
            } 
            else if (_currentTimeDying >= _currentPlant.timeToDie)
            {
                CurrentPlantState = PlantState.Dead;
            }
        }

        /**
         * Pop out the plant from the plot when the plant is mature
         */
        private void PopPlant()
        {
            _rigidbody.isKinematic = false;
            _rigidbody.AddForce(Vector3.up * _popForce, ForceMode.Impulse);
            float randomSpin = Random.Range(-0.2f, 0.2f);
            _rigidbody.AddTorque(new Vector3(randomSpin, 0, randomSpin), ForceMode.Impulse);
        }
        
        /**
         * Calculate the wetness rate (between 0-1) of the plant
         */
        public float CalculateWetness()
        {
            return Mathf.Clamp01((_currentWaterLevel - _currentPlant.minWater) / (_currentPlant.maxWater - _currentPlant.minWater));
        }
    }
}