using Eyeware.BeamEyeTracker.Unity;
using UnityEngine;
using UnityEngine.InputSystem;

public class MinimapInputHandler : MonoBehaviour
{
    [SerializeField] private ImmersiveHUDPanelBehaviour minimapHud;

    public void OnMinimapToggle(InputValue value)
    {
        if (value.isPressed && minimapHud != null)
            minimapHud.NotifyMapPressed();
    }
}
