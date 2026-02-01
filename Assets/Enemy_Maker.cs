using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Maker : MonoBehaviour
{
    public List<GameObject> EnemyPrefabs = new List<GameObject>();

    public float spawnInterval = 2f;

    // به جای یک محدوده، چندین نقطه برای اسپاون تعریف می‌کنیم
    public Transform spawnPoints ;

    public int maxEnemiesToSpawn = 0; // 0 = بی‌نهایت
    private int enemiesSpawned = 0;

    public GameObject target; // هدف دشمن‌ها
    public game_maneger game_Maneger;

    void Start()
    {
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        while (maxEnemiesToSpawn == 0 || enemiesSpawned < maxEnemiesToSpawn)
        {
            // انتخاب یک دشمن تصادفی
            int randomEnemyIndex = Random.Range(0, EnemyPrefabs.Count);
            GameObject enemyPrefab = EnemyPrefabs[randomEnemyIndex];

            // انتخاب یک نقطه اسپاون تصادفی

            Vector2 spawnPosition = spawnPoints.position;

            // اسپاون دشمن
            GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

            // اختصاص Target و GameManager به دشمن
            EnemyScript enemyScript = enemy.GetComponent<EnemyScript>();
            enemyScript.game_Maneger = game_Maneger;
            enemyScript.target = target; // مطمئن شو که EnemyScript یک فیلد public GameObject target دارد

            enemiesSpawned++;

            // انتظار برای فاصله زمانی بعدی
            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
