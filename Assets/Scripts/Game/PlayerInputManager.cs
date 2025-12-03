using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
using TMPro;
using UnityEngine.UI;  // TextMeshPro namespace

public class PlayerInputManager : MonoBehaviour
{
    [SerializeField] private PlayerInput playerInput1;
    [SerializeField] private PlayerInput playerInput2;

    [SerializeField] private TextMeshProUGUI player1ControllerNameText; // Assign in Inspector
    [SerializeField] private TextMeshProUGUI player2ControllerNameText;

    [SerializeField] private Toggle keyboard1;
    [SerializeField] private Toggle gamepad1;
    [SerializeField] private Toggle keyboard2;
    [SerializeField] private Toggle gamepad2;

    private List<Gamepad> assignedGamepads = new List<Gamepad>();
    private Dictionary<InputUser, PlayerInput> userPlayerInputMap = new Dictionary<InputUser, PlayerInput>();
    private Dictionary<InputUser, List<InputDevice>> userDevicesMap = new Dictionary<InputUser, List<InputDevice>>();

    public bool AssignGamepadToPlayer(PlayerInput playerInput)
    {
        Gamepad availableGamepad = null;
        foreach (var gp in Gamepad.all)
        {
            if (!assignedGamepads.Contains(gp))
            {
                availableGamepad = gp;
                break;
            }
        }

        if (availableGamepad == null)
        {
            Debug.LogWarning("No unassigned gamepad available.");
            return false;
        }

        InputUser user = playerInput.user;

        if (!userPlayerInputMap.ContainsKey(user))
            userPlayerInputMap.Add(user, playerInput);
        else if (userPlayerInputMap[user] != playerInput)
            userPlayerInputMap[user] = playerInput;

        foreach (var otherUser in InputUser.all)
        {
            if (otherUser != user)
            {
                otherUser.UnpairDevice(availableGamepad);
                if (userPlayerInputMap.TryGetValue(otherUser, out PlayerInput otherPlayerInput))
                {
                    if (otherPlayerInput != null && otherPlayerInput.enabled)
                        otherPlayerInput.DeactivateInput();
                }
                if (userDevicesMap.TryGetValue(otherUser, out List<InputDevice> otherDevices))
                    otherDevices.Remove(availableGamepad);
            }
        }

        InputUser.PerformPairingWithDevice(availableGamepad, user);
        playerInput.SwitchCurrentControlScheme("Gamepad", availableGamepad);

        assignedGamepads.Add(availableGamepad);

        if (!userDevicesMap.ContainsKey(user))
            userDevicesMap[user] = new List<InputDevice>();
        if (!userDevicesMap[user].Contains(availableGamepad))
            userDevicesMap[user].Add(availableGamepad);

        Debug.Log($"Gamepad {availableGamepad.displayName} assigned exclusively to {playerInput.gameObject.name}");

        UpdateControllerText(playerInput);

        return true;
    }

    public void UnassignGamepadFromPlayer(PlayerInput playerInput)
    {
        InputUser user = playerInput.user;

        if (userDevicesMap.TryGetValue(user, out List<InputDevice> devices))
        {
            foreach (var device in devices)
            {
                user.UnpairDevice(device);
                assignedGamepads.Remove(device as Gamepad);
                Debug.Log($"Gamepad {device.displayName} unassigned from {playerInput.gameObject.name}");
            }
            devices.Clear();
        }

        playerInput.DeactivateInput();

        if (userDevicesMap.ContainsKey(user))
            userDevicesMap.Remove(user);
        if (userPlayerInputMap.ContainsKey(user))
            userPlayerInputMap.Remove(user);

        ClearControllerText(playerInput);
        
    }

    private void UpdateControllerText(PlayerInput playerInput)
    {
        var user = playerInput.user;
        if (userDevicesMap.TryGetValue(user, out List<InputDevice> devices) && devices.Count > 0)
        {
            string controllerName = devices[0].displayName;
            if (playerInput == playerInput1 && player1ControllerNameText != null)
            {
                player1ControllerNameText.text = $"Controller: {controllerName}";
            }
            else if (playerInput == playerInput2 && player2ControllerNameText != null)
            {
                player2ControllerNameText.text = $"Controller: {controllerName}";
            }
        }
    }

    private void ClearControllerText(PlayerInput playerInput)
    {
        if (playerInput == playerInput1 && player1ControllerNameText != null)
        {
            player1ControllerNameText.text = "No Controller Assigned";
            
        }
        else if (playerInput == playerInput2 && player2ControllerNameText != null)
        {
            player2ControllerNameText.text = "No Controller Assigned";
            
        }
    }

    // UI wrapper methods for buttons
    public void AssignGamepadToPlayer1() { AssignGamepadToPlayer(playerInput1);
        if (keyboard1.isOn) { 
        keyboard1.SetIsOnWithoutNotify(false);
        }

    }
    public void AssignGamepadToPlayer2()
    {
        AssignGamepadToPlayer(playerInput2);
        if (keyboard2.isOn)
        {
            keyboard2.SetIsOnWithoutNotify(false);
        }
    }
    public void UnassignGamepadFromPlayer1() { 
        UnassignGamepadFromPlayer(playerInput1);
        keyboard1.SetIsOnWithoutNotify(false);
        gamepad1.SetIsOnWithoutNotify(false);
    }
    public void UnassignGamepadFromPlayer2() { UnassignGamepadFromPlayer(playerInput2);
        keyboard2.SetIsOnWithoutNotify(false);
        gamepad2.SetIsOnWithoutNotify(false);
    }
}
