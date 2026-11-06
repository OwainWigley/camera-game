using UnityEngine;
using UnityEngine.Events;

namespace Eyeware.BeamEyeTracker.Unity
{
    [System.Serializable]
    public class HealthChangedEvent : UnityEvent<int>
    {
    }

    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maxHealth = 100;
        [SerializeField] private int currentHealth = 100;
        [SerializeField] private HealthChangedEvent onHealthChanged =
            new HealthChangedEvent();

        public int CurrentHealth => currentHealth;

        private void Awake()
        {
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        }

        public void SetHealth(int newHealth)
        {
            newHealth = Mathf.Clamp(newHealth, 0, maxHealth);

            if (newHealth == currentHealth)
                return;

            currentHealth = newHealth;
            onHealthChanged.Invoke(currentHealth);
        }
    }
}