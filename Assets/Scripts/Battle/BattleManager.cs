using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    public enum BattleState
    {
        Start,        // 战斗开始，初始化阶段
        PlayerTurn,   // 玩家行动回合
        EnemyTurn,    // 敌方行动回合
        Won,          // 玩家胜利
        Lost          // 玩家失败
    }
    public List<BattleSpirite> playerBattleSps = new List<BattleSpirite>();//玩家拥有的所有精灵

    public List<BattleSpirite> enemyBattleSps = new List<BattleSpirite>();//敌人拥有的所有精灵
    public  BattleSpirite playerSpirite;//当前战斗中的我方精灵
    public  BattleSpirite enemySpirite;//当前战斗中的敌方精灵

    public static BattleRoom room;

    [Header("卡牌设置")]
    public List<CardData> playerDeck;// 玩家卡组
    public List<CardData> enemyDeck;//对手卡组

    [Header("能量设置")]
    public int maxEnergy = 10;

    private int E_index;
    private int P_index;
    
    // 当前战斗状态
    public BattleState State { get; private set; }

    // 战斗资源
    static public int currentEnergy;
    static public int currentTurn = 0;

    static public bool isCardSelected = false;
    static public bool isSpiriteSelected = false;



    // UI引用
    [SerializeField]
    public BattleUI battleUI;
    public ChooseUi chooseUI;

    void Start()
    { 
        for (int i = 0; i < Player.Instance.MySpirites.Count; i++)//传入玩家的精灵
        {
            BattleSpirite t = new BattleSpirite(Player.Instance.MySpirites[i]);
            playerBattleSps.Add(t);
            
        }
        Debug.Log($"{playerBattleSps[0].data.creatureName}");
        for (int i = 0; i < room.enermy.Count; i++)
        {
            enemyBattleSps.Add(new(room.enermy[i]));//传入该房间的精灵
            
        }
        Debug.Log($"{enemyBattleSps[0].data.creatureName}");
        battleUI.hide_ui();
        chooseUI.hide_ui();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        // 开始战斗
        State = BattleState.Start;
        StartCoroutine(SetupBattle());
    }

    private void Update()
    {
        isover();
        if (State==BattleState.Lost|| State == BattleState.Won)
        { 
                battleUI.DestoryPre();//摧毁预制体
                StartCoroutine(ReturnToMap());//回到探索地图
        }
    }

    IEnumerator SetupBattle()
    {
        E_index = 0;
        P_index = 0;
        enemySpirite = enemyBattleSps[E_index++];
        StartCoroutine(ChooseTurn());//玩家先选择要出战的精灵
        yield return new WaitUntil(() => isSpiriteSelected);
        while (!(State == BattleState.Won) && !(State == BattleState.Lost))
        {
            enemyDeck = enemySpirite.data.skills;
            currentEnergy = maxEnergy;
            currentTurn++;
            // 根据速度决定先手
            if (playerSpirite.speed >= enemySpirite.speed)
            {
                if (playerSpirite.currentHealth == 0)//我方换精灵
                    yield return ChooseTurn();
                else
                {

                    yield return PlayerTurn();//玩家回合
                }

                if (enemySpirite.currentHealth == 0)//敌方换精灵
                {
                    if(E_index<enemyBattleSps.Count)
                    enemySpirite = enemyBattleSps[E_index];
                    E_index++;
                    _update();
                }
                else
                {

                    yield return EnemyTurn();//敌方回合
                }
            }
            else
            {
                if (enemySpirite.currentHealth == 0)//敌方换精灵
                {
                    if (E_index < enemyBattleSps.Count)
                    {
                        battleUI.showtip("敌方精灵阵亡，正在更换精灵");
                        yield return new WaitForSeconds(1f);
                        battleUI.hidetip();
                        enemySpirite = enemyBattleSps[E_index];
                    }
                    E_index++;
                    _update();
                }
                else
                {
                    yield return EnemyTurn();
                }

                if (playerSpirite.currentHealth == 0)//我方换精灵
                    yield return ChooseTurn();
                else
                {
                    yield return PlayerTurn();
                }

            }
        }
       
    }

    public void _update()//更新ui和模型
    {
        battleUI.UpdatePre(playerSpirite, enemySpirite);
        battleUI.UpdateUI(playerSpirite, enemySpirite, currentEnergy, currentTurn);
        battleUI.show_ui();
    }
    private IEnumerator ChooseTurn()
    {
     
        chooseUI.hide_ui();
        chooseUI.updateUi(this);
        chooseUI.show_ui();
        isSpiriteSelected = false;
        yield return new WaitUntil(() => isSpiriteSelected);
        P_index++;
        chooseUI.hide_ui();
        _update();
        yield break;
    }
    private IEnumerator PlayerTurn()
    {//更新界面
        battleUI.showtip("进入我方回合");
        yield return new WaitForSeconds(1f);
        battleUI.hidetip();
        battleUI.UpdateUI(playerSpirite, enemySpirite, currentEnergy, currentTurn);//更新ui
        Debug.Log($"显示技能牌{Player.Instance.MyCards.Count}张");
        battleUI.ShowCards(this);//展示技能牌
        isCardSelected = false;
        yield return new WaitUntil(() => isCardSelected);
        battleUI.UpdateUI(playerSpirite, enemySpirite, currentEnergy, currentTurn);
        battleUI.HideCards();//隐藏技能牌
        yield break;
    }
    public void PlayCard(CardData card, BattleSpirite mine, BattleSpirite him)
    {
        switch (card.cardType)
        {
            case CardType.Attack:
                him.TakeDamage(card.effectValue);
                currentEnergy -= card.energyCost;
                battleUI.showtip($"{mine.data.creatureName}使用攻击牌{card.cardName}");
                break;
            case CardType.Heal:
                mine.Heal(card.effectValue);
                currentEnergy -= card.energyCost;
                battleUI.showtip($"{mine.data.creatureName}使用治疗牌{card.cardName}");
                break;
        }
    }

    public void onButtonClick()
    {
        State = BattleState.Lost;
    }
    private IEnumerator EnemyTurn()
    {
        battleUI.showtip("进入敌方回合");
        yield return new WaitForSeconds(1f);
        battleUI.hidetip();
        battleUI.UpdateUI(playerSpirite, enemySpirite, currentEnergy, currentTurn);//更新ui
        yield return new WaitForSeconds(1f);
        List<CardData> attackCard = new List<CardData>();
        List<CardData> healCard = new List<CardData>();
        bool isNocard = true;
        foreach (CardData skill in enemyDeck)
        {
            if (skill.energyCost <= currentEnergy)
            {
                isNocard = false;
                if (skill.cardType == CardType.Attack)
                {
                    attackCard.Add(skill);
                }
                if (skill.cardType == CardType.Heal)
                {
                    healCard.Add(skill);
                }
            }
        }
        if (isNocard)
        {
            battleUI.showtip("对方无牌可用，跳过");
            yield return new WaitForSeconds(1f);
            yield break;
        }
        if (enemySpirite.currentHealth < 0.3 * enemySpirite.data.maxHealth&&healCard.Count>0)
        {
            int i = Random.Range(0, healCard.Count);
            PlayCard(healCard[i], enemySpirite, playerSpirite);
            healCard[i].playTX(battleUI.play_pos.transform);
        }
        else
        {
            int i = Random.Range(0, attackCard.Count);
            PlayCard(attackCard[i], enemySpirite, playerSpirite);
            attackCard[i].playTX(battleUI.play_pos.transform);
        }
        yield return new WaitForSeconds(1f);
        battleUI.UpdateUI(playerSpirite, enemySpirite, currentEnergy, currentTurn);
        yield break;
    }

    public void isover()
    {
        if (P_index == playerBattleSps.Count && playerSpirite.currentHealth == 0)
        {
            Au.Instance.playeLose();
            battleUI.showtip("精灵全部阵亡，你输了，损失一点生命值");
            battleUI.DestoryPre();
            State = BattleState.Lost;
            return;
        }
        else if (E_index == enemyBattleSps.Count && enemySpirite.currentHealth == 0)
        {
            Au.Instance.playeWin();
            battleUI.showtip($"敌方精灵全部阵亡，你赢了,获得{room.gold}枚金币");
            Player.Instance.addGold(room.gold);
            battleUI.DestoryPre();
            room.deleteSpirite();
            room.isWon = true;
            State = BattleState.Won;
            return;
        }
        else
            return;
        
        // 如果双方都存活，状态保持不变，战斗继续
    }

    private GameObject FindDisabledGameObject(string objectName)
    {
        // 查找所有 GameObject（包括被禁用的）
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            if (obj.name == objectName && obj.scene.name == "map") // 确保是map场景中的对象
            {
                return obj;
            }
        }
        return null;
    }
    private IEnumerator ReturnToMap()
    {
        // 恢复map场景
        GameObject all = FindDisabledGameObject("all");
        GameObject p = FindDisabledGameObject("player(Clone)");
        p.transform.position = room.pos.transform.position;
        all.SetActive(true);
        if(State == BattleState.Lost)
        Player.Instance.desHeart();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        AsyncOperation unloadOp = SceneManager.UnloadSceneAsync("Battle");
        yield return new WaitUntil(() => unloadOp.isDone);
    }
}