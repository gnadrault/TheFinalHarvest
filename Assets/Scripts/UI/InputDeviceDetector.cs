using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

namespace UI
{
    public class InputDeviceDetector : MonoBehaviour
    {
        public static bool IsGamepad { get; private set; }

        private void OnEnable()
        {
            InputSystem.onAnyButtonPress.Call(OnAnyButtonPressed);
        }

        void OnAnyButtonPressed(InputControl control)
        {
            IsGamepad = control.device is Gamepad;
        }
    }
}
