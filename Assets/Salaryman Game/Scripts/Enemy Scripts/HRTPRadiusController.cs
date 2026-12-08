using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HRTPRadiusController : MonoBehaviour
{
    [SerializeField] private GameObject HRRep;
    [SerializeField] private HRController HRController;
    public List<GameObject> TPLocations = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HRController = HRRep.GetComponent<HRController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(HRController.canTeleport == true)
        {
            int location = Random.Range(0,TPLocations.Count);
            if (TPLocations[location] != null)
                HRRep.transform.position = TPLocations[location].transform.position;
            HRController.canTeleport = false;
        }
    }
}
