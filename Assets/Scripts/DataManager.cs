using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class HighScoreEntry
{
    public string playerName;
    public int score;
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
    }
}
