using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class QuestionManager : MonoBehaviour
{
    public GameObject fallingNumberPrefab;

    public TextMeshProUGUI questionText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;

    public GameObject winPanel;
    public TextMeshProUGUI winScoreText;

    public GameObject losePanel;
    public TextMeshProUGUI loseScoreText;

    private int correctAnswer;
    public int score = 0;
    public int lives = 3;
    public int questionIndex = 0;
    public int totalQuestions = 10;

    void Start()
    {
        UpdateHUD();
        SpawnQuestion();
    }

    void SpawnQuestion()
    {
        int a = Random.Range(1, 10);
        int b = Random.Range(1, 10);
        correctAnswer = a + b;

        questionText.text = a + " + " + b + " = ?";

        int[] values = new int[4];
        values[0] = correctAnswer;

        for (int i = 1; i < 4; i++)
        {
            int wrong;
            do
            {
                wrong = correctAnswer + Random.Range(-3, 4);
            } while (wrong == correctAnswer || wrong < 0 || System.Array.IndexOf(values, wrong) != -1);
            values[i] = wrong;
        }

        for (int i = 0; i < values.Length; i++)
        {
            int temp = values[i];
            int randomIndex = Random.Range(i, values.Length);
            values[i] = values[randomIndex];
            values[randomIndex] = temp;
        }

        float[] xPositions = { -6f, -2f, 2f, 6f };

        for (int i = 0; i < 4; i++)
        {
            Vector3 spawnPos = new Vector3(xPositions[i], 5f, 0f);
            GameObject obj = Instantiate(fallingNumberPrefab, spawnPos, Quaternion.identity);

            FallingNumber fn = obj.GetComponent<FallingNumber>();
            fn.value = values[i];
            fn.isCorrect = (values[i] == correctAnswer);
        }
    }

    public void OnNumberSliced(bool wasCorrect)
    {
        if (wasCorrect)
        {
            score += 10;
        }
        else
        {
            lives--;
        }

        UpdateHUD();

        if (lives <= 0)
        {
            ClearRemainingNumbers();
            ShowLosePanel();
            return;
        }

        questionIndex++;

        if (questionIndex >= totalQuestions)
        {
            ClearRemainingNumbers();
            ShowWinPanel();
        }
        else
        {
            ClearRemainingNumbers();
            SpawnQuestion();
        }
    }

    void ShowWinPanel()
    {
        winPanel.SetActive(true);
        winScoreText.text = "Score: " + score;
    }

    void ShowLosePanel()
    {
        losePanel.SetActive(true);
        loseScoreText.text = "Score: " + score;
    }

    void UpdateHUD()
    {
        scoreText.text = "Score : " + score;
        livesText.text = "Lives : " + lives;
    }

    void ClearRemainingNumbers()
    {
        FallingNumber[] remaining = FindObjectsOfType<FallingNumber>();
        foreach (FallingNumber fn in remaining)
        {
            Destroy(fn.gameObject);
        }
    }

    // ---- Button callbacks ----

    public void OnPlayAgainPressed()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnRestartPressed()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnRevivePressed()
    {
        losePanel.SetActive(false);
        lives = 1;
        UpdateHUD();
        SpawnQuestion();
    }

    public void OnDoubleScorePressed()
    {
        score *= 2;
        winScoreText.text = "Score: " + score;
    }
}