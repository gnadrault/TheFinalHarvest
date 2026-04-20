using System.Collections;
using Controllers;
using TMPro;
using UnityEngine;

namespace Utilities
{
    public class OnBoxTrigger : MonoBehaviour
    {
        [SerializeField] private GameObject textPrefab;
        
        /**
         * Detect plant into the box, add hunger points, destroy the plant, display points
         */
        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out PlantController plantController))
            {
                StartCoroutine(HandlePlantAccepted(plantController));
            }
        }

        private IEnumerator HandlePlantAccepted(PlantController plant)
        {
            Rigidbody plantRb = plant.GetComponent<Rigidbody>();
            plantRb.linearVelocity = Vector3.zero;
            
            float hungerPoints = plant.NutritionalValue;
            yield return new WaitForSeconds(0.2f);
            
            Vector3 spawnPoint = plant.transform.position;
            
            Destroy(plant.gameObject);
            
            GameObject pointText = Instantiate(textPrefab, spawnPoint, Quaternion.identity);
            
            TextMeshPro textMeshPro = pointText.GetComponent<TextMeshPro>();
            textMeshPro.SetText($"+{plant.NutritionalValue}");
            
            GameManager.Instance.AddHunger(hungerPoints);
            Destroy(textMeshPro, 0.5f);
        }
    }
}
