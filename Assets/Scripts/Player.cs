using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    private Collider _collider;
    private Rigidbody _rb;
    private Camera _camera;

    [SerializeField]
    private float _speed = 10f;
    private Vector3 _direction = Vector3.zero;

    [SerializeField]
    private float _jumpSpeed = 10f;
    private bool _canJump = true;
    private bool _performJump = false;

    [SerializeField]
    private Transform _grounCheckObject;
    [SerializeField]
    private Transform _weaponMount;

    [SerializeField]
    private Weapon _weapon;

    public static Player instance;

    [HideInInspector]
    public UnityEvent<InputAction.CallbackContext> Shooting;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        _collider = GetComponent<Collider>();
        _rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        _camera = Camera.main;
        Cursor.lockState = CursorLockMode.Locked;
        var gun = Instantiate(_weapon.Gun, _weaponMount.position, new Quaternion(0, 0, 0, 0), _weaponMount.transform);
        gun.GetComponent<Gun>().Bullet = _weapon.Ammo;
    }

    void Update()
    {
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    public void OnMove(InputAction.CallbackContext callbackContext)
    {
        _direction = callbackContext.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext callbackContext)
    {
        var movementDirection = callbackContext.ReadValue<Vector2>();
        transform.Rotate(0, movementDirection.x, 0);
        _camera.transform.localEulerAngles += new Vector3(
            Mathf.Clamp(-movementDirection.y, -80, 80), 0, 0
            );
    }

    public void OnShoot(InputAction.CallbackContext callbackContext)
    {
        Shooting.Invoke(callbackContext);
    }

    private void MovePlayer()
    {
        var forward = _camera.transform.forward;
        var right = _camera.transform.right;

        forward.y = 0;
        right.y = 0;

        var velocity = (_direction.x * right + _direction.y * forward) * _speed;
        _rb.linearVelocity = new Vector3(velocity.x, _rb.linearVelocity.y, velocity.z);
    }
}