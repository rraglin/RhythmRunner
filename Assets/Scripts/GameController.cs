using UnityEngine;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic; 
using UnityEngine.Events;

public class GameController : MonoBehaviour
{
    
    [SerializeField] public float _BPM;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private Intervals[] _intervals;
    public Beatmap beatmap;
    public bool IsPlaying =>
    _audioSource != null && _audioSource.isPlaying;

    void Start()
    {
        _BPM = beatmap.BPM;
        _audioSource.clip = beatmap.song;
        _audioSource.Play();
    }

    void Update()
    {
        if (PauseMenu.IsPaused)
            return;
        
        if (_audioSource == null || _audioSource.clip == null || !_audioSource.isPlaying || _BPM <= 0)
            return;
        
        float currentBeat = GetCurrentBeat();
        foreach (Intervals interval in _intervals)
        {
            interval.CheckForNewInterval(currentBeat);
        }
    }

    [System.Serializable]
    public class Intervals
    {

        [SerializeField] private float _steps = 1f;
        [SerializeField] private UnityEvent _trigger;
        private int _lastInterval;
        public float GetintervalLength (float BPM) 
        {
            return 60f/ (BPM * _steps);
        }
        public void CheckForNewInterval (float currentBeat)
        {
            int currentInterval = Mathf.FloorToInt(currentBeat * _steps);
            if (currentInterval != _lastInterval)
            {
                _lastInterval = currentInterval;
                _trigger.Invoke();
            }
        }
    }
    public void OnBeat()
    {
    Debug.Log("Beat detected!");
    }

    public float GetSongPosition()
    {
        return (float)_audioSource.timeSamples / _audioSource.clip.frequency;
    }

    public float GetCurrentBeat()
    {
        return (GetSongPosition() - beatmap.beatOffset) * (_BPM / 60f);
    }

    
}
