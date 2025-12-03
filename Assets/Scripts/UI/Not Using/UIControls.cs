using UnityEngine;

public class UIControls : MonoBehaviour
{
    [SerializeField] GameObject mainScreen;
    [SerializeField] GameObject controlsScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CloseControls()
    {
        mainScreen.SetActive(true);
        controlsScreen.SetActive(false);
    }
}
