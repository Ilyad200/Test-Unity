using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float mouseSensitivity = 0.1f;

    [SerializeField] private GameObject target;
    [SerializeField] private float distance = 10f;
    [SerializeField] private float minDistance = 5f;
    [SerializeField] private float maxDistance = 20f;

    public float minPitch = 0;
    public float maxPitch = 60f;

    public float rotationSmoothTime = 0.08f;

    private float xRotation;
    private float yRotation;
    private Vector3 currentRotation;
    private Vector3 rotationSmoothVelocity;

    private PlayerInputs input;

    [SerializeField] private Camera camera;

    private void Awake()
    {
        input = new PlayerInputs();

        GameManager.OnInventoryUpdate += GameStateChanged;
        GameManager.OnPlayerLiveStatusUpdate += GameStateChanged;
    }
    void Start()
    {
        xRotation = transform.rotation.x;
        yRotation = transform.rotation.y;
    }

    private void OnEnable() => input.Player.Enable();
    private void OnDisable() => input.Player.Disable();


    void Update()
    {
        MoveCamera();
        RotateCamera();
    }

    void RotateCamera()
    {
        Vector2 mouseDelta = input.Player.Look.ReadValue<Vector2>();

        if (mouseDelta.sqrMagnitude < 0.001f) return;

        float yaw = mouseDelta.x;
        float pitch = mouseDelta.y;

        xRotation -= pitch * mouseSensitivity;
        yRotation += yaw * mouseSensitivity;

        xRotation = Mathf.Clamp(xRotation, minPitch, maxPitch);

        Vector3 targetEuler = new(xRotation, yRotation, 0f);

        //currentRotation = Vector3.SmoothDamp(currentRotation, targetEuler, ref rotationSmoothVelocity, rotationSmoothTime);
        //transform.rotation = Quaternion.Euler(currentRotation);

        transform.rotation = Quaternion.Euler(targetEuler);
    }

    void MoveCamera()
    {
        transform.position = target.transform.position;

        camera.transform.position = transform.position - camera.transform.forward * distance;
    }
    private void GameStateChanged(bool lockCameraMove)
    {
        if (lockCameraMove)
            input.Player.Disable();
        else
            input.Player.Enable();
    }

    private void OnDestroy()
    {
        GameManager.OnInventoryUpdate -= GameStateChanged;
        GameManager.OnPlayerLiveStatusUpdate -= GameStateChanged;
    }
}
