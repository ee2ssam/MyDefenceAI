using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Float : 실수형 데이터 형식 (32비트 부동 소수점 숫자)
public class FloatDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        float f = 3.14f;
        Debug.Log(f);

        float min = float.MinValue;
        float max = float.MaxValue;

        Debug.Log("float 최소값 : " + min);
        Debug.Log("float 최대값 : " + max);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
