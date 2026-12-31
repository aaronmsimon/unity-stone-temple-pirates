using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

namespace STP.Input
{
    [CreateAssetMenu(fileName = "InputReader", menuName = "Game/Input Reader")]
    public class InputReader : ScriptableObject, InputActions.ITempleActions
    {
        // Temple
        public event UnityAction<float> moveCharacterEvent;
        public event UnityAction<bool> aimStonePowerEvent;
        public event UnityAction<Vector2> moveAimReticleEvent;
        public event UnityAction activateStonePowerEvent;
        public event UnityAction jumpEvent;
        public event UnityAction jumpCancelledEvent;

        private InputActions inputActions;

        private void OnEnable()
        {
            if (inputActions == null)
            {
                inputActions = new InputActions();
                inputActions.Temple.SetCallbacks(this);
            }

            EnableTempleInput();
        }

        private void OnDisable()
        {
            DisableAllInput();
        }

        // Temple

        public void OnMoveCharacter(InputAction.CallbackContext context)
        {
        	if (moveCharacterEvent != null)
        	{
        		moveCharacterEvent?.Invoke(context.ReadValue<float>());
        	}
        }

        public void OnAimStonePower(InputAction.CallbackContext context)
        {
            if (context.phase == InputActionPhase.Started)
                aimStonePowerEvent?.Invoke(true);
            if (context.phase == InputActionPhase.Canceled)
                aimStonePowerEvent?.Invoke(false);
        }

        public void OnMoveAimReticle(InputAction.CallbackContext context)
        {
            if (moveAimReticleEvent != null)
            {
                moveAimReticleEvent?.Invoke(context.ReadValue<Vector2>());
            }
        }

        public void OnActivateStonePower(InputAction.CallbackContext context)
        {
            if (context.phase == InputActionPhase.Performed)
                activateStonePowerEvent?.Invoke();
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.phase == InputActionPhase.Started)
                jumpEvent?.Invoke();
            if (context.phase == InputActionPhase.Canceled)
                jumpCancelledEvent?.Invoke();
        }

        // Enable/Disable

        public void EnableTempleInput()
        {
            inputActions.Temple.Enable();
        }

        public void DisableAllInput()
        {
            inputActions.Temple.Disable();
        }
    }
}
