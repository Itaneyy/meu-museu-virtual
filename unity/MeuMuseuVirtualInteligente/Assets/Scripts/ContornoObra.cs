using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Contorna a obra de laranja enquanto o raio do controle aponta para ela.
/// Coloque no MESMO objeto que tem o XR Simple Interactable.
/// Precisa do shader em Assets/Resources/ContornoLaranja.shader.
/// </summary>
[RequireComponent(typeof(XRBaseInteractable))]
public class ContornoObra : MonoBehaviour
{
    public Color cor = new Color(1f, 0.5f, 0f, 1f);
    [Tooltip("Espessura em metros")]
    public float espessura = 0.015f;

    readonly List<GameObject> contornos = new List<GameObject>();
    XRBaseInteractable interactable;
    Material material;

    void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();

        var shader = Resources.Load<Shader>("ContornoLaranja");
        if (shader == null)
        {
            Debug.LogError("Shader ContornoLaranja não encontrado em Assets/Resources.");
            return;
        }

        material = new Material(shader);
        material.SetColor("_Cor", cor);
        material.SetFloat("_Espessura", espessura);

        // cria uma "casca" para cada malha da obra
        foreach (var filtro in GetComponentsInChildren<MeshFilter>())
        {
            if (filtro.sharedMesh == null || filtro.GetComponent<MeshRenderer>() == null) continue;

            var casca = new GameObject("Contorno");
            casca.transform.SetParent(filtro.transform, false);
            casca.AddComponent<MeshFilter>().sharedMesh = filtro.sharedMesh;

            var materiais = new Material[filtro.sharedMesh.subMeshCount];
            for (int i = 0; i < materiais.Length; i++) materiais[i] = material;
            casca.AddComponent<MeshRenderer>().sharedMaterials = materiais;

            casca.SetActive(false);
            contornos.Add(casca);
        }
    }

    void OnEnable()
    {
        interactable.hoverEntered.AddListener(AoApontar);
        interactable.hoverExited.AddListener(AoSair);
    }

    void OnDisable()
    {
        interactable.hoverEntered.RemoveListener(AoApontar);
        interactable.hoverExited.RemoveListener(AoSair);
        Mostrar(false);
    }

    void OnDestroy()
    {
        if (material != null) Destroy(material);
    }

    void AoApontar(HoverEnterEventArgs args) { Mostrar(true); }

    void AoSair(HoverExitEventArgs args) { Mostrar(interactable.isHovered); }

    public void Mostrar(bool ligado)
    {
        foreach (var c in contornos)
            if (c != null) c.SetActive(ligado);
    }
}
