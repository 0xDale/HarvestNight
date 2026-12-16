using UnityEngine;
using UnityEngine.UI;

// Надписи по центру экрана: подсказка "E - ..." и короткие сообщения.
public class GameMessage : MonoBehaviour
{
    [SerializeField] private Text promptText;  // подсказка, пока стоишь рядом с предметом
    [SerializeField] private Text messageText; // сообщение на пару секунд

    private static GameMessage instance; // один на сцену, чтобы звать из любого скрипта
    private float hideTime;

    private void Awake()
    {
        instance = this;
        promptText.text = "";
        messageText.text = "";
    }

    private void Update()
    {
        if (Time.unscaledTime > hideTime) { messageText.text = ""; }
    }

    public static void Show(string text)
    {
        instance.messageText.text = text;
        instance.hideTime = Time.unscaledTime + 2.5f;
    }

    public static void ShowPrompt(string text)
    {
        instance.promptText.text = text;
    }
}
