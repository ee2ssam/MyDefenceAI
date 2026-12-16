using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //[1]
        Debug.Log("Hello World!!!");

        //[2]
        UnityEngine.Debug.Log("Hello Unity!!!");

        //[3]
        Debug.Log("결과는 : " + 5);

        Debug.Log("결과는 : " + (5 + 10));

        Debug.Log("결과는 : " + 5 + 10);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
