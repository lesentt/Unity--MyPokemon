using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using Unity.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using Random = UnityEngine.Random;


public class BattleRoom : Room
{
    [Header("房间设置")]
    public GameObject pos;
    public List<SpiriteData> EnermyData=new List<SpiriteData>();//精灵配置
    public int gold = 100;
    [Header("寻路设置")]
    public List<GameObject>desition=new List<GameObject>();
    [Header("生成精灵数量设置")]
    public int num = 1;//精灵数量；
    private bool isCreated=false;

    private NavMeshAgent monsterAi;
    private GameObject Monster;
    public bool isWon=false;
    int next = 0;
       

    public List<SpiriteData>enermy=new List<SpiriteData>();
    public override void OnPlayerEnter()
    {
        if (!isUsed)
        {
            type = RoomType.BattleRoom;
            isUsed = true;
            CloseDoors();
            createSpirite();    
        }
        BattleManager.room = this;

    }
    public void createSpirite()
    {
        int k = 0;
        for (int i = 0; i < num; i++)
        {
            k++;
            int j = Random.Range(0, EnermyData.Count);
           
            if (k == 1)//创建一个怪兽预制体
            {
                Vector3 pos = GetComponent<Transform>().position;
                pos.y += 2.9f;
                GameObject monster = Instantiate(EnermyData[j].modelPrefab, pos, GetComponent<Transform>().rotation, transform);
                Monster = monster;
                enemyControl x=monster.GetComponent<enemyControl>();
                x.room = this;
                monsterAi=Monster.GetComponent<NavMeshAgent>();
                monsterAi.SetDestination(desition[next].transform.position);
                isCreated = true;
            }
            enermy.Add(EnermyData[j]);
        }
    }
    
    public void deleteSpirite()
    {
        Destroy(Monster);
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

    public void monsterWay()
    {
        if (isCreated && Monster != null )
        {
            float x = Vector3.Distance(Monster.transform.position, Player.Instance.transform.position);
            if( Vector3.Distance(Monster.transform.position,desition[next].transform.position)<1.0f)
            { 
                int k=Random.Range(0,desition.Count);
                next = k;
                Vector3 des = desition[next].transform.position;
                monsterAi.SetDestination(des);
                
            }
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        monsterWay();
    }
}
