using UnityEngine;

// Кровать: днём можно поспать — сердечки восстанавливаются, и сразу наступает ночь.
public class Bed : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private DayNightCycle dayNight;

    public void Sleep()
    {
        if (dayNight.IsNight)
        {
            GameMessage.Show("Ghosts are out! No time to sleep");
            return;
        }

        playerHealth.Heal(playerHealth.Max);
        dayNight.SkipToNight();
        GameMessage.Show("You slept until night. Hearts restored!");
    }
}
