using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameUi : MonoBehaviour
{
   public static GameUi instance;
   public Text gold;
    public GameObject endui;
    private void Awake()
    {
        if(instance != null&&instance!=this)
            Destroy(instance);
        else
            instance = this;
        endui = GameObject.FindWithTag("end");
        endui.SetActive(false);
    }
    public void onBagclikced()
    {
        Au.Instance.playeClick();
        BagUi.instance.canvas.SetActive(true);
    }

    public void onSetclikecd()
    {
        Au.Instance.playeClick();
    }
    public void endGame()
    {
        if(Player.Instance.hp==0)
        {
            endui.SetActive(true);
        }
    }
    public void OnEndClick()
    {
        Application.Quit();
        UnityEditor.EditorApplication.isPlaying = false;
    }

    public void onShopcliked()
    {
        Au.Instance.playeClick();
        shopUi.Instance.ui.SetActive(true);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       gold.text=Player.Instance.getGold().ToString();
        endGame();
    }
}
