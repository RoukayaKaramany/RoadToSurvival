using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DoctorEvans : MonoBehaviour
{
    public Transform player;
    public float moveSpeed;
    public float followDistance;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        if (player == null)
            return;

        float distance = Vector2.Distance(
            transform.position, player.position);

        if (distance > followDistance)
        {
            float direction = Mathf.Sign(
                player.position.x - transform.position.x);

            rb.velocity = new Vector2(
                direction * moveSpeed,
                rb.velocity.y
            );

            spriteRenderer.flipX = direction < 0;
        }
        else
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
        }

        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
        }
    }
}
