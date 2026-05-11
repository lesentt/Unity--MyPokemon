using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class beginUI : MonoBehaviour
{
    public GameObject all;
    public GameObject begin;
    void Start()
    {
        all.SetActive(false);
        begin.SetActive(true);
    }
    public void onBeginClicked()
    {
        Au.Instance.playeClick();
        all.SetActive(true);
        begin.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
