using UnityEngine;

public class ZombieSimpleAI : MonoBehaviour
{
    public float velocidad = 1f;
    public float distanciaAtaque = 2f;

    private Transform player;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogError("No se encontró el Player. Revisa que el jugador tenga Tag Player.");
        }
    }

    void Update()
    {
        if (player == null)
        {
            return;
        }

        Vector3 direccion = player.position - transform.position;
        direccion.y = 0;

        float distancia = direccion.magnitude;

        if (distancia <= distanciaAtaque)
        {
            return;
        }

        if (direccion.magnitude > 0.1f)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, Time.deltaTime * 5f);

            Vector3 movimiento = direccion.normalized * velocidad * Time.deltaTime;
            transform.position += movimiento;
        }
    }
}