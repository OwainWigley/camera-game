using UnityEngine;

namespace Eyeware.BeamEyeTracker.Unity
{
    public class Cube : MonoBehaviour 
    {
        public int changeInHealth = 0;

        private void OnTriggerEnter(Collider other)
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
                playerHealth.SetHealth(playerHealth.CurrentHealth + changeInHealth);
        }
    }
}
