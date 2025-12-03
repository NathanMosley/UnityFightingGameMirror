using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class ControlsCanvasPerPlayer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] CanvasGroup playerUICanvasGroup;
    [SerializeField] CanvasGroup OtherOne;
    public int playerID = 1;
    void Start()
    {
        // Example: Assuming Player 1 controls this UI
        if (playerID == 1) // Replace with your actual player identification logic
        {
            playerUICanvasGroup.interactable = true;
        }
        else
        {
            playerUICanvasGroup.interactable = false;
        }
    }
}
