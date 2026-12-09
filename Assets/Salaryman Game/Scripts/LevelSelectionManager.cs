using UnityEngine;
using UnityEngine.SceneManagement;


public class LevelSelectionManager : MonoBehaviour
{
    [SerializeField] private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        player.GetComponent<SalarymanController>().inSelection = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadStart()
    {
        SceneManager.LoadScene("Test Level");
        player.GetComponent<SalarymanController>().inSelection = false;
    }
    public void LoadToilet()
    {
        SceneManager.LoadScene("Toilet");
        player.GetComponent<SalarymanController>().inSelection = false;
    }
    public void LoadMiddleManagment()
    {
        SceneManager.LoadScene("Middle Managment");
        player.GetComponent<SalarymanController>().inSelection = false;
    }
    public void LoadWcBonalds()
    {
        SceneManager.LoadScene("Wc Bonalds");
                player.GetComponent<SalarymanController>().inSelection = false;
    }
    public void LoadCEOPenthouse()
    {
        //The Bellhop is broken right now, so I'm just circumventing the foyer
        SceneManager.LoadScene("CEO Office");
                player.GetComponent<SalarymanController>().inSelection = false;
    }
}
