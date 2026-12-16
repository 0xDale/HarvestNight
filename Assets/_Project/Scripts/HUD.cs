using UnityEngine;
using UnityEngine.UI;

// Интерфейс на экране: сердечки, тыквы, души и время суток.
public class HUD : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private Inventory inventory;
    [SerializeField] private DayNightCycle dayNight;
    [SerializeField] private Image[] hearts;      // картинки сердечек слева сверху
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;
    [SerializeField] private Text itemsText;
    [SerializeField] private Text timeText;

    private void Start()
    {
        // Подписываемся на события: обновляем только когда что-то поменялось.
        playerHealth.OnChanged += UpdateHealth;
        inventory.OnChanged += UpdateItems;
        UpdateHealth();
        UpdateItems();
    }

    private void Update()
    {
        // Время меняется каждый кадр, поэтому его обновляем в Update.
        string part = dayNight.IsNight ? "Night" : "Day";
        timeText.text = part + " " + dayNight.DayNumber + "  " + Mathf.CeilToInt(dayNight.TimeLeft) + "s";
    }

    private void UpdateHealth()
    {
        // Показываем столько сердечек, сколько Max. Первые Current полные, остальные пустые.
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].enabled = i < playerHealth.Max;
            hearts[i].sprite = i < playerHealth.Current ? fullHeart : emptyHeart;
        }
    }

    private void UpdateItems()
    {
        itemsText.text = "Souls: " + inventory.Souls + "   Pumpkins: " + inventory.Pumpkins;
    }
}
