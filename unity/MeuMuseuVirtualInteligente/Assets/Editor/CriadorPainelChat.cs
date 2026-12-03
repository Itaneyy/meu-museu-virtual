#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

/// <summary>
/// Menu: Museu > Criar Painel de Chat
/// Cria o Canvas world-space com título, área de histórico com ScrollRect, container de opções e botão fechar,
/// cria o objeto "Chat" (ChatDinamico) já ligado, e preenche o campo "chat" de todos os ObraInfo da cena.
/// Este arquivo precisa ficar dentro de uma pasta chamada "Editor" (Assets/Editor).
/// </summary>
public static class CriadorPainelChat
{
    [MenuItem("Museu/Criar Painel de Chat")]
    static void Criar()
    {
        if (Object.FindFirstObjectByType<ChatDinamico>() != null)
        {
            EditorUtility.DisplayDialog("Painel de Chat", "Já existe um ChatDinamico na cena. Apague o antigo antes de criar outro.", "OK");
            return;
        }

        var api = Object.FindFirstObjectByType<ApiClient>();
        if (api == null)
        {
            EditorUtility.DisplayDialog("Painel de Chat", "Não achei o ApiClient na cena (objeto \"API\"). Crie-o primeiro.", "OK");
            return;
        }

        // ---------- Canvas raiz (world space) ----------
        var root = new GameObject("Painel_Chat", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(TrackedDeviceGraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(root, "Criar Painel de Chat");

        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;

        root.GetComponent<CanvasScaler>().dynamicPixelsPerUnit = 3f;

        var rootRT = root.GetComponent<RectTransform>();
        rootRT.sizeDelta = new Vector2(800, 560);
        rootRT.localScale = Vector3.one * 0.001f; // 0,8 m x 0,56 m
        rootRT.position = new Vector3(0f, 1.3f, 2f);

        var seguir = root.AddComponent<PainelSeguirCabeca>();
        seguir.distancia = 1.8f;
        seguir.alturaRelativa = -0.35f;
        seguir.anguloMaximo = 40f;
        seguir.folgaDistancia = 0.7f;
        seguir.suavidade = 5f;

        // ---------- Fundo ----------
        var fundo = NovoObjeto("Panel_Fundo", root.transform, typeof(Image));
        Esticar(fundo, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        fundo.GetComponent<Image>().color = new Color(0.08f, 0.09f, 0.12f, 0.92f);
        fundo.GetComponent<Image>().raycastTarget = false;

        // ---------- Título ----------
        var titulo = Texto("Txt_Titulo", root.transform, "Título", 40, TextAlignmentOptions.MidlineLeft, false);
        titulo.fontStyle = FontStyles.Bold;
        Esticar(titulo.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(30, -90), new Vector2(-100, -20));

        // ---------- Área de histórico com ScrollRect ----------
        var scrollRT = NovoObjeto("Scroll_Historico", root.transform, typeof(Image), typeof(ScrollRect));
        Esticar(scrollRT, new Vector2(0, 0), new Vector2(1, 1), new Vector2(30, 190), new Vector2(-30, -100));
        var scrollImg = scrollRT.GetComponent<Image>();
        scrollImg.color = new Color(0.13f, 0.15f, 0.20f, 0.75f);
        scrollImg.raycastTarget = false;

        var viewportRT = NovoObjeto("Viewport", scrollRT, typeof(Image), typeof(RectMask2D));
        Esticar(viewportRT, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var viewportImg = viewportRT.GetComponent<Image>();
        viewportImg.color = new Color(1f, 1f, 1f, 0.01f);
        viewportImg.raycastTarget = false;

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

        var scrollRect = scrollRT.GetComponent<ScrollRect>();
        scrollRect.viewport = viewportRT;
        scrollRect.content = contentRT;
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.scrollSensitivity = 25f;

        // ---------- Container de opções de pergunta ----------
        var containerOpcoesRT = NovoObjeto("Container_Opcoes", root.transform, typeof(VerticalLayoutGroup));
        Esticar(containerOpcoesRT, new Vector2(0, 0), new Vector2(1, 0), new Vector2(30, 20), new Vector2(-30, 175));

        var opcoesLayout = containerOpcoesRT.GetComponent<VerticalLayoutGroup>();
        opcoesLayout.spacing = 8;
        opcoesLayout.childAlignment = TextAnchor.MiddleCenter;
        opcoesLayout.childControlWidth = true;
        opcoesLayout.childControlHeight = true;
        opcoesLayout.childForceExpandWidth = true;
        opcoesLayout.childForceExpandHeight = true;

        // ---------- Botão fechar ----------
        var fechar = NovoBotao("Btn_Fechar", root.transform, "X", new Color(0.7f, 0.2f, 0.2f, 1f));
        var fecharRT = fechar.GetComponent<RectTransform>();
        fecharRT.anchorMin = fecharRT.anchorMax = fecharRT.pivot = new Vector2(1, 1);
        fecharRT.sizeDelta = new Vector2(64, 64);
        fecharRT.anchoredPosition = new Vector2(-20, -20);

        // ---------- Objeto Chat (sempre ativo, fora do painel) ----------
        var chatGO = new GameObject("Chat");
        Undo.RegisterCreatedObjectUndo(chatGO, "Criar Chat");
        var chat = chatGO.AddComponent<ChatDinamico>();
        chat.api = api;
        chat.painelRaiz = root;
        chat.txtTitulo = titulo;
        chat.scrollRect = scrollRect;
        chat.contentHistorico = contentRT;
        chat.containerBotoes = containerOpcoesRT;


        UnityEventTools.AddPersistentListener(fechar.onClick, chat.Fechar);

        // ---------- Liga todas as estátuas ao chat ----------
        int ligadas = 0;
        foreach (var obra in Object.FindObjectsByType<ObraInfo>(FindObjectsSortMode.None))
        {
            obra.chat = chat;
            EditorUtility.SetDirty(obra);
            ligadas++;
        }

        EditorUtility.SetDirty(chat);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = root;

        EditorUtility.DisplayDialog("Painel de Chat",
            "Painel criado.\n\nChat ligado a " + ligadas + " estátua(s) (ObraInfo).\n\nLembre-se de atribuir mensagemPrefab e botaoOpcaoPrefab no componente ChatDinamico e salvar a cena (Ctrl+S).",
            "OK");
    }

    // ---------- Helpers ----------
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

    static TextMeshProUGUI Texto(string nome, Transform pai, string conteudo, float tamanho, TextAlignmentOptions alinhamento, bool autoTamanho)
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

    static Button NovoBotao(string nome, Transform pai, string rotulo, Color cor)
    {
        var rt = NovoObjeto(nome, pai, typeof(Image), typeof(Button));
        var img = rt.GetComponent<Image>();
        img.color = cor;

        var botao = rt.GetComponent<Button>();
        botao.targetGraphic = img;
        var c = botao.colors;
        c.normalColor = Color.white;
        c.highlightedColor = new Color(0.85f, 0.92f, 1f, 1f);
        c.pressedColor = new Color(0.65f, 0.75f, 0.9f, 1f);
        c.selectedColor = Color.white;
        c.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.6f);
        botao.colors = c;

        var label = Texto("Text (TMP)", rt, rotulo, 26, TextAlignmentOptions.Center, true);
        label.fontSizeMin = 16;
        label.fontSizeMax = 28;
        Esticar(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(12, 8), new Vector2(-12, -8));
        return botao;
    }
}
#endif