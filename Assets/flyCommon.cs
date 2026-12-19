using System.Collections;
using UnityEngine;

public class flyCommon : MonoBehaviour
{
    RectTransform rt;
    Vector2 loc;
    RectTransform oRt;
    public RectTransform canvasRect; 
    public GameObject owner;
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
        rt = GetComponent<RectTransform>();
        loc = RectTransformUtility.WorldToScreenPoint(null, rt.position);
        transform.Translate(new Vector2(2.5f,0));
        if (loc.x >= Screen.width)
        {
            Destroy(gameObject);
        }
    }
}
