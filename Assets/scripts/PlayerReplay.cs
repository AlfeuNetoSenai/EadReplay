using UnityEngine;

public class PlayerReplay : MonoBehaviour
{
    public float velocidade = 5f;

    Fila fila = new Fila();

    bool gravando = true;
    bool replay = false;

    void Update()
    {
        if (gravando)
        {
            float x = Input.GetAxisRaw("Horizontal");
            float y = Input.GetAxisRaw("Vertical");

            Vector3 mov = new Vector3(x, y, 0) * velocidade * Time.deltaTime;

            transform.position += mov;

            fila.Enfileirar(transform.position);

            if (Input.GetKeyDown(KeyCode.E))
            {
                gravando = false;
                replay = true;
            }
        }
        else if (replay)
        {
            if (!fila.EstaVazia())
            {
                transform.position = fila.Desenfileirar();
            }
        }
    }
}

