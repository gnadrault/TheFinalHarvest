using Controllers;
using UnityEngine;

namespace Utilities
{
    public class PlayerSensor : MonoBehaviour
    {
        private PlotController _plotController;
        private WaterTankController _waterTankController;
    
        public static PlayerSensor Instance;
    
        public PlotController PlotController => _plotController;
        public WaterTankController WaterTankController => _waterTankController;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /**
     * Try to get the interactable object below the player
     */
        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out PlotController plotController))
            {
                _plotController = plotController;
            } 
            else if (other.TryGetComponent(out WaterTankController waterTankController))
            {
                _waterTankController = waterTankController;
            }
        }

        /**
     * Reset current interactable object on exit
     */
        private void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out PlotController plotController) && plotController == _plotController)
            {
                _plotController = null;
            }
            else if (other.TryGetComponent(out WaterTankController waterTankController) && waterTankController == _waterTankController)
            {
                _waterTankController = null;
            }
        }
    }
}
