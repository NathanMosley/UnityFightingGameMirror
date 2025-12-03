using UnityEngine;
using UnityEngine.InputSystem;

public class BringDataP2 : MonoBehaviour
{
    private PlayerInput playerInput;
    private PlayerInput V2;

    private InputDevice lastDevice; // Track last assigned device to avoid repeated switching

    void Start()
    {
        playerInput = GameObject.Find("PlayerContorllerDataHolder (1)").GetComponent<PlayerInput>();
        V2 = GameObject.Find("Player ControllerBetterControls (2)").GetComponent<PlayerInput>();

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
                    V2.SwitchCurrentControlScheme("Arrows", currentDevice);
                    Debug.Log("Switched V2 to Arrows with device: " + currentDevice.displayName);
                }

                lastDevice = currentDevice;
            }
        }
    }
}
