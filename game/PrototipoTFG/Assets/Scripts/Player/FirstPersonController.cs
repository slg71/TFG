using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float gravity = -9.81f;

    [Header("Camara")]
    public Transform camaraPlayer;
    public float sensitivity = 2f;

    private CharacterController controller;
    private float rotationX = 0f;
    private Vector3 speedVertical;
    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
        // block y ocluto el raton
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        RotateCam();
    }

    private void Move()
    {
        float moveX = Input.GetAxis("Horizontal"); // A D
        float moveZ = Input.GetAxis("Vertical"); // W S

        Vector3 direction = transform.right * moveX + transform.forward * moveZ;
        controller.Move(direction * speed * Time.deltaTime);

        // aplicar gravedad
        if(controller.isGrounded && speedVertical.y < 0)
        {
            speedVertical.y = -2f; // fuerza de gravedad
        }

        speedVertical.y += gravity * Time.deltaTime;
        controller.Move(speedVertical * Time.deltaTime);
    }
    private void RotateCam()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;
        
        // rotar la cam up y down
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);
        camaraPlayer.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        
        // rotar hacia los lados el player
        transform.Rotate(Vector3.up * mouseX);
    }
}
