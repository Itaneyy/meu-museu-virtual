using UnityEngine;
using TMPro;

public class PainelPersonagem : MonoBehaviour
{
    public PersonagemData dados;
    public TMP_Text txtNome;
    public TMP_Text txtPeriodo;
    public TMP_Text txtDescricao;

    void Start()
    {
        if (dados == null)
        {
            Debug.LogWarning("PainelPersonagem: falta arrastar o asset de dados.", this);
            return;
        }

        txtNome.text = dados.nome;
        txtPeriodo.text = dados.periodo;
        txtDescricao.text = dados.descricao;
    }
}