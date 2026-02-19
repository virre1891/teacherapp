using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PomodoroTimer : MonoBehaviour
{
    TMP_Text timerText;
    AudioSource source;
    bool shouldCount;
    [SerializeField] float timer = 60;
    // Start is called before the first frame update
    void Start()
    {
        timerText = GetComponent<TMP_Text>();
        source = GetComponent<AudioSource>();
    }
    public void ToggleTimer()
    {
        shouldCount = !shouldCount;
    }
    // Update is called once per frame
    void Update()
    {
        if (shouldCount)
        {
            timer -= Time.deltaTime;
        }
        if (timer <= 0)
        {
            shouldCount = false;
            source.Play();
        }
       
        
        timerText.text = timer.ToString("F0");    
    }
}
