using Controllers;
using UnityEngine;

namespace Utilities
{
    public class MagneticAttractorSystem : MonoBehaviour
    {
        [SerializeField] private Transform targetPosition;
        [SerializeField] private float magnetForce = 10;
        [SerializeField] private float dampingForce = 6;
    
        /**
         * Use magnet on objet inside beam to the target point
         */
        private void OnTriggerStay(Collider other)
        {
            if (PlayerManager.Instance.ToolAction == ToolAction.Magnet &&
                other.TryGetComponent(out PlantController plant))
            {
                Rigidbody plantRb = other.attachedRigidbody;
                Vector3 direction = targetPosition.position - plantRb.position;
                Vector3 velocityTarget = direction * magnetForce;
                Vector3 force = (velocityTarget - plantRb.linearVelocity) * dampingForce; 
                plantRb.AddForce(force, ForceMode.Acceleration);
            }
        }
    }
}
