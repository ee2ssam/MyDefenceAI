using UnityEngine;

public class FucntionCall : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //[2]함수 사용(호출)하기 : 3번 호출
        Hi(); //호출
        Hi();
        Hi();

    }

    //[1] 함수 만들기(선언, 정의)
    void Hi()
    {
        Debug.Log("안녕하세요");
    }


}
