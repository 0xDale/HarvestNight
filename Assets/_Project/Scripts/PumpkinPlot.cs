using UnityEngine;

// Грядка: на ней растёт тыква. Сорвали — через время вырастает новая.
public class PumpkinPlot : MonoBehaviour
{
    // Время роста общее для всех грядок, его ускоряет удобрение.
    public static float GrowTime = 25f;

    [SerializeField] private GameObject pumpkinPrefab;

    private GameObject pumpkin;
    private float growTimer;
    private bool firstPumpkin = true; // в начале игры тыквы уже выросли

    private void Update()
    {
        // Тыквы нет (сорвали) — сажаем новую маленькую.
        if (pumpkin == null)
        {
            pumpkin = Instantiate(pumpkinPrefab, transform.position, Quaternion.identity, transform);
            pumpkin.GetComponent<Collider2D>().enabled = false; // пока растёт, сорвать нельзя
            growTimer = 0f;

            if (firstPumpkin)
            {
                growTimer = GrowTime - 0.01f; // почти выросла — дорастёт в этом же кадре
                firstPumpkin = false;
            }
        }

        if (growTimer < GrowTime)
        {
            growTimer += Time.deltaTime;
            // Растёт от маленькой до полной.
            float size = Mathf.Lerp(0.3f, 1f, growTimer / GrowTime);
            pumpkin.transform.localScale = new Vector3(size, size, 1f);

            if (growTimer >= GrowTime)
            {
                pumpkin.GetComponent<Collider2D>().enabled = true; // выросла — можно собирать
            }
        }
    }
}
