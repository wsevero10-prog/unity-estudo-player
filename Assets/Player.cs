using UnityEngine;

public class Player : MonoBehaviour
{
    float velocidade = 5f;
    Animator anim;
    void Start()
    {
        anim = GetComponentInParent<Animator>();
        
    }
    void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {

            transform.Translate(velocidade * Time.deltaTime, 0, 0);
        }
        {

            bool andando = false;
            if (Input.GetKey(KeyCode.W))
            {
                transform.Translate(0, 0, velocidade * Time.deltaTime);
                andando = true;
            }

            if (anim != null)

            {
                anim.SetBool("andando", andando);
            }
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(-velocidade * Time.deltaTime, 0, 0);
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(0, -velocidade * Time.deltaTime, 0);
        }
        {
        }
    }
}