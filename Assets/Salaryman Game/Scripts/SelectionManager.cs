using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectionManager : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject ruler;
    [SerializeField] private GameObject mop;
    [SerializeField] private GameObject umbrella;
    [SerializeField] private GameObject stapler;
    [SerializeField] private GameObject briefcase;
    [SerializeField] private GameObject printer;
    [SerializeField] private GameObject upgrade;
    [SerializeField] private TextMeshProUGUI moneyCount;
    [SerializeField] private TextMeshProUGUI primaryUpgradeCost;
    [SerializeField] private TextMeshProUGUI secondaryUpgradeCost;
    private int primaryUpgrades = 0;
    private int secondaryUpgrades = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moneyCount.text = "You have : $" + (player.GetComponent<SalarymanController>().money);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void UpdateText()
    {
        moneyCount.text = "You have : $" + (player.GetComponent<SalarymanController>().money);
        primaryUpgradeCost.text = "Upgrade your primary for $" + (25 + (5 * primaryUpgrades));
        secondaryUpgradeCost.text = "Upgrade your secondary for $" + (25 + (5 * secondaryUpgrades));
    }

    public void setMelee()
    {
        if (player.GetComponent<SalarymanController>().money >= 50)
        {
            if (player.GetComponent<SalarymanController>().weaponTypePrimary == 0)
            {
                if (gameObject.CompareTag("Ruler"))
                    player.GetComponent<SalarymanController>().weaponTypePrimary = 1;
                if (gameObject.CompareTag("Mop"))
                    player.GetComponent<SalarymanController>().weaponTypePrimary = 3;
                if (gameObject.CompareTag("Umbrella"))
                    player.GetComponent<SalarymanController>().weaponTypePrimary = 5;
            }

            else if (player.GetComponent<SalarymanController>().weaponTypePrimary != 0)
            {
                if (gameObject.CompareTag("Ruler"))
                    player.GetComponent<SalarymanController>().weaponTypeSecondary = 1;
                if (gameObject.CompareTag("Mop"))
                    player.GetComponent<SalarymanController>().weaponTypeSecondary = 3;
                if (gameObject.CompareTag("Umbrella"))
                    player.GetComponent<SalarymanController>().weaponTypeSecondary = 5;
            }
            Object.Destroy(gameObject);
            player.GetComponent<SalarymanController>().money -= 50;
            UpdateText();
        }
    }

    public void setRanged()
    {
        if (player.GetComponent<SalarymanController>().money >= 50)
        {
            if (player.GetComponent<SalarymanController>().weaponTypePrimary == 0)
            {
                if (gameObject.CompareTag("Stapler"))
                    player.GetComponent<SalarymanController>().weaponTypePrimary = 2;
                if (gameObject.CompareTag("Briefcase"))
                    player.GetComponent<SalarymanController>().weaponTypePrimary = 4;
                if (gameObject.CompareTag("Printer"))
                    player.GetComponent<SalarymanController>().weaponTypePrimary = 6;
            }

            else if (player.GetComponent<SalarymanController>().weaponTypePrimary != 0)
            {
                if (gameObject.CompareTag("Stapler"))
                    player.GetComponent<SalarymanController>().weaponTypeSecondary = 1;
                if (gameObject.CompareTag("Briefcase"))
                    player.GetComponent<SalarymanController>().weaponTypeSecondary = 3;
                if (gameObject.CompareTag("Printer"))
                    player.GetComponent<SalarymanController>().weaponTypeSecondary = 5;
            }
            Object.Destroy(gameObject);
            player.GetComponent<SalarymanController>().money -= 50;
            UpdateText();
        }
    }

    public void upgradePrimary()
    {
        if (player.GetComponent<SalarymanController>().money >= 25 + (5 * primaryUpgrades) && primaryUpgrades < 4 && player.GetComponent<SalarymanController>().weaponTypePrimary != 0)
        {
            player.GetComponent<SalarymanController>().money -= 25 + (5 * primaryUpgrades);
            primaryUpgrades++;
            UpdateText();
        }
    }
    public void upgradeSecondary()
    {
        if (player.GetComponent<SalarymanController>().money >= 25 + (5 * secondaryUpgrades) && secondaryUpgrades < 4 && player.GetComponent<SalarymanController>().weaponTypeSecondary != 0)
        {
            player.GetComponent<SalarymanController>().money -= 25 + (5 * secondaryUpgrades);
            secondaryUpgrades++;
            UpdateText();
        }
    }

    public void loadScene()
    {
        player.GetComponent<SalarymanController>().primaryWeaponUpgrade = primaryUpgrades;
        player.GetComponent<SalarymanController>().inSelection = false;
        SceneManager.LoadScene("Level Select");
    }

    public void quit()
    {
        player.GetComponent<SalarymanController>().destroySelf();
        SceneManager.LoadScene("Main Menu");
    }
}