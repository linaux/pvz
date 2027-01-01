using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Clear : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        walkCommon.arrive = false;
        createZombie.zmList.Clear();
        Bite.plants.Clear();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
