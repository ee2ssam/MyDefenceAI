using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 정수형 변수의 값을 1씩 증가
public class IncrementNumber : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //num 정수형 변수 선언하고 10 값으로 초기화
        int num = 10;  // num : 10
        num = num + 1; // num 1 증가식
        Debug.Log(num); // 11
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
