using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;

    private Transform player;

    [Header("Animation")]
    private Animator anim;

    void Start()
    {
        // Find player using tag
        player = GameObject.FindGameObjectWithTag("Player").transform;

        // Get animator
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (player == null) return;

        // Move enemy toward player
        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            moveSpeed * Time.deltaTime
        );

        // Check distance
        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        // Animation
        if (distance > 0.1f)
        {
            anim.SetBool("isMoving", true);
        }
        else
        {
            anim.SetBool("isMoving", false);
        }
    }
}