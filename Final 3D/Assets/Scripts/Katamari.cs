using System.Collections.Generic;
using UnityEngine;

public class Katamari : MonoBehaviour
{
    [SerializeField] private AudioSource _equipAudioSource;
    [SerializeField] private AudioSource _bonkAudioSource;
    [SerializeField] private AudioSource _unequipAudioSource;
    [SerializeField] private GameController _gameController;
    [SerializeField] private float _radiusGrowAmount = 1.0f;
    [SerializeField] private SphereCollider _katamariCollider;
    [SerializeField] private Transform _sphereTransform;

    private readonly List<Collectable> _katamariCollection = new List<Collectable>();
    private readonly Collider[] _obstacleOverlaps = new Collider[32];
    private HashSet<Collider> _touchedObstacles = new HashSet<Collider>();
    private HashSet<Collider> _nearbyObstacles = new HashSet<Collider>();
    private Player _player;
    private Vector3 _initialScale;
    private Vector3 _initialSpherePosition;
    private Vector3 _lastPlayerPosition;
    private float _initialRadius;
    private float _nextObstacleHitTime;

    private float Radius => _katamariCollider.radius * _sphereTransform.lossyScale.x;

    private void Awake()
    {
        _player = GetComponentInParent<Player>();
        _lastPlayerPosition = _player.transform.position;
        _initialScale = _sphereTransform.localScale;
        _initialSpherePosition = _sphereTransform.localPosition;
        _initialRadius = Radius;

        // The player's Rigidbody handles movement. The ball follows as a trigger.
        Rigidbody body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        _katamariCollider.isTrigger = true;
    }

    private void FixedUpdate()
    {
        if (!_player.isActiveAndEnabled)
        {
            return;
        }

        Vector3 center = _sphereTransform.position;
        float radius = Radius;
        // Resizing the trigger can restart Unity overlap events. Keep a hit latched until the ball clears the obstacle.
        int overlapCount = Physics.OverlapSphereNonAlloc(center, radius + 0.3f, _obstacleOverlaps,
            Physics.AllLayers, QueryTriggerInteraction.Ignore);
        _nearbyObstacles.Clear();
        bool newHit = false;
        for (int index = 0; index < overlapCount; index++)
        {
            Collider obstacle = _obstacleOverlaps[index];
            if (!obstacle.CompareTag("Obstacle"))
            {
                continue;
            }

            if (_touchedObstacles.Contains(obstacle))
            {
                _nearbyObstacles.Add(obstacle);
            }
            else if ((obstacle.ClosestPoint(center) - center).sqrMagnitude <= radius * radius)
            {
                _nearbyObstacles.Add(obstacle);
                newHit = true;
            }
        }

        (_touchedObstacles, _nearbyObstacles) = (_nearbyObstacles, _touchedObstacles);
        if (newHit && Time.fixedTime >= _nextObstacleHitTime)
        {
            _nextObstacleHitTime = Time.fixedTime + 0.4f;
            DropRandomItem();
        }
    }

    private void OnTriggerEnter(Collider otherCollider)
    {
        OnTriggerStay(otherCollider);
    }

    private void OnTriggerStay(Collider otherCollider)
    {
        if (_player.isActiveAndEnabled && !otherCollider.CompareTag("Obstacle"))
        {
            // A nearby object can become collectible after the ball grows.
            TryCollect(otherCollider);
        }
    }

    private void TryCollect(Collider otherCollider)
    {
        Collectable item = otherCollider.GetComponentInParent<Collectable>();
        if (item == null || !item.CanCollect || item.MeasureHalfSize() >= Radius)
        {
            return;
        }

        Vector3 contactDirection = (otherCollider.bounds.center - _sphereTransform.position).normalized;
        if (contactDirection == Vector3.zero)
        {
            contactDirection = -_player.transform.forward;
        }

        _katamariCollection.Add(item);
        ResizeSphere();
        item.Collect(_sphereTransform, _sphereTransform.position + contactDirection * Radius);
        _gameController?.CollectItem(item.Rarity);
        _equipAudioSource?.Play();
    }

    private void DropRandomItem()
    {
        if (_katamariCollection.Count == 0)
        {
            _bonkAudioSource?.Play();
            return;
        }

        int index = Random.Range(0, _katamariCollection.Count);
        Collectable item = _katamariCollection[index];
        _katamariCollection.RemoveAt(index);
        Vector3 dropPosition = _sphereTransform.position + Vector3.up * (Radius + item.HalfSize + 0.25f);
        item.Drop(dropPosition);
        _gameController?.RemoveItem(item.Rarity);
        ResizeSphere();
        _unequipAudioSource?.Play();
    }

    private void ResizeSphere()
    {
        Vector3 previousScale = _sphereTransform.localScale;
        _sphereTransform.localScale = _initialScale + Vector3.one * (_radiusGrowAmount * _katamariCollection.Count);

        // Keep the bottom near the ground and the back of the ball in front of the player.
        float radiusChange = Radius - _initialRadius;
        _sphereTransform.localPosition = _initialSpherePosition + (Vector3.up + Vector3.forward) * radiusChange;

        foreach (Collectable item in _katamariCollection)
        {
            if (item.transform.parent == _sphereTransform)
            {
                item.transform.localScale *= previousScale.x / _sphereTransform.localScale.x;
            }
        }
    }

    public void Roll()
    {
        Vector3 playerPosition = _player.transform.position;
        Vector3 movement = Vector3.ProjectOnPlane(playerPosition - _lastPlayerPosition, Vector3.up);
        _lastPlayerPosition = playerPosition;
        if (movement.sqrMagnitude > 0.000001f)
        {
            Vector3 axis = Vector3.Cross(Vector3.up, movement).normalized;
            float angle = movement.magnitude / Radius * Mathf.Rad2Deg;
            _sphereTransform.Rotate(axis, angle, Space.World);
        }
    }
}
