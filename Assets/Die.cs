using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; 
using UnityEngine.UI;

public class Die : MonoBehaviour
{
    public GameObject die;
    // Start is called before the first frame update
    void Start()
    {
        die.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (walkCommon.arrive == true)
        {
            die.SetActive(true);
            StartCoroutine(back());
        }
    }
    IEnumerator back()
    {
        yield return new WaitForSeconds(4f);
        SceneManager.LoadScene(0);
    }
}
