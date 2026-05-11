using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpiriteData", menuName = "卡牌游戏/精灵数据")]
public class SpiriteData : ScriptableObject
{
    [Header("基本属性")]
    public string creatureName;
    public int maxHealth = 30;
    public int defense = 5;
    public int speed = 10; // 决定行动顺序
    public Sprite sprite; // 精灵图标
    public GameObject modelPrefab;
    public List<CardData> skills=new List<CardData>();//精灵当作怪物时拥有的技能
}