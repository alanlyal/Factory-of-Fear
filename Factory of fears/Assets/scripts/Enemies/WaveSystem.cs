using UnityEngine;
using System.Collections.Generic;

public class WaveSystem : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private List<EnemySpawner> enemySpawners;
    [SerializeField] private UIManager UICanvas;
    [SerializeField] private GameObject Exit;
    private int enemiesKilled;
    private int totalZombieCap;

    public bool waveCleared = false;

    private void Start()
    {
        foreach (EnemySpawner spawner in enemySpawners)
        {
           totalZombieCap += spawner.zombieCap;
        }
    }

    public void EnemyKilled()
    {
        enemiesKilled++;

        if (enemiesKilled >= totalZombieCap && !waveCleared)
        {
            UICanvas.ClearWave();
            waveCleared = true;
            Exit.SetActive(true);
        }
    }
}
