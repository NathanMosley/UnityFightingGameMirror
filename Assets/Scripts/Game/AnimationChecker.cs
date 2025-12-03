using System.Collections;
using UnityEngine;

public class AnimationChecker : MonoBehaviour
{
    public bool AnimationEnd;

    public bool AnimationStart;

    public bool launchSmallFireball;

    public bool launchBigFireball;
    public void OnAnimationEnd()
    {
        AnimationStart = false;
        AnimationEnd = true;
        // Perform actions here, like enabling another component, changing state, etc.
    }
    public void launchFireballSmall()
    {
        launchSmallFireball = true;
    }
    public void pastLaunchSmallFireball()
    {
        launchSmallFireball = false;
    }
    public void launchFireballBig()
    {
        launchBigFireball = true;
    }


    private IEnumerator wait()
    {
        yield return new WaitForSeconds(.05f);
        yield break;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(launchSmallFireball);
    }
}
