using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed = 4f;
    [SerializeField] private float _jumpForce = 5f;

    private Animator _animator;
    private Rigidbody _rb;
    private InputAction _moveAction;
    private InputAction _jumpAction;

    void Start()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody>();
        _moveAction = InputSystem.actions.FindAction("Move");
        _jumpAction = InputSystem.actions.FindAction("Jump");
    }

    void Update()
    {
        // Приседание (удерживать левый Ctrl)
        bool isCrouching = Keyboard.current.leftCtrlKey.isPressed;
        _animator.SetBool("IsCrouching", isCrouching);

        // Танец брейкданс (нажать клавишу F)
        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            _animator.SetTrigger("Dance");
        }

        // Движение на WASD
        Vector2 input = _moveAction.ReadValue<Vector2>();
        Vector3 direction = new Vector3(input.x, 0, input.y).normalized;

        if (!isCrouching && direction.magnitude > 0.1f)
        {
            transform.Translate(direction * _speed * Time.deltaTime, Space.World);
            transform.rotation = Quaternion.LookRotation(direction);
            _animator.SetFloat("Speed", direction.magnitude);
        }
        else
        {
            _animator.SetFloat("Speed", 0f);
        }

        // Прыжок на Пробел (только если стоим на земле)
        if (_jumpAction.WasPressedThisFrame() && Mathf.Abs(_rb.linearVelocity.y) < 0.05f)
        {
            _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
            _animator.SetTrigger("Jump");
        }
    }
}