using UnityEngine;

public class DoctorFollow : MonoBehaviour
{
    public Transform player;
    public float followDistance = 1.5f;
    public float followSpeed = 4f;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null) player = playerObject.transform;
        }
    }

    void LateUpdate()
    {
        if (player == null) return;
        PlayerController controller = player.GetComponent<PlayerController>();
        float direction = controller != null && controller.spriteRenderer != null && controller.spriteRenderer.flipX ? 1f : -1f;
        Vector3 target = new Vector3(player.position.x + direction * followDistance, transform.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * followSpeed);
        if (spriteRenderer != null) spriteRenderer.flipX = direction > 0;
    }
}
