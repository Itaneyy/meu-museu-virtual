using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Rola o chat com o analógico do controle. Coloque no painel e arraste a Action do thumbstick
/// (ex.: XRI RightHand Locomotion/Move ou uma Action própria do tipo Vector2) em "thumbstick".
/// Dica: se o analógico também move o jogador, use o esquerdo para andar e o direito para rolar.
/// </summary>
public class ScrollThumbstick : MonoBehaviour
{
    public ScrollRect scroll;
    public InputActionProperty thumbstick;
    public float velocidade = 1.2f;

    void OnEnable() { thumbstick.action?.Enable(); }

    void Update()
    {
        if (scroll == null || thumbstick.action == null) return;
        float y = thumbstick.action.ReadValue<Vector2>().y;
        if (Mathf.Abs(y) > 0.15f)
            scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition + y * velocidade * Time.deltaTime);
    }
}
