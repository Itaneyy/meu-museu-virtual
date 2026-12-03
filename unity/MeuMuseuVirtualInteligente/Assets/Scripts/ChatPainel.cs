using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Painel de chat. Abre ao selecionar uma peça; ao fechar ou se afastar, TUDO é apagado.
/// Botões de pergunta pronta: no OnClick do botão, chame PerguntarPronta e escreva a pergunta no campo.
/// </summary>
public class ChatPainel : MonoBehaviour
{
    [Header("Referências")]
    public ApiClient api;
    public GameObject painelRaiz;          // objeto que liga/desliga o painel inteiro
    public ScrollRect scroll;
    public RectTransform content;          // Content do ScrollView (Vertical Layout Group + Content Size Fitter)
    public GameObject balaoUsuarioPrefab;  // precisa ter um TMP_Text em si ou em um filho
    public GameObject balaoGuiaPrefab;
    public TMP_Text tituloTexto;

    [Header("Comportamento")]
    public float distanciaMaxima = 4f;     // se o visitante se afastar mais que isso, o chat fecha
    public int maxHistorico = 6;
    public string saudacao = "Olá! Pergunte algo sobre {0}.";

    ObraInfo obraAtual;
    readonly List<MensagemApi> historico = new List<MensagemApi>();
    bool aguardando;

    void Start() { painelRaiz.SetActive(false); }

    void Update()
    {
        if (obraAtual == null || !painelRaiz.activeSelf) return;
        var cam = Camera.main;
        if (cam != null && Vector3.Distance(cam.transform.position, obraAtual.transform.position) > distanciaMaxima)
            Fechar();
    }

    public void AbrirPara(ObraInfo obra)
    {
        if (obraAtual != obra) ResetarChat();
        obraAtual = obra;
        painelRaiz.SetActive(true);
        if (tituloTexto != null) tituloTexto.text = obra.nomeExibicao;
        if (content.childCount == 0) CriarBalao(balaoGuiaPrefab, string.Format(saudacao, obra.nomeExibicao));
        HapticFeedback.Vibrar(0.3f, 0.1f);
    }

    // Ligue ao botão X do painel
    public void Fechar()
    {
        ResetarChat();
        obraAtual = null;
        painelRaiz.SetActive(false);
    }

    public void ResetarChat()
    {
        StopAllCoroutines();
        aguardando = false;
        foreach (Transform filho in content) Destroy(filho.gameObject);
        historico.Clear();
    }

    // Use no OnClick dos botões de perguntas prontas (campo string do Inspector)
    public void PerguntarPronta(string texto) { Perguntar(texto); }

    public void Perguntar(string texto)
    {
        if (aguardando || obraAtual == null || string.IsNullOrWhiteSpace(texto)) return;
        StartCoroutine(FluxoPergunta(texto.Trim()));
    }

    IEnumerator FluxoPergunta(string pergunta)
    {
        aguardando = true;
        CriarBalao(balaoUsuarioPrefab, pergunta);
        TMP_Text balaoGuia = CriarBalao(balaoGuiaPrefab, "pensando...");
        yield return RolarParaBaixo();

        var enviados = new List<MensagemApi>(historico);   // histórico ANTES desta pergunta
        bool sucesso = false; string texto = "";
        yield return api.Perguntar(obraAtual.personagemId, pergunta, enviados, (ok, t) => { sucesso = ok; texto = t; });

        balaoGuia.text = texto;
        if (sucesso)
        {
            historico.Add(new MensagemApi { papel = "user", texto = pergunta });
            historico.Add(new MensagemApi { papel = "assistant", texto = texto });
            while (historico.Count > maxHistorico) historico.RemoveAt(0);
            HapticFeedback.Vibrar(0.5f, 0.15f);
        }
        aguardando = false;
        yield return RolarParaBaixo();
    }

    TMP_Text CriarBalao(GameObject prefab, string texto)
    {
        var obj = Instantiate(prefab, content);
        var tmp = obj.GetComponentInChildren<TMP_Text>();
        tmp.text = texto;
        return tmp;
    }

    IEnumerator RolarParaBaixo()
    {
        yield return null;
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
        scroll.verticalNormalizedPosition = 0f;
    }
}
