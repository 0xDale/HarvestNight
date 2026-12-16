using UnityEngine;
using UnityEngine.Rendering.Universal;

// Смена дня и ночи: меняем цвет и яркость глобального света.
public class DayNightCycle : MonoBehaviour
{
    [SerializeField] private Light2D globalLight;
    [SerializeField] private float dayLength = 60f;   // секунд длится день
    [SerializeField] private float nightLength = 90f; // секунд длится ночь
    [SerializeField] private Color dayColor = new Color(1f, 0.95f, 0.85f);
    [SerializeField] private Color nightColor = new Color(0.35f, 0.4f, 0.75f);
    [SerializeField] private float dayIntensity = 1f;
    [SerializeField] private float nightIntensity = 0.45f;

    public bool IsNight { get; private set; }
    public int DayNumber { get; private set; } = 1;
    public float TimeLeft { get; private set; } // сколько осталось до смены

    private void Start()
    {
        TimeLeft = dayLength;
    }

    // Кровать: проспать до ночи.
    public void SkipToNight()
    {
        if (!IsNight) { TimeLeft = 0f; }
    }

    private void Update()
    {
        TimeLeft -= Time.deltaTime;

        if (TimeLeft <= 0f)
        {
            IsNight = !IsNight;
            if (IsNight) { TimeLeft = nightLength; }
            else { TimeLeft = dayLength; DayNumber++; }
        }

        // Плавно тянем свет к нужному цвету.
        Color targetColor = IsNight ? nightColor : dayColor;
        float targetIntensity = IsNight ? nightIntensity : dayIntensity;
        globalLight.color = Color.Lerp(globalLight.color, targetColor, Time.deltaTime);
        globalLight.intensity = Mathf.Lerp(globalLight.intensity, targetIntensity, Time.deltaTime);
    }
}
