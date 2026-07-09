using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Vector2 movementInput;
    private float movementSpeed = 5f;

    void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        // 01. "Input.GetAxisRaw" gives you -1, 0, or 11 based on WASD/Arrow key inputs
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // 02. Create the movement vector and normalize it (to prevent faster diagonal movement)
        Vector2 movement = new Vector2(moveX, moveY).normalized;

        // 03. Move the player
        //     (Convnerting the Vector2 to Vector3 because transform.position is a Vector3)
        transform.position += (Vector3)(movement * movementSpeed * Time.deltaTime);
    }
}
