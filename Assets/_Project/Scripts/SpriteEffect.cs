using UnityEngine;

// Проигрывает кадры эффекта по очереди (взмах, пуф, вспышка).
// Если loop выключен — после последнего кадра объект удаляется.
public class SpriteEffect : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float fps = 12f;
    [SerializeField] private bool loop = false;

    private SpriteRenderer sr;
    private float timer;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (frames == null || frames.Length == 0) { return; }

        timer += Time.deltaTime;
        int frame = (int)(timer * fps); // номер кадра по прошедшему времени

        if (frame >= frames.Length)
        {
            if (!loop) { Destroy(gameObject); return; }
            frame = frame % frames.Length; // начинаем сначала
        }

        sr.sprite = frames[frame];
    }
}
