using UnityEngine;

// [Q] 1부터 n(100)까지중에서 3의 배수를 제외한 합을 구하는 프로그램 구현
//for
public class ContinueDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int n = 100;
        int sum = 0; //변수 선언하고 0 초기화

        for (int i = 1; i <= n; i++)
        {
            //3의 배수를 제외
            if (i % 3 == 0)
            {
                continue;
            }

            sum += i; //누적식
        }

        //출력
        Debug.Log($"1부터 {n}까지중에서 3의 배수를 제외한 합 : {sum}");
    }
}

