using UnityEngine;
using UnityEngine.UIElements;

public class Brickzilla : MonoBehaviour
{

    public float rotationSpeed = 30.0f;
    public float dirctionChangeTime = 2.0f;

    private Vector3 rotationDirection;
    private float timer;
    private Renderer brickzillaRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        brickzillaRenderer = GetComponent<Renderer>();
        ChangeDirection();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(rotationDirection * rotationSpeed * Time.deltaTime);

        timer += Time.deltaTime;

        if (timer >= dirctionChangeTime)
        {
            ChangeDirection();
            timer = 0.0f;
        }
    }

    void ChangeDirection()
    {
        rotationDirection = new Vector3(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f)).normalized;
        ChangeColor();       
    }

    void ChangeColor()
    {
        Color[] brickColors =
        {
            Color.green, Color.yellow, Color.blue, Color.red
        };

        Color newColor = brickColors[Random.Range(0, brickColors.Length)];
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        block.SetColor("_BaseColor", newColor);
        brickzillaRenderer.SetPropertyBlock(block);
    }
}
