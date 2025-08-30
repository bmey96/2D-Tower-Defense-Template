using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float _damageRadius = .8f;
    [SerializeField] private float _damageAmount = 2;
    [SerializeField] private AnimationCurve _speedCurve;
    [SerializeField] private float _lifetime = 2;

    float _timeSinceSpawned = 0;

    private bool _canMove = true;

    private void Start()
    {
        transform.localScale = Vector3.one * _damageRadius;
    }

    void HandleMovement()
    {


        Vector3 direction = transform.right;

        transform.position += direction * Time.deltaTime * _speedCurve.Evaluate(_timeSinceSpawned);
    }

    void HandleDamagingEnemies()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, _damageRadius);

        for (int i = 0; i < colliders.Length; i++)
        {
            Enemy enemy = colliders[i].transform.GetComponent<Enemy>();

            if (enemy != null)
            {

                enemy.Damage(_damageAmount);
                
                Destroy(this.gameObject);   

                break;
            }
        }
    }

    private void Update()
    {
        _timeSinceSpawned += Time.deltaTime;

        if(_timeSinceSpawned >= _lifetime)
        {
            Destroy(this.gameObject);
        }

        if (_canMove)
        {
            HandleMovement();
        }

        HandleDamagingEnemies();
    }
}
