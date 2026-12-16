using UnityEngine;

//Integer : 정수형 변수
public class IntegerDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int min = -2147483648; //int 정수형이 가질수 있는 가장 작은값
        int max = 2147483647; //int 정수형이 가질수 있는 가장 큰값

        Debug.Log("int 변수의 최소값 : " + min);
        Debug.Log("int 변수의 최대값 : " + max);
    }


}
