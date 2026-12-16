using UnityEngine;

public class OperatorPractice : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int i = 5;
        int j = 3;

        int k;

        k = i + j;
        Debug.Log(k);

        k = i - j;
        Debug.Log(k);

        k = i * j;
        Debug.Log(k);

        k = i / j;
        Debug.Log(k);

        k = i % j;
        Debug.Log(k);
    }

}


/*
[Q]
정수형 변수 i, j, k 선언 사용
5, 3 의 +, - *, / , % 연산한 결과값을 출력

[output]
8
2
15
1
2
 * */












