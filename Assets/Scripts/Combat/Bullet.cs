using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    private Vector2 _moveDirection;

    public void Launch(Vector2 direction)
    {
        _moveDirection = direction;
        
        Invoke(nameof(Deactivate), 3f);
    }

    void Update()
    {
        transform.Translate(_moveDirection * speed * Time.deltaTime, Space.World);
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponent<IDamageable>();

        if (damageable != null)
        {
            damageable.TakeDamage(1f);
            
            gameObject.SetActive(false);
        }
    }

    private void Deactivate()
    {
        CancelInvoke();
        gameObject.SetActive(false);
    }
    
}
