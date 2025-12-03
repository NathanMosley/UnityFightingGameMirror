using UnityEngine;
using UnityEngine.InputSystem;

public class BringDataP1 : MonoBehaviour
{
    private PlayerInput playerInput;
    private PlayerInput V2;

    private SpriteRenderer spriteRenderer;


    private InputDevice lastDevice; // Track last assigned device to avoid repeated switching

    void Start()
    {
        playerInput = GameObject.Find("PlayerContorllerDataHolder").GetComponent<PlayerInput>();
        V2 = GameObject.Find("Player ControllerBetterControls (1)").GetComponent<PlayerInput>();

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        Debug.Log(spriteRenderer.sprite);

        // Example: Set the sprite color to red when the game starts
        spriteRenderer.color = Color.green;


        lastDevice = null;
    }

    void Update()
    {
        var currentDevices = playerInput.devices;

        if (currentDevices.Count > 0)
        {
            var currentDevice = currentDevices[0];

            // Only switch if device changed
            if (currentDevice != lastDevice)
            {
                if (currentDevice is Gamepad)
                {
                    V2.SwitchCurrentControlScheme("Gamepad", currentDevice);
                    Debug.Log("Switched V2 to Gamepad with device: " + currentDevice.displayName);
                }
                else if (currentDevice is Keyboard)
                {
                    V2.SwitchCurrentControlScheme("WASD", currentDevice);
                    Debug.Log("Switched V2 to WASD with device: " + currentDevice.displayName);
                }

                lastDevice = currentDevice;
            }
        }
    }
}
