using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerControlerManager2 : MonoBehaviour
{

    private bool wasdJoined = false;
    private bool arrowsJoined = false;
    private bool gamepadJoined = false;
    [SerializeField] GameObject game;
    [SerializeField] GameObject key;

    private PlayerInput playerInput;

    [SerializeField] GameObject ui1;
    [SerializeField] GameObject ui2;
    [SerializeField] GameObject ui3;

    [SerializeField] private TextMeshProUGUI player2ControllerNameText;

    [SerializeField] private Toggle gamepad2;

    private bool hasUsed;

    private void Awake()
    {
        playerInput = GameObject.Find("PlayerContorllerDataHolder (1)").GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {

        if (hasUsed)
        {
            ui2.SetActive(false);
            ui3.SetActive(false);
            ui1.SetActive(false);
        }







    }

    public void ChangeUiKeyboard()
    {
        ui1.SetActive(true);
        playerInput.SwitchCurrentControlScheme("WASD", Keyboard.current);
        hasUsed = true;
        player2ControllerNameText.text = $"Controller: WASD";
        game.SetActive(false);
        key.SetActive(true);

    }
    public void ChangeUiGamepad()
    {
        if (Gamepad.current == null) { }
        else
        {
            ui3.SetActive(true);
            game.SetActive(true);
            key.SetActive(false);
            hasUsed = true;
        }
    }
    public void ChangeUIArrows()
    {
        ui2.SetActive(true);
        playerInput.SwitchCurrentControlScheme("Arrows", Keyboard.current);
        hasUsed = true;
        player2ControllerNameText.text = $"Controller: Arrows";
        if (gamepad2.isOn)
        {
            gamepad2.SetIsOnWithoutNotify(false);
        }
    }
    public void Uncheckmark()
    {
        hasUsed = false;
    }
}
