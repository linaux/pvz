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
    public bool keyd = false;
    // Start is called before the first frame update
    void Start()
    {
        Pl = KeyCode.Alpha0 + order;
        image = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {

        cost = int.Parse(image.sprite.name.Substring(image.sprite.name.Length-3));
        sunnum = int.Parse(sun.text);
        if (Input.GetKeyDown(Pl))
        {
            keyd = true;
        }
        if ((keyd && Input.GetMouseButtonDown(0)) && (sunnum >= cost))
        {
            Vector3 mouse = Input.mousePosition;
            mouse.z = 10f;
            GameObject pling = Instantiate(gameObject);
            pling.transform.SetParent(gameObject.transform.parent, false);
            RectTransform rect = pling.GetComponent<RectTransform>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                gameObject.transform.parent.GetComponent<RectTransform>(),
                Input.mousePosition,
                null,
                out Vector2 localPoint
            );
            rect.anchoredPosition = localPoint;
            sunnum -= cost;     
            sun.text = sunnum.ToString();
        }
    }

}
