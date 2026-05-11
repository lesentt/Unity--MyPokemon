using UnityEngine;
using UnityEngine.UI;

public class CardButton : MonoBehaviour
{
    public Text cardNameText;
    public Text energyCostText;
    public Text descriptionText;
    public Image cardImage;
    public Text num;
    private CardData cardData;
    private BattleManager BM;

    public void Initialize(CardData data,BattleManager bm)//在战斗时初始化技能卡牌。
    {
        cardData = data;
        cardNameText.text = data.cardName;
        energyCostText.text = data.energyCost.ToString();
        descriptionText.text = data.description;
        cardImage.sprite = data.cardArt;
        BM = bm;
        num.text = Player.Instance.MyCards[data].ToString();
    }

    public void init(CardData data)//在获得奖励时初始化技能卡牌
    {
        cardData = data;
        cardNameText.text = data.cardName;
        energyCostText.text = data.energyCost.ToString();
        descriptionText.text = data.description;
        cardImage.sprite = data.cardArt;
    }
    public void OnCardClicked()
    {
        Au.Instance.playeClick();
        if (BattleManager.isCardSelected)
        {
            return;
        }
        if(cardData.energyCost<=BattleManager.currentEnergy)
        {  
            BM.PlayCard(cardData,BM.playerSpirite,BM.enemySpirite);
            if(cardData.cardType==CardType.Attack)
            cardData.playTX(BM.battleUI.enemy_pos.transform);
            if(cardData.cardType==CardType.Heal)
            cardData.playTX(BM.battleUI.play_pos.transform);

            BattleManager.isCardSelected = true;
        }
        else
        {
            Debug.Log("剩余能量不足，请选择其他技能");
        }
        
    }

}