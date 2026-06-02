using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;

    [Header("Cantidad")]
    public int cantidadZombies = 5;
    public static int zombiesActivos = 0;
    public static int maxZombiesActivos = 100;

    [Header("Spawn")]
    public float radioSpawn = 4f;
    public float distanciaFrenteJugador = 10f;
    public float alturaExtra = 0.5f;
    public float tiempoEntreActivaciones = 5f;
    public bool generarAlIniciar = true;

    [Header("Ajuste visual")]
    public Vector3 rotacionZombie = new Vector3(90f, 180f, 0f);
    public Vector3 escalaZombie = new Vector3(1f, 1f, 1f);

    private bool puedeActivarse = true;
    private Collider zonaTrigger;
    private GameManager gameManager;
    private Transform player;

    void Start()
    {
        zombiesActivos = 0;

        zonaTrigger = GetComponent<Collider>();
        gameManager = FindObjectOfType<GameManager>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogError("No se encontró el Player. Revisa que tenga Tag Player.");
        }

        if (zombiePrefab == null)
        {
            Debug.LogError("No hay Zombie Prefab asignado en el ZombieSpawner.");
            return;
        }

        if (zonaTrigger == null)
        {
            Debug.LogError("Este spawner no tiene Collider.");
        }

        InvokeRepeating(nameof(ReactivarSpawner), tiempoEntreActivaciones, tiempoEntreActivaciones);

        if (generarAlIniciar)
        {
            Invoke(nameof(GenerarGrupoZombies), 1f);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Entró al spawner: " + other.name);

        if (puedeActivarse && other.CompareTag("Player"))
        {
            puedeActivarse = false;

            GenerarGrupoZombies();

            if (zonaTrigger != null)
            {
                zonaTrigger.enabled = false;
            }
        }
    }

    void ReactivarSpawner()
    {
        puedeActivarse = true;

        if (zonaTrigger != null)
        {
            zonaTrigger.enabled = true;
        }
    }

    void GenerarGrupoZombies()
    {
        if (zombiePrefab == null)
        {
            Debug.LogError("No se pueden crear zombies porque el prefab está vacío.");
            return;
        }

        int cantidadFinal = Mathf.Max(5, cantidadZombies);

        int zombiesExtra = 0;

        if (gameManager != null)
        {
            zombiesExtra = gameManager.zombiesMuertos / 5;
        }

        int totalZombiesDeseados = cantidadFinal + zombiesExtra;

        int zombiesQueSePuedenCrear = Mathf.Max(0, maxZombiesActivos - zombiesActivos);
        int zombiesACrear = Mathf.Min(totalZombiesDeseados, zombiesQueSePuedenCrear);

        Debug.Log("Zombies que se van a crear: " + zombiesACrear);

        for (int i = 0; i < zombiesACrear; i++)
        {
            SpawnZombie(i, zombiesACrear);
        }
    }

    void SpawnZombie(int index, int total)
    {
        Vector3 centroSpawn;

        if (player != null)
        {
            centroSpawn = player.position + player.forward * distanciaFrenteJugador;
        }
        else
        {
            centroSpawn = transform.position + transform.forward * distanciaFrenteJugador;
        }

        float angulo = index * Mathf.PI * 2f / total;

        Vector3 separacion = new Vector3(
            Mathf.Cos(angulo),
            0f,
            Mathf.Sin(angulo)
        ) * radioSpawn;

        Vector3 posicionSpawn = centroSpawn + separacion;
        posicionSpawn.y = centroSpawn.y + alturaExtra;

        Quaternion rotacionSpawn;

        if (player != null)
        {
            rotacionSpawn = Quaternion.Euler(
                rotacionZombie.x,
                player.eulerAngles.y + rotacionZombie.y,
                rotacionZombie.z
            );
        }
        else
        {
            rotacionSpawn = Quaternion.Euler(rotacionZombie);
        }

        GameObject zombie = Instantiate(zombiePrefab, posicionSpawn, rotacionSpawn);

        zombie.name = "ZombieGirl_" + index;
        zombie.transform.localScale = escalaZombie;

        zombiesActivos++;

        Debug.Log("Zombie creado: " + zombie.name + " en " + posicionSpawn);
    }
}
