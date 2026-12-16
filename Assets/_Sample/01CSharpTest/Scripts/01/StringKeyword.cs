using UnityEngine;

// string : 문자열 데이터 형식, 
public class StringKeyword : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
	//[1]string 변수 선언하고 초기화
        string name = "홍길동";

	//[2]사용하기
        Debug.Log("안녕하세요" + name + "입니다");
        Debug.Log($"반갑습니다 {name}입니다");
        
    }

}
