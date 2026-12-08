using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Rigidbody _ballRigidbody;
    [SerializeField] private Rigidbody _playerRigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jump;
    [SerializeField] private float _mouseSensitivity;

    private Transform _cameraTrans;
    private Vector3 _cameraOffset;
    private float _rotationX;
    private float _rotationY;
    private Vector2 _moveInput;
    private bool _jumpRequested;
    private bool _jumpInProgress;
    private Katamari _katamari;
    private readonly HashSet<Collider> _groundContacts = new HashSet<Collider>();

    // ------------------------------------------------------------------------
    private void Awake()
    {
        if (_playerRigidbody == null)
        {
            _playerRigidbody = GetComponent<Rigidbody>();
        }

        // Physics contacts can move the player, but only mouse input should turn them.
        _playerRigidbody.constraints |= RigidbodyConstraints.FreezeRotation;

        _katamari = _ballRigidbody.GetComponent<Katamari>();
        _cameraTrans = Camera.main.transform;
        _cameraOffset = _cameraTrans.localPosition;
        _rotationX = transform.eulerAngles.y;
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        float mouseY = Input.GetAxis("Mouse Y");
        _rotationY += mouseY * _mouseSensitivity;
        _rotationY = Mathf.Clamp(_rotationY, -60.0f, 60.0f);

        float mouseX = Input.GetAxis("Mouse X");
        _rotationX += mouseX * _mouseSensitivity;

        _moveInput = Vector2.ClampMagnitude(new Vector2(
            Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
        _jumpRequested |= Input.GetKeyDown(KeyCode.Space) && _groundContacts.Count > 0;
    }

    private void FixedUpdate()
    {
        if (_playerRigidbody == null)
        {
            return;
        }

        Quaternion facing = Quaternion.Euler(0f, _rotationX, 0f);
        // MoveRotation is constrained by the solver on this dynamic body.
        if (Mathf.Abs(Mathf.DeltaAngle(_playerRigidbody.rotation.eulerAngles.y, _rotationX)) > 0.01f)
        {
            _playerRigidbody.rotation = facing;
        }

        Vector3 currentVelocity = _playerRigidbody.linearVelocity;
        Vector3 move = facing * new Vector3(_moveInput.x, 0f, _moveInput.y) * _moveSpeed;
        if (_jumpRequested && _groundContacts.Count > 0)
        {
            currentVelocity.y = _jump;
            _jumpInProgress = true;
            _groundContacts.Clear();
        }

        _jumpRequested = false;
        _playerRigidbody.linearVelocity = new Vector3(move.x, currentVelocity.y, move.z);

        if (_animator != null)
        {
            bool grounded = _groundContacts.Count > 0;
            Vector3 planarVelocity = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
            _animator.SetBool("IsGrounded", grounded);
            _animator.SetBool("IsWalking", _moveInput.sqrMagnitude > 0f && planarVelocity.sqrMagnitude > 0.01f);
        }
    }

    private void LateUpdate()
    {
        // Follow the interpolated player position without inheriting the physics pose's rotation.
        Quaternion facing = Quaternion.Euler(0f, _rotationX, 0f);
        Quaternion view = Quaternion.Euler(-_rotationY, _rotationX, 0f);
        _cameraTrans.SetPositionAndRotation(transform.position + facing * _cameraOffset, view);
        _katamari.Roll();
    }

    private void OnDisable()
    {
        _jumpRequested = false;
        _moveInput = Vector2.zero;
        if (_playerRigidbody != null && !_playerRigidbody.isKinematic)
        {
            Vector3 velocity = _playerRigidbody.linearVelocity;
            _playerRigidbody.linearVelocity = new Vector3(0f, velocity.y, 0f);
        }

        if (_animator != null)
        {
            _animator.SetBool("IsWalking", false);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionExit(Collision collision)
    {
        _groundContacts.Remove(collision.collider);
    }

    private void UpdateGroundContact(Collision collision)
    {
        if (!collision.collider.CompareTag("Ground") ||
            (_jumpInProgress && _playerRigidbody.linearVelocity.y > 0.05f))
        {
            return;
        }

        for (int contactIndex = 0; contactIndex < collision.contactCount; contactIndex++)
        {
            if (collision.GetContact(contactIndex).normal.y >= 0.6f)
            {
                _groundContacts.Add(collision.collider);
                _jumpInProgress = false;
                return;
            }
        }

        _groundContacts.Remove(collision.collider);
    }
}
