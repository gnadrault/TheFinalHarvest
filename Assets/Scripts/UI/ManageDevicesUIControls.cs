using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ManageDevicesUIControls : MonoBehaviour
    {
        [SerializeField] private Image useToolControl;
        [SerializeField] private Image leftKeyPlants;
        [SerializeField] private Image rightKeyPlants;
    
        [SerializeField] private Sprite useToolSprite;
        [SerializeField] private Sprite leftKeyPlantSprite;
        [SerializeField] private Sprite rightKeyPlantSprite;
    
        [SerializeField] private Sprite useToolSpriteGamePad;
        [SerializeField] private Sprite leftKeyPlantSpriteGamePad;
        [SerializeField] private Sprite rightKeyPlantSpriteGamePad;

        private bool _lastDeviceGamepad;

        private void Update()
        {
            if (_lastDeviceGamepad == InputDeviceDetector.IsGamepad) return;
            
            UpdateUIForDevice(InputDeviceDetector.IsGamepad);
            _lastDeviceGamepad = InputDeviceDetector.IsGamepad;
        }

        private void UpdateUIForDevice(bool isGamepad)
        {
            useToolControl.sprite = isGamepad ? useToolSpriteGamePad : useToolSprite;
            leftKeyPlants.sprite = isGamepad ? leftKeyPlantSpriteGamePad : leftKeyPlantSprite;
            rightKeyPlants.sprite = isGamepad ? rightKeyPlantSpriteGamePad : rightKeyPlantSprite;
        }
    }
}
