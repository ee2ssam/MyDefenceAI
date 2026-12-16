using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//제어문 : 조건문(if, switch), 반복문(for, while..)
public class ForDescription : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // for(초기식;조건식;증감식) {반복문}
        //안녕하세요를 3번 출력하는 프로그램
        for(int i = 0; i < 3; i++)
        {
            //반복 실행문
            Debug.Log("안녕하세요");
        }

        //초기식 i:0 -> (참) -> 출력 -> i: 1 -> (참) -> 출력 -> i: 2 -> (참) -> 출력
        // -> i: 3 -> (거짓)-> for 문 종료
    }
}

/*
//초기식 : 조건식에서 사용하는 변수의 초기값 설정(초기화)
//조건식 : 조건식을 참, 거짓으로 판별, 참일 경우 반복문을 실행, 거짓일 경우 for문 종료
//증감식 : 반복문을 실행할때 마다 실행한 직후 조건식 변수의 값을 다시 연산해주는 식
for(초기식; 조건식; 증감식)
{
    //반복 실행문
}

초기식 -> 조건식 판별(참) -> 반복 명령문 실행 -> 증감식 -> 조건식 판별(참) -> 반복 명령문 실행
-> 증감식 -> 조건식 판별(거짓) -> for 문 종료
*/