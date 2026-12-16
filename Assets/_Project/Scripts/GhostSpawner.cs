using UnityEngine;

// Ночью из могил вылезают призраки. Каждая следующая ночь сложнее:
// призраков больше, они крепче и быстрее, появляются красные элитные.
// На рассвете все призраки исчезают.
public class GhostSpawner : MonoBehaviour
{
    [SerializeField] private GameObject ghostPrefab;
    [SerializeField] private Transform[] spawnPoints; // могилы, откуда они вылезают
    [SerializeField] private DayNightCycle dayNight;

    private float timer;
    private bool wasNight;

    private void Update()
    {
        if (!dayNight.IsNight)
        {
            if (wasNight)
            {
                // Рассвет: призраки растворяются.
                wasNight = false;
                foreach (Transform child in transform) { Destroy(child.gameObject); }
                GameMessage.Show("Dawn! The ghosts fade away");
            }
            return;
        }

        int night = dayNight.DayNumber; // номер ночи: 1, 2, 3...

        if (!wasNight)
        {
            wasNight = true;
            timer = 1f;
            GameMessage.Show("Night " + night + ": the ghosts grow stronger!");
        }

        timer -= Time.deltaTime;
        if (timer > 0f) { return; }
        timer = Mathf.Max(1f, 4f - 0.4f * night); // с каждой ночью появляются чаще

        int maxGhosts = 3 + night * 2;
        if (transform.childCount >= maxGhosts) { return; }

        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Vector3 pos = point.position + Vector3.down * 0.7f; // чуть ниже могилы, чтобы не застрять
        GameObject ghost = Instantiate(ghostPrefab, pos, Quaternion.identity, transform);

        // Сила призрака зависит от номера ночи.
        int hp = 1 + night;
        float speed = Mathf.Min(3f, 1.4f + 0.15f * night);
        bool elite = Random.value < Mathf.Min(0.5f, 0.12f * (night - 1));

        Enemy enemy = ghost.GetComponent<Enemy>();
        if (elite) { enemy.Setup(hp * 3, speed * 0.9f, 2, 3, true); } // крепкий, бьёт на 2, даёт 3 души
        else { enemy.Setup(hp, speed, 1, 1, false); }
    }
}
