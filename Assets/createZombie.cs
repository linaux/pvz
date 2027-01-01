using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;

public class createZombie : MonoBehaviour
{
    int time = 0;
    public Sprite commonZombie;
    public Image commonImage;
    static readonly System.Random random = new System.Random();
    public Canvas canvas;
    RectTransform rt;
    float randint;
    public int health;
    public static List<RectTransform> zmList = new List<RectTransform>();
    // Start is called before the first frame update
    void Start()
    {
        commonZombie = Resources.Load<Sprite>("普通僵尸");
    }
    // Update is called once per frame
    void Update()
    {
        time += 1;
        if (time >= 500 )
        {
            time = 0;
            Common();
            zmList.Add(rt);
        }
    }
    void Common()
    {
        randint = (float)(random.Next(-257,170));
        GameObject cz = new GameObject("cz");
        commonImage = cz.AddComponent<Image>();
        commonImage.sprite = commonZombie;
        rt = cz.GetComponent<RectTransform>();
        rt.position = new Vector2(1350f,randint);
        walkCommon wc = cz.AddComponent<walkCommon>();
        Bite bt = cz.AddComponent<Bite>();
        wc.sCanvas = canvas;
        wc.health = health;
        commonImage.raycastTarget = false;
    }
}
