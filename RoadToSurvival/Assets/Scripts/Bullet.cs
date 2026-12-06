using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed;
    public PlayerController player;
    public int damage;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private float timer = 0;
    private float lifeTime = 2;
    
    void Start()
    {
        player = FindObjectOfType<PlayerController>();
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        sr.flipX = player.spriteRenderer.flipX;
    }

    // Update is called once per frame
    void Update()
    {
       if (sr.flipX)
       {
        rb.velocity = new Vector2(-speed, rb.velocity.y);
        }

        else
        {
            rb.velocity = new Vector2(speed, rb.velocity.y);
        }
        if((timer += Time.deltaTime) >= lifeTime)
        {
            Destroy(gameObject); 
            }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Enemy")
        {
            other.GetComponent<EnemyController>().TakeDamage(damage);
            Destroy(gameObject);
        }

        if (other.tag == "Wall")
        {
            Destroy(gameObject);
        }
    }
        
} 
