using UnityEngine;

// 배열(Array) : 하나의 이름으로 같은 데이터 형식을 여러개 보관해 놓는 그릇
// c# 선언: (데이터 타입)[] 변수명(이름); 
public class ArrayDescription : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //[1]배열 선언
        int[] numbers;

        //[2] 배열의 요소수 생성 - 그릇 갯수 지정 크기(n)
        numbers = new int[10]; // 0 ~ n-1

        //[3] 배열 초기화
        numbers[0] = 3840;
        numbers[1] = 2160;
        
        //[4] 배열 사용
        Debug.Log($"{numbers[0]} * {numbers[1]} * {numbers[2]}");

    }
}
