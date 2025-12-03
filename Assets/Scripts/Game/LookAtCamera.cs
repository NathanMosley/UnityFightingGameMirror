using UnityEngine;

public class OrientToCamera : MonoBehaviour
{
    [SerializeField] GameObject sprite;

    void Update()
    {
        if (sprite.transform.localScale.x > 0)
        {
            gameObject.transform.localScale = new Vector3(-1,1,1);
        }
        else
        {
            gameObject.transform.localScale = new Vector3(1, 1, 1);
        }
    }
}

