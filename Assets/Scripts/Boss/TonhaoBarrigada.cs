
using UnityEngine;

public class TonhaoBarrigada : MonoBehaviour
{
    private bool ataqueAtivo;
    private bool jogadorAtingido;

    public void AtivarAtaque()
    {
        ataqueAtivo = true;
        jogadorAtingido = false;
        Debug.Log("BARRIGADA ATIVA!");
    }

    public void DesativarAtaque()
    {
        ataqueAtivo = false;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!ataqueAtivo || jogadorAtingido)
            return;

        Debug.Log("OBJETO DETECTADO: " + other.name +
                  " | TAG: " + other.tag);

        if (other.CompareTag("Player"))
        {
            SistemaDeVidas vidas =
                other.GetComponent<SistemaDeVidas>();

            if (vidas == null)
                vidas = other.GetComponentInParent<SistemaDeVidas>();

            if (vidas != null)
            {
                jogadorAtingido = true;
                vidas.ReceberDano();

                Debug.Log("DANO CAUSADO AO JOGADOR!");
            }
            else
            {
                Debug.LogError("Jogador detectado, mas SistemaDeVidas não encontrado!");
            }
        }
    }
}
