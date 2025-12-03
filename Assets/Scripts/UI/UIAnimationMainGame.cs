using UnityEngine;

public class UIAnimationMainGame : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    [SerializeField] CanvasGroup mainScreen;
    [SerializeField] CanvasGroup blankscreen;
    [SerializeField] CanvasGroup optionScreen;
    [SerializeField] GameObject transition;
    [SerializeField] GameObject main;
    [SerializeField] GameObject selector;
    [SerializeField] GameObject forground;
    [SerializeField] Camera mainOne;

    private float time;

    private bool finish;

    public Vector3 scaleIncrement = new Vector3(0.1f, 0.1f, 0.1f); // Add 0.1 to each axis

    public void IncreaseSize()
    {
        main.transform.localScale += scaleIncrement;
        forground.transform.localScale += scaleIncrement;
    }

    void Start()
    {
     transition.SetActive(true);   
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (finish == false) { 
            transition.SetActive (true);
            blankscreen.alpha += .025f; 
        }

        IncreaseSize();
        time = time += Time.deltaTime;
        mainScreen.alpha -= .025f;
        
        if (time > .5f)
        {
            optionScreen.alpha += .05f;
        }
        if (finish == false && blankscreen.alpha == 1)
        {
            finish = true;
            blankscreen.alpha = 0;
        }

        if (optionScreen.alpha == 1) {
            main.SetActive(false);
            finish = false;
            time = 0;
            transition.SetActive(false);
            selector.GetComponent<MainGameIndicator>().enabled = false;
            GetComponent<UIAnimationMainGame>().enabled = false;

        }
    }
}
