using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
public class forEverySun : MonoBehaviour,IPointerClickHandler 
{
    public TMP_Text showsun;
    // Start is called before the first frame update
    void Start(){}

    // Update is called once per frame
    void Update(){}
    public void OnPointerClick(PointerEventData eventData){
      int sunnum = int.Parse(showsun.text);
      System.Random sunrandom = new System.Random();
      int addsun = sunrandom.Next(0,10000);
      sunnum += addsun;
      showsun.text = sunnum.ToString();
      Destroy(gameObject);
      }
}
