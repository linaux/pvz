using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class plant : MonoBehaviour
{
    public Image image;
    public int sunnum;
    public TMP_Text sun;
    public int cost;
    public int order;
    public KeyCode Pl;
    public Sprite sprite;
    Image plantImage;
    public bool keyd = false;
    string usename;
    public Sprite iShooting;
    public RectTransform cr;
    // Start is called before the first frame update
    IEnumerator Start()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        cr = canvas.GetComponent<RectTransform>();     
        yield return new WaitForSeconds(1f);
        Pl = KeyCode.Alpha0 + order;
        image = GetComponent<Image>();
        usename = image.sprite.name.Substring(0,image.sprite.name.Length-3); 
        sprite = Resources.Load<Sprite>(usename);
        cost = int.Parse(image.sprite.name.Substring(image.sprite.name.Length-3));
    }

    // Update is called once per frame
    void Update()
    {
        sunnum = int.Parse(sun.text);
        if (Input.GetKeyDown(Pl))
        {
            keyd = true;
        }
        if ((keyd && Input.GetMouseButtonDown(0)) && (sunnum >= cost))
        {
            Vector3 mouse = Input.mousePosition;
            mouse.z = 0f;
            GameObject pling = new GameObject("Image");
            plantImage = pling.AddComponent<Image>();
            plantImage.sprite = sprite;
            pling.transform.SetParent(cr, false);
            RectTransform rect = pling.GetComponent<RectTransform>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                cr.GetComponent<RectTransform>(),
                Input.mousePosition,
                null,
                out Vector2 localPoint
            );
            rect.anchoredPosition = localPoint;
            Bite.plants.Add(pling);
            plantImage.raycastTarget = false;
            switch (usename)
            {
                case "豌豆射手":
                    shoot sh = pling.AddComponent<shoot>();
                    sh.self = pling;
                    break;
                default:
                    break;
            }
            sunnum -= cost;     
            sun.text = sunnum.ToString();
            keyd = false;
        }
    }

}
