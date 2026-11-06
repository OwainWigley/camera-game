using TMPro;
using UnityEngine;

namespace Eyeware.BeamEyeTracker.Unity
{
    [RequireComponent(typeof(TMP_Text))]
    public class HealthTextDisplay : MonoBehaviour
    {
        private TMP_Text healthText;

        private void Awake()
        {
            healthText = GetComponent<TMP_Text>();
        }

        public void UpdateHealthText(int currentHealth)
        {
            healthText.text = currentHealth.ToString();
        }
    }
}