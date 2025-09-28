using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainManager : MonoBehaviour
{
    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    public Text ScoreText;
    public Text HighScoreText;      // assign in Inspector
    public GameObject GameOverText;

    private bool m_Started = false;
    private int m_Points;
    private bool m_GameOver = false;

    private int m_HighScore = 0;

    // name of the save file (will be placed in Application.persistentDataPath)
    private readonly string saveFileName = "savefile.json";

    [Serializable]
    private class SaveData
    {
        public int highScore;
    }

    private string SavePath => Path.Combine(Application.persistentDataPath, saveFileName);

    // Load before Start so UI in Start can use it
    private void Awake()
    {
        LoadHighScoreFromFile();
    }

    // Start is called before the first frame update
    void Start()
    {
        // Safe update to UI (prevents NullReferenceException if not assigned)
        if (HighScoreText != null)
            HighScoreText.text = $"High Score : {m_HighScore}";

        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);

        int[] pointCountArray = new[] { 1, 1, 2, 2, 5, 5 };
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }

    private void Update()
    {
        if (!m_Started)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                m_Started = true;
                float randomDirection = UnityEngine.Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                Ball.transform.SetParent(null);
                Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
            }
        }
        else if (m_GameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    void AddPoint(int point)
    {
        m_Points += point;

        if (ScoreText != null)
            ScoreText.text = $"Score : {m_Points}";

        // Update high score live (will be saved at GameOver or OnApplicationQuit)
        if (m_Points > m_HighScore)
        {
            m_HighScore = m_Points;
            if (HighScoreText != null)
                HighScoreText.text = $"High Score : {m_HighScore}";
        }
    }

    public void GameOver()
    {
        m_GameOver = true;
        if (GameOverText != null)
            GameOverText.SetActive(true);

        // Save immediately if we have a new high score
        SaveHighScoreToFile();
    }

    // Save to JSON file
    private void SaveHighScoreToFile()
    {
        try
        {
            SaveData data = new SaveData { highScore = m_HighScore };
            string json = JsonUtility.ToJson(data);
            File.WriteAllText(SavePath, json);
            Debug.Log($"Saved high score {m_HighScore} to: {SavePath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save high score: {e}");
        }
    }

    // Load from JSON file
    private void LoadHighScoreFromFile()
    {
        try
        {
            if (File.Exists(SavePath))
            {
                string json = File.ReadAllText(SavePath);
                SaveData data = JsonUtility.FromJson<SaveData>(json);
                m_HighScore = (data != null) ? data.highScore : 0;
                Debug.Log($"Loaded high score {m_HighScore} from: {SavePath}");
            }
            else
            {
                m_HighScore = 0;
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to load high score: {e}");
            m_HighScore = 0;
        }
    }

    // Save as a last-resort when app quits
    private void OnApplicationQuit()
    {
        SaveHighScoreToFile();
    }

    // Optional: UI button can call this to reset the saved high score
    public void ResetHighScore()
    {
        m_HighScore = 0;
        if (File.Exists(SavePath))
            File.Delete(SavePath);

        if (HighScoreText != null)
            HighScoreText.text = $"High Score : {m_HighScore}";

        Debug.Log("High score reset.");
    }
}

