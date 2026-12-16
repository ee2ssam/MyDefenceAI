using UnityEngine;

//순차문 : 위에서 아래로 순서대로 명령문을 실행
public class SequenceDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int kor = 100;
        int eng = 90;

        int total = 0;  //총점
        double avg = 0.0; //평균점수

        total = kor + eng; //총점 구하기
        avg = total / 2.0; //평균 구하기

        Debug.Log($"총점 : {total}");
        Debug.Log($"평균 : {avg:F1}"); //소수 첫째점까지 출력
    }
}


/*
= 제어문 : 조건문, 반복문, 기타 
제어문 : 프로그램의 흐름(순서)을 정하는 명령문
조건문 : if, switch





 */