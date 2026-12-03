using UnityEngine;

/// <summary>
/// Coloca o painel (Canvas World Space) na frente do visitante.
/// Ao abrir, aparece direto no lugar. Depois fica parado e só se reposiciona
/// se o visitante virar muito a cabeça ou se afastar, para os botões não "fugirem".
/// Coloque no objeto raiz do painel. NÃO deixe o Canvas como filho da câmera.
/// </summary>
public class PainelSeguirCabeca : MonoBehaviour
{
    [Header("Posição")]
    public float distancia = 1.8f;
    public float alturaRelativa = -0.35f;   // negativo = abaixo dos olhos

    [Header("Quando reposicionar")]
    public float anguloMaximo = 40f;        // graus para os lados
    public float folgaDistancia = 0.7f;     // metros
    public float suavidade = 5f;

    bool movendo;
    bool precisaPosicionar;

    void OnEnable()
    {
        precisaPosicionar = true;
        movendo = false;
    }

    void LateUpdate()
    {
        var cam = Camera.main;
        if (cam == null) return;

        // só a direção horizontal, para o painel não subir quando se olha para cima
        Vector3 frente = cam.transform.forward;
        frente.y = 0f;
        if (frente.sqrMagnitude < 0.001f) return;
        frente.Normalize();

        Vector3 alvo = cam.transform.position + frente * distancia + Vector3.up * alturaRelativa;

        if (precisaPosicionar)
        {
            transform.position = alvo;
            Encarar(cam.transform.position);
            precisaPosicionar = false;
            return;
        }

        Vector3 ateoPainel = transform.position - cam.transform.position;
        ateoPainel.y = 0f;
        if (Vector3.Angle(frente, ateoPainel) > anguloMaximo ||
            Mathf.Abs(ateoPainel.magnitude - distancia) > folgaDistancia)
            movendo = true;

        if (!movendo) return;

        float t = 1f - Mathf.Exp(-suavidade * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, alvo, t);
        Encarar(cam.transform.position);

        if (Vector3.Distance(transform.position, alvo) < 0.05f) movendo = false;
    }

    void Encarar(Vector3 posicaoCabeca)
    {
        Vector3 direcao = transform.position - posicaoCabeca;
        if (direcao.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(direcao, Vector3.up);
    }
}
