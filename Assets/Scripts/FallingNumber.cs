using UnityEngine;
using TMPro;

public class FallingNumber : MonoBehaviour
{
    public int value;
    public bool isCorrect;
    public float fallSpeed = 2f;
    public float missY = -6f;

    public TextMeshPro numberText;

    void Start()
    {
        numberText.text = value.ToString();
    }

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y < missY)
        {
            if (isCorrect)
            {
                FindObjectOfType<QuestionManager>().OnNumberSliced(false);
            }
            Destroy(gameObject);
        }
    }

    public void Slice()
    {
        FindObjectOfType<QuestionManager>().OnNumberSliced(isCorrect);
        Destroy(gameObject);
    }
}