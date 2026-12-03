using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Chat simples: painel com a resposta da IA e botões de perguntas prontas.
/// Coloque este script em um objeto SEMPRE ATIVO (ex.: GameObject vazio "Chat").
/// "painelRaiz" é o painel que liga e desliga (NÃO pode ser o mesmo objeto deste script).
/// </summary>
public class ChatSimples : MonoBehaviour
{
    [Header("Referências")]
    public ApiClient api;
    public GameObject painelRaiz;
    public TMP_Text txtTitulo;
    public TMP_Text txtResposta;

    [Header("Perguntas prontas")]
    [Tooltip("Arraste Btn_Pergunta_1, 2, 3... na mesma ordem das perguntas abaixo")]
    public Button[] botoesPergunta;
    public string[] perguntas =
    {
        "Quem foi essa pessoa?",
        "Qual foi sua maior conquista?",
        "Como foi o fim da sua vida?"
    };

    [Header("Histórico (conversa com memória)")]
    [Tooltip("O backend aceita papel 'user' e 'assistant' (schemas.py)")]
    public bool usarHistorico = true;
    public string papelUsuario = "user";
    public string papelAssistente = "assistant";
    public int maxMensagensHistorico = 6;

    [Header("Teste no PC (sem VR)")]
    [Tooltip("Arraste uma estátua para abrir o chat já ligado a ela ao dar Play")]
    public ObraInfo obraDeTeste;
    public string perguntaTeste = "Quem foi essa pessoa?";

    [Header("Comportamento")]
    public float distanciaMaxima = 4f;

    ObraInfo obraAtual;
    bool aguardando;
    readonly List<MensagemApi> historico = new List<MensagemApi>();

    void Start()
    {
        ConfigurarBotoes();

        if (obraDeTeste != null) AbrirPara(obraDeTeste);
        else painelRaiz.SetActive(false);
    }

    void Update()
    {
        if (obraAtual == null || obraAtual == obraDeTeste || !painelRaiz.activeSelf) return;
        var cam = Camera.main;
        if (cam != null && Vector3.Distance(cam.transform.position, obraAtual.transform.position) > distanciaMaxima)
            Fechar();
    }

    // Escreve o texto de cada botão e liga o clique, sem precisar mexer no OnClick do Inspector
    void ConfigurarBotoes()
    {
        if (botoesPergunta == null) return;

        for (int i = 0; i < botoesPergunta.Length; i++)
        {
            var botao = botoesPergunta[i];
            if (botao == null) continue;

            if (i >= perguntas.Length)
            {
                botao.gameObject.SetActive(false); // botão sem pergunta
                continue;
            }

            string pergunta = perguntas[i]; // cópia local para o lambda
            var label = botao.GetComponentInChildren<TMP_Text>(true);
            if (label != null) label.text = pergunta;

            botao.onClick.RemoveAllListeners();
            botao.onClick.AddListener(() => PerguntarPronta(pergunta));
        }
    }

    void DefinirBotoes(bool ativos)
    {
        if (botoesPergunta == null) return;
        foreach (var b in botoesPergunta)
            if (b != null) b.interactable = ativos;
    }

    // Chamado pelo ObraInfo quando a estátua é selecionada
    public void AbrirPara(ObraInfo obra)
    {
        // Clicou de novo na mesma estátua com o chat aberto: não reinicia a conversa
        if (obraAtual == obra && painelRaiz.activeSelf) return;

        StopAllCoroutines();
        aguardando = false;
        DefinirBotoes(true);
        historico.Clear();

        obraAtual = obra;
        painelRaiz.SetActive(true);
        if (txtTitulo != null) txtTitulo.text = obra.nomeExibicao;
        txtResposta.text = "Escolha uma pergunta sobre " + obra.nomeExibicao + ".";
        HapticFeedback.Vibrar(0.3f, 0.1f);
    }

    // Ligue ao botão Btn_Fechar
    public void Fechar()
    {
        StopAllCoroutines();
        aguardando = false;
        DefinirBotoes(true);
        historico.Clear();
        obraAtual = null;
        painelRaiz.SetActive(false);
    }

    public void PerguntarPronta(string texto)
    {
        if (aguardando) return;
        if (obraAtual == null) { txtResposta.text = "Selecione uma estátua primeiro."; return; }
        StartCoroutine(Fluxo(texto));
    }

    // Teste sem clicar: Play > botão direito no título do componente > "Perguntar teste"
    [ContextMenu("Perguntar teste")]
    void PerguntarTeste() { PerguntarPronta(perguntaTeste); }

    IEnumerator Fluxo(string pergunta)
    {
        aguardando = true;
        DefinirBotoes(false);
        txtResposta.text = "Pensando...";

        var enviado = usarHistorico ? new List<MensagemApi>(historico) : new List<MensagemApi>();
        bool ok = false;
        string msg = "";

        yield return api.Perguntar(obraAtual.personagemId, pergunta, enviado,
            (sucesso, texto) => { ok = sucesso; msg = texto; });

        aguardando = false;
        DefinirBotoes(true);
        txtResposta.text = msg;

        if (ok && usarHistorico)
        {
            historico.Add(new MensagemApi { papel = papelUsuario, texto = pergunta });
            historico.Add(new MensagemApi { papel = papelAssistente, texto = msg });
            while (historico.Count > maxMensagensHistorico) historico.RemoveAt(0);
        }
    }
}
