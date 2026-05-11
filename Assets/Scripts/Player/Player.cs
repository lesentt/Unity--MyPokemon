using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{ public static Player Instance { get; set; }

    [Header("基础设置")]
    private int speed=3;//行走速度
    private int gold=300;//金币
    public int hp = 3;
    public GameObject heart;
    [Header("精灵卡牌设置")]
    public CardData attack;//初始技能卡牌;
    public SpiriteData test;//初始精灵；
    public List<SpiriteData> MySpirites = new List<SpiriteData>();//我的精灵
    public Dictionary<CardData,int> MyCards=new Dictionary<CardData, int>();//我的卡牌

    private void Start()
    {
        if(Instance!=null&&Instance!=this)
            Destroy(Instance);
        else
            Instance = this;

        MyCards.Add(attack, 1);
        MySpirites.Add(test);
    }

    public void desHeart()
    {
        
        GameObject a = GameObject.FindWithTag("HP");
        if (hp >=1)
        {
            Transform x = a.transform.GetChild(hp - 1);
            Destroy(x.gameObject);
            hp--;
        }
    }

    public void addHeart()
    {
       
        GameObject a = GameObject.FindWithTag("HP");
        if ((hp <3))
        {
            GameObject h = Instantiate(heart, a.transform);
            h.GetComponent<RectTransform>().anchoredPosition = new Vector3(1018, 323 - hp * 100, 0);
            hp++;
        }
    }
  
    private void Update()
    {
        
    }

    public void addCards(CardData card)
    {
        bool ishave = false;

        // 创建键的副本进行遍历
        var keys = new List<CardData>(MyCards.Keys);

        foreach (CardData c in keys)
        {
            if (c.cardName == card.cardName)
            {
                MyCards[c]++;  
                ishave = true;
                break;  
            }
        }

        if (!ishave)
        {
            MyCards.Add(card, 1);
        }
    }

    public void desCards(CardData card)
    {
        List<CardData> Removecards = new List<CardData>();
        foreach (CardData c in MyCards.Keys)
        {
            if (c.cardName == card.cardName)
            {
                if(MyCards[c] > 1)//如果大于1张就减少牌数，否则之间删除
                MyCards[c]--;
                else
                Removecards.Add(c);
              
            }
        }
        foreach (CardData x in Removecards)
        {
            MyCards.Remove(x);
        }
    }


    public void addSpirite(SpiriteData s)//添加精灵，但确保不重复
    {
        bool ishave = false;
        foreach (SpiriteData a in MySpirites)
        {
            if (a.creatureName == s.creatureName)
                ishave = true;
        }

        if (!ishave)
        {
            MySpirites.Add(s);
        }
       
    }

    public void desSpirite(SpiriteData s)
    {
        foreach (SpiriteData a in MySpirites)
        {
            if (a.creatureName == s.creatureName)
                 MySpirites.Remove(a);
        }
    }

    public int getSpeed()
    {
        return speed;
    }

    public int getGold()
    {
        return gold;
    }

    public void setSpeed(int speed)
    {
        this.speed = speed;
    }

    public void addGold(int gold)
    {
        this.gold += gold;
    }

    

   
}