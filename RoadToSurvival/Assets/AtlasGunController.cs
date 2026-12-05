using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AtlasGunController : MonoBehaviour
{
    public float moveSpeed;
    public float jumpHeight;
    public KeyCode SpaceBar;
    public KeyCode Left;
    public KeyCode Right;
    public KeyCode attack; 
    private bool grounded;
    public LayerMask whatIsGround;
    public Transform groundedCheck;
    public float groundedCheckRadius;
    private Animator anim;



    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void FixedUpdate(){
        grounded = Physics2D.OverlapCircle(groundedCheck.position, groundedCheckRadius, whatIsGround);
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(SpaceBar) && grounded){
            jump();
        }

        if(Input.GetKey(Left)){
            GetComponent<Rigidbody2D>().velocity = new Vector2(-moveSpeed, GetComponent<Rigidbody2D>().velocity.y);

            if(GetComponent<SpriteRenderer>() != null){
                GetComponent<SpriteRenderer>().flipX = true;
            }
        }

        if(Input.GetKey(Right)){
            GetComponent<Rigidbody2D>().velocity = new Vector2(moveSpeed, GetComponent<Rigidbody2D>().velocity.y);
            if(GetComponent<SpriteRenderer>() != null){
                GetComponent<SpriteRenderer>().flipX = false;
            }
        }
        
        anim.SetFloat("Speed", Mathf.Abs(GetComponent<Rigidbody2D>().velocity.x));
        anim.SetFloat("Height",GetComponent<Rigidbody2D>().velocity.y);
        anim.SetBool("Grounded",grounded);
    }

    void jump(){
        GetComponent<Rigidbody2D>().velocity = new Vector2(GetComponent<Rigidbody2D>().velocity.x, jumpHeight);
    }
}
