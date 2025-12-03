using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class SimpleRebindUI : MonoBehaviour
{
    public InputActionReference actionReference;
    public TMP_Text bindingText;
    public int bindingIndex = 0;

    public void UpdateBindingText()
    {
        if (actionReference == null || bindingText == null) return;

        var displayString = actionReference.action.GetBindingDisplayString(bindingIndex);
        bindingText.text = displayString;
    }

    private void OnEnable()
    {
        UpdateBindingText();
    }
}
