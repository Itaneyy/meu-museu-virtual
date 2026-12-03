using UnityEngine;

[CreateAssetMenu(fileName = "NovoPersonagem", menuName = "Museu/Personagem")]
public class PersonagemData : ScriptableObject
{
    public string nome;
    public string periodo;
    [TextArea(4, 10)] public string descricao;
}