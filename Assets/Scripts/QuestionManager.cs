using UnityEngine;

public class QuestionManager : MonoBehaviour
{
    public GameObject fallingNumberPrefab;

    private int correctAnswer;
    public int score = 0;
    public int lives = 3;
    public int questionIndex = 0;
    public int totalQuestions = 10;

    void Start()
    {
        SpawnQuestion();
    }

    void SpawnQuestion()
    {
        int a = Random.Range(1, 10);
        int b = Random.Range(1, 10);
        correctAnswer = a + b;

        Debug.Log("Q" + (questionIndex + 1) + ": " + a + " + " + b + " = ?");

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
            Debug.Log("Correct! Score: " + score);
            questionIndex++;

            if (questionIndex >= totalQuestions)
            {
                Debug.Log("LEVEL COMPLETE! Final score: " + score);
            }
            else
            {
                ClearRemainingNumbers();
                SpawnQuestion();
            }
        }
        else
        {
            lives--;
            Debug.Log("Wrong! Lives left: " + lives);

            if (lives <= 0)
            {
                ClearRemainingNumbers();
                Debug.Log("GAME OVER. Final score: " + score);
            }
        }
    }

    void ClearRemainingNumbers()
    {
        FallingNumber[] remaining = FindObjectsOfType<FallingNumber>();
        foreach (FallingNumber fn in remaining)
        {
            Destroy(fn.gameObject);
        }
    }
}