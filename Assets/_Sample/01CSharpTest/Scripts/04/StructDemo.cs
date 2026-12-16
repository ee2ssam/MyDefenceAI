using UnityEngine;

//구조체(Struct): 하나의 이름으로 서로 다른 데이터와 함수들을 묶어 관리하는 데이터 구조
//[1]구조체 정의, 선언 : 두개의 정수를 관리하는 구조체 정의
struct Point
{
    public int x; //public 키워드로 외부에서 int X 변수를 사용 가능하도록 설정
    public int y;
}

public class StructDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //[2]구조체 형식의 변수 선언 : Point 구조체 형식의 변수 선언
        Point p; //Point point;

        //[3] x, y 변수에 값을 저장(대입,할당) 초기화  //Point 구조체의 x, y 값 초기화, 할당
        p.x = 100;
        p.y = 200;

        //[4]사용 //Point 구조체 사용
        Debug.Log($"x : {p.x} , y : {p.y}");
    }

}


/*
Variable(변수) : 데이터를 저장하는 그릇
Array(배열) : 변수의 확장, 하나의 이름으로 같은 형식의 데이터를 여러개 담는 그릇, 묶음
Struct(구조체) : 변수의 확장, 하나의 이름으로 서로 다른 데이터들, 함수들을 묶어 관리하는 그릇(데이터 구조)
              : 사용자 정의 데이터 형식
//구조체 형식
struct (구조체 이름)
{
    //서로 다른 데이터들
    //함수들
}
*/