using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "Award", menuName = "卡牌游戏/奖励")]
public class Award : ScriptableObject
{
    [Header("奖励设置")]
    public List<CardData> cards=new List<CardData>();//奖励的技能卡牌
    public List<SpiriteData> spirites=new List<SpiriteData>();//奖励的精灵
    public int c_num;//卡牌数量
    public int s_num;//精灵数量
    public int gold_num;//金币数量    
}
