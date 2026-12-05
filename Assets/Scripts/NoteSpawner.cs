using UnityEngine;
using System.Collections.Generic;

public class NoteSpawner : MonoBehaviour
{
    public GameController gc;

    public GameObject notePrefab;
    public Sprite[] laneSprites;

    public Transform[] spawnPoints;
    public Transform[] hitZones;
    public HitConfirm[] hitConfirms;

    public float beatsAhead = 4f;

    private int nextNoteIndex = 0;
    private List<BeatmapNote> sortedNotes;

    void Start()
    {
        sortedNotes = new List<BeatmapNote>(gc.beatmap.notes);

        sortedNotes.Sort((a, b) => a.beat.CompareTo(b.beat));
    }

    void Update()
    {
        if (PauseMenu.IsPaused || !gc.IsPlaying || LevelCompletion.IsComplete)
            return;
        
        if (gc == null || !gc.IsPlaying || sortedNotes == null)
            return;
        
        float currentBeat = gc.GetCurrentBeat();

        while (nextNoteIndex < sortedNotes.Count)
        {
            BeatmapNote note = sortedNotes[nextNoteIndex];

            if (currentBeat >= note.beat - beatsAhead)
            {
                SpawnNote(note);
                nextNoteIndex++;
            }
            else
            {
                break;
            }
        }
    }

    public void SpawnNote(BeatmapNote noteData)
    {
        int lane = noteData.lane;

        Vector3 spawnPosition = new Vector3(spawnPoints[lane].position.x,hitZones[lane].position.y,spawnPoints[lane].position.z);

        GameObject note = Instantiate(notePrefab,spawnPosition,Quaternion.identity);

        // Assign sprite based on lane.
        SpriteRenderer sr = note.GetComponent<SpriteRenderer>();
        sr.sprite = laneSprites[lane];

        NoteController nc = note.GetComponent<NoteController>();

        nc.gc = gc;
        nc.targetBeat = noteData.beat;
        nc.duration = noteData.duration;
        nc.hitZoneX = hitZones[lane].position.x;

        nc.unitsPerBeat = (spawnPoints[lane].position.x - hitZones[lane].position.x) / beatsAhead;

        nc.hitConfirm = hitConfirms[lane];
        nc.lane = lane;
    }
}