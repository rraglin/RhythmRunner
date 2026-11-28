using UnityEngine;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic; 
using UnityEngine.Events;

public class GameController : MonoBehaviour
{
    
    private float _BPM;
    private AudioSource _audioSource;
    private Intervals[] _intervals;

    void Update()
    {
        foreach (Intervals interval in _intervals)
        {
            float sampledTime = (_audioSource.timeSamples / (_audioSource.clip.frequency * interval.GetintervalLength(_BPM)));
            interval.CheckForNewInterval(sampledTime);
        }
    }

    [System.Serializable]
    public class Intervals
    {

        private float _steps;
        private UnityEvent _trigger;
        private int _lastInterval;
        public float GetintervalLength (float BPM) 
        {
            return 60f/ (BPM * _steps);
        }
        public void CheckForNewInterval (float interval)
        {
            if (Mathf.FloorToInt(interval) != _lastInterval)
            {
                _lastInterval = Mathf.FloorToInt(interval);
                _trigger.Invoke();
            }
        }
    }
    // Update is called once per frame
    
}
