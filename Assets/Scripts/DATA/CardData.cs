using UnityEngine;

[CreateAssetMenu(fileName = "CardData", menuName = "卡牌游戏/卡牌数据")]
public class CardData : ScriptableObject
{
    public string cardName;
    public int energyCost = 1;
    public CardType cardType;
    public int effectValue; // 攻击力或治疗量
    public string description;
    public Sprite cardArt;
    public GameObject particle;//特效

    public void playTX(Transform pos)
    {
        GameObject newEffect = Instantiate(particle);
        newEffect.transform.position = pos.position;
        ParticleSystem ps = newEffect.GetComponent<ParticleSystem>();
        ps.Play();
    }
} 

public enum CardType
{
    Attack,     // 攻击牌
    Heal        // 治疗牌
}