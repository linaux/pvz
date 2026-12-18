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
    // Start is called before the first frame update
    IEnumerator Start()
    {
        yield return new WaitForSeconds(1f);//等加载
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
            pling.transform.SetParent(gameObject.transform.parent, false);
            RectTransform rect = pling.GetComponent<RectTransform>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                gameObject.transform.parent.GetComponent<RectTransform>(),
                Input.mousePosition,
                null,
                out Vector2 localPoint
            );
            rect.anchoredPosition = localPoint;
            switch (usename)
            {
                case "豌豆射手":
                    pling.AddComponent<shoot>();
                    //shoot.sImage = iShooting;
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
