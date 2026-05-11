using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class shopUi : MonoBehaviour
{
    public static shopUi Instance;
    public GameObject ui;
    public Text tip;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        ui.SetActive(false);
    }
    public void onBuyClicked()
    {
        Au.Instance.playeClick();
        if (Player.Instance.getGold()>=300&&Player.Instance.hp<3)
        {
            Player.Instance.addGold(-300);
            Player.Instance.addHeart();
            tip.text = "购买成功！";
        }
        else if(Player.Instance.hp==3)
        {
            tip.text = "你已经满血了，无法继续购买。";
        }
        else
        {
            tip.text = "你的金币不够哦。";
        }
    }

    public void OnEnable()
    {
        tip.text = " ";
    }
    public void onExitClicked()
    {
        Au.Instance.playeClick();
        ui.SetActive(false);
    }
    
}
