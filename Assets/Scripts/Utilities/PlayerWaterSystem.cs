using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Utilities
{
    public class PlayerWaterSystem : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TextMeshProUGUI waterLevelText;
    
        [Header("Variables")]
        [SerializeField] private int playerWaterMaxCapacity = 200;
        [SerializeField] private float speedConsume = 20f;
        [SerializeField] private float speedRecharge = 20f;
    
        [Header("References")]
        [SerializeField] private Image waterFill;
    
        [Header("SFX")]
        [SerializeField] private AudioClip wateringClip;
    
        private AudioSource _audioSource;
        private float _currentWaterStock;
        
        public static PlayerWaterSystem Instance;
        public bool CanRechargeWater => _currentWaterStock < playerWaterMaxCapacity;
        public bool CanSpray => _currentWaterStock > 0;
    
        private void Awake()
        {
            // Singleton
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    
        private void Start()
        {
            _currentWaterStock = playerWaterMaxCapacity;
        }

        public void Update()
        {
            switch (PlayerManager.Instance.ToolAction)
            {
                case ToolAction.Water:
                    SprayOnPlot();
                    break;
                case ToolAction.Recharge:
                    RechargeFromWaterTank();
                    break;
            }
        
            waterFill.fillAmount = _currentWaterStock / playerWaterMaxCapacity;
            waterLevelText.text = (int)_currentWaterStock + " / " +  playerWaterMaxCapacity;
        }

        /**
     * Spray on plot => growing plant
     */
        private void SprayOnPlot()
        {
            float amount = Time.deltaTime * speedConsume;
            _currentWaterStock -= amount;
            if (_currentWaterStock < 0)
            {
                _currentWaterStock = 0;
            }
            if (PlayerSensor.Instance.PlotController)
            {
                PlayerSensor.Instance.PlotController.Spray(amount);
            }
        }

        /**
         * Recharging water level from water tank
         */
        private void RechargeFromWaterTank()
        {
            if (PlayerSensor.Instance.WaterTankController)
            {
                float amount = PlayerSensor.Instance.WaterTankController.ConsumeWater(Time.deltaTime * speedRecharge);
                _currentWaterStock += amount;
                if (_currentWaterStock > playerWaterMaxCapacity)
                {
                    _currentWaterStock = playerWaterMaxCapacity;
                }
            }
        }
    }
}
