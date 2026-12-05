using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class BeatmapImporter
{
    [System.Serializable]
    private class BeatmapData
    {
        public string songName;
        public float BPM;
        public float beatOffset;
        public List<BeatmapNote> notes;
    }

    [MenuItem("Tools/Rhythm Game/Import Beatmap")]
    public static void ImportBeatmap()
    {
        string path = EditorUtility.OpenFilePanel("Select Beatmap JSON", "", "json");

        if (string.IsNullOrEmpty(path))
            return;

        string json = File.ReadAllText(path);

        BeatmapData data = JsonUtility.FromJson<BeatmapData>(json);

        Beatmap beatmap = ScriptableObject.CreateInstance<Beatmap>();

        beatmap.songName = data.songName;
        beatmap.BPM = data.BPM;
        beatmap.beatOffset = data.beatOffset;
        beatmap.notes = data.notes;

        string assetPath = AssetDatabase.GenerateUniqueAssetPath("Assets/" + data.songName + ".asset");

        AssetDatabase.CreateAsset(beatmap, assetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Selection.activeObject = beatmap;

        Debug.Log("Imported " + beatmap.notes.Count + " notes.");
    }
}