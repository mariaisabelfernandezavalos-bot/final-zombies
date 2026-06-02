using System.Collections;
using UnityEngine;

public enum ZombieType
{
    Walker,
    Crawler,
    FastWalker
}

public class NPCMovement : MonoBehaviour
{
    private Animator animator;
    private Transform target;

    public ZombieType tipo;
    public float attackRange = 1.5f;
    public float health = 100;
    public float distanciaMaxima = 100f;

    private GameManager gameManager;

    private bool isCrawler;
    private bool hasStoodUp = false;
    private bool isAwake = false;
    private bool isDead = false;
    private bool isPerformingAction = false;
    private bool isBiting = false;

    private float velocidad = 1.5f;

    void Start()
    {
        animator = GetComponent<Animator>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            target = playerObj.transform;
        }
        else
        {
            Debug.LogError("Player no encontrado. Revisa que el jugador tenga Tag Player.");
        }

        gameManager = FindObjectOfType<GameManager>();

        float r = Random.value;

        if (r < 0.4f)
            tipo = ZombieType.Walker;
        else if (r < 0.7f)
            tipo = ZombieType.Crawler;
        else
            tipo = ZombieType.FastWalker;

        isCrawler = tipo == ZombieType.Crawler;

        float multiplicadorVelocidad = 1f;

        if (gameManager != null)
            multiplicadorVelocidad = 1f + gameManager.zombiesMuertos * 0.02f;

        switch (tipo)
        {
            case ZombieType.Walker:
                velocidad = Random.Range(1.2f, 2f) * multiplicadorVelocidad;
                break;

            case ZombieType.FastWalker:
                velocidad = Random.Range(2.5f, 3.5f) * multiplicadorVelocidad;
                break;

            case ZombieType.Crawler:
                velocidad = Random.Range(0.4f, 0.8f) * multiplicadorVelocidad;
                break;
        }

        if (animator != null)
        {
            SetBoolIfExists("Crawler", isCrawler);
        }

        StartCoroutine(InitZombie());
    }

    IEnumerator InitZombie()
    {
        yield return new WaitForSeconds(0.5f);

        if (isCrawler)
        {
            SetBoolIfExists("Crawl", true);
        }
        else
        {
            SetTriggerIfExists("Wake");
            yield return new WaitForSeconds(1f);
            SetBoolIfExists("Walk", true);
            hasStoodUp = true;
        }

        isAwake = true;
    }

    void Update()
    {
        if (!isAwake || isDead || target == null)
            return;

        float distance = Vector3.Distance(transform.position, target.position);

        if (distance > distanciaMaxima)
        {
            ZombieSpawner.zombiesActivos = Mathf.Max(0, ZombieSpawner.zombiesActivos - 1);
            Destroy(gameObject);
            return;
        }

        if (distance <= attackRange)
        {
            if (isCrawler && !hasStoodUp)
            {
                if (!isPerformingAction)
                    StartCoroutine(StandUpAndAttack());
            }
            else
            {
                HandleAttackOrBite(true);
            }
        }
        else
        {
            StopBiting();
            HandleAttackOrBite(false);
            MoveToTarget();
        }
    }

    void MoveToTarget()
    {
        if (isPerformingAction || target == null)
            return;

        Vector3 direccion = target.position - transform.position;
        direccion.y = 0;

        if (direccion.magnitude < 0.1f)
            return;

        Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, Time.deltaTime * 5f);

        transform.position += direccion.normalized * velocidad * Time.deltaTime;

        if (isCrawler)
            SetBoolIfExists("Crawl", true);
        else
            SetBoolIfExists("Walk", true);
    }

    IEnumerator StandUpAndAttack()
    {
        isPerformingAction = true;

        SetBoolIfExists("Crawl", false);
        SetTriggerIfExists("Wake");

        isCrawler = false;

        yield return new WaitForSeconds(1.5f);

        hasStoodUp = true;
        SetBoolIfExists("Walk", true);

        isPerformingAction = false;
    }

    void HandleAttackOrBite(bool inRange)
    {
        if (!inRange)
        {
            StopBiting();
            return;
        }

        if (inRange && !isPerformingAction)
        {
            if (Random.value < 0.5f)
            {
                StartCoroutine(PerformAttack());
                StopBiting();
            }
            else
            {
                StartCoroutine(PerformBite());
            }
        }
    }

    void StopBiting()
    {
        isBiting = false;
        SetBoolIfExists("Bite", false);
    }

    IEnumerator PerformAttack()
    {
        isPerformingAction = true;

        SetBoolIfExists("Walk", false);
        SetTriggerIfExists("Attack");

        yield return new WaitForSeconds(1.5f);

        if (target != null && target.CompareTag("Player"))
        {
            FirstPersonController player = target.GetComponent<FirstPersonController>();

            if (player != null)
                player.Die();

            PlayerReaparecer playerHealth = target.GetComponent<PlayerReaparecer>();

            if (playerHealth != null)
                playerHealth.Die();
        }

        isPerformingAction = false;
    }

    IEnumerator PerformBite()
    {
        isPerformingAction = true;
        isBiting = true;

        SetBoolIfExists("Walk", false);
        SetBoolIfExists("Bite", true);

        yield return new WaitForSeconds(2.5f);

        SetBoolIfExists("Bite", false);

        isBiting = false;
        isPerformingAction = false;
    }

    public void Hit(string body)
    {
        if (isDead || !isAwake)
            return;

        if (isBiting)
            StopBiting();

        float damage = 0;

        switch (body)
        {
            case "Head":
                damage = Random.Range(60f, 150f);
                break;

            case "Spine2":
                damage = Random.Range(50f, 60f);
                break;

            case "CopZombie":
                damage = 30f;
                break;

            default:
                damage = 25f;
                break;
        }

        health -= damage;

        if (health <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(PerformHit());
        }
    }

    IEnumerator PerformHit()
    {
        isPerformingAction = true;

        SetTriggerIfExists("Hit");

        yield return new WaitForSeconds(1.2f);

        isPerformingAction = false;
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isPerformingAction = true;

        if (gameManager != null)
        {
            gameManager.SumarZombie();
        }
        else
        {
            ZombieSpawner.zombiesActivos = Mathf.Max(0, ZombieSpawner.zombiesActivos - 1);
        }

        SetBoolIfExists("Walk", false);
        SetBoolIfExists("Crawl", false);
        SetBoolIfExists("Eat", false);
        SetBoolIfExists("Bite", false);

        if (Random.value < 0.5f)
            SetTriggerIfExists("Death1");
        else
            SetTriggerIfExists("Death2");

        Debug.Log("El zombie murió");

        StartCoroutine(DestruirZombie());
    }

    IEnumerator DestruirZombie()
    {
        yield return new WaitForSeconds(20f);
        Destroy(gameObject);
    }

    void SetBoolIfExists(string parameterName, bool value)
    {
        if (animator == null)
            return;

        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == parameterName && param.type == AnimatorControllerParameterType.Bool)
            {
                animator.SetBool(parameterName, value);
                return;
            }
        }
    }

    void SetTriggerIfExists(string parameterName)
    {
        if (animator == null)
            return;

        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == parameterName && param.type == AnimatorControllerParameterType.Trigger)
            {
                animator.SetTrigger(parameterName);
                return;
            }
        }
    }
}