using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

/// <summary>
/// Chat do museu: perguntas prontas (somem ao clicar) + campo de texto livre com teclado em VR.
/// O painel é criado em runtime. O personagem_id enviado é o da obra selecionada.
/// </summary>
public class ChatDinamico : MonoBehaviour
{
    [Header("Referências (Opcional se deixar auto-criar em runtime)")]
    public ApiClient api;
    public GameObject painelRaiz;
    public TMP_Text txtTitulo;

    [Header("Histórico com Barra de Rolagem")]
    public ScrollRect scrollRect;
    public RectTransform contentHistorico;
    public TMP_Text mensagemPrefab;

    [Header("Opções de Pergunta")]
    public Transform containerBotoes;
    public Button botaoOpcaoPrefab;
    public string[] opcoesPadrao =
    {
        "Quem foi?",
        "Qual foi sua maior conquista?",
        "Como foi o fim da sua vida?"
    };

    [Header("Texto livre (teclado VR)")]
    public bool permitirTextoLivre = true;
    public int maxCaracteres = 200;

    [Header("Comportamento")]
    public bool criarPainelEmRuntimeSeFaltar = true;
    public float distanciaMaxima = 4f;
    public int maxMensagensHistorico = 6;

    // posições verticais do painel (pixels do Canvas)
    const float AlturaPainel = 900f;
    const float ScrollBaixoNormal = 340f;
    const float ScrollBaixoComTeclado = 520f;

    static readonly string[][] LinhasTeclas =
    {
        new[] { "1","2","3","4","5","6","7","8","9","0" },
        new[] { "q","w","e","r","t","y","u","i","o","p" },
        new[] { "a","s","d","f","g","h","j","k","l","ç" },
        new[] { "z","x","c","v","b","n","m",",",".","?" },
        new[] { "á","é","í","ó","ú","ã","õ","â","ê","ô" },
    };

    ObraInfo obraAtual;
    bool aguardandoResposta;
    bool uiInicializada;
    readonly List<MensagemApi> historico = new List<MensagemApi>();
    readonly List<Button> botoesInstanciados = new List<Button>();

    // entrada de texto
    RectTransform scrollRT;
    RectTransform tecladoRT;
    TMP_Text txtCampo;
    string textoDigitado = "";
    bool tecladoAberto;
    bool ouvindoTecladoFisico;

    void Awake()
    {
        if (api == null)
            api = FindFirstObjectByType<ApiClient>();

        if (painelRaiz != null)
        {
            uiInicializada = true;
            painelRaiz.SetActive(false);
        }
    }

    void OnDisable()
    {
        OuvirTecladoFisico(false);
    }

    void Update()
    {
        if (obraAtual == null || painelRaiz == null || !painelRaiz.activeSelf) return;

        var cam = Camera.main;
        if (cam != null && Vector3.Distance(cam.transform.position, obraAtual.transform.position) > distanciaMaxima)
        {
            Fechar();
        }
    }

    public void AbrirChatDaObra(ObraInfo obra)
    {
        if (obra == null) return;

        if (!uiInicializada)
        {
            if (painelRaiz == null && criarPainelEmRuntimeSeFaltar)
                ConstruirPainelEmRuntime();

            uiInicializada = true;
        }

        if (obraAtual == obra && painelRaiz != null && painelRaiz.activeSelf)
            return;

        StopAllCoroutines();
        aguardandoResposta = false;
        LimparConversaEOpcoes();
        LimparEntrada();

        obraAtual = obra;

        if (painelRaiz != null)
            painelRaiz.SetActive(true);

        if (txtTitulo != null)
            txtTitulo.text = obra.nomeExibicao;

        AdicionarLinhaHistorico($"<i>Chat iniciado com {obra.nomeExibicao}. Escolha uma opção ou digite sua pergunta:</i>");
        CriarOpcoesParaObra(obra);

        HapticFeedback.Vibrar(0.3f, 0.1f);
    }

    public void Fechar()
    {
        StopAllCoroutines();
        aguardandoResposta = false;
        LimparConversaEOpcoes();
        LimparEntrada();
        obraAtual = null;

        if (painelRaiz != null)
            painelRaiz.SetActive(false);
    }

    // ---------------------------------------------------------------- construção do painel

    void ConstruirPainelEmRuntime()
    {
        var root = new GameObject("Painel_Chat_Runtime",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(TrackedDeviceGraphicRaycaster));

        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;

        root.GetComponent<CanvasScaler>().dynamicPixelsPerUnit = 3f;

        var rootRT = root.GetComponent<RectTransform>();
        rootRT.sizeDelta = new Vector2(900, AlturaPainel);
        rootRT.localScale = Vector3.one * 0.001f;

        var seguir = root.GetComponent<PainelSeguirCabeca>();
        if (seguir == null) seguir = root.AddComponent<PainelSeguirCabeca>();
        seguir.distancia = 1.8f;
        seguir.alturaRelativa = -0.2f;
        seguir.anguloMaximo = 40f;
        seguir.folgaDistancia = 0.7f;
        seguir.suavidade = 5f;

        // Fundo
        var fundo = NovoObjeto("Panel_Fundo", root.transform, typeof(Image));
        Esticar(fundo, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var imgFundo = fundo.GetComponent<Image>();
        imgFundo.color = new Color(0.08f, 0.09f, 0.12f, 0.94f);
        imgFundo.raycastTarget = false;

        // Título
        txtTitulo = CriarTexto("Txt_Titulo", root.transform, "Título", 38, TextAlignmentOptions.MidlineLeft, false);
        txtTitulo.fontStyle = FontStyles.Bold;
        Esticar(txtTitulo.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(30, -90), new Vector2(-100, -20));

        // Scroll histórico
        scrollRT = NovoObjeto("Scroll_Historico", root.transform, typeof(Image), typeof(ScrollRect));
        Esticar(scrollRT, new Vector2(0, 0), new Vector2(1, 1), new Vector2(30, ScrollBaixoNormal), new Vector2(-30, -100));
        var scrollImg = scrollRT.GetComponent<Image>();
        scrollImg.color = new Color(0.13f, 0.15f, 0.20f, 0.8f);
        scrollImg.raycastTarget = true;   // o raio precisa "pegar" a área para arrastar e rolar

        var viewportRT = NovoObjeto("Viewport", scrollRT, typeof(Image), typeof(RectMask2D));
        Esticar(viewportRT, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var viewportImg = viewportRT.GetComponent<Image>();
        viewportImg.color = new Color(1f, 1f, 1f, 0.01f);
        viewportImg.raycastTarget = true;

        var contentRT = NovoObjeto("Content", viewportRT, typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        contentRT.anchorMin = new Vector2(0, 1);
        contentRT.anchorMax = new Vector2(1, 1);
        contentRT.pivot = new Vector2(0.5f, 1f);
        contentRT.sizeDelta = new Vector2(0, 0);

        var vlg = contentRT.GetComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(14, 14, 14, 14);
        vlg.spacing = 10;
        vlg.childAlignment = TextAnchor.UpperLeft;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var csf = contentRT.GetComponent<ContentSizeFitter>();
        csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scrollRect = scrollRT.GetComponent<ScrollRect>();
        scrollRect.viewport = viewportRT;
        scrollRect.content = contentRT;
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.scrollSensitivity = 25f;
        contentHistorico = contentRT;

        // Container das perguntas prontas
        var containerOpcoesRT = NovoObjeto("Container_Opcoes", root.transform, typeof(VerticalLayoutGroup));
        Esticar(containerOpcoesRT, new Vector2(0, 0), new Vector2(1, 0), new Vector2(30, 100), new Vector2(-30, 330));
        var opcoesLayout = containerOpcoesRT.GetComponent<VerticalLayoutGroup>();
        opcoesLayout.spacing = 8;
        opcoesLayout.childAlignment = TextAnchor.MiddleCenter;
        opcoesLayout.childControlWidth = true;
        opcoesLayout.childControlHeight = true;
        opcoesLayout.childForceExpandWidth = true;
        opcoesLayout.childForceExpandHeight = true;
        containerBotoes = containerOpcoesRT;

        // Campo de texto + Enviar + Teclado
        if (permitirTextoLivre)
        {
            ConstruirTeclado(root.transform);
            ConstruirLinhaDeEntrada(root.transform);
        }

        // Botão fechar
        var fechar = CriarBotao("Btn_Fechar", root.transform, "X", new Color(0.72f, 0.2f, 0.2f, 1f));
        var fecharRT = fechar.GetComponent<RectTransform>();
        fecharRT.anchorMin = fecharRT.anchorMax = fecharRT.pivot = new Vector2(1, 1);
        fecharRT.sizeDelta = new Vector2(64, 64);
        fecharRT.anchoredPosition = new Vector2(-20, -20);
        fechar.onClick.AddListener(Fechar);

        // Prefab de mensagem em runtime (se não foi setado no Inspector)
        if (mensagemPrefab == null)
        {
            var msgTemp = CriarTexto("Msg_Template", root.transform, "", 26, TextAlignmentOptions.TopLeft, false);
            msgTemp.textWrappingMode = TextWrappingModes.Normal;
            var msgCsf = msgTemp.gameObject.AddComponent<ContentSizeFitter>();
            msgCsf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            msgCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            msgTemp.gameObject.SetActive(false);
            mensagemPrefab = msgTemp;
        }

        // Prefab de botão em runtime (se não foi setado no Inspector)
        if (botaoOpcaoPrefab == null)
        {
            var btnTemp = CriarBotao("Btn_Opcao_Template", root.transform, "Opção", new Color(0.2f, 0.42f, 0.72f, 1f));
            var le = btnTemp.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 56f;
            btnTemp.gameObject.SetActive(false);
            botaoOpcaoPrefab = btnTemp;
        }

        painelRaiz = root;
        painelRaiz.SetActive(false);
    }

    void ConstruirLinhaDeEntrada(Transform pai)
    {
        var linha = NovoObjeto("Linha_Entrada", pai, typeof(HorizontalLayoutGroup));
        Esticar(linha, new Vector2(0, 0), new Vector2(1, 0), new Vector2(30, 20), new Vector2(-30, 90));
        var hlg = linha.GetComponent<HorizontalLayoutGroup>();
        hlg.spacing = 8;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;

        // "campo": um botão que, ao ser tocado, abre o teclado
        var campo = CriarBotao("Campo_Texto", linha, "", new Color(0.16f, 0.19f, 0.26f, 1f));
        campo.gameObject.AddComponent<LayoutElement>().flexibleWidth = 5;
        txtCampo = campo.GetComponentInChildren<TMP_Text>();
        txtCampo.enableAutoSizing = false;
        txtCampo.fontSize = 26;
        txtCampo.alignment = TextAlignmentOptions.MidlineLeft;
        txtCampo.textWrappingMode = TextWrappingModes.NoWrap;
        campo.onClick.AddListener(() => AlternarTeclado(!tecladoAberto));

        var enviar = CriarBotao("Btn_Enviar", linha, "Enviar", new Color(0.18f, 0.55f, 0.34f, 1f));
        enviar.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
        enviar.onClick.AddListener(EnviarTexto);

        AtualizarCampo();
    }

    void ConstruirTeclado(Transform pai)
    {
        tecladoRT = NovoObjeto("Teclado", pai, typeof(Image), typeof(VerticalLayoutGroup));
        Esticar(tecladoRT, new Vector2(0, 0), new Vector2(1, 0), new Vector2(30, 100), new Vector2(-30, 510));
        var bg = tecladoRT.GetComponent<Image>();
        bg.color = new Color(0.05f, 0.06f, 0.09f, 0.95f);
        bg.raycastTarget = false;

        var vlg = tecladoRT.GetComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(6, 6, 6, 6);
        vlg.spacing = 6;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = true;

        var corTecla = new Color(0.25f, 0.28f, 0.36f, 1f);

        foreach (var teclas in LinhasTeclas)
        {
            var linha = NovaLinhaTeclado(tecladoRT);
            foreach (var t in teclas)
            {
                string letra = t;
                var b = CriarBotao("Tecla_" + letra, linha, letra, corTecla);
                b.onClick.AddListener(() => Digitar(letra));
            }
        }

        // última linha: Ocultar | espaço | Apagar
        var ultima = NovaLinhaTeclado(tecladoRT);

        var ocultar = CriarBotao("Tecla_Ocultar", ultima, "Ocultar", new Color(0.45f, 0.3f, 0.3f, 1f));
        ocultar.gameObject.AddComponent<LayoutElement>().flexibleWidth = 2;
        ocultar.onClick.AddListener(() => AlternarTeclado(false));

        var espaco = CriarBotao("Tecla_Espaco", ultima, "espaço", corTecla);
        espaco.gameObject.AddComponent<LayoutElement>().flexibleWidth = 5;
        espaco.onClick.AddListener(() => Digitar(" "));

        var apagar = CriarBotao("Tecla_Apagar", ultima, "Apagar", new Color(0.55f, 0.35f, 0.2f, 1f));
        apagar.gameObject.AddComponent<LayoutElement>().flexibleWidth = 2;
        apagar.onClick.AddListener(Apagar);

        tecladoRT.gameObject.SetActive(false);
    }

    static RectTransform NovaLinhaTeclado(RectTransform pai)
    {
        var linha = NovoObjeto("Linha", pai, typeof(HorizontalLayoutGroup));
        var hlg = linha.GetComponent<HorizontalLayoutGroup>();
        hlg.spacing = 6;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;
        return linha;
    }

    // ---------------------------------------------------------------- entrada de texto

    void Digitar(string s)
    {
        if (textoDigitado.Length + s.Length > maxCaracteres) return;
        textoDigitado += s;
        AtualizarCampo();
        HapticFeedback.Vibrar(0.15f, 0.02f);
    }

    void Apagar()
    {
        if (textoDigitado.Length == 0) return;
        textoDigitado = textoDigitado.Substring(0, textoDigitado.Length - 1);
        AtualizarCampo();
    }

    void EnviarTexto()
    {
        string pergunta = textoDigitado.Trim();
        if (pergunta.Length == 0 || aguardandoResposta || obraAtual == null || api == null) return;

        textoDigitado = "";
        AtualizarCampo();
        AlternarTeclado(false);
        StartCoroutine(EnviarPerguntaCoroutine(pergunta, false));
    }

    void AtualizarCampo()
    {
        if (txtCampo == null) return;

        if (textoDigitado.Length == 0)
        {
            txtCampo.text = tecladoAberto ? "_" : "Toque aqui para digitar sua pergunta...";
            txtCampo.color = new Color(0.7f, 0.74f, 0.82f, 1f);
            return;
        }

        string visivel = textoDigitado.Length > 38
            ? "…" + textoDigitado.Substring(textoDigitado.Length - 38)
            : textoDigitado;
        txtCampo.text = tecladoAberto ? visivel + "_" : visivel;
        txtCampo.color = Color.white;
    }

    void AlternarTeclado(bool abrir)
    {
        if (tecladoRT == null) abrir = false;
        tecladoAberto = abrir;

        if (tecladoRT != null) tecladoRT.gameObject.SetActive(abrir);
        if (containerBotoes != null) containerBotoes.gameObject.SetActive(!abrir);

        if (scrollRT != null)
            scrollRT.offsetMin = new Vector2(scrollRT.offsetMin.x, abrir ? ScrollBaixoComTeclado : ScrollBaixoNormal);

        OuvirTecladoFisico(abrir);
        AtualizarCampo();

        if (painelRaiz != null && painelRaiz.activeInHierarchy)
            StartCoroutine(RolarParaBaixo());
    }

    void LimparEntrada()
    {
        textoDigitado = "";
        AlternarTeclado(false);
    }

    // Bônus: se houver teclado físico no PC, também funciona (útil para testar sem o headset)
    void OuvirTecladoFisico(bool ouvir)
    {
        if (ouvir == ouvindoTecladoFisico) return;
        if (Keyboard.current == null) return;

        if (ouvir) Keyboard.current.onTextInput += AoDigitarNoTecladoFisico;
        else Keyboard.current.onTextInput -= AoDigitarNoTecladoFisico;
        ouvindoTecladoFisico = ouvir;
    }

    void AoDigitarNoTecladoFisico(char c)
    {
        if (c == '\b') Apagar();
        else if (c == '\n' || c == '\r') EnviarTexto();
        else if (!char.IsControl(c)) Digitar(c.ToString());
    }

    // ---------------------------------------------------------------- perguntas prontas

    void CriarOpcoesParaObra(ObraInfo obra)
    {
        if (containerBotoes == null || botaoOpcaoPrefab == null) return;

        string[] listaOpcoes = (obra.opcoesPergunta != null && obra.opcoesPergunta.Length > 0)
            ? obra.opcoesPergunta
            : opcoesPadrao;

        foreach (string opcao in listaOpcoes)
        {
            if (string.IsNullOrWhiteSpace(opcao)) continue;

            string textoOpcao = opcao.Trim();
            Button novoBotao = Instantiate(botaoOpcaoPrefab, containerBotoes);
            novoBotao.gameObject.SetActive(true);

            var label = novoBotao.GetComponentInChildren<TMP_Text>(true);
            if (label != null) label.text = textoOpcao;

            novoBotao.onClick.AddListener(() => AoClicarOpcao(textoOpcao, novoBotao));
            botoesInstanciados.Add(novoBotao);
        }
    }

    void AoClicarOpcao(string perguntaEscolhida, Button botaoClicado)
    {
        if (aguardandoResposta || obraAtual == null || api == null) return;

        if (botaoClicado != null)
            botaoClicado.gameObject.SetActive(false);

        StartCoroutine(EnviarPerguntaCoroutine(perguntaEscolhida, true));
    }

    // ---------------------------------------------------------------- envio ao backend

    IEnumerator EnviarPerguntaCoroutine(string pergunta, bool veioDeOpcao)
    {
        aguardandoResposta = true;
        DefinirBotoesInteragiveis(false);

        AdicionarLinhaHistorico($"<b>Você:</b> {pergunta}");
        TMP_Text linhaResposta = AdicionarLinhaHistorico($"<b>{obraAtual.nomeExibicao}:</b> <i>Pensando...</i>");
        yield return RolarParaBaixo();

        var historicoAtual = new List<MensagemApi>(historico);
        bool sucesso = false;
        string textoResposta = "";

        yield return api.Perguntar(
            obraAtual.personagemId,
            pergunta,
            historicoAtual,
            (ok, resp) =>
            {
                sucesso = ok;
                textoResposta = resp;
            }
        );

        linhaResposta.text = $"<b>{obraAtual.nomeExibicao}:</b> {textoResposta}";

        if (sucesso)
        {
            historico.Add(new MensagemApi { papel = "user", texto = pergunta });
            historico.Add(new MensagemApi { papel = "assistant", texto = textoResposta });

            while (historico.Count > maxMensagensHistorico)
                historico.RemoveAt(0);

            HapticFeedback.Vibrar(0.5f, 0.15f);
        }

        aguardandoResposta = false;
        DefinirBotoesInteragiveis(true);

        if (veioDeOpcao && TodasOpcoesForamUsadas())
            AdicionarLinhaHistorico(permitirTextoLivre
                ? "<i>Você usou todas as opções. Toque no campo abaixo para digitar sua pergunta.</i>"
                : "<i>Você já usou todas as opções de pergunta desta obra.</i>");

        yield return RolarParaBaixo();
    }

    bool TodasOpcoesForamUsadas()
    {
        foreach (var btn in botoesInstanciados)
        {
            if (btn != null && btn.gameObject.activeSelf)
                return false;
        }
        return botoesInstanciados.Count > 0;
    }

    void DefinirBotoesInteragiveis(bool interactable)
    {
        foreach (var btn in botoesInstanciados)
        {
            if (btn != null && btn.gameObject.activeSelf)
                btn.interactable = interactable;
        }
    }

    void LimparConversaEOpcoes()
    {
        historico.Clear();

        if (contentHistorico != null)
        {
            for (int i = contentHistorico.childCount - 1; i >= 0; i--)
                Destroy(contentHistorico.GetChild(i).gameObject);
        }

        foreach (var btn in botoesInstanciados)
        {
            if (btn != null) Destroy(btn.gameObject);
        }
        botoesInstanciados.Clear();
    }

    TMP_Text AdicionarLinhaHistorico(string textoFormatado)
    {
        if (contentHistorico == null || mensagemPrefab == null) return null;

        TMP_Text item = Instantiate(mensagemPrefab, contentHistorico);
        item.gameObject.SetActive(true);
        item.text = textoFormatado;
        return item;
    }

    IEnumerator RolarParaBaixo()
    {
        yield return null;
        if (contentHistorico != null)
        {
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(contentHistorico);
        }
        if (scrollRect != null)
            scrollRect.verticalNormalizedPosition = 0f;
    }

    // ---------------------------------------------------------------- utilitários de UI

    static RectTransform NovoObjeto(string nome, Transform pai, params System.Type[] componentes)
    {
        var tipos = new System.Type[componentes.Length + 1];
        tipos[0] = typeof(RectTransform);
        for (int i = 0; i < componentes.Length; i++) tipos[i + 1] = componentes[i];
        var go = new GameObject(nome, tipos);
        go.transform.SetParent(pai, false);
        return go.GetComponent<RectTransform>();
    }

    static void Esticar(RectTransform rt, Vector2 min, Vector2 max, Vector2 offMin, Vector2 offMax)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = offMin;
        rt.offsetMax = offMax;
    }

    static TextMeshProUGUI CriarTexto(string nome, Transform pai, string conteudo, float tamanho, TextAlignmentOptions alinhamento, bool autoTamanho)
    {
        var rt = NovoObjeto(nome, pai);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = conteudo;
        t.fontSize = tamanho;
        t.alignment = alinhamento;
        t.color = Color.white;
        t.enableAutoSizing = autoTamanho;
        t.raycastTarget = false;
        return t;
    }

    static Button CriarBotao(string nome, Transform pai, string rotulo, Color cor)
    {
        var rt = NovoObjeto(nome, pai, typeof(Image), typeof(Button));
        var img = rt.GetComponent<Image>();
        img.color = cor;

        var botao = rt.GetComponent<Button>();
        botao.targetGraphic = img;

        var label = CriarTexto("Text (TMP)", rt, rotulo, 24, TextAlignmentOptions.Center, true);
        label.fontSizeMin = 15;
        label.fontSizeMax = 26;
        Esticar(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(12, 6), new Vector2(-12, -6));
        return botao;
    }
}