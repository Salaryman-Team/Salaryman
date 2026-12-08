using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CEOTPRadiusController : MonoBehaviour
{
    [SerializeField] private GameObject CEO;
    [SerializeField] private CEOController CEOController;
    public List<GameObject> TPLocations = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CEOController = CEO.GetComponent<CEOController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(CEOController.canTeleport == true)
        {
            int location = Random.Range(0,TPLocations.Count);
            if (TPLocations[location] != null)
                CEO.transform.position = TPLocations[location].transform.position;
            CEOController.canTeleport = false;
        }
    }
}
