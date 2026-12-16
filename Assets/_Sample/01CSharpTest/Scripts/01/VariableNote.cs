using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 변수(Variable) : 프로그램에서 사용할 데이터를 저장해 놓는 그릇
public class VariableNote : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //[1] 변수 만들기(선언)
        int i; //i 이름으로 (정수형)변수 만들기

        //[2] 변수에 값을 저장하기(대입, 할당, 초기화)
        i = 1234;

        //[3] 변수에 들어있는 값을 사용하기(참조)
        Debug.Log(i); //i를 출력 : 1234
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
