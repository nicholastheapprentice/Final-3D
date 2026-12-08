using UnityEngine;

public enum ItemRarity
{
    Common,
    Uncommon,
    Rare
}

[RequireComponent(typeof(Rigidbody))]
public class Collectable : MonoBehaviour
{
    [SerializeField] private ItemRarity _rarity;

    private Collider[] _colliders;
    private bool[] _enabledBeforeCollection;
    private Rigidbody _rigidbody;
    private NPC _npc;
    private bool _collected;
    private float _canCollectAfter;

    public ItemRarity Rarity => _rarity;
    public bool CanCollect => !_collected && (_npc == null || !_npc.IsEjected) && Time.time >= _canCollectAfter;
    public float HalfSize { get; private set; }

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _npc = GetComponent<NPC>();
        _colliders = GetComponentsInChildren<Collider>();
        _enabledBeforeCollection = new bool[_colliders.Length];
    }

    public float MeasureHalfSize()
    {
        Bounds combinedBounds = default;
        bool hasBounds = false;
        foreach (Collider itemCollider in _colliders)
        {
            if (!itemCollider.enabled || itemCollider.attachedRigidbody != _rigidbody)
            {
                continue;
            }

            if (hasBounds)
            {
                combinedBounds.Encapsulate(itemCollider.bounds);
            }
            else
            {
                combinedBounds = itemCollider.bounds;
                hasBounds = true;
            }
        }

        Vector3 extents = combinedBounds.extents;
        HalfSize = Mathf.Max(extents.x, Mathf.Max(extents.y, extents.z));
        return HalfSize;
    }

    public void Collect(Transform sphere, Vector3 position)
    {
        _collected = true;
        _npc?.PickUp();
        _rigidbody.isKinematic = true;

        for (int index = 0; index < _colliders.Length; index++)
        {
            _enabledBeforeCollection[index] = _colliders[index].enabled;
            _colliders[index].enabled = false;
        }

        transform.SetParent(sphere, true);
        transform.position = position;
    }

    public void Drop(Vector3 position)
    {
        _collected = false;
        _canCollectAfter = Time.time + 0.75f;
        transform.SetParent(null, true);
        transform.position = position;

        for (int index = 0; index < _colliders.Length; index++)
        {
            _colliders[index].enabled = _enabledBeforeCollection[index];
        }

        _rigidbody.isKinematic = false;
        _rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        _rigidbody.linearVelocity = Vector3.up * 4f;
        _rigidbody.angularVelocity = Vector3.zero;
        _npc?.Eject();
    }
}
