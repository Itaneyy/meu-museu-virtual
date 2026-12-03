using UnityEngine;

/// <summary>Teste de conexão sem VR e sem clicar: dê Play e leia o Console.</summary>
public class PingAoIniciar : MonoBehaviour
{
    public ApiClient api;

    void Start()
    {
        StartCoroutine(api.Ping((ok, msg) =>
        {
            if (ok) Debug.Log("CONECTOU: " + msg);
            else Debug.LogError("FALHOU: " + msg);
        }));
    }
}
