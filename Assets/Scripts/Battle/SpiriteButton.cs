using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpiriteButton : MonoBehaviour
{
    [SerializeField]
    public Text sp_name;
    [SerializeField]
    public Text sp_hp;
    [SerializeField]
    public Text sp_speed;
    [SerializeField]
    public Text sp_defense;
    [SerializeField]
    public Image Image;
    
    public BattleSpirite data;
    public BattleManager bm;


    public void Initialize(BattleSpirite data,BattleManager bm)
    {
        sp_name.text = data.data.creatureName;
        sp_hp.text=data.currentHealth.ToString();
        sp_speed.text = data.data.speed.ToString();
        sp_defense.text = data.data.defense.ToString();
        Image.sprite = data.data.sprite;
        this.data = data;
        this.bm = bm;
    }

    public void init(SpiriteData data)
    {
        sp_name.text = data.creatureName;
        sp_hp.text = data.maxHealth.ToString();
        sp_speed.text = data.speed.ToString();
        sp_defense.text = data.defense.ToString();
        Image.sprite = data.sprite;
        
    }

    public void OnSpiriteClick()
    {
        Au.Instance.playeClick();
        if (BattleManager.isSpiriteSelected)
            return;
        else
        {
            if (data.currentHealth > 0)
            {
                bm.playerSpirite = data;
                BattleManager.isSpiriteSelected = true;
            }
            else
            {
                Debug.Log("当前精灵濒死，请更换一只精灵吧");
            }
            
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
