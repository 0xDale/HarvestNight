using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Окно инвентаря: открывается на Tab или I, показывает предметы по ячейкам.
public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private GameObject window;    // само окно (включаем/выключаем)
    [SerializeField] private Text pumpkinCount;    // цифра в ячейке с тыквой
    [SerializeField] private Text soulCount;       // цифра в ячейке с душой
    [SerializeField] private Health playerHealth;  // чтобы тыква лечила

    private void Start()
    {
        window.SetActive(false);
        inventory.OnChanged += Refresh;
        Refresh();
    }

    private void Update()
    {
        // Tab или I — открыть/закрыть.
        if (Keyboard.current.tabKey.wasPressedThisFrame || Keyboard.current.iKey.wasPressedThisFrame)
        {
            window.SetActive(!window.activeSelf);
        }

        // Q — съесть тыкву.
        if (Keyboard.current.qKey.wasPressedThisFrame && Time.timeScale > 0f)
        {
            EatPumpkin();
        }
    }

    // Съесть тыкву: +1 сердечко. Тоже вызывается кликом по ячейке с тыквой.
    public void EatPumpkin()
    {
        if (playerHealth.IsFull) { GameMessage.Show("You are not hungry"); return; }
        if (!inventory.UsePumpkins(1)) { GameMessage.Show("No pumpkins"); return; }
        playerHealth.Heal(1);
        GameMessage.Show("Yum! +1 heart");
    }

    private void Refresh()
    {
        pumpkinCount.text = inventory.Pumpkins.ToString();
        soulCount.text = inventory.Souls.ToString();
    }
}
