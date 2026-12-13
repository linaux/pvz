using System.Collections;
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class producesuns : MonoBehaviour
{
    public GameObject suns;
    public Sprite sprite;
    Image sunImage;
    public TMP_Text shownsun;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(enumerator());
    }

    // Update is called once per frame
    void Update()
    {
    }
    IEnumerator enumerator()
    {
    while (true){
        System.Random random = new System.Random();
        int trandint = random.Next(10,30);
        yield return new WaitForSeconds(trandint);
        GameObject sun = new GameObject("Image");
        sun.transform.SetParent(suns.transform, false);
        sunImage = sun.AddComponent<Image>();
        sunImage.sprite = sprite;
        forEverySun foreverySun = sun.AddComponent<forEverySun>();
        foreverySun.showsun = shownsun;
        RectTransform rt = sun.GetComponent<RectTransform>();
        random = new System.Random();
        RectTransform rectSIze = suns.GetComponent<RectTransform>();
        int maxX = (int)(rectSIze.rect.width / 2f);
        int maxY = (int)(rectSIze.rect.height / 2f);
        int xrandint = random.Next(-maxX,maxX);
        int yrandint = random.Next(-maxY,maxY);
        rt.sizeDelta = new Vector2(100,100);
        rt.anchoredPosition = new Vector2(xrandint,yrandint);
        }
    }
}
