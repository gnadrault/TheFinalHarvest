using UnityEngine;

namespace Controllers
{
    public class WaterTankController : MonoBehaviour
    {
        [Header("Variables")]
        [SerializeField] private float speedRecharge = 20f;
        [SerializeField] private int maxWaterStockCapacity = 500;
        
        [Header("UI")]
        [SerializeField] private Transform waterTransform;
        
        [Header("FX")]
        [SerializeField] private ParticleSystem rechargeAnimation;
        
        private const float MinWaterCapacity = 0f;
        private const float MaxWaterCapacity = 0.4f;

        private float _currentWaterStock;
        
        public bool IsWaterLevelInRange => _currentWaterStock >= 0f && 
                                           _currentWaterStock <= maxWaterStockCapacity;

        private void Start()
        {
            _currentWaterStock = maxWaterStockCapacity;
        }

        public float ConsumeWater(float amount)
        {
            if (_currentWaterStock - amount >= 0)
            {
                _currentWaterStock -= amount;
                return amount;
            }
            _currentWaterStock = 0;
            return 0;
        }

        private void RefillWater(float amount)
        {
            if (_currentWaterStock + amount < maxWaterStockCapacity)
            {
                _currentWaterStock += amount;
            }
            else
            {
                _currentWaterStock = maxWaterStockCapacity;
            }
        }

        private void Update()
        {
            if (PlayerManager.Instance.ToolAction == ToolAction.Recharge)
            {
                if (!rechargeAnimation.isPlaying) rechargeAnimation.Play();
            }
            else
            {
                if (rechargeAnimation.isPlaying) rechargeAnimation.Stop();
                RefillWater(speedRecharge * Time.deltaTime);
            }
            float newHeightWater = MinWaterCapacity + ((_currentWaterStock / maxWaterStockCapacity) * (MaxWaterCapacity - MinWaterCapacity));
            waterTransform.localPosition = new Vector3(waterTransform.localPosition.x, newHeightWater, waterTransform.localPosition.z);
        }
    }
}
