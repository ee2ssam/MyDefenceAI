using UnityEngine;

//반복문 : for, while, do, foreach
public class WhileDescrition : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
       //for(int i = 1; i <= 10; i++) // 반복횟수 : (10-1)+1
        //for(int i = 0; i < 10; i++)  // 반복횟수 : 10
        //"안녕하세요" 를 3번 출력하는 프로그램 구현
        /*for (int i = 0; i < 3; i++) // 반복횟수 (n) : 3
        {
            //반복 실행문
            Debug.Log("안녕하세요");
        }*/

        int i = 0;  //초기식
        while (i < 3) //조건식 참이면 실행문을 반복해서 실행, 조건문이 거짓이면 while문 종료
        {
            //실행문
            Debug.Log("안녕하세요"); //실행문

            i++; //증감식 1 -> 2 -> 3
        }

        //명령문
    }

}


/*
// 조건식이 true이면 반복문을 실행한다
// 조건식이 false되면 while을 종료한다
//조건식은 true, false

while(조건식)
{
    //반복 실행문
}


조건식 판별(참) -> 반복문 실행 -> 조건식 판별(참) -> 반복문 실행 -> 조건식 판별(거짓) -> while 문 종료 

*/