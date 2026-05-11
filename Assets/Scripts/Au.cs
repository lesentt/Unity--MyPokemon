using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Au : MonoBehaviour
{
    public static Au Instance;
    public AudioSource _audio;
    [Header("“Ù–ß…Ë÷√")]
    public AudioClip walksound;
    public AudioClip clickSound;
    public AudioClip attackSound;
    public AudioClip healSound;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip groundSound;
    private void Awake()
    {
        if(Instance == null) 
            Instance = this;
        _audio = GetComponent<AudioSource>();
    }
    public void playsound(AudioClip sound)
    {
        _audio.PlayOneShot(sound);
    }
    public void playeWalk()
    {
       _audio.PlayOneShot(walksound);
   }
    public void playeClick()
    {
        _audio.PlayOneShot(clickSound);
    }
    public void playAttack()
    {
        _audio.PlayOneShot(attackSound);
    }
    public void playHeal()
    {
        _audio.PlayOneShot (healSound);
    }
    public void playeWin()
    {
        _audio.PlayOneShot(winSound);
    }
    public void playeLose()
    {
        _audio.PlayOneShot(loseSound);
    }

    public void playGround()
    {
        _audio.Play();
    }
    public void stopGround()
    {
        _audio.Pause();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
