using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//증가 연산자: 정수형 변수의 값을 1 증가
public class IncrementOperator : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int num = 100;
        //1 증가
        //num = num + 1; //101
        //num += 1; //101
        ++num; //101
        Debug.Log("num: " + num);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
