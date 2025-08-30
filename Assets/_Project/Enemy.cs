using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int _moneyReward = 2;
    [SerializeField] private float _movementSpeed = 1;
    [SerializeField] private bool _isMoving = false;
    [SerializeField] private float _health = 3;

    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _damageSound;

    [SerializeField] private Path _path;

    public float health => _health;

    private int _currentPointIndex = 0;

    public int moneyReward => _moneyReward;

    public void SetIsMoving(bool isMoving)
    {
        _isMoving = isMoving;
    }

    public void Damage(float damageAmount)
    {
        _health -= damageAmount;

        if(_health <= 0)
        {
            GameManager.Instance.OnEnemyKilled(this);
        }

        if (_audioSource != null && _damageSound != null)
        {
            _audioSource.PlayOneShot(_damageSound);
        }
    }

    public void Initialize(Path path)
    {
        _path = path;
    }

    public void SetHealth(float health)
    {
        _health = health;
    }
    public void SetMovementSpeed(float movementSpeed)
    {
        _movementSpeed = movementSpeed;
    }
    private void HandlePathTraversal()
    {
        if (!_isMoving)
        {
            return;
        }


        if (_path != null)
        {
            if(Vector3.Distance(transform.position, _path.points[_currentPointIndex].position) < .1f)
            {
                _currentPointIndex++;
            }

            if(_currentPointIndex >= _path.points.Count)
            {
                GameManager.Instance.OnEnemyReachedEnd(this);
            }

            else
            {
                Vector3 direction = (_path.points[_currentPointIndex].position - transform.position).normalized;

                transform.position += direction * _movementSpeed * Time.deltaTime;
            }

        }
    }

    private void Update()
    {
        HandlePathTraversal();
    }


}
