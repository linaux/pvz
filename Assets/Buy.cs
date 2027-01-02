using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class Buy : MonoBehaviour,IPointerClickHandler 
{
    public Image image;
    public int cost;
    public int money;

    // Start is called before the first frame update
    void Start()
    {
        image = GetComponent<Image>();
        cost = int.Parse(image.sprite.name.Substring(image.sprite.name.Length-3));
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (money >= cost)
        {
            //
        }
        else
        {
            //
        }
    }
}
