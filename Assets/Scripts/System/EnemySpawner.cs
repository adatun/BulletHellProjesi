 using System.Collections;
 using UnityEngine;
 
 public class EnemySpawner : MonoBehaviour
 {
     [Header("Spawn Ayarları")]
     [SerializeField] private GameObject enemyPrefab;
     [SerializeField] private float spawnInterval = 2f;
     [SerializeField] private Vector2 spawnAreaSize = new Vector2(10, 10);
 
     void Start()
     {
         StartCoroutine(SpawnEnemyRoutine());
     }
 
     private IEnumerator SpawnEnemyRoutine()
     {
         while (true) 
         {
             SpawnEnemy();
             
             yield return new WaitForSeconds(spawnInterval);
         }
     }
 
     private void SpawnEnemy()
     {
         
         Vector2 randomPos = new Vector2(
             Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
             Random.Range(-spawnAreaSize.y / 2, spawnAreaSize.y / 2)
         );
         
         Instantiate(enemyPrefab, randomPos, Quaternion.identity);
         
     }
 }
