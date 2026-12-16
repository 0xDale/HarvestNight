using UnityEngine;
using UnityEngine.UI;

// Котёл в доме: тратим тыквы и души на улучшения.
// Каждый следующий уровень дороже. Ритуал (последняя покупка) снимает проклятие — победа.
public class UpgradeShop : MonoBehaviour
{
    [SerializeField] private GameObject window;
    [SerializeField] private Inventory inventory;
    [SerializeField] private Health playerHealth;
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private AudioClip buySound;

    // Надписи на кнопках
    [SerializeField] private Text heartLabel;
    [SerializeField] private Text scytheLabel;
    [SerializeField] private Text swingLabel;
    [SerializeField] private Text bootsLabel;
    [SerializeField] private Text fertilizerLabel;
    [SerializeField] private Text ritualLabel;

    [SerializeField] private int ritualSouls = 60;
    [SerializeField] private int ritualPumpkins = 25;

    // Уровень, максимум и цена (P - тыквы, S - души) каждого улучшения
    private int heartLvl = 0, heartMax = 5, heartP = 4, heartS = 0;
    private int scytheLvl = 0, scytheMax = 5, scytheP = 3, scytheS = 4;
    private int swingLvl = 0, swingMax = 4, swingP = 2, swingS = 3;
    private int bootsLvl = 0, bootsMax = 3, bootsP = 5, bootsS = 0;
    private int fertLvl = 0, fertMax = 3, fertP = 5, fertS = 0;

    private void Start()
    {
        window.SetActive(false);
        PumpkinPlot.GrowTime = 25f; // static не сбрасывается при рестарте, сбрасываем сами
    }

    public void Open()
    {
        window.SetActive(true);
        UpdateLabels();
    }

    public void Close()
    {
        window.SetActive(false);
    }

    public void BuyHeart()
    {
        if (heartLvl >= heartMax || !Pay(heartP, heartS)) { return; }
        playerHealth.IncreaseMax(1);
        heartLvl++; heartP += 3; heartS += 3;
        Bought("Heart Potion: +1 heart!");
    }

    public void BuyScythe()
    {
        if (scytheLvl >= scytheMax || !Pay(scytheP, scytheS)) { return; }
        playerAttack.UpgradeDamage(1);
        scytheLvl++; scytheP += 3; scytheS += 5;
        Bought("Sharp Scythe: +1 damage!");
    }

    public void BuySwing()
    {
        if (swingLvl >= swingMax || !Pay(swingP, swingS)) { return; }
        playerAttack.UpgradeRadius(0.15f);
        swingLvl++; swingP += 2; swingS += 4;
        Bought("Wide Swing: longer reach!");
    }

    public void BuyBoots()
    {
        if (bootsLvl >= bootsMax || !Pay(bootsP, bootsS)) { return; }
        playerController.UpgradeSpeed(0.5f);
        bootsLvl++; bootsP += 4; bootsS += 3;
        Bought("Swift Boots: you run faster!");
    }

    public void BuyFertilizer()
    {
        if (fertLvl >= fertMax || !Pay(fertP, fertS)) { return; }
        PumpkinPlot.GrowTime *= 0.7f; // тыквы растут быстрее
        fertLvl++; fertP += 4; fertS += 2;
        Bought("Fertilizer: pumpkins grow faster!");
    }

    public void BuyRitual()
    {
        if (!Pay(ritualPumpkins, ritualSouls)) { return; }
        window.SetActive(false);
        gameManager.Win();
    }

    // Проверяем, хватает ли тыкв и душ, и списываем.
    private bool Pay(int pumpkins, int souls)
    {
        if (inventory.Pumpkins < pumpkins || inventory.Souls < souls)
        {
            GameMessage.Show("Need " + pumpkins + " pumpkins and " + souls + " souls");
            return false;
        }
        inventory.UsePumpkins(pumpkins);
        inventory.UseSouls(souls);
        return true;
    }

    private void Bought(string text)
    {
        GameMessage.Show(text);
        if (buySound != null) { AudioSource.PlayClipAtPoint(buySound, Camera.main.transform.position); }
        UpdateLabels();
    }

    private void UpdateLabels()
    {
        heartLabel.text = Label("Heart Potion", heartLvl, heartMax, heartP, heartS);
        scytheLabel.text = Label("Sharp Scythe", scytheLvl, scytheMax, scytheP, scytheS);
        swingLabel.text = Label("Wide Swing", swingLvl, swingMax, swingP, swingS);
        bootsLabel.text = Label("Swift Boots", bootsLvl, bootsMax, bootsP, bootsS);
        fertilizerLabel.text = Label("Fertilizer", fertLvl, fertMax, fertP, fertS);
        ritualLabel.text = "RITUAL: lift the curse   " + ritualPumpkins + "P " + ritualSouls + "S";
    }

    // Текст кнопки: "Sharp Scythe 2/5   9P 14S" или "MAX".
    private string Label(string name, int lvl, int max, int p, int s)
    {
        if (lvl >= max) { return name + "  MAX"; }
        return name + " " + lvl + "/" + max + "   " + p + "P " + s + "S";
    }
}
