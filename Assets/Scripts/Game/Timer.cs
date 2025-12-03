using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    private float remainingTime;
    private float countDown;

    [SerializeField] GameObject IntroScreen;
    [SerializeField] GameObject Go;



    private PlayerController currrentHealthP1;
    private PlayerController currrentHealthP2;
    

    [SerializeField] TextMeshProUGUI winner;
    [SerializeField] GameObject endScreen;
    private float l;
    private void Start()
    {
        Go.SetActive(true);
        Time.timeScale = 1.0f;
        remainingTime = 99f;
        countDown = .5f;
    }
    // Update is called once per frame
    void Update()
    {
        countDown -= Time.deltaTime;

        if (countDown < -.5)
        {
            Go.SetActive(false);
        }
        
        GameObject targetObject = GameObject.Find("Player ControllerBetterControls (1)"); // Or GameObject.FindWithTag("TagName");
        GameObject targetObject2 = GameObject.Find("Player ControllerBetterControls (2)");
        currrentHealthP1 = targetObject.GetComponent<PlayerController>();
        currrentHealthP2 = targetObject2.GetComponent<PlayerController>();
        Debug.Log(currrentHealthP1.currrentHealth);
        Debug.Log(currrentHealthP2.currrentHealth);
        GameOver();
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }
        else if (remainingTime < 0)
        {
            remainingTime = 0;

            timerText.color = Color.red;
            TimeOut();
        }
        int seconds = Mathf.CeilToInt(remainingTime % 99);
        timerText.text = string.Format("{0}", seconds);
        
    }
    private void GameOver()
    {
        if (currrentHealthP1.currrentHealth < 0 && currrentHealthP2.currrentHealth < 0)
        {
            endScreen.SetActive(true);
            Time.timeScale = 0.0f;
            winner.text = "Tie";
        }
        if (currrentHealthP2.currrentHealth < 0)
        {
            endScreen.SetActive(true);
            Time.timeScale = 0.0f;
            winner.text = "Player 1 Wins";
        }
        if (currrentHealthP1.currrentHealth < 0)
        {
            endScreen.SetActive(true);
            Time.timeScale = 0.0f;
            winner.text = "Player 2 Wins";
        }
    }
    private void TimeOut()
    {
        if (currrentHealthP1.currrentHealth > currrentHealthP2.currrentHealth)
        {
            endScreen.SetActive(true);
            Time.timeScale = 0.0f;
            winner.text = "Player 1 Wins";
        }
        if (currrentHealthP1.currrentHealth < currrentHealthP2.currrentHealth)
        {
            endScreen.SetActive(true);
            Time.timeScale = 0.0f;
            winner.text = "Player 2 Wins";
        }
        if (currrentHealthP1.currrentHealth == currrentHealthP2.currrentHealth)
        {
            endScreen.SetActive(true);
            Time.timeScale = 0.0f;
            winner.text = "Tie";
        }
    }
    public void RestartScene()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Title()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("TitleSceen");
    }
}
