using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class PacManMovement : MonoBehaviour
{
    public float speed = 5f;
    private Vector3 direccion;
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        direccion = new Vector3(moveX, 0f, moveY).normalized;
    }

    void FixedUpdate() // Movimiento con física
    {
        if (direccion != Vector3.zero)
        {
            rb.MovePosition(rb.position + direccion * speed * Time.fixedDeltaTime);
            Quaternion targetRotation = Quaternion.LookRotation(direccion);
            rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, 0.15f);
        }
    }
}
