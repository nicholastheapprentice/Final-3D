using UnityEngine;
using UnityEngine.AI;

public class NPC : MonoBehaviour
{
    [SerializeField] private float _interactDistance = 5.0f;
    [SerializeField] private float _runDistance = 5.0f;
    [SerializeField] private Animator _animator;
    [SerializeField] private NavMeshAgent _navAgent;
    [SerializeField] private GameObject _explosionVFX;
    [SerializeField] private AudioClip _explosionSound;

    private Transform _playerTransform;
    private bool _captured;
    private bool _exploded;
    private float _nextEscapeUpdate;
    private NavMeshPath _escapePath;

    public bool IsEjected { get; private set; }

    private void Awake()
    {
        _escapePath = new NavMeshPath();
        // Let the NavMeshAgent move the gecko until the ball picks it up.
        if (TryGetComponent(out Rigidbody body))
        {
            body.isKinematic = true;
        }
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        _playerTransform = GameObject.FindWithTag("Player")?.transform;
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        if (_captured || IsEjected || !_navAgent.isOnNavMesh || _playerTransform == null)
        {
            return;
        }

        if (Time.time >= _nextEscapeUpdate && Vector3.Distance(transform.position, _playerTransform.position) <= _interactDistance)
        {
            _nextEscapeUpdate = Time.time + 0.3f;
            UpdateEscapePath();
        }

        _animator.SetBool("running", _navAgent.velocity.magnitude > 0.0f);
    }

    private void UpdateEscapePath()
    {
        Vector3 away = Vector3.ProjectOnPlane(transform.position - _playerTransform.position, Vector3.up).normalized;
        if (away == Vector3.zero)
        {
            away = transform.forward;
        }

        for (int attempt = 0; attempt < 7; attempt++)
        {
            int angle = (attempt + 1) / 2 * 25 * (attempt % 2 == 0 ? 1 : -1);
            Vector3 direction = Quaternion.AngleAxis(angle, Vector3.up) * away;
            Vector3 target = transform.position + direction * _runDistance;
            if (NavMesh.SamplePosition(target, out NavMeshHit hit, 4f, _navAgent.areaMask) &&
                _navAgent.CalculatePath(hit.position, _escapePath) && _escapePath.status == NavMeshPathStatus.PathComplete)
            {
                _navAgent.SetPath(_escapePath);
                return;
            }
        }
    }
    
    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    public void PickUp ()
    {
        _captured = true;
        _navAgent.enabled = false;
        _animator.SetBool("running", false);
        _animator.SetBool("trapped", true);
    }

    public void Eject()
    {
        _captured = false;
        IsEjected = true;
        _animator.SetBool("trapped", false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!IsEjected || _exploded)
        {
            return;
        }

        _exploded = true;
        Vector3 contact = collision.contactCount > 0 ? collision.GetContact(0).point : transform.position;
        if (_explosionVFX != null)
        {
            Instantiate(_explosionVFX, contact, Quaternion.identity);
        }
        if (_explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(_explosionSound, contact);
        }
        Destroy(gameObject);
    }
}
