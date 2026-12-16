using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FunctionDeom : MonoBehaviour
{
   //[1] Show 메서드(함수) 선언, 정의
    void Show()
    {
        Debug.Log("Hello World");
    }

    // Start is called before the first frame update
    void Start()
    {
        //[2] Show함수 호출
        Show();
    }
}

/*
함수(Function)/ 메서드(Method)
 : 반복해서 사용하도록 만들어진 하나이상의 명령문으로 구성된 코드블록

- 내장 함수 : 닷넷에서 제공, 유니티에서 제공하는 함수
- 사용자 함수 : 개발자가 만드는 함수

- 매개변수가 없는 함수
- 매개변수가 있는 함수
- 반환값이 있는 함수

void 함수이름()
{
    //하나이상의 명령문...
}

void 함수이름(매개변수)
{
    //하나이상의 명령문...
}

(데이터타입) 함수이름(매개변수)
{
    //하나이상의 명령문...

    return (데이터타입)변수;
}

//함수 구성
입력 -> 처리(연산) -> 출력(print x)
*/

