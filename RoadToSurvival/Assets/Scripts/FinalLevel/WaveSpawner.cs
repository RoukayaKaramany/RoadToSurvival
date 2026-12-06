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

            foreach (EnemySpawnGroup group in wave.enemyGroups)
            {
                if (group.enemyPrefab == null || group.spawnPoint == null)
                {
                    Debug.LogError(
                        "WaveSpawner: Assign an enemy prefab and spawn point to every spawn group.",
                        this
                    );
                    continue;
                }

                for (int i = 0; i < group.enemyCount; i++)
                {
                    GameObject enemy = Instantiate(
                        group.enemyPrefab,
                        group.spawnPoint.position,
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

                    follower.player = player;
                    spawnedZombies.Add(zombie);

                    if (i < group.enemyCount - 1 && group.timeBetweenSpawns > 0f)
                        yield return new WaitForSeconds(group.timeBetweenSpawns);
                }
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
    public EnemySpawnGroup[] enemyGroups;
}

[System.Serializable]
public class EnemySpawnGroup
{
    public GameObject enemyPrefab;
    public int enemyCount = 3;
    public Transform spawnPoint;
    public float timeBetweenSpawns = 1f;
}