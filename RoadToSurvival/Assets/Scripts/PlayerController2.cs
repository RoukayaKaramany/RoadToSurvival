using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController2 : MonoBehaviour
{
    public float movespeed;
    public float jumpheight;
    public KeyCode SpaceBar;
     public KeyCode attackKey;

    public KeyCode L;
    public KeyCode R;

    public Transform groundcheck;
    public float groundcheckradius;
    public LayerMask whatIsGround;
    public bool grounded;

    public Collider2D GunHitbox;
    public float GunSwingTime;
    public float timeBetweenAttacks;
    private float nextAttackTime;

    private Animator anim;
    private Rigidbody2D rigidBody;
    private SpriteRenderer spriteRenderer;

    public AudioSource audioSource;
    public AudioClip shootingSound;
    public AudioClip jumpSound;

    void Start()
    {
        anim= GetComponent<Animator>();
        rigidBody = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        GunHitbox.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
      if(Input.GetKeyDown(SpaceBar) && grounded){
        Jump();

        if(audioSource != null && jumpSound != null)
        {
            audioSource.PlayOneShot(jumpSound);
        }
}

       if(Input.GetKey(L)){
        GetComponent<Rigidbody2D>().velocity = new Vector2(-movespeed,GetComponent<Rigidbody2D>().velocity.y);

        if (GetComponent<SpriteRenderer>()!=null){
            GetComponent<SpriteRenderer>().flipX=true;
        }

      }

      anim.SetFloat("Speed",Mathf.Abs(GetComponent<Rigidbody2D>().velocity.x));

       if(Input.GetKey(R)){
         GetComponent<Rigidbody2D>().velocity = new Vector2(movespeed,GetComponent<Rigidbody2D>().velocity.y);

          if (GetComponent<SpriteRenderer>()!=null){
            GetComponent<SpriteRenderer>().flipX=false;
        }
      }
      anim.SetFloat("Height", GetComponent<Rigidbody2D>().velocity.y);
      anim.SetBool("Grounded", grounded);

       if (Input.GetKeyDown(attackKey) && Time.time >= nextAttackTime)
        {
            Attack();
        }

       
    }

     void Jump(){
         GetComponent<Rigidbody2D>().velocity = new Vector2(GetComponent<Rigidbody2D>().velocity.x, jumpheight);
    }

    void FixedUpdate(){
        grounded = Physics2D.OverlapCircle(groundcheck.position, groundcheckradius,whatIsGround);
    }

    void Attack()
{
    Debug.Log("Attack function called");

    nextAttackTime = Time.time + timeBetweenAttacks;
    anim.SetTrigger("Attack");

    Vector3 hitboxPosition = GunHitbox.transform.localPosition;

    if (spriteRenderer.flipX == true)
    {
        hitboxPosition.x = -Mathf.Abs(hitboxPosition.x);
    }
    else
    {
        hitboxPosition.x = Mathf.Abs(hitboxPosition.x);
    }

    GunHitbox.transform.localPosition = hitboxPosition;

    GunHitbox.enabled = true;
    Invoke("EndAttack", GunSwingTime);

    if(audioSource != null && shootingSound != null)
    {
        audioSource.PlayOneShot(shootingSound);
    }
}

    void EndAttack()
    {
        GunHitbox.enabled = false;
    }
}
