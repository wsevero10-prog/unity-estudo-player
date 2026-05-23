using UnityEngine;

public class Player : MonoBehaviour
{
    float velocidade = 0.1f;

    void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(velocidade, 0, 0);
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(-velocidade, 0, 0);
        }

        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(0, velocidade, 0);
        }

        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(0, -velocidade, 0);
        }
    }
}