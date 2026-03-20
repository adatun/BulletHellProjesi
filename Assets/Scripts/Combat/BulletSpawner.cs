using System.Collections;
using UnityEngine;

public class BulletSpawner : MonoBehaviour 
{
    [SerializeField] private BulletPool bulletPool;
    [SerializeField] private float fireRate = 0.2f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (true) 
        {
            SpawnBullet();
            yield return new WaitForSeconds(fireRate);
        }
    }

    private void SpawnBullet()
    {
        Bullet bullet = bulletPool.GetPooledBullet();
    
        if (bullet != null)
        {
            Vector3 mousePos = Input.mousePosition;
            Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, 10f));
            worldMousePos.z = 0f;
            
            Vector2 fireDirection = ((Vector2)worldMousePos - (Vector2)transform.position).normalized;
            
            bullet.transform.position = transform.position;
            bullet.gameObject.SetActive(true);
            
            bullet.Launch(fireDirection); 
        }
    }
}