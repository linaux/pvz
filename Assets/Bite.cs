using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class Bite : MonoBehaviour
{
    public static List<GameObject> plants = new List<GameObject>();
    RectTransform self;
    // Start is called before the first frame update
    void Start()
    {
        self = gameObject.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        foreach (GameObject p in plants)
        {
            if (p == null) continue;
            if (UIRectUtils.IsOverlap(self, p.GetComponent<RectTransform>()))
            {
                Destroy(p);
            break;
            }
        }
    }
}
