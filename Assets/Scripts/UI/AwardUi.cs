using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public  class AwardUi : MonoBehaviour
{
    public static AwardUi Instance {  get; private set; }
    public GameObject award_ui;
    public GameObject area;
    public GameObject c_pre;
    public GameObject s_pre;
    public Text gold;
    public Button exit;
    Vector2 pos;

    public void showAward(List<CardData> cards,List<SpiriteData>sps,int c_num,int s_num,int g_num)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (area.transform.childCount != 0)//清空原来的奖励
        {
            for (int i = area.transform.childCount - 1; i >= 0; i--)
            {
                Destroy(area.transform.GetChild(i).gameObject);
            }
        }
        if (c_num>3) c_num = 3;//最多只能设置3张技能奖励
        if(s_num>1) s_num = 1;//最多只能得到1张精灵奖励
        gold.text=g_num.ToString();
        Player.Instance.addGold(g_num);
        int c=Random.Range(1,c_num+1);//获得1-3张技能奖励
        for (int i = 0; i < c; i++)
        {   
            int cj=Random.Range(0,cards.Count);
            GameObject temp = Instantiate(c_pre, area.transform);
            CardButton temp_car = temp.GetComponent<CardButton>();
            temp_car.init(cards[cj]);
            Player.Instance.addCards(cards[cj]);
            Debug.Log($"增加手牌{cards[cj].cardName}，现在手牌有{Player.Instance.MyCards.Count}张");
            temp.transform.localPosition = new Vector2(-430f + i * 260f, -30f);
        }
        int s=Random.Range(1,s_num+1);//获得0-1张精灵奖励
        for(int k=0;k<s;k++)
        {
            int sj=Random.Range(0,sps.Count);
            GameObject s_temp= Instantiate(s_pre, area.transform);
            SpiriteButton temp_scar = s_temp.GetComponent<SpiriteButton>();
            temp_scar.init(sps[sj]);
            Player.Instance.addSpirite(sps[sj]);
            Debug.Log($"增加精灵{sps[sj].creatureName}，现在精灵有{Player.Instance.MySpirites.Count}个");
            s_temp.transform.localPosition = new Vector2( -430f+c*260f, -30f);
        }

    }
    private void Awake()
    {
        // 在 Awake 中初始化 Instance
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            // 防止重复实例
            Destroy(gameObject);
        }
    }

    public void OnExitclicked()
    {
        Au.Instance.playeClick();
        Debug.Log("退出");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        AwardUi.Instance.award_ui.SetActive(false);
    }

    void Start()
    {
        AwardUi.Instance.award_ui.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
