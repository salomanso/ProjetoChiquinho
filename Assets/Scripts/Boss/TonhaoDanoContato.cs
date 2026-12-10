
using UnityEngine;

public class TonhaoDanoContato : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        // Pega a posição do jogador e do Boss.
        float jogadorY = collision.transform.position.y;
        float bossY = transform.position.y;

        // Se o jogador estiver acima do Boss, não causa dano.
        if (jogadorY > bossY + 0.5f)
            return;

        SistemaDeVidas vidas =
            collision.gameObject.GetComponent<SistemaDeVidas>();

        if (vidas == null)
            vidas = collision.gameObject.GetComponentInParent<SistemaDeVidas>();

        if (vidas != null)
        {
            vidas.ReceberDano();
            Debug.Log("DANO DE CONTATO!");
        }
    }
}

