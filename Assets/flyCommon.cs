using System.Collections;
using UnityEngine;

public class flyCommon : MonoBehaviour
{
    RectTransform rt;
    Vector2 loc;
    public RectTransform canvasRect; 
    // Start is called before the first frame update
    void Start()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        canvasRect = canvas.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        rt = GetComponent<RectTransform>();
        loc = RectTransformUtility.WorldToScreenPoint(null, rt.position);
        transform.Translate(new Vector2(1f,0));
        gameObject.transform.SetAsLastSibling();
        if (loc.x >= 1550f)
        {
            Destroy(gameObject);
        }
    }
}
