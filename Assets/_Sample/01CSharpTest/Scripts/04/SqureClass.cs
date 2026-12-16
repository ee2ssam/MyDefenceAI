using UnityEngine;

public class SqureClass : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //Squre클래스의 정적(static) 메서드 GetName() 호출
        //호출 방법 : 클래스이름(Squre).메서드이름(GetName())
        string name = Squre.GetName();
        Debug.Log(name);
    }
}
