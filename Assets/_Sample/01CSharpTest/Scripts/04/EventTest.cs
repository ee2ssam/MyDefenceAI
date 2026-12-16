using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventTest : MonoBehaviour
{
    private void Awake()
    {
        Debug.Log("[1] Awake 실행"); //1회만 실행
    }

    private void OnEnable()
    {
        Debug.Log("[9] OnEnable 실행"); //1회 실행 - 활성화 될때
    }

    private void Start()
    {
        Debug.Log("[2] Start 실행"); //1회만 실행
    }

    private void FixedUpdate()
    {
        Debug.Log("[3] FixedUpdate 실행"); //1초 50번 고정
    }

    private void Update()
    {
        Debug.Log("[4] Update 실행"); //매 프래임마다 호출, 1초 n번 호출
    }

    private void LateUpdate()
    {
        Debug.Log("[5] LateUpdate 실행"); //Update() 실행에 뒤에 바로 따라서 실행
    }

    private void OnDisable()
    {
        Debug.Log("[9-1] OnDisable 실행"); //1회 실행 - 비활성화 될때
    }

    private void OnDestroy()
    {
        Debug.Log("[6] OnDestroy 실행");
    }
}

