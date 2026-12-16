using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 대입 연산자를 축약해서 사용하기
public class ShortcutOperator : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int x = 3;
        x = x + 2; //x를 2 증가
        Debug.Log("x: " + x);

        int y = 3;
        //y = y + 2;
        y += 2; //축약형
        Debug.Log("y: " + y);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
