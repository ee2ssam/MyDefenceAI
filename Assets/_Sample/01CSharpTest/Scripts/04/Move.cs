using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{
    //속도
    public float speed = 0f;

    // Start is called before the first frame update
    void Start()
    {
        //속도 초기화
        //speed = 3f;
    }

    // Update is called once per frame
    void Update()
    {
        MoveObject();
    }

    //오브젝트 앞으로 이동하라
    private void MoveObject()
    {
        this.transform.Translate(Vector3.forward * Time.deltaTime * speed, Space.World); //앞 방향으로 이동
    }
}

