using UnityEngine;

public class ExpItem : MonoBehaviour
{
    public float expValue = 10f;

    [Header("Magnet")]
    public float attractRange = 3f;
    public float moveSpeed = 5f;

    private Transform player;
    private bool isAttracting = false;

    void Start()
    {
        Player p = FindFirstObjectByType<Player>();
        if (p != null)
        {
            player = p.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= attractRange)
        {
            isAttracting = true;
        }

        if (isAttracting)
        {
            float speed = moveSpeed * 2f;

            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                speed * Time.deltaTime
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player p = collision.GetComponent<Player>();

        if (p != null)
        {
            p.AddExp(expValue);
            Destroy(gameObject);
        }
    }
}