using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreen : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private TextMeshProUGUI moneyCount;
    [SerializeField] private TextMeshProUGUI weapon1;
    [SerializeField] private TextMeshProUGUI weapon2;
    [SerializeField] private TextMeshProUGUI upgrade1;
    [SerializeField] private TextMeshProUGUI upgrade2;
    private enum Weapon
    {
        Ruler,
        Stapler,
        Mop,
        Briefcase,
        Umbrella,
        Printer
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        moneyCount.text = "You had: $" + (player.GetComponent<SalarymanController>().money);
        weapon1.text = "Your Primary Was: " + ((Weapon)player.GetComponent<SalarymanController>().weaponTypePrimary).ToString();
        weapon2.text = "Your Secondary Was: " + ((Weapon)player.GetComponent<SalarymanController>().weaponTypeSecondary).ToString();
        upgrade1.text = "Your Primary Was Upgraded " + player.GetComponent<SalarymanController>().primaryWeaponUpgrade.ToString() + " Time(s)";
        upgrade2.text = "Your Secondary Was Upgraded " + player.GetComponent<SalarymanController>().secondaryWeaponUpgrade.ToString() + " Time(s)";
    }

    public void quit()
    {
        Application.Quit();
    }
}
