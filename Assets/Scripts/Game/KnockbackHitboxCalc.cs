using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnockbackHitboxCalc : MonoBehaviour
{
    public float newKBForceH;
    public float newKBForceV;
    public float newKBCounter;
    public float newOGhitStun;
    public float newKBtotalTime;
    public float newHitStun;
    public int newDamageAmount;
    public bool newKnockFromRight;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
        private void OnTriggerEnter2D(Collider2D collision)
    {


        if (collision.gameObject.tag == "Box")
        {
            
            Debug.Log("Hit");
            if (collision.transform.position.x >= transform.position.x)
            {
                newKnockFromRight = false;
                newHitStun = newOGhitStun;

                Debug.Log("ShouldFly");
            }

            else
            {
                newKnockFromRight = true;
                newHitStun = newOGhitStun;
            }
        }
        }
    }
