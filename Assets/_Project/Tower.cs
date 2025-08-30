using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] private int _cost = 100;
    [SerializeField] private float _fireRate = 1;
    [SerializeField] private float _damage = 1;
    [SerializeField] private float _targetRadius = 4;
    [SerializeField] private float _turretOriginAngle = 0;

    [SerializeField] private Transform _turret;
    [SerializeField] private Transform _projectileOrigin;
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _fireSound;
    [SerializeField] private Transform _targetRadiusDisplay;
    [SerializeField] private List<SpriteRenderer> _spriteRenderers;

    [SerializeField] private Enemy _target = null;
    [SerializeField] private bool _canTarget = true;

    public int cost => _cost;

    private float _fireTimer = 0;

    private void Start()
    {
        _targetRadiusDisplay.localScale = Vector3.one * (_targetRadius * 2);
    }


    private void Update()
    {
        if (_canTarget)
        {
            HandleTurretFiring();
        }

    }

    private void FireProjectile()
    {
        if(_projectilePrefab == null)
        {
            return;
        }

        Instantiate(_projectilePrefab, _projectileOrigin.position, _projectileOrigin.rotation);

        if(_audioSource != null && _fireSound != null)
        {
            _audioSource.PlayOneShot(_fireSound);
        }
    }

    private void HandleTurretFiring()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, _targetRadius);

        // Check distance between transform and current enemy
        // If target has been set
        if (_target != null)
        {
            float distance = Vector3.Distance(transform.position, _target.transform.position);

            // If target is out of range
            if (distance > _targetRadius)
            {
                _target = null;

                _turret.transform.rotation = Quaternion.Euler(new Vector3(0, 0, _turretOriginAngle));
            }

            // If target is within range
            else
            {
                LookAt2D(_turret, _target.transform.position);

                _fireTimer += Time.deltaTime;

                if (_fireTimer >= 60 / _fireRate)
                {
                    _fireTimer = 0;

                    FireProjectile();
                }

            }
        }

        // If target has not been set
        else
        {

            for (int i = 0; i < colliders.Length; i++)
            {
                Enemy enemy = colliders[i].transform.GetComponent<Enemy>();

                if (enemy != null)
                {

                    _target = enemy;

                    break;
                }
            }
        }
    }

        public bool Place(Vector3 position) 
    {
        bool isPlacementAllowed = false;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, .1f);

        for (int i = 0; i < colliders.Length; i++)
        {
            PlacementZone placementZone = colliders[i].transform.GetComponent<PlacementZone>();

            if(placementZone != null)
            {
                isPlacementAllowed = placementZone.AddTower(this);

                if (!isPlacementAllowed)
                {
                    break;
                }

                transform.position = position;

                break;
            }
        }

        return isPlacementAllowed;
    }

    public void SetCanTarget(bool canTarget)
    {
        _canTarget = canTarget;



        if (_canTarget)
        {
            for (int i = 0; i < _spriteRenderers.Count; i++)
            {
                Color ogColor = _spriteRenderers[i].color;

                ogColor.a = 1;

                _spriteRenderers[i].color = ogColor;
            }
        }
        else
        {
            for (int i = 0; i < _spriteRenderers.Count; i++)
            {
                Color ogColor = _spriteRenderers[i].color;

                ogColor.a = .2f;

                _spriteRenderers[i].color = ogColor;
            }
        }
    }

    private static void LookAt2D(Transform transform, Vector2 targetPosition, float offsetAngle = 0f)
    {
        Vector2 direction = targetPosition - (Vector2)transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle + offsetAngle, Vector3.forward);
    }
}
