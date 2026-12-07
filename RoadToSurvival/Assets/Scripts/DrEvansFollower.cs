using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrEvansFollower : MonoBehaviour
{
    public Transform player;
    public GameObject wave1Zombies;
    public GameObject wave2Zombies;
    public float followDistance = 1.8f;

    private SpriteRenderer spriteRenderer;
    private SpriteRenderer atlasSprite;
    private BoxCollider2D boxCollider;
    private Rigidbody2D body;
    private Rigidbody2D playerBody;
    private bool isFollowing;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
        body = GetComponent<Rigidbody2D>();
        atlasSprite = player.GetComponent<SpriteRenderer>();
        playerBody = player.GetComponent<Rigidbody2D>();

        spriteRenderer.enabled = false;
        boxCollider.enabled = false;
        body.simulated = false;
    }

    void Update()
    {
        if (isFollowing || player == null || wave1Zombies == null || wave2Zombies == null)
            return;

        if (AllZombiesAreDead(wave1Zombies) && AllZombiesAreDead(wave2Zombies))
        {
            float behindAtlas = atlasSprite != null && atlasSprite.flipX ? 1f : -1f;
            transform.position = player.position + new Vector3(behindAtlas * 2f, 0f, 0f);

            spriteRenderer.enabled = true;
            boxCollider.enabled = true;
            body.simulated = true;
            isFollowing = true;
        }
    }

    void FixedUpdate()
    {
        if (!isFollowing || playerBody == null)
            return;

        if (atlasSprite != null)
            spriteRenderer.flipX = atlasSprite.flipX;

        float playerSpeed = playerBody.velocity.x;
        if (Mathf.Abs(playerSpeed) < 0.1f)
        {
            body.velocity = new Vector2(0f, body.velocity.y);
            return;
        }

        float playerDirection = Mathf.Sign(playerSpeed);
        float targetX = player.position.x - playerDirection * followDistance;
        float distanceToTarget = targetX - transform.position.x;
        float move = Mathf.Abs(distanceToTarget) > 0.1f ? Mathf.Sign(distanceToTarget) * Mathf.Abs(playerSpeed) : 0f;

        body.velocity = new Vector2(move, body.velocity.y);
    }

    bool AllZombiesAreDead(GameObject group)
    {
        ZombieController[] zombies = group.GetComponentsInChildren<ZombieController>(true);
        foreach (ZombieController zombie in zombies)
        {
            if (!zombie.isDead)
                return false;
        }

        return true;
    }
}