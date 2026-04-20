using Data;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Utilities
{
    public class PlantSelector : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionReference previousActionRef;
        [SerializeField] private InputActionReference nextActionRef;
    
        [Header("Data")]
        [SerializeField] private PlantData[] availablePlantsData;
        [SerializeField] private PanelPlantUI panelPlantUIPrefab;
        [SerializeField] private Transform panelPlantsContainer;
    
        private int _currentIndexPlantPrefabSelected;
        public static PlantSelector Instance;
        private PanelPlantUI[] _panelPlantUIs;
    
        public PlantData SelectedPlantData => availablePlantsData[_currentIndexPlantPrefabSelected];
    
        private void Awake()
        {
            // Singleton
            if (Instance == null)
            {
                Instance = this;
                BuildHUD();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void BuildHUD()
        {
            _panelPlantUIs = new PanelPlantUI[availablePlantsData.Length];
            for (int i=0; i<availablePlantsData.Length; i++)
            {
                int lastIndex = panelPlantsContainer.childCount - 1;
                PanelPlantUI panel = Instantiate(panelPlantUIPrefab, panelPlantsContainer, false);
                panel.Initialize(availablePlantsData[i]);
                panel.transform.SetSiblingIndex(lastIndex);
                _panelPlantUIs[i] = panel;
            }
            _panelPlantUIs[_currentIndexPlantPrefabSelected].SetSelected(true);
        }
    
        private void OnEnable()
        {
            nextActionRef.action.performed += OnSelectNextPlant;
            previousActionRef.action.performed += OnSelectPreviousPlant;
        }

        private void OnDisable()
        {
            nextActionRef.action.performed -= OnSelectNextPlant;
            previousActionRef.action.performed -= OnSelectPreviousPlant;
        }
    
        /**
         * Change to the previous selected plant
         */
        private void OnSelectPreviousPlant(InputAction.CallbackContext obj)
        {
            int oldIndex = _currentIndexPlantPrefabSelected;
            if (_currentIndexPlantPrefabSelected > 0)
            {
                _currentIndexPlantPrefabSelected--;
            }
            else
            {
                _currentIndexPlantPrefabSelected = availablePlantsData.Length - 1;
            }
            SetSelectedPlantPanel(oldIndex, _currentIndexPlantPrefabSelected);
        }
    
        /**
         * Change to the next selected plant
         */
        private void OnSelectNextPlant(InputAction.CallbackContext obj)
        {
            int oldIndex = _currentIndexPlantPrefabSelected;
            if (_currentIndexPlantPrefabSelected < availablePlantsData.Length - 1)
            {
                _currentIndexPlantPrefabSelected++;
            }
            else
            {
                _currentIndexPlantPrefabSelected = 0;
            }
            SetSelectedPlantPanel(oldIndex, _currentIndexPlantPrefabSelected);
        }

        private void SetSelectedPlantPanel(int oldIndex, int newIndex)
        {
            _panelPlantUIs[oldIndex].SetSelected(false);
            _panelPlantUIs[newIndex].SetSelected(true);
        }
    }
}
