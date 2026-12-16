using UnityEngine;

public class ifElseAll : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int a = 3;

        //if문 - 짝수 판별식
        if(a % 2 == 0)
        {
            Debug.Log($"{a}는 짝수");
        }

        //else 문 - 홀,짝수 판별식
        if (a % 2 != 0)
        {
            Debug.Log($"{a}는 홀수");
        }
        else
        {
            Debug.Log($"{a}는 짝수");
        }

        //else if문 - 3의 배수, 5의 배수, 7의 배수 판별식
        if(a % 3 == 0)
        {
            Debug.Log($"{a}는 3의 배수");
        }
        else if (a % 5 == 0)
        {
            Debug.Log($"{a}는 5의 배수");
        }
        else if (a % 7 == 0)
        {
            Debug.Log($"{a}는 7의 배수");
        }
        else
        {
            Debug.Log($"{a}는 3,5,7의 배수가 아닌 수");
        }

    }


}
