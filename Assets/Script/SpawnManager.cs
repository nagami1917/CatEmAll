using UnityEngine;
using Unity.Cinemachine;

public class RespawnManager : MonoBehaviour
{
    public GameObject playerPrefab;
    public Transform respawnPoint;

    public CinemachineCamera virtualCamera;

    GameObject currentPlayer;

    void Start()
    {
        SpawnPlayer();
    }

    public void SpawnPlayer()
    {
        currentPlayer = Instantiate(
            playerPrefab,
            respawnPoint.position,
            Quaternion.identity
        );

        // Reassign camera
        virtualCamera.Follow = currentPlayer.transform;
    }

    public void Respawn()
    {
        if (currentPlayer != null)
        {
            Destroy(currentPlayer);
        }

        SpawnPlayer();
    }
}