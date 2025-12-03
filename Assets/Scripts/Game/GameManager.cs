using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject main;

    public int targetFPS = 60; // Set your desired frame rate 

    Renderer _topWallColor;
    Renderer _bottomWallColor;
    Renderer _leftWallColor;
    Renderer _rightWallColor;
    MeshRenderer RightWall;
    MeshRenderer LeftWall;
    MeshRenderer TopWall;
    MeshRenderer BottomWall;
    private MeshRenderer meshRenderer;
    public Material newMaterial1;
    public Material newMaterial2;

    private bool flying;

    private PlayerController[] players;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        main.SetActive(false);
        Application.targetFrameRate = targetFPS;
        

    }
    
    // Update is called once per frame
    void Update()
    {
        players = FindObjectsOfType<PlayerController>();
        if (!AnyPlayerInHitStun())
        {
            RightWall = GameObject.Find("BottomMirror (3)").GetComponent<MeshRenderer>();
            RightWall.material = newMaterial2;
            TopWall = GameObject.Find("BottomMirror (2)").GetComponent<MeshRenderer>();
            TopWall.material = newMaterial2;
            LeftWall = GameObject.Find("BottomMirror (1)").GetComponent<MeshRenderer>();
            LeftWall.material = newMaterial2;
            BottomWall = GameObject.Find("BottomMirror").GetComponent<MeshRenderer>();
            BottomWall.material = newMaterial2;
            _topWallColor = GameObject.Find("_topWall").GetComponent<Renderer>();
            _topWallColor.material.SetColor("_Color", Color.black);
            _bottomWallColor = GameObject.Find("_bottomWall").GetComponent<Renderer>();
            _bottomWallColor.material.SetColor("_Color", Color.black);
            _leftWallColor = GameObject.Find("_leftWall").GetComponent<Renderer>();
            _leftWallColor.material.SetColor("_Color", Color.black);
            _rightWallColor = GameObject.Find("_rightWall").GetComponent<Renderer>();
            _rightWallColor.material.SetColor("_Color", Color.black);
        }
    }
    private bool AnyPlayerInHitStun()
    {
        foreach (var player in players)
        {
            if (player.KBCounter > 0)
            {
                return true;
            }
        }
        return false;
    }

}
