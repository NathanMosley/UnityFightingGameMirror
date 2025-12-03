using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Audio;
using UnityEngine.EventSystems;

public class UIoptions : MonoBehaviour
{

    [SerializeField] Toggle fullscreenTog, vsynchTog;

    [SerializeField] GameObject optionsScreen;

    [SerializeField] GameObject titleScreen;

    [SerializeField] GameObject selectablesTitle;

    [SerializeField] GameObject firstToggle;

    public List<ResItem> resolutions = new List<ResItem>();

    private int selectedResolution;

    [SerializeField] TMP_Text resolutionlabel;

    public AudioMixer theMixer;

    [SerializeField] TMP_Text masterLabel, musicLabel, sfxLabel;

    [SerializeField] Slider masterSlider, musicSlider, sfxSlider;

    [SerializeField] CanvasGroup main;

    [SerializeField] CanvasGroup options;

    [SerializeField] GameObject forground;



    
    public void CloseOptions()
    {
        Debug.Log("checking3");
        selectablesTitle.GetComponent<TitleScreenIndicator>().enabled = true;
        titleScreen.SetActive(true);
        main.alpha = 1.0f;
        titleScreen.transform.localScale = Vector3.one;
        forground.transform.localScale = Vector3.one;  
        options.alpha = 0f;
        
        // set title screen script to false as well to make sure that the ui doesn't bug out with slection
        optionsScreen.SetActive(false);
        optionsScreen.GetComponent<UIoptions>().enabled = false;
    }


    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("checking");

        EventSystem.current.SetSelectedGameObject(firstToggle);
        
        fullscreenTog.isOn = Screen.fullScreen;

        if (QualitySettings.vSyncCount == 0)
        {
            vsynchTog.isOn = false;
        }
        else
        {
            vsynchTog.isOn = true;
        }

        bool foundRes = false;
        for (int i = 0; i < resolutions.Count; i++) 
        {
            if(Screen.width == resolutions[i].horizontal && Screen.height == resolutions[i].vertical)
            {
                foundRes = true;

                selectedResolution = i;

                UpdateResLabel();
            }
        }

        if (!foundRes) 
        {
            ResItem newRes = new ResItem();
            newRes.horizontal = Screen.width;
            newRes.vertical = Screen.height;

            resolutions.Add(newRes);
            selectedResolution = resolutions.Count - 1;

            UpdateResLabel();
        }

        float vol = 0f;
        theMixer.GetFloat("MasterVol", out vol);
        masterSlider.value = vol;
        theMixer.GetFloat("MusicVol", out vol);
        musicSlider.value = vol;
        theMixer.GetFloat("SFXVol", out vol);
        sfxSlider.value = vol;

        masterLabel.text = Mathf.RoundToInt((masterSlider.value + 80) * 1.25f).ToString();
        musicLabel.text = Mathf.RoundToInt((musicSlider.value + 80) * 1.25f).ToString();
        sfxLabel.text = Mathf.RoundToInt((sfxSlider.value + 80) * 1.25f).ToString();

    }

    

    public void ResLeft()
    {
        selectedResolution--;
        if (selectedResolution < 0)
        {
            selectedResolution = 0;
        }

        UpdateResLabel();
    }

    public void ResRight()
    {
        selectedResolution++;
        if (selectedResolution > resolutions.Count - 1)
        {
            selectedResolution = resolutions.Count - 1;
        }

        UpdateResLabel();
    }

    public void UpdateResLabel()
    {
        resolutionlabel.text = resolutions[selectedResolution].horizontal.ToString() + "x" + resolutions[selectedResolution].vertical.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ApplyGraphics()
    {
        ///Screen.fullScreen = fullscreenTog.isOn;

        if (vsynchTog.isOn)
        {
            QualitySettings.vSyncCount = 1;
        }
        else
        {
            QualitySettings.vSyncCount = 0;
        }
        Screen.SetResolution(resolutions[selectedResolution].horizontal, resolutions[selectedResolution].vertical, fullscreenTog.isOn);
    }

    public void SetMasterVol()
    {
        masterLabel.text = Mathf.RoundToInt((masterSlider.value+80)*1.25f).ToString();

        theMixer.SetFloat("MasterVol", masterSlider.value);

        PlayerPrefs.SetFloat("MasterVol", masterSlider.value );

    }
    public void SetMusicVol()
    {
        musicLabel.text = Mathf.RoundToInt((musicSlider.value + 80) * 1.25f).ToString();

        theMixer.SetFloat("MusicVol", musicSlider.value);

        PlayerPrefs.SetFloat("MusicVol", musicSlider.value);
    }
    public void SetSFXVol()
    {
        sfxLabel.text = Mathf.RoundToInt((sfxSlider.value + 80) * 1.25f).ToString();

        theMixer.SetFloat("SFXVol", sfxSlider.value);

        PlayerPrefs.SetFloat("SFXVol", sfxSlider.value);
    }

}

[System.Serializable]
public class ResItem
{
    public int horizontal, vertical;
}