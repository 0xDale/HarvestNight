using UnityEngine;

// Дверь: игрок зашёл в триггер — переносим его в точку exitPoint (в дом или из дома).
public class Door : MonoBehaviour
{
    [SerializeField] private Transform exitPoint;
    [SerializeField] private AudioClip doorSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) { return; }

        other.GetComponent<Rigidbody2D>().position = exitPoint.position;
        other.transform.position = exitPoint.position;

        // Камеру переносим сразу, чтобы она не летела через всю карту.
        Transform cam = Camera.main.transform;
        cam.position = new Vector3(exitPoint.position.x, exitPoint.position.y, cam.position.z);

        if (doorSound != null) { AudioSource.PlayClipAtPoint(doorSound, cam.position); }
    }
}
