using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.UI;

public class BagUi : MonoBehaviour
{
    public static BagUi instance;
    public GameObject canvas;
    public Transform background;

    public GameObject sp;
    public GameObject card;
    // Start is called before the first frame update
    private void Awake()
    {
        if (instance == null)
        instance = this;
        canvas.SetActive(false);
    }
    void Start()
    {
        
    }

    private void OnEnable()
    {
        for (int i = 0; i < Player.Instance.MySpirites.Count; i++)
        {
            GameObject s=Instantiate(sp,background.transform);
            sp_inbag o=s.GetComponent<sp_inbag>();
            o.init_(Player.Instance.MySpirites[i]);
            s.transform.localPosition=new Vector2(50+192*(i%4),162-138*(i/4));
        }
        int k = -1;
        foreach(CardData a in Player.Instance.MyCards.Keys)
        {
            k++;
            GameObject c = Instantiate(card, background.transform);
            card_inbag o = c.GetComponent<card_inbag>();
            o.init_(a);
            c.transform.localPosition = new Vector2(-625 + 206 *k , -317);
        }

    }

    public void onExitClicked()
    {
        Au.Instance.playeClick();
        instance.canvas.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
