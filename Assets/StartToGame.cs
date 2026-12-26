using System.Collections;
using UnityEngine.SceneManagement; 
using UnityEngine.EventSystems;
using UnityEngine;

public class StartToGame : MonoBehaviour,IPointerClickHandler 
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        SceneManager.LoadScene(1);
    }
}
