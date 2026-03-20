using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab; 
    [SerializeField] private int poolSize = 200;
    
    private List<Bullet> _pool = new List<Bullet>();

    void Awake()
    {
        for (int i = 0; i < poolSize; i++)
        {
            Bullet bullet = Instantiate(bulletPrefab);
            bullet.gameObject.SetActive(false);
            _pool.Add(bullet);
        }
    }
    
    public Bullet GetPooledBullet()
    {
        for (int i = 0; i < _pool.Count; i++)
        {
            if (!_pool[i].gameObject.activeInHierarchy)
            {
                return _pool[i];
            }
        }
        return null;
    }
}