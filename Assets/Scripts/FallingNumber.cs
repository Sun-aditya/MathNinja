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
    if (isCorrect)
    {
        Debug.Log("Correct! Sliced: " + value);
    }
    else
    {
        Debug.Log("Wrong! Sliced: " + value);
    }
    Destroy(gameObject);
}
}