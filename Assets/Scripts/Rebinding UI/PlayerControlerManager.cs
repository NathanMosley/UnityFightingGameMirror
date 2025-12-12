using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerControlerManager : MonoBehaviour
{

    private bool wasdJoined = false;
    private bool arrowsJoined = false;
    private bool gamepadJoined = false;

    private PlayerInput playerInput;

    [SerializeField] GameObject ui1;
    [SerializeField] GameObject ui2;
    [SerializeField] GameObject ui3;
    [SerializeField] GameObject game;
    [SerializeField] GameObject key;
    [SerializeField] private TextMeshProUGUI player1ControllerNameText; // Assign in Inspector
    [SerializeField] private Toggle gamepad1;

    private bool hasUsed;

    private void Awake()
    {
        playerInput = GameObject.Find("PlayerContorllerDataHolder").GetComponent<PlayerInput>();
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
        player1ControllerNameText.text = $"Controller: WASD";
        if (gamepad1.isOn)
        {
            gamepad1.SetIsOnWithoutNotify(false);
        }
        game.SetActive(false);
        key.SetActive(true);
    }
    public void ChangeUiGamepad()
    {
        if (Gamepad.current == null) { }
        else
        {
            ui3.SetActive(true);
            playerInput.SwitchCurrentControlScheme("Gamepad", Gamepad.current);
            game.SetActive(true);
            key.SetActive(false);
            //key.SetActive(false);
            hasUsed = true;
        }
    }
    public void Uncheckmark()
    {
        hasUsed = false;
    }
    public void PlayGame()
    {
        SceneManager.LoadScene("FirstSceneTesting");
    }
}
