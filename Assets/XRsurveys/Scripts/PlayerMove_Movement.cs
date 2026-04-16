using UnityEngine;

public class PlayerMove_Movement : MonoBehaviour /*************** Manages the player movement (non VR)***************/
{
    public CharacterController charController;
    public float gravity = -9.81f;
    public float moveSpeed = 12f;
    public float jumpHeight = 3f;
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public static bool canMove = true;
    public LayerMask groundMask; //ground is recognized based on layer mask
    bool isGrounded;
    Vector3 speed;

    void Update() //basic movement and ground check
    {
        if (canMove)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
            if (isGrounded && speed.y < 0)
            {
                speed.y = -2f;
            }
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");
            Vector3 pohyb = transform.right * x + transform.forward * z;
            charController.Move(pohyb * moveSpeed * Time.deltaTime);
            if (Input.GetButtonDown("Jump") && isGrounded)
            {
                speed.y += Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            speed.y += gravity * Time.deltaTime;
            charController.Move(speed * Time.deltaTime);
        }
    }
}
