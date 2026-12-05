using System.Collections;
using TMPro;
using UnityEngine;

public class circontext : MonoBehaviour
{
    // Start is called before the first frame update
    public string ctext;
    public TMP_Text t;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        t.text = ctext;
    }
}
