using Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class PanelPlantUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI valueText;
        [SerializeField] private GameObject selectionPanel;
        [SerializeField] private Image icon;

        public void Initialize(PlantData data)
        {
            nameText.text = data.plantName;
            valueText.text = "+" + data.nutritionalValue;
            icon.sprite = data.sprite;
        }

        public void SetSelected(bool selected)
        {
            selectionPanel.SetActive(selected);
        }
    }
}
