using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//숫자 이외의 데이터 형식 : bool, char, string 숫자 이외의 데이터 저장 
//char(문자) : 문자 데이터 형식
public class CharacterDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
	//[1] char 형 변수 선언 및 초기화
        char grade = 'A';
        char kor = '한';

	//사용하기
        Debug.Log("grade : " + grade);
        Debug.Log("kor : " + kor);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
