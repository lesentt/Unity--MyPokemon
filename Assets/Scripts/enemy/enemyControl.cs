using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class enemyControl : MonoBehaviour
{

    NavMeshAgent agent;
    public BattleRoom room;
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        // 如果没有找到，则自动添加一个
        if (agent == null)
        {
            agent = gameObject.AddComponent<NavMeshAgent>();
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player")&&!BattleManager.room.isWon)
        {
            StartCoroutine(intoBattle());
        }
    }
    public IEnumerator intoBattle()
    {
        GameObject all = GameObject.Find("all");
        all.SetActive(false);
        AsyncOperation pro = SceneManager.LoadSceneAsync("Battle", LoadSceneMode.Additive);
        yield return new WaitUntil(() => pro.isDone == true);
        GameObject BM = GameObject.FindWithTag("BattleManager");
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
