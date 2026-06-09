using UnityEngine;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using TMPro;

// Tek bir oyuncunun skor verisi
[System.Serializable]
public class PlayerScore
{
    public string studentNumber;
    public float completionTimeInSeconds;

    public PlayerScore(string num, float time)
    {
        studentNumber = num;
        completionTimeInSeconds = time;
    }
}

// Tüm skor listesini sarmalayan sýnýf (JSON dönüþtürmesi için þart)
[System.Serializable]
public class LeaderboardData
{
    public List<PlayerScore> scores = new List<PlayerScore>();
}

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance;

    [Header("Mevcut Oyuncu Bilgileri")]
    public string currentStudentNumber;
    private float gameTimer = 0f;
    private bool isTimerRunning = false;

    private string savePath;
    private LeaderboardData leaderboardData = new LeaderboardData();

    private void Awake()
    {
        // Singleton Yapýsý (Her yerden eriþebilmek için)
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }

        savePath = Path.Combine(Application.persistentDataPath, "leaderboard.json");
        LoadLeaderboard();
    }

    private void Update()
    {
        if (isTimerRunning)
        {
            gameTimer += Time.deltaTime;
        }
    }

    public void StartTimer(string studentNumber)
    {
        currentStudentNumber = studentNumber;
        gameTimer = 0f;
        isTimerRunning = true;
    }

    public void StopAndSaveTimer()
    {
        isTimerRunning = false;

        // Yeni skoru listeye ekle
        PlayerScore newScore = new PlayerScore(currentStudentNumber, gameTimer);
        leaderboardData.scores.Add(newScore);

        // Skorlarý en kýsa süreden en uzun süreye doðru sýrala (Sistem Analizi Mantýðý)
        leaderboardData.scores.Sort((x, y) => x.completionTimeInSeconds.CompareTo(y.completionTimeInSeconds));

        // Listeyi ilk 10 skorla sýnýrla (Opsiyonel)
        if (leaderboardData.scores.Count > 10)
        {
            leaderboardData.scores.RemoveRange(10, leaderboardData.scores.Count - 10);
        }

        SaveLeaderboard();
    }

    // Skorlarý JSON olarak kaydetme
    private void SaveLeaderboard()
    {
        string json = JsonUtility.ToJson(leaderboardData, true);
        File.WriteAllText(savePath, json);
    }

    // Skorlarý JSON'dan geri yükleme
    private void LoadLeaderboard()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            leaderboardData = JsonUtility.FromJson<LeaderboardData>(json);
        }
    }

    // Skor tablosunu ekranda göstermek için metin formatýna çevirme
    public string GetLeaderboardAsText()
    {
        string text = "--- EN ÝYÝ SÝSTEM ANALÝSTLERÝ ---\n\n";
        int rank = 1;

        foreach (var score in leaderboardData.scores)
        {
            int minutes = Mathf.FloorToInt(score.completionTimeInSeconds / 60f);
            int seconds = Mathf.FloorToInt(score.completionTimeInSeconds % 60f);

            text += $"{rank}. Öðrenci: {score.studentNumber} -> {minutes:00}:{seconds:00} dk\n";
            rank++;
        }

        return text;
    }
}