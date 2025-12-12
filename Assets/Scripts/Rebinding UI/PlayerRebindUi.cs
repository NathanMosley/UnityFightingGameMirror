using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class SimpleRebindUI : MonoBehaviour
{
    public InputActionReference actionReference;
    public TMP_Text bindingText;
    public string bindingGroup = "Gamepad"; 

    int bindingIndex = -1;
    InputActionRebindingExtensions.RebindingOperation rebindOp;

    void OnEnable()
    {
        if (actionReference == null) return;

        var action = actionReference.action;
        bindingIndex = action.GetBindingIndex(InputBinding.MaskByGroup(bindingGroup));
        if (bindingIndex != -1)
            UpdateBindingText();
    }

    void OnDisable()
    {
        rebindOp?.Dispose();
        rebindOp = null;
    }

    public void StartRebind()
    {
        if (actionReference == null || bindingIndex < 0) return;

        var action = actionReference.action;

        rebindOp?.Cancel();


        action.Disable();

        rebindOp = action.PerformInteractiveRebinding(bindingIndex)
            .OnComplete(operation =>
            {
                action.Enable();            
                UpdateBindingText();         
                operation.Dispose();          
                rebindOp = null;


            });

        rebindOp.Start();
    }

    public void UpdateBindingText()
    {
        if (actionReference == null || bindingText == null) return;
        if (bindingIndex < 0) return;

        bindingText.text = actionReference.action.GetBindingDisplayString(bindingIndex);
    }
}
