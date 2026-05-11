using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class treasure : MonoBehaviour
{
    [Header("½±Àø")]
    public Award award;
    int num = 0;

    public void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player")&&num==0)
        {
            num++;
            AwardUi.Instance.award_ui.SetActive(true);
            AwardUi.Instance.showAward(award.cards, award.spirites, award.c_num, award.s_num, award.gold_num);  
        }
    }
}
