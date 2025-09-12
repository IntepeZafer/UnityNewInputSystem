using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance { get; private set; }
    [Header("References")]
    [SerializeField] private InputHandler _inputHandler;
    [Header("Movement Settings")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _jumpForce = 5f;

    private Rigidbody _playerRigidbody;
    public bool _isWalking;

    private void Awake()
    {
        Instance = this; 
        _playerRigidbody = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        HandleMovement();
        HandleJump();
    }
    private void FixedUpdate()
    {

    }

    private void HandleMovement()
    {
        Vector2 inputVector = _inputHandler.GetMovementVector2Normalized();
        Vector3 moveDirection = new Vector3(inputVector.x, 0f, inputVector.y);
        transform.position += moveDirection * _moveSpeed * Time.deltaTime;
        _isWalking = moveDirection != Vector3.zero;
        float rotateSpeed = 10f;
        transform.forward = Vector3.Slerp(transform.forward, moveDirection, Time.deltaTime *rotateSpeed);
    }
    public void HandleJump()
    {
        _playerRigidbody.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
    }
}
