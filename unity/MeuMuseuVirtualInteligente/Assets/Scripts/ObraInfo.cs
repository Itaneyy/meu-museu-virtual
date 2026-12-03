using UnityEngine;

public class ObraInfo : MonoBehaviour
{
    public string personagemId; // ex.: nefertiti, alexandre, julio_cesar
    public string nomeExibicao;
    [TextArea] public string textoPainel;

    [Tooltip("Se deixar vazio, o ChatDinamico usa as opções padrão")]
    public string[] opcoesPergunta;

    [Header("Referência Única")]
    public ChatDinamico chat;

    public void AoSelecionar()
    {
        if (chat != null)
        {
            chat.AbrirChatDaObra(this);
        }
    }
}