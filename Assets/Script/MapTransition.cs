using Unity.Cinemachine;
using UnityEngine;
using System.Collections;

public class MapTransition : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private PolygonCollider2D mapBoundary;
    private CinemachineConfiner2D confiner;

    [Header("Transition")]
    [SerializeField] private Direction direction;
    [SerializeField] private Transform teleportTargetPosition;
    [SerializeField] private float additiveDistance = 1f;

    private bool isTransitioning = false;

    private enum Direction
    {
        Up,
        Down,
        Left,
        Right,
        Teleport
    }

    private void Awake()
    {
        confiner = FindFirstObjectByType<CinemachineConfiner2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isTransitioning) return;
        if (!collision.CompareTag("Player")) return;

        if (confiner == null)
        {
            Debug.LogError("CinemachineConfiner2D is NULL!");
            return;
        }

        if (mapBoundary == null)
        {
            Debug.LogError("Map Boundary is NULL on " + gameObject.name);
            return;
        }

        StartCoroutine(HandleTransition(collision));
    }

    private IEnumerator HandleTransition(Collider2D collision)
    {
        isTransitioning = true;

        // 🚫 Prevent instant re-trigger spam
        collision.enabled = false;

        // 1. Move player first
        UpdatePlayerPosition(collision.transform);

        // wait 1 frame so physics updates cleanly
        yield return null;

        // 2. Change camera boundary
        confiner.BoundingShape2D = mapBoundary;
        confiner.InvalidateBoundingShapeCache();

        // small delay to let camera settle
        yield return new WaitForSeconds(0.2f);

        // 3. Re-enable collider
        collision.enabled = true;

        isTransitioning = false;
    }

    private void UpdatePlayerPosition(Transform player)
    {
        if (direction == Direction.Teleport)
        {
            if (teleportTargetPosition != null)
                player.position = teleportTargetPosition.position;

            return;
        }

        Vector3 newPos = player.position;

        switch (direction)
        {
            case Direction.Up:
                newPos.y += additiveDistance;
                break;

            case Direction.Down:
                newPos.y -= additiveDistance;
                break;

            case Direction.Left:
                newPos.x -= additiveDistance;
                break;

            case Direction.Right:
                newPos.x += additiveDistance;
                break;
        }

        player.position = newPos;
    }
}