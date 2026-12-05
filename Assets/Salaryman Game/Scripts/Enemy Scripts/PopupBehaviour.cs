using TMPro;
using UnityEngine;

public class PopupBehaviour : MonoBehaviour
{
    [SerializeField] private TextMeshPro text;
    private int keyCode;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        while(true)
        {
            keyCode = Random.Range(98, 123);
            if (keyCode == 100 || keyCode == 101 || keyCode == 115 || keyCode == 119)
                continue;
            else
                break;
        }
        text.text = "Press: " + ((KeyCode)keyCode).ToString() + " to Dismiss :)";
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown((KeyCode)keyCode))
            Destroy(gameObject);
    }
}
