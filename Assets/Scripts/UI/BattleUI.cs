  using System;
using System.Collections.Generic;
using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.UI;

public class BattleUI : MonoBehaviour
{
    [Header("整体ui")]
    public GameObject ui;
    [Header("玩家UI")]
    public Text playerNameText;
    public Image P_hp;
    public Text playerHealthText;
    public Text playerDefenseText;

    [Header("敌人UI")]
    public Text enemyNameText;
    public Image E_hp;
    public Text enemyHealthText;
    public Text enemyDefenseText;

    [Header("战斗信息")]
    public Text energyText;
    public Text turnText;
    public Text tip;

    [Header("坐标设置")]
    public GameObject play_pos;
    public GameObject enemy_pos;


    [Header("卡牌区域")]
    public Transform cardHandArea;
    public GameObject cardButtonPrefab;

    private GameObject pre1;
    private GameObject pre2;

    public void UpdatePre(BattleSpirite player, BattleSpirite enemy)
    {
        if (pre1 != null)
            Destroy(pre1);
        if (pre2 != null)
            Destroy(pre2);   
        GameObject P_spirite = Instantiate(player.data.modelPrefab, play_pos.GetComponent<Transform>());     
        pre1 = P_spirite;
        pre1.transform.LookAt(enemy_pos.transform);
        GameObject E_spirite = Instantiate(enemy.data.modelPrefab, enemy_pos.GetComponent<Transform>());
        pre2 = E_spirite;
        pre2.transform.LookAt(play_pos.transform);
    }

    public void showtip(string a)
    {
        HideCards();
        tip.text = a;
        tip.gameObject.SetActive(true);
    }
    public void hidetip()
    {
        tip.gameObject.SetActive(false);
    }
    public void DestoryPre()
    {
        Destroy(pre1);
        Destroy(pre2);
    }
    public void UpdateUI(BattleSpirite player, BattleSpirite enemy, int energy, int turn)
    {
         // 更新玩家信息
        playerNameText.text = player.data.creatureName;
        P_hp.fillAmount = (float)player.currentHealth / player.data.maxHealth;
        playerHealthText.text = $"HP：{player.currentHealth}/{player.data.maxHealth}";
        playerDefenseText.text = $"防御力：{player.currentDefense}";

        // 更新敌人信息
        enemyNameText.text = enemy.data.creatureName;
        E_hp.fillAmount = (float)enemy.currentHealth / enemy.data.maxHealth;
        enemyHealthText.text = $"HP：{enemy.currentHealth}/{enemy.data.maxHealth}";
        enemyDefenseText.text = $"防御力：{enemy.currentDefense}";
        // 更新战斗信息
        energyText.text = $"当前能量: {energy}";
        turnText.text = $"当前回合: {turn}";
  
    }

    public void ShowCards(BattleManager bm)
    {
        // 清空现有卡牌按钮
        foreach (Transform child in cardHandArea)
        {
            Destroy(child.gameObject);
        }
        int i = -1;
        foreach(CardData card in Player.Instance.MyCards.Keys)
        {
            i++;
            GameObject cardButton = Instantiate(cardButtonPrefab, cardHandArea);
            RectTransform rect = cardButton.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(-490f+i * 220f, 1); // 120f是卡牌间距
            CardButton button= cardButton.GetComponent<CardButton>();
            button.Initialize(card,bm);
        }
    }
    public void show_ui()
    { 
        ui.SetActive(true);
    }

    public void hide_ui()
    {
        ui.SetActive(false);
    }

    public void HideCards()
    {
        foreach (Transform child in cardHandArea)
        {
            Destroy(child.gameObject);
        }

    }

 
}