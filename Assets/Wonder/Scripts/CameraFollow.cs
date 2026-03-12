using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float leftScreenPercent = 0.35f;

    private float maxXReached;
    private Camera cam;

    public float LeftEdge { get; private set; }

    private void Start()
    {
        cam = GetComponent<Camera>();
        maxXReached = transform.position.x;
    }

    private void LateUpdate()
    {
        FollowForwardOnly();
        LockPlayerInsideCamera();
    }

    private void FollowForwardOnly()
    {
        float screenHalfWidth = cam.orthographicSize * cam.aspect;
        float screenWidth = screenHalfWidth * 2f;

        float offset = screenWidth * (0.5f - leftScreenPercent);
        float targetX = target.position.x + offset;

        if (targetX > maxXReached)
        {
            maxXReached = targetX;
        }

        transform.position = new Vector3(
            maxXReached,
            transform.position.y,
            transform.position.z
        );

        LeftEdge = transform.position.x - screenHalfWidth;
    }

    private void LockPlayerInsideCamera()
    {
        float playerLeft = target.GetComponent<BoxCollider2D>().bounds.min.x;

        if (playerLeft < LeftEdge)
        {
            Vector3 pos = target.position;
            float playerHalfWidth = target.GetComponent<BoxCollider2D>().bounds.extents.x;

            pos.x = LeftEdge + playerHalfWidth;

            target.position = pos;
        }
    }
    public void ResetCameraX(float newX)
    {
        maxXReached = newX;

        transform.position = new Vector3(
            newX,
            transform.position.y,
            transform.position.z
        );
    }
} 