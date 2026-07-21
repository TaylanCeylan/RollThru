using UnityEngine;
using UnityEngine.InputSystem;

public class BallController : MonoBehaviour
{
    [SerializeField] private InputAction moveAction;
    [SerializeField] private GameObject cameraPivotObject;
    [SerializeField] private float moveSpeed = 50f;

    private Rigidbody myRigidbody;
    private Vector3 cameraForwardVector = Vector3.zero;
    private Vector3 camereRightVector = Vector3.zero;
    private Vector3 moveDirectionVector = Vector3.zero;
    private Vector2 moveInputVector = Vector2.zero;

    private void Awake()
    {
        myRigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void Update()
    {
        GetInputs();
        GetMoveDirection();
    }

    private void FixedUpdate()
    {
        ApplyMovement();
    }

    private void GetInputs()
    {
        moveInputVector = moveAction.ReadValue<Vector2>();
    }

    private void GetMoveDirection()
    {
        cameraForwardVector = cameraPivotObject.transform.forward;
        camereRightVector = cameraPivotObject.transform.right;

        cameraForwardVector.y = 0f;
        camereRightVector.y = 0f;

        cameraForwardVector.Normalize();
        camereRightVector.Normalize();

        moveDirectionVector = (cameraForwardVector * moveInputVector.y) + (camereRightVector * moveInputVector.x);
    }

    private void ApplyMovement()
    {
        if (moveInputVector != Vector2.zero)
        {
            myRigidbody.AddForce(moveDirectionVector * moveSpeed, ForceMode.Force);
        }
    }
}
