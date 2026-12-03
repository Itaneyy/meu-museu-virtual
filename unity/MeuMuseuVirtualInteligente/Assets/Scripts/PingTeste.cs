using TMPro;
using UnityEngine;

/// <summary>
/// Teste de rede (Aula 2). Ligue um botão a TestarConexao e coloque um TMP_Text em "resultado".
/// </summary>
public class PingTeste : MonoBehaviour
{
    public ApiClient api;
    public TMP_Text resultado;

    public void TestarConexao()
    {
        resultado.text = "testando...";
        StartCoroutine(api.Ping((ok, msg) => resultado.text = ok ? "CONECTOU: " + msg : "FALHOU: " + msg));
    }
}
