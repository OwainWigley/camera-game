using Eyeware.BeamEyeTracker.Unity;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Eyeware.BeamEyeTracker.Unity
{
    public class SkillInputHandler : MonoBehaviour
    {
        [SerializeField] private ImmersiveHUDPanelBehaviour skillsHud;

        public void OnLeftSkill(InputValue value) => HandleSkillInput(value);
        public void OnRightSkill(InputValue value) => HandleSkillInput(value);
        public void OnTopSkill(InputValue value) => HandleSkillInput(value);
        public void OnBottomSkill(InputValue value) => HandleSkillInput(value);

        private void HandleSkillInput(InputValue value)
        {
            if (value.isPressed && skillsHud != null)
            {
                skillsHud.NotifySkillPressed();
            }
        }
    }
}