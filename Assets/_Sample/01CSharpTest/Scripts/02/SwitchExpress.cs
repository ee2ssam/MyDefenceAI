using UnityEngine;

//switch 문 : 선택문
public class SwitchExpress : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int x = 2; //[1]

        //switch(조건) : 데이터값을 판별
        switch (x)
        {
            case 1:
                Debug.Log("x는 1입니다"); //실행문 [2]
                break;

            case 2:
                Debug.Log("x는 2입니다"); //실행문 [3]
                break;
        }

        Debug.Log("프로그램 종료"); //실행문 [4]

        //int x = 2; [1] -> [3] -> [4]
        //int x = 1; [1] -> [2] -> [4]
        //int x = 3; [1] -> [4]
    }
}


/*
if(조건식) : 참 거짓 판별
{
    실행문1
}
else
{
    실행문2
}
 
switch(조건) : Data 값 판별 
{
    case 1번:
        //실행문 1
        break;

    case 2번:
        //실행문 2
        break;

    case 3번:
        //실행문 3
        break;

    default:
        //실행문 4
        break;

}

*/
