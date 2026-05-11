using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ChooseUi : MonoBehaviour
{
    [Header("ui设置")]
     public GameObject ui;
     public  GameObject title;
     public Transform area;
    [Header("精灵按钮预制体")]
    public GameObject pre;
    public void updateUi( BattleManager bm)
    {
        foreach (Transform child in area)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < bm.playerBattleSps.Count; i++)
        {
            GameObject cardButton = Instantiate(pre,area);
            RectTransform rect = cardButton.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(-350f + i * 180f, -8); // 20f是卡牌间距
            SpiriteButton button = cardButton.GetComponent<SpiriteButton>();
            button.Initialize(bm.playerBattleSps[i], bm);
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

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
