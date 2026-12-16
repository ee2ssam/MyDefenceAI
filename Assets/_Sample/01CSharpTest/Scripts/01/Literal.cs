using UnityEngine;

// Literal (데이터 값)
public class Literal : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //[1] 변수 만들기 (선언)
        int num; //정수형 변수
        double su; //실수형 변수
        bool flag; //부울형 변수
        string str; //문자열 변수
        char c; //문자형 변수

        //[2] 변수에 값을 저장
        num = 1234;
        su = 3.14159;
        flag = true; //true, false
        str = "안녕하세요";
        c = 'a';

        //[3] 변수 사용하기
        Debug.Log("num : " + num);
        Debug.Log("su : " + su);
        Debug.Log("flag : " + flag);
        Debug.Log("str : " + str);
        Debug.Log("c : " + c);

    }

}

/*
    void Start()
    {
        //[1] 정수 리터널 : 1234
        Debug.Log(1234);

        //[2] 실수 Literal : 3.14
        Debug.Log(3.14F);

        //[3] 문자 Literal : A
        Debug.Log('A');

        //[4] 문자열 Literal : HELLO
        Debug.Log("HELLO");
    }

*/