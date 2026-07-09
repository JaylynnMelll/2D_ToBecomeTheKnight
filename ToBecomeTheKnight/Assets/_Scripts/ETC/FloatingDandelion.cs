using UnityEngine;

public class FloatingDandelion : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float floatSpeed = 2f;         // How fast Dandelion bobs up and down
    [SerializeField] private float floatAmplitude = 0.5f;   // How high or low Dandelion goes

    private Vector2 startPosition;

    private void Start()
    {
        SetStartingPos();
    }

    private void Update()
    {
        FloatDandelion();
    }

    private void SetStartingPos()
    {
        // Store the starting position of Dandelion
        startPosition = transform.position;
    }

    private void FloatDandelion()
    {
        // 01. Calculate the raw sine wave using time multiplied by speed
        float rawSin = Mathf.Sin(Time.time * floatSpeed);

        // 02. Scale the wave so it doesn't move too far up or down, or... make it customizable!
        float yOffset = rawSin * floatAmplitude;

        // 03. Add the offset to the starting position to get the new Y position
        float newYPosition = startPosition.y + yOffset;

        // 04. Apply the offset to the starting Y position
        transform.position = new Vector2(startPosition.x, newYPosition);
    }
}





