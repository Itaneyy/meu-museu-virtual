using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[Serializable] public class MensagemApi { public string papel; public string texto; }

[Serializable]
public class PerguntaApi
{
    public string personagem_id;
    public string pergunta;
    public List<MensagemApi> historico;
}

[Serializable]
public class RespostaApi { public string resposta; public int tempo_ms; public string modo; }

/// <summary>
/// Fala com o FastAPI. Coloque em um GameObject "Api" e preencha baseUrl.
/// Ex.: http://192.168.0.10:8000  (IP do PC, descubra com "ipconfig").
/// No Android: Player Settings > Other Settings > "Allow downloads over HTTP" = Always allowed.
/// </summary>
public class ApiClient : MonoBehaviour
{
    public string baseUrl = "http://localhost:8000";
    public int timeoutSegundos = 90;

    public IEnumerator Ping(Action<bool, string> aoTerminar)
    {
        us  ing (var req = UnityWebRequest.Get(baseUrl + "/ping"))
        {
            req.timeout = 10;
            yield return req.SendWebRequest();
            bool ok = req.result == UnityWebRequest.Result.Success;
            aoTerminar(ok, ok ? req.downloadHandler.text : req.error);
        }
    }

    public IEnumerator Perguntar(string personagemId, string pergunta,
                                 List<MensagemApi> historico, Action<bool, string> aoTerminar)
    {
        var corpo = new PerguntaApi { personagem_id = personagemId, pergunta = pergunta, historico = historico };
        byte[] bytes = Encoding.UTF8.GetBytes(JsonUtility.ToJson(corpo));

        using (var req = new UnityWebRequest(baseUrl + "/perguntar", "POST"))
        {
            req.uploadHandler = new UploadHandlerRaw(bytes);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            req.timeout = timeoutSegundos;
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
            {
                var resp = JsonUtility.FromJson<RespostaApi>(req.downloadHandler.text);
                aoTerminar(true, resp.resposta);
            }
            else
            {
                aoTerminar(false, "Não consegui falar com o guia agora. (" + req.error + ")");
            }
        }
    }
}
