using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour {

    public float walkSpeed = 6f;
    public float jumpForce = 7f;
    public float gravity = 20f;

    private CharacterController controller;
    private Vector3 velocity;

    void Start () {
        controller = GetComponent<CharacterController>();
    }

    void Update () {
        if (controller.isGrounded && velocity.y < 0f) {
            velocity.y = -2f;
        }

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        controller.Move(move * walkSpeed * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && controller.isGrounded) {
            velocity.y = jumpForce;
        }

        velocity.y -= gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
