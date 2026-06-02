using UnityEngine;
using TMPro;

public class HUD : MonoBehaviour
{
    private GameManager gameManager;

    public TextMeshProUGUI zombies;
    public TextMeshProUGUI zombiesActivosText;
    public TextMeshProUGUI velocidadZombiesText;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
            return;
        }

        if (zombies != null)
        {
            zombies.text = "Zombies Muertos: " + gameManager.zombiesMuertos.ToString();
        }

        if (zombiesActivosText != null)
        {
            int activosCorrectos = Mathf.Max(0, ZombieSpawner.zombiesActivos);
            zombiesActivosText.text = "Zombies Activos: " + activosCorrectos + "/" + ZombieSpawner.maxZombiesActivos;
        }

        if (velocidadZombiesText != null)
        {
            float velocidadBase = 1f + gameManager.zombiesMuertos * 0.02f;
            velocidadZombiesText.text = "Velocidad Zombie x" + velocidadBase.ToString("F2");
        }
    }
}