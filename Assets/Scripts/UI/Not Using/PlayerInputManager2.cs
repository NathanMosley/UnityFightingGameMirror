using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager2 : MonoBehaviour
{
    private bool wasdJoined = false;
    private bool gamepadJoined = false;

    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private SimpleRebindUI rebindUI; // Assign in inspector

    private PlayerInput playerInput;

    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    void Update()
    {


        if (!wasdJoined && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            playerInput.SwitchCurrentControlScheme("WASD", Keyboard.current);
            wasdJoined = true;
            Debug.Log(playerInput.ToString());
        }

        if (!gamepadJoined && Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame)
        {
            playerInput.SwitchCurrentControlScheme("Gamepad", Gamepad.current);
            gamepadJoined = true;

        }
    }
}