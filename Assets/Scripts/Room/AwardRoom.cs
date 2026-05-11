using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;

public class AwardRoom : Room
{
    [Header("房间设置")]
    public GameObject baoxiang;
    

    public override void OnPlayerEnter()
    {
        if(!isUsed)
        {
            isUsed = true;
            GameObject bx = Instantiate(baoxiang, transform);
            Vector3 pos = transform.position;
        }

    }

    private void OnTriggerEnter(Collider other)
    {

        // 检查进入的物体是否是玩家
        if (other.CompareTag("Player"))
        {
            OnPlayerEnter();
        }
    }



    void Start()
    {
        
    }

   
    void Update()
    {
        
    }
}
