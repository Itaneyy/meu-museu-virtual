using UnityEngine;

/// <summary>
/// Coloque em cada peça do museu. Diz quem a peça é e abre o chat ao ser selecionada.
/// No XR Simple Interactable da peça, ligue o evento "Select Entered" a ObraInfo.AoSelecionar.
/// </summary>
public class ObraInfo : MonoBehaviour
{
    [Tooltip("Mesmo id do arquivo JSON do backend: alexandre, julio_cesar, cleopatra")]
    public string personagemId;
    public string nomeExibicao;
    [TextArea] public string textoPainel;

    [Header("Referência")]
    public ChatPainel chat;

    public void AoSelecionar()
    {
        if (chat != null) chat.AbrirPara(this);
    }
}
