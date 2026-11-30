using UnityEngine;
using System.Collections.Generic;
using System.IO;

[System.Serializable]
public class HighScoreEntry
{
    public string playerName;
    public int score;
}

[System.Serializable]
public class SaveData
{
    public List<HighScoreEntry> highScores;
}

public class DataManager : MonoBehaviour
{

    public static DataManager Instance;
    public string playerName;
    public List<HighScoreEntry> highScores = new List<HighScoreEntry>();

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadHighScores();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddHighScore(int score)
    {
        HighScoreEntry newScore = new HighScoreEntry();

        newScore.playerName = playerName;
        newScore.score = score;

        highScores.Add(newScore);
        highScores.Sort((a, b) => b.score.CompareTo(a.score));

        if (highScores.Count > 5)
        {
            highScores.RemoveAt(highScores.Count - 1);
        }

        SaveHighScores();
    }

    public void SaveHighScores()
    {
        SaveData data = new SaveData();

        data.highScores = highScores;

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(Path.Combine(Application.persistentDataPath, "highscores.json"), json);
    }

    public void LoadHighScores()
    {
        string path = Path.Combine(Application.persistentDataPath, "highscores.json");

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);

            SaveData data = JsonUtility.FromJson<SaveData>(json);

            highScores = data.highScores;
        }
    }
}
