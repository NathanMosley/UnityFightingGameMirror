using UnityEngine;
using UnityEngine.InputSystem;

namespace UnityEngine.InputSystem.Samples.RebindUI
{
    public class RebindBindingSwitcher : MonoBehaviour
    {

        public RebindActionUI rebindUI;
        public string keyboardGroup = "Arrows";   // match Groups column for keyboard
        public string gamepadGroup = "Gamepad";  // match Groups column for gamepad

        public void UseKeyboardBinding()
        {
            SetBindingForGroup(keyboardGroup);
        }

        public void UseGamepadBinding()
        {
            SetBindingForGroup(gamepadGroup);
        }

        void SetBindingForGroup(string group)
        {
            if (rebindUI == null || rebindUI.actionReference == null)
                return;

            var action = rebindUI.actionReference.action;
            var index = action.GetBindingIndex(InputBinding.MaskByGroup(group));
            if (index < 0)
            {
                Debug.LogWarning($"No binding with group '{group}' on action {action}");
                return;
            }

            // Point RebindActionUI at this binding instead of the keyboard one
            rebindUI.bindingId = action.bindings[index].id.ToString();
            rebindUI.UpdateBindingDisplay();

            Debug.Log($"Rebind UI now targets {group} binding {index} ({action.bindings[index].path})");
        }
    }
}