using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class flyCommon : MonoBehaviour
{
    RectTransform rt;
    Vector2 loc;
    RectTransform oRt;
    public RectTransform canvasRect; 
    public GameObject owner;
    public int damage;
    public static List<RectTransform> zombies = new List<RectTransform>();
    // Start is called before the first frame update
    void Start()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        canvasRect = canvas.GetComponent<RectTransform>();
        oRt = owner.GetComponent<RectTransform>();
        rt = GetComponent<RectTransform>();
        rt.position = oRt.position;
        gameObject.transform.SetAsLastSibling();
    }

    // Update is called once per frame
    void Update()
    {
        zombies = createZombie.zmList;
        rt = GetComponent<RectTransform>();
        loc = RectTransformUtility.WorldToScreenPoint(null, rt.position);
        transform.Translate(new Vector2(2.5f,0));
        if (loc.x >= Screen.width)
        {
            Destroy(gameObject);
        }
        foreach (RectTransform z in zombies)
        {
            if (z == null) continue;
            if (UIRectUtils.IsOverlap(rt, z))
            {
                z.GetComponent<walkCommon>().health -= damage;
                Destroy(gameObject);
            break;
            }
        }
    }
}
