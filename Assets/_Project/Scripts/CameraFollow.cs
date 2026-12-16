using UnityEngine;

// Камера плавно едет за целью.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime = 0.15f;

    private Vector3 velocity;

    // LateUpdate, потому что игрок двигается в Update — камера должна ехать после него.
    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        // Берём X и Y от игрока, а Z оставляем свой, иначе камера влетит в сцену.
        Vector3 goal = new Vector3(target.position.x, target.position.y, transform.position.z);

        transform.position = Vector3.SmoothDamp(transform.position, goal, ref velocity, smoothTime);
    }
}
