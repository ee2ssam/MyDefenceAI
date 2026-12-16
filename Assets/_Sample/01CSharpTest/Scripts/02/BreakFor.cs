using UnityEngine;

// break : 반복문(for, while) { } 을 빠져나오는 명령문
//         반복문(for, while)을 강제 종료 시킨다
public class BreakFor : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //5번 반복하는 for문 - i가 2일때 for문 종료
        for (int i = 0; i < 5; i++) //5번 반복
        {
            //반복 실행문1

            if (i == 2) //3번 반복 실행후 for문 종료
            {
                break;
            }
        }

        //명령문2

        // i=0 반복 실행문1 -> i=1 반복 실행문1 -> i=2  반복 실행문1, break -> for문 종료 -> 명령문2
        //반복 실행문1 (5번 실행) -> 명령문2
    }

}
