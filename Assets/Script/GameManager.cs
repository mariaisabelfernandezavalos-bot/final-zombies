using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int zombiesMuertosCount;

    public int zombiesMuertos
    {
        get { return zombiesMuertosCount; }
    }

    void Start()
    {
        zombiesMuertosCount = 0;
        ZombieSpawner.zombiesActivos = 0;
    }

    public void SumarZombie()
    {
        zombiesMuertosCount += 1;
        ZombieSpawner.zombiesActivos = Mathf.Max(0, ZombieSpawner.zombiesActivos - 1);

        Debug.Log("Zombies muertos: " + zombiesMuertosCount);
        Debug.Log("Zombies activos: " + ZombieSpawner.zombiesActivos);
    }
}