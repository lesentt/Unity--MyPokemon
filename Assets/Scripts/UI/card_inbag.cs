using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class card_inbag : MonoBehaviour
{
    [SerializeField]
    public Image image;
    [SerializeField]
    public CardData card;
    public Text num;

    public void init_(CardData a)
    {
        image.sprite = a.cardArt;
        card = a;
        num.text = Player.Instance.MyCards[a].ToString();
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
