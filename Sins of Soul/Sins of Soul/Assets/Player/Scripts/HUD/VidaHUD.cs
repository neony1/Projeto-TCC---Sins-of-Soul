using UnityEngine;
using UnityEngine.UI;

public class VidaHUD : MonoBehaviour
{
    public GameObject[] coracoesAnimados; // GameObjects com animação de coração
    public Sprite coracaoVazio;           // Sprite do coração vazio (estático)
    public Image[] coracoesImg;           // Image que vai mostrar o vazio

    public int vidaAtual;

    public void LevarDano(int dano)
    {
        vidaAtual -= dano;
        AtualizarCoracoes();
    }

    void AtualizarCoracoes()
    {
        for (int i = 0; i < coracoesAnimados.Length; i++)
        {
            if (i < vidaAtual)
            {
                // Mostra coração animado
                coracoesAnimados[i].SetActive(true);
                coracoesImg[i].enabled = false;
            }
            else
            {
                // Mostra coração vazio (desliga animação)
                coracoesAnimados[i].SetActive(false);
                coracoesImg[i].enabled = true;
                coracoesImg[i].sprite = coracaoVazio;
            }
        }
    }
}
