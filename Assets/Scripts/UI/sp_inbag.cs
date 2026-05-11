using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class sp_inbag : MonoBehaviour
{ 
        [SerializeField]
        public Image image;
        [SerializeField]
        public SpiriteData spirite;

    public void init_(SpiriteData a)
    {
        image.sprite = a.sprite;
        spirite = a;
    }

}
