using System;
using UnityEngine;

public class InputHandlerPlataforma2D : MonoBehaviour
{
    public static event Action OnReiniciar;

    public static void Reiniciar()
    {
        OnReiniciar?.Invoke();
    }
}