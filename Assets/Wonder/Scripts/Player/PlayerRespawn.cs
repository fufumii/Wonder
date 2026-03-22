using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector3 checkpointPosition;

    private CameraFollow cam;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        cam = Camera.main.GetComponent<CameraFollow>();

        GameObject spawn = GameObject.FindWithTag("Spawn");

        if (spawn != null)
        {
            transform.position = spawn.transform.position;
            checkpointPosition = spawn.transform.position;

            if (cam != null)
            {
                cam.ResetCameraX(spawn.transform.position.x);
            }
        }
    }

    public void SetCheckpoint(Vector3 newCheckpoint)
    {
        checkpointPosition = newCheckpoint;
    }

    public void Respawn()
    {
        rb.velocity = Vector2.zero;

        transform.position = checkpointPosition;

        if (cam != null)
        {
            cam.ResetCameraX(checkpointPosition.x);
        }
    }
}