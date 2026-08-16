using UnityEngine;
using TMPro;

public class FallingNumber : MonoBehaviour
{
    public int value;
    public bool isCorrect;
    public float fallSpeed = 2f;

    public TextMeshPro numberText;

    void Start()
    {
        numberText.text = value.ToString();
    }

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }

    public void Slice()
    {
        FindObjectOfType<QuestionManager>().OnNumberSliced(isCorrect);
        Destroy(gameObject);
    }
}