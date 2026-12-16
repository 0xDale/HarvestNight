using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// Предмет, с которым можно что-то сделать на E (кровать, котёл).
// Нужен Collider2D с Is Trigger — зона, где работает E.
public class Interactable : MonoBehaviour
{
    [SerializeField] private string prompt = "E - use";
    [SerializeField] private UnityEvent onUse;   // что делать на E (настраивается в инспекторе)
    [SerializeField] private UnityEvent onLeave; // что делать, когда игрок отошёл

    private bool playerNear;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) { return; }
        playerNear = true;
        GameMessage.ShowPrompt(prompt);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) { return; }
        playerNear = false;
        GameMessage.ShowPrompt("");
        onLeave.Invoke();
    }

    private void Update()
    {
        if (playerNear && Time.timeScale > 0f && Keyboard.current.eKey.wasPressedThisFrame)
        {
            onUse.Invoke();
        }
    }
}
