using UnityEngine;

// else : 아니면
public class ElseNote : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        if(1 != 1)
        {
            //실행문1
            Debug.Log("조건식이 참이면 실행문1을 실행합니다");
        }
        else
        {
            //실행문2
            Debug.Log("조건식이 거짓이면 실행문2를 실행합니다");
        }
    }
}

/*
else문
if 조건식이 참일때만 else 실행문2이 실행하지 않습니다
if 조건식이 거짓이면 else 실행문2을 실행합니다

if(조건식)
{
    //실행문 1
}
else
{
    //실행문 2
}

//실행문 3

1. 조건식 참
실행문 1 -> 실행문 3

2. 조건식 거짓
실행문 2 -> 실행문 3


 */