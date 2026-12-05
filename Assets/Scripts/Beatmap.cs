using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewBeatmap",
    menuName = "Rhythm Game/Beatmap")]
public class Beatmap : ScriptableObject
{
    public string songName;
    public AudioClip song;

    public float BPM = 84f;
    public float beatOffset = 0f;

    public List<BeatmapNote> notes = new List<BeatmapNote>();
}

[System.Serializable]
public class BeatmapNote
{
    public float beat;

    [Range(0, 1)]
    public int lane;

    [Min(0f)]
    public float duration = 0f;
}