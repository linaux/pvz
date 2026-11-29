using System.Collections;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    // Start is called before the first frame update
    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.5f);
        transform.Translate(new Vector2(180.11f,0));
        yield return new WaitForSeconds(0.5f);
    }

    // Update is called once per frame
    void Update()
    {
    }
}
