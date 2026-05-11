using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum RoomType { StartRoom, BattleRoom, AwardRoom, BossRoom, EventRoom }

public class Room : MonoBehaviour
{
    public RoomType type;
    public bool isUsed=false;
  

    public virtual void OnPlayerEnter() 
    { 
    }
    

    public void CloseDoors()
    {

    }

    public virtual void OnPlayerLeave()
    {
       
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
