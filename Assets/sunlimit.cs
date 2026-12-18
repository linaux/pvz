using System.Collections;
using TMPro;
using UnityEngine;

public class sunlimit : MonoBehaviour
{
    public TMP_Text sun;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (int.Parse(sun.text) > 999999)
        {
            sun.text = "999999";
        }

    }
}
