using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;

/// <summary>
/// Vibração dos controles do Quest (3ª modalidade). Uso: HapticFeedback.Vibrar(0.5f, 0.15f);
/// Não precisa ser colocado em objeto nenhum.
/// </summary>
public static class HapticFeedback
{
    public static void Vibrar(float intensidade = 0.5f, float duracaoSegundos = 0.1f)
    {
        Enviar(XRNode.RightHand, intensidade, duracaoSegundos);
        Enviar(XRNode.LeftHand, intensidade, duracaoSegundos);
    }

    static void Enviar(XRNode mao, float intensidade, float duracao)
    {
        var dispositivos = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(mao, dispositivos);
        foreach (var d in dispositivos)
            if (d.TryGetHapticCapabilities(out var cap) && cap.supportsImpulse)
                d.SendHapticImpulse(0, intensidade, duracao);
    }
}
