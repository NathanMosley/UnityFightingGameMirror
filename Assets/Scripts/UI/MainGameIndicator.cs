using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class MainGameIndicator : MonoBehaviour
{

    [SerializeField] RectTransform[] charBtn;
    [SerializeField] RectTransform indicator;
    [SerializeField] GameObject indie;
    [SerializeField] GameObject optionsScreen;
    [SerializeField] GameObject mainScreen;
    [SerializeField] float moveDelay;
    [SerializeField] GameObject uiAnimation;

    private bool _run = true;

    private float _time = 0;

    private float _aniTime = 0;


    int indicatorpos;
    float moveTimer;

    float firstMove;
    GameObject lr;

    private bool _holdDown;

    private float limitcheck;

    private bool overLimit;

    // Start is called before the first frame update
    private void Awake()
    {
        _run = false;
    }

    private void indMove()
    {
        _aniTime += Time.deltaTime;
        if (_aniTime > .4)
        {
            if (limitcheck >= 5)
            {
                overLimit = true;
            }
            if (limitcheck <= -5)
            {
                overLimit = false;
            }
            if (overLimit == false)
            {
                indie.transform.position += new Vector3(0, 2f, 0);
                limitcheck += 2f;
            }
            
            if (overLimit == true)
            {
                indie.transform.position += new Vector3(0, -2f, 0);
                limitcheck -= 2f;
            }
            
            _aniTime = 0;
        }
        
        
        Debug.Log(indie.transform.position);
    }
    // Update is called once per frame
    void Update()
    {
        indMove();


        var gamepad = Gamepad.current;
        if (_run == false)
        {
            _time += Time.unscaledDeltaTime;
        }
        if (_time > .2)
        {
            _run = true;
            _time = 0;
        }
        if (_run)
        {


            Debug.Log(indicatorpos);
            if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.X) || Input.GetKey(KeyCode.Return))
            {
                AudioManager.Instance.Play(AudioManager.SoundType.uiScreen);
                if (indicatorpos == 0)
                {
                    resumeGame();
                }
                else if (indicatorpos == 2)
                {
                    OpenOptions();
                }
                else if (indicatorpos == 1)
                {
                    endGame();
                }
            }
            
            if (gamepad != null)
            {
                if(Gamepad.current.buttonEast.wasPressedThisFrame || Gamepad.current.buttonSouth.wasPressedThisFrame)
                {
                    AudioManager.Instance.Play(AudioManager.SoundType.uiScreen);
                    if (indicatorpos == 0)
                    {
                        resumeGame();
                    }
                    else if (indicatorpos == 1)
                    {
                        endGame();
                    }
                }
            }
                firstMove += Time.unscaledDeltaTime;



            if (firstMove > .1f)
            {
                indie.SetActive(true);
            }


            if (moveTimer < moveDelay)
            {
                moveTimer += Time.unscaledDeltaTime;
            }
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                if (moveTimer >= moveDelay)
                {
                    AudioManager.Instance.Play(AudioManager.SoundType.uiScreen);

                    if (indicatorpos < charBtn.Length - 1)
                    {
                        indicatorpos++;
                    }
                    else
                    {
                        indicatorpos = 0;
                    }
                    moveTimer = 0;
                }
            }
            else if (gamepad != null && Gamepad.current.leftStick.value.y < -.5)
            {
                if (moveTimer >= moveDelay)
                {
                    AudioManager.Instance.Play(AudioManager.SoundType.uiScreen);

                    if (indicatorpos < charBtn.Length - 1)
                    {
                        indicatorpos++;
                    }
                    else
                    {
                        indicatorpos = 0;
                    }
                    moveTimer = 0;
                }
            }
            else if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                if (moveTimer >= moveDelay)
                {
                    AudioManager.Instance.Play(AudioManager.SoundType.uiScreen);
                    if (indicatorpos > 0)
                    {
                        indicatorpos--;
                    }
                    else
                    {
                        indicatorpos = charBtn.Length - 1;
                    }
                    moveTimer = 0;
                }
            }
            else if (gamepad != null)
            {
                if (Gamepad.current.leftStick.value.y > .5)
                {
                    if (moveTimer >= moveDelay)
                    {
                        AudioManager.Instance.Play(AudioManager.SoundType.uiScreen);
                        if (indicatorpos > 0)
                        {
                            indicatorpos--;
                        }
                        else
                        {
                            indicatorpos = charBtn.Length - 1;
                        }
                        moveTimer = 0;
                    }
                }
            }
            if (charBtn == null)
            {
                indicatorpos = 1;
            }
            else
            {
                indicator.localPosition = charBtn[indicatorpos].localPosition;
            }
        }
    }

    public void HoverOnButton(int btnPos)
    {
        indicatorpos = btnPos;
        AudioManager.Instance.Play(AudioManager.SoundType.uiScreen);

    } 

    public void resumeGame()
    {
        Time.timeScale = 1;
        mainScreen.SetActive(false);
        
    }

    public void OpenOptions()
    {
        uiAnimation.GetComponent<UIAnimationMainGame>().enabled = true;
        optionsScreen.SetActive(true);
        _time = 0;
        _run = false;
        mainScreen.SetActive(false);
        GetComponent<MainGameIndicator>().enabled = false;

    }

    public void endGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("TitleSceen");
    }
    }


