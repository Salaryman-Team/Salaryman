using UnityEngine;

public class EnemyRadiusChecker : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Collider2D enemyRadius;
    [SerializeField] private GameObject player;
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = player.transform.position;
    }

    private void OnTriggerEnter2D(Collider2D trigger)
    {
        if (trigger.CompareTag("Enemy"))
        {
            GameObject enemyObj = trigger.gameObject;
            EnemyController enemyController = enemyObj.GetComponent<EnemyController>();
            enemyController.canAttack = true;
        }
        if (trigger.CompareTag("Sniper"))
        {
            GameObject enemyObj = trigger.gameObject;
            SniperController sniperController = enemyObj.GetComponent<SniperController>();
            sniperController.canAttack = true;
        }
        if (trigger.CompareTag("Tank"))
        {
            GameObject enemyObj = trigger.gameObject;
            TankController tankController = enemyObj.GetComponent<TankController>();
            tankController.canAttack = true;
        }
        if (trigger.CompareTag("Roller"))
        {
            GameObject enemyObj = trigger.gameObject;
            RollerController rollerController = enemyObj.GetComponent<RollerController>();
            rollerController.canAttack = true;
        }
        if (trigger.CompareTag("Popup "))
        {
            GameObject enemyObj = trigger.gameObject;
            PopupController popupController = enemyObj.GetComponent<PopupController>();
            popupController.canAttack = true;
        }
    }
    private void OnTriggerExit2D(Collider2D trigger)
    {
        if (trigger.CompareTag("Enemy"))
        {
            GameObject enemyObj = trigger.gameObject;
            EnemyController enemyController = enemyObj.GetComponent<EnemyController>();
            enemyController.canAttack = false;
        }
        if (trigger.CompareTag("Sniper"))
        {
            GameObject enemyObj = trigger.gameObject;
            SniperController sniperController = enemyObj.GetComponent<SniperController>();
            sniperController.canAttack = false;
        }
        if (trigger.CompareTag("Tank"))
        {
            GameObject enemyObj = trigger.gameObject;
            TankController tankController = enemyObj.GetComponent<TankController>();
            tankController.canAttack = false;
        }
        if (trigger.CompareTag("Roller"))
        {
            GameObject enemyObj = trigger.gameObject;
            RollerController rollerController = enemyObj.GetComponent<RollerController>();
            rollerController.canAttack = false;
        }
        if (trigger.CompareTag("Popup "))
        {
            GameObject enemyObj = trigger.gameObject;
            PopupController popupController = enemyObj.GetComponent<PopupController>();
            popupController.canAttack = false;
        }
    }
}
