using UnityEngine;

/// <summary>
/// Faz o painel (Canvas World Space) ficar centralizado na parte inferior da visão, com movimento suave.
/// Coloque no objeto raiz do painel. NÃO deixe o Canvas como filho da câmera.
/// Sugestão de tamanho do painel: ~1,2 m x 0,5 m (largura x altura) com escala 0.001 no Canvas.
/// </summary>
public class PainelSeguirCabeca : MonoBehaviour
{
    public float distancia = 1.3f;
    public float alturaRelativa = -0.4f;   // negativo = abaixo do centro do olhar
    public float suavidade = 5f;

    void LateUpdate()
    {
        var cam = Camera.main;
        if (cam == null) return;

        // usa só a direção horizontal da cabeça, para o painel não "subir" ao olhar para cima
        Vector3 frente = cam.transform.forward; frente.y = 0f;
        if (frente.sqrMagnitude < 0.001f) return;
        frente.Normalize();

        Vector3 alvoPos = cam.transform.position + frente * distancia + Vector3.up * alturaRelativa;
        Quaternion alvoRot = Quaternion.LookRotation(frente, Vector3.up);

        float t = 1f - Mathf.Exp(-suavidade * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, alvoPos, t);
        transform.rotation = Quaternion.Slerp(transform.rotation, alvoRot, t);
    }
}
