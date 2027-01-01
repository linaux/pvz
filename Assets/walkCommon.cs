using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class walkCommon : MonoBehaviour
{
    public Canvas sCanvas;
    public RectTransform cr;
    RectTransform rt;
    public static bool arrive;
    public int health = 100;
    // Start is called before the first frame update
    void Start()
    {
        cr = sCanvas.GetComponent<RectTransform>();
        rt = GetComponent<RectTransform>();
        gameObject.transform.SetParent(cr, false);
        gameObject.transform.SetSiblingIndex(11);
    }

    // Update is called once per frame
    void Update(){
        rt.transform.Translate(new Vector2(-0.5f,0));
        if (rt.position.x <= 0)
        {
            arrive = true;
            Destroy(gameObject);
        }
        if (health <= 0){
            Destroy(gameObject);
        }
    }
}
