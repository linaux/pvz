using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class shoot : MonoBehaviour
{
    Image shootsImage;
    public Sprite sImage;
    public RectTransform canvasRect;
    float lTime;
    public GameObject self;
    // Start is called before the first frame update
    void Start()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        canvasRect = canvas.GetComponent<RectTransform>();  
        sImage = Resources.Load<Sprite>("shooting");
    }

    // Update is called once per frame
    void Update()
    {
        lTime += Time.deltaTime;
        if (lTime >= 1f)
        {
            lTime = 0f;
            Shoot();
        }
    }
    void Shoot()
    {
        GameObject shoots = new GameObject("Image");
        shootsImage = shoots.AddComponent<Image>();
        shootsImage.sprite = sImage;
        shoots.transform.SetParent(canvasRect, false);
        flyCommon fc = shoots.AddComponent<flyCommon>();
        fc.owner = self;
        fc.damage = 1;
        shoots.transform.SetSiblingIndex(1023);
        shootsImage.raycastTarget = false;
    }
}
