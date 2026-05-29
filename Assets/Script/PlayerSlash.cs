using UnityEngine;

public class PlayerSlash : MonoBehaviour
{
    public GameObject slashPrefab;
    public Transform slashPoint;

    public float slashCooldown = 0.5f;

    private float nextSlash;

    void Update()
    {
        if (Input.GetMouseButtonDown(1) && Time.time >= nextSlash)
        {
            nextSlash = Time.time + slashCooldown;

            Slash();
        }
    }

    void Slash()
    {
        GameObject slash = Instantiate(
            slashPrefab,
            slashPoint.position,
            slashPoint.rotation
        );

        slash.transform.SetParent(slashPoint);
    }
}