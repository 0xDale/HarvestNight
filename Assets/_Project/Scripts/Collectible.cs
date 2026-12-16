using UnityEngine;

// Предмет на земле. Игрок наступил — предмет в сумку, а сам исчезает.
// На объекте должен быть Collider2D с галкой Is Trigger.
public class Collectible : MonoBehaviour
{
    public enum ItemType { Pumpkin, Soul }

    [SerializeField] private ItemType type = ItemType.Pumpkin;
    [SerializeField] private int amount = 1;
    [SerializeField] private GameObject pickupEffect; // вспышка при подборе (можно пусто)
    [SerializeField] private AudioClip pickupSound;   // звук подбора

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Реагируем только на игрока.
        if (!other.CompareTag("Player")) { return; }

        Inventory inventory = other.GetComponent<Inventory>();
        if (inventory == null) { return; }

        if (type == ItemType.Pumpkin)
        {
            inventory.AddPumpkin(amount);
        }
        else { inventory.AddSoul(amount); }

        if (pickupEffect != null)
        {
            Instantiate(pickupEffect, transform.position, Quaternion.identity);
        }

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, Camera.main.transform.position);
        }

        Destroy(gameObject); // предмет пропадает
    }
}
