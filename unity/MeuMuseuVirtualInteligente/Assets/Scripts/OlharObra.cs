using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Modalidade "olhar": raycast do centro da cabeça. Acumula quantos segundos cada peça foi observada.
/// Coloque em qualquer objeto da cena. As peças precisam ter Collider e o componente ObraInfo.
/// </summary>
public class OlharObra : MonoBehaviour
{
    public float distanciaMaxima = 6f;
    public LayerMask camadas = ~0;

    public ObraInfo ObraOlhada { get; private set; }
    readonly Dictionary<string, float> tempos = new Dictionary<string, float>();

    void Update()
    {
        var cam = Camera.main;
        if (cam == null) return;

        ObraInfo obra = null;
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out var hit, distanciaMaxima, camadas))
            obra = hit.collider.GetComponentInParent<ObraInfo>();

        ObraOlhada = obra;
        if (obra != null)
        {
            tempos.TryGetValue(obra.personagemId, out float t);
            tempos[obra.personagemId] = t + Time.deltaTime;
        }
    }

    public float TempoDe(string personagemId)
    {
        tempos.TryGetValue(personagemId, out float t);
        return t;
    }

    public string MaisObservada()
    {
        string melhor = null; float max = 0f;
        foreach (var kv in tempos) if (kv.Value > max) { max = kv.Value; melhor = kv.Key; }
        return melhor;
    }
}
