using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Wave[] waves;

    private IEnumerator Start()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player == null)
        {
            Debug.LogError("WaveSpawner: Assign the player or tag its GameObject 'Player'.", this);
            yield break;
        }

        foreach (Wave wave in waves)
        {
            if (wave.delayBeforeWave > 0f)
                yield return new WaitForSeconds(wave.delayBeforeWave);

            List<ZombieController> spawnedZombies = new List<ZombieController>();

            foreach (EnemySpawn spawn in wave.enemies)
            {
                if (spawn.delayBeforeSpawn > 0f)
                    yield return new WaitForSeconds(spawn.delayBeforeSpawn);

                if (spawn.enemyPrefab == null || spawn.spawnPoint == null)
                {
                    Debug.LogError(
                        "WaveSpawner: Assign an enemy prefab and spawn point to every enemy entry.",
                        this
                    );
                    continue;
                }

                GameObject enemy = Instantiate(
                    spawn.enemyPrefab,
                    spawn.spawnPoint.position,
                    Quaternion.identity
                );

                FollowerEnemy follower = enemy.GetComponent<FollowerEnemy>();
                ZombieController zombie = enemy.GetComponent<ZombieController>();

                if (follower == null || zombie == null)
                {
                    Debug.LogError(
                        "Each enemy prefab needs FollowerEnemy and ZombieController components.",
                        enemy
                    );
                    Destroy(enemy);
                    continue;
                }

                follower.SetTarget(player);
                spawnedZombies.Add(zombie);
            }

            yield return new WaitUntil(() => AllZombiesAreDead(spawnedZombies));
        }

        Debug.Log("All waves completed!");
    }

    private bool AllZombiesAreDead(List<ZombieController> zombies)
    {
        foreach (ZombieController zombie in zombies)
        {
            if (zombie != null && !zombie.isDead)
                return false;
        }

        return true;
    }
}

[System.Serializable]
public class Wave
{
    public float delayBeforeWave = 2f;
    public EnemySpawn[] enemies;
}

[System.Serializable]
public class EnemySpawn
{
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public float delayBeforeSpawn;
}