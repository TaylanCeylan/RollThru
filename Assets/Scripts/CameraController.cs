using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private InputAction cameraRotationAction;
    [SerializeField] private InputAction zoomAction;
    [SerializeField] private GameObject cameraPivotObject;
    [SerializeField] private GameObject cameraTargetObject;
    [SerializeField] private Camera mainCameraObject;
    [SerializeField] float cameraSensitivity = 0.5f;

    private Vector2 rotationInputVector = Vector2.zero;
    private Vector2 zoomInputVector = Vector2.zero;
    private float xRotation = 0f;
    private float yRotation = 0f;
    private float fovAmount = 60f;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Start()
    {
        transform.position = cameraTargetObject.transform.position;
    }

    private void OnEnable()
    {
        cameraRotationAction.Enable();
        zoomAction.Enable();
    }

    private void Update()
    {
        GetInputs();
        RotateCameraPivot();
        ZoomMainCamera();

        transform.position = cameraTargetObject.transform.position;
    }

    private void GetInputs()
    {
        rotationInputVector = cameraRotationAction.ReadValue<Vector2>();

        zoomInputVector = zoomAction.ReadValue<Vector2>();
    }

    private void RotateCameraPivot()
    {
        xRotation -= rotationInputVector.y * cameraSensitivity;
        yRotation += rotationInputVector.x * cameraSensitivity;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cameraPivotObject.transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }

    private void ZoomMainCamera()
    {
        fovAmount -= zoomInputVector.y;

        fovAmount = Mathf.Clamp(fovAmount, 30, 70);

        mainCameraObject.fieldOfView = fovAmount;    
    }
}
