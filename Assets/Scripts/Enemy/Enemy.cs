using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] private float moveSpeed = 3f;
    
    private Transform _playerTransform;

    void Awake()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) 
        {
            _playerTransform = player.transform;
        }
    }

    void Update()
    {
        if (_playerTransform == null) return;
        
        transform.position = Vector2.MoveTowards(
            transform.position, 
            _playerTransform.position, 
            moveSpeed * Time.deltaTime
        );
        
        LookAtPlayer();
    }

    private void LookAtPlayer()
    {
        Vector2 direction = (_playerTransform.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}