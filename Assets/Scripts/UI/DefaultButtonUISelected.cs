using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
    public class DefaultButtonUISelected : MonoBehaviour
    {
        [SerializeField] private GameObject defaultButton;

        private void OnEnable()
        {
            if (defaultButton != null)
            {
                EventSystem.current.SetSelectedGameObject(defaultButton, null);
            }
        }
    }
}
