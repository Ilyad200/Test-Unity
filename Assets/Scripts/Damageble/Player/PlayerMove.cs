using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public const float Gravity = -9.81f;

    private float _gravitatedY = 0f;
    private Vector3 velocity;
    private Vector3 _moveVector;
    private Vector3 _moveInput;
    private CharacterController _controller;
    public PlayerInputs _playerInputs;
    [SerializeField] private float rotationSpeed = 20f;
    [SerializeField] private Camera camera;

    private Dictionary<StatType, float> _stats;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();

        _playerInputs = new PlayerInputs();
        _stats = GetComponent<PlayerStats>().Stats;

        _playerInputs.Player.Move.performed += Move;
        _playerInputs.Player.Move.canceled += Move;

        GameManager.OnInventoryUpdate += GameStateChanged;
        GameManager.OnPlayerLiveStatusUpdate += GameStateChanged;
    }

    void OnEnable()
    {
        _playerInputs.Player.Enable();
    }
    void Start()
    {
        if (camera == null)
        {
            camera = Camera.main;
        }
    }

    void Update()
    {
        ColculateGravity();

        _moveVector = (camera.transform.forward * _moveInput.y + camera.transform.right * _moveInput.x);
        _moveVector.y = 0;
        _moveVector.Normalize();

        if (_moveVector.magnitude > 0.1f)
        {
            _controller.Move(_moveVector * ((_stats != null ? _stats[StatType.Speed] : 5f) * Time.deltaTime));
            Quaternion targetRot = Quaternion.LookRotation(_moveVector);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotationSpeed);
        }
        if (_gravitatedY < 0)
        {
            _controller.Move(new Vector3(0, _gravitatedY * Time.deltaTime, 0));
        }

    }

    private void OnDisable()
    {
        _playerInputs.Player.Disable();
    }

    private void OnDestroy()
    {
        _playerInputs.Player.Move.performed -= Move;
        _playerInputs.Player.Move.canceled -= Move;

        GameManager.OnInventoryUpdate -= GameStateChanged;
        GameManager.OnPlayerLiveStatusUpdate -= GameStateChanged;
    }

    void Move(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            _moveInput = context.ReadValue<Vector2>();
        }
        if (context.canceled)
        {
            _moveInput = Vector3.zero;
        }

    }

    void ColculateGravity()
    {
        if (_controller.isGrounded)
        {
            _gravitatedY = 0;
            return;
        }
        _gravitatedY += Gravity * Time.deltaTime;

    }
    private void GameStateChanged(bool lockMove)
    {
        if (lockMove)
            _playerInputs.Player.Disable();
        else
            _playerInputs.Player.Enable();
    }
}
