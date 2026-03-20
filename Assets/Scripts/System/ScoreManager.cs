using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("UI Elemanları")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    private int _currentScore = 0;
    private int _highScore = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
        _highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    void Start()
    {
        UpdateScoreUI();
        UpdateHighScoreUI();
    }

    public void AddScore(int amount)
    {
        _currentScore += amount;
        
        if (_currentScore > _highScore)
        {
            _highScore = _currentScore;
            PlayerPrefs.SetInt("HighScore", _highScore);
            PlayerPrefs.Save();
            UpdateHighScoreUI();
        }

        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "SCORE: " + _currentScore;
    }

    private void UpdateHighScoreUI()
    {
        if (highScoreText != null) highScoreText.text = "HIGH SCORE: " + _highScore;
    }
}