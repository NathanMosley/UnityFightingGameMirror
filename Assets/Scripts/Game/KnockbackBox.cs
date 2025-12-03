using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class KnockbackBox : MonoBehaviour
{
    public int maxHeath = 100;
    public int currrentHealth;
    private Rigidbody2D rb;
    private BoxCollider2D _col;
    public float KBForceH;
    public float KBForceV;
    public float KBCounter;
    public float KBTotalTime;
    public float OGhitStun;
    public float HitStun;
    public int damageAmount;
    public bool wall = false;
    public bool hit = false;
    public bool KnockFromRight;
    public Vector2 oldRbVel;
    Renderer _topWallColor;
    Renderer _bottomWallColor;
    Renderer _leftWallColor;
    Renderer _rightWallColor;
    Renderer _box;

    GameObject fake;

    public void EnableCollisions()
    {
        Physics2D.IgnoreCollision(_col, _platform, false);
        Physics2D.IgnoreCollision(_col, _platform2, false);
        Physics2D.IgnoreCollision(_col, _platform3, false);
        Physics2D.IgnoreCollision(_col, _platform4, false);
        Physics2D.IgnoreCollision(_col, _platform5, false);
    }
    public void DisableCollisions()
    {
        Physics2D.IgnoreCollision(_col, _platform, true);
        Physics2D.IgnoreCollision(_col, _platform2, true);
        Physics2D.IgnoreCollision(_col, _platform3, true);
        Physics2D.IgnoreCollision(_col, _platform4, true);
        Physics2D.IgnoreCollision(_col, _platform5, true);
    }

    public KnockbackHitboxCalc kb;


    [SerializeField] BoxCollider2D _platform;
    [SerializeField] BoxCollider2D _platform2;
    [SerializeField] BoxCollider2D _platform3;
    [SerializeField] BoxCollider2D _platform4;
    [SerializeField] BoxCollider2D _platform5;



    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "TopWallBorder" && KBCounter > 0)
        {
            if (HitStun < 0)
            {
                Debug.Log("Launch");
                rb.linearVelocity = new Vector2(oldRbVel.x, oldRbVel.y * -.75f);
            }
            else { rb.linearVelocity = new Vector2(0, 0); }

        }

        if (collision.gameObject.tag == "nGround" && KBCounter > 0)
        {
            if (HitStun < 0)
            {
                Debug.Log("Launch");
                rb.linearVelocity = new Vector2(oldRbVel.x, oldRbVel.y * -.75f);
            }
            else { rb.linearVelocity = new Vector2(0, 0); }

        }
        if (collision.gameObject.tag == "SideWallBorder" && KBCounter > 0)
        {
            if (HitStun < 0)
            {
                if (KnockFromRight == true)
                {
                    Debug.Log("Launch");
                    rb.linearVelocity = new Vector2(oldRbVel.x * -.75f, oldRbVel.y);
                }
                else
                {
                    Debug.Log("Launch");
                    rb.linearVelocity = new Vector2(oldRbVel.x * -.75f, oldRbVel.y);
                }
            }
            else { rb.linearVelocity = new Vector2(0, 0); }

        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "HitBox")
        {
            kb = null;
            kb = collision.GetComponent<KnockbackHitboxCalc>();

            if (HitStun < 0)
            {
                
                
                Debug.Log("Hit");
                if (collision.transform.position.x <= transform.position.x)
                {
                    KnockFromRight = false;
                    KBCounter = kb.newKBCounter;
                    HitStun = kb.newHitStun;
                    KBForceH = kb.newKBForceH;
                    KBForceV= kb.newKBForceV;
                    OGhitStun = HitStun;
                    damageAmount = kb.newDamageAmount;
                    Debug.Log("ShouldFly");
                    hit = true;



                    rb.linearVelocity = new Vector2(0, 0);
                    TakeDamage(damageAmount);
                }

                else
                {
                    KnockFromRight = true;
                    KBCounter = kb.newKBCounter;
                    HitStun = kb.newHitStun;
                    KBForceH = kb.newKBForceH;
                    KBForceV = kb.newKBForceV;
                    hit = true;
                    damageAmount = kb.newDamageAmount;
                    rb.linearVelocity = new Vector2(0, 0);
                    TakeDamage(damageAmount);
                }

            }

        }
        if (collision.gameObject.tag == "TopWallBorder" && KBCounter > 0)
        {
            HitStun = OGhitStun * .5f;
            if (rb.linearVelocity != Vector2.zero)
            {
                oldRbVel = rb.linearVelocity;
            }

            TakeDamage(damageAmount/2);

            if (_topWallColor.material.color == Color.yellow)
            {
                _topWallColor.material.color = Color.red;
                oldRbVel = new Vector2(0, 0);
                KBCounter = .01f;
            }

            else if (rb.linearVelocity.y >= 0)
            {
                _topWallColor.material.SetColor("_Color", Color.yellow);

            }

        }

        if (collision.gameObject.tag == "nGround" && KBCounter > 0)
        {
            if (_bottomWallColor.material.color == Color.yellow)
            {
                _bottomWallColor.material.color = Color.red;
                oldRbVel = new Vector2(0, 0);
                KBCounter = .01f;
            }
            else
            {
                HitStun = OGhitStun * .5f;
                if (rb.linearVelocity != Vector2.zero)
                {
                    oldRbVel = rb.linearVelocity;
                }
                _bottomWallColor.material.SetColor("_Color", Color.yellow);

            }

            TakeDamage(damageAmount/2);



        }
        if (collision.gameObject.tag == "SideWallBorder" && KBCounter > 0)
        {
            HitStun = OGhitStun * .5f;
            if (rb.linearVelocity != Vector2.zero)
            {
                oldRbVel = rb.linearVelocity;
            }
            TakeDamage(damageAmount / 2);

            if (rb.linearVelocity.x < 0)
            {
                if (_leftWallColor.material.color == Color.yellow)
                {

                    _leftWallColor.material.color = Color.red;
                    oldRbVel = new Vector2(0, 0);
                    KBCounter = .01f;
                }
                else
                {
                    _leftWallColor.material.SetColor("_Color", Color.yellow);
                    wall = true;
                }


            }
            else
            {
                if (_rightWallColor.material.color == Color.yellow)
                {

                    _rightWallColor.material.color = Color.red;
                    oldRbVel = new Vector2(0, 0);
                    KBCounter = .01f;

                }
                else
                {
                    _rightWallColor.material.SetColor("_Color", Color.yellow);
                    wall = true;
                }
            }
            
        }

    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<BoxCollider2D>();
        _box = GameObject.Find("KnockbackBox").GetComponent<Renderer>();
        fake = GameObject.Find("fakeknock");
        kb = fake.GetComponent<KnockbackHitboxCalc>();
        
    }

    public HealthBar HealthBar;
    void Start()
    {
        currrentHealth = maxHeath;
        HealthBar.SetMaxHealth(maxHeath);
        
    }

    private void KnockbackEntity()
    {
        if (KBCounter > 0 && HitStun < 0)
        {
            rb.linearVelocity *= Mathf.Exp(-5 * Time.fixedDeltaTime);
        }
        if (KBCounter < 0)
        {

            EnableCollisions();

        }
        else
        {
            HitStun -= Time.deltaTime;

            Debug.Log("work");
            DisableCollisions();
            if (KBCounter > 0 && KnockFromRight == true && hit == true && HitStun < 0)
            {
                Debug.Log("Help");
                rb.linearVelocity = new Vector2(KBForceH * -1, KBForceV);
                hit = false;
            }
            else if (KBCounter > 0 && hit == true && HitStun < 0)
            {
                rb.linearVelocity = new Vector2(0, 0);
                rb.linearVelocity = new Vector2(KBForceH, KBForceV);
                hit = false;
            }
            else if (HitStun > 0 && wall)
            {


            }
            else if (wall)
            {

                wall = false;
            }
            else if (HitStun > 0)
            {
                rb.linearVelocity = new Vector2(0, 0);
            }
            else
            {

                KBCounter -= Time.deltaTime;
            }
        }
    }
    private void ColorChanging()
    {
        
        if (HitStun > 0)
        {
            _box.material.SetColor("_Color", Color.cyan);
        }
        else if (KBCounter <= 0)
        {
            _box.material.SetColor("_Color", Color.white);
            _topWallColor = GameObject.Find("_topWall").GetComponent<Renderer>();
            _topWallColor.material.SetColor("_Color", Color.black);
            _bottomWallColor = GameObject.Find("_bottomWall").GetComponent<Renderer>();
            _bottomWallColor.material.SetColor("_Color", Color.black);
            _leftWallColor = GameObject.Find("_leftWall").GetComponent<Renderer>();
            _leftWallColor.material.SetColor("_Color", Color.black);
            _rightWallColor = GameObject.Find("_rightWall").GetComponent<Renderer>();
            _rightWallColor.material.SetColor("_Color", Color.black);
        }
        else
        {
            _box.material.SetColor("_Color", Color.red);
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {

        KnockbackEntity();
        
        ColorChanging();
    }

    void TakeDamage(int damage)
    {
        currrentHealth -= damage;

        HealthBar.SetHealth(currrentHealth);
    }
}
