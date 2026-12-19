using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class NewBehaviourScript : MonoBehaviour
{
    public GameObject other;
    public Image a1;
    public Sprite  peashooter;
    public circontext t;
    // Start is called before the first frame update
    IEnumerator Start()
    {
        a1.sprite = peashooter;
        other.SetActive(false);
        t = other.GetComponent<circontext>();
        yield return new WaitForSeconds(0.5f);
        transform.Translate(new Vector2(100.11f,0));
        yield return new WaitForSeconds(0.5f);
        transform.Translate(new Vector2(80f,0));
        yield return new WaitForSeconds(0.3f);
        other.SetActive(true);
        t.ctext = "l give you a package of peashooters' seed and go to kill the zombies!";
        Vector3 v = transform.localScale;
        transform.localScale *= 1.2f;
        a1.sprite = peashooter;
        yield return new WaitForSeconds(5f);
        t.ctext = "其实我是拖你时间的你气不气";
        yield return new WaitForSeconds(1f);
        t.ctext = "按卡槽对应数字键后鼠标左键种植";
        yield return new WaitForSeconds(1f);
        transform.localScale = v;
        yield return new WaitForSeconds(3f);
        t.ctext = "";
        yield return new WaitForSeconds(0.01f);
        other.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        transform.Translate(new Vector2(-80f,0));
        yield return new WaitForSeconds(0.5f);
        transform.Translate(new Vector2(-100.11f,0));
    }

    // Update is called once per frame
    void Update()
    {
    }
}
