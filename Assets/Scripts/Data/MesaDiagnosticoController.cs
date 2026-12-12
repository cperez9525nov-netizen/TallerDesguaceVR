using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRSocketInteractor))]
public class MesaDiagnosticoController : MonoBehaviour
{
    public event Action<PiezaData> OnPiezaDetectada;
    public event Action OnMesaVacia;

    private XRSocketInteractor _socket;

    private void Awake()
    {
        _socket = GetComponent<XRSocketInteractor>();
    }

    private void OnEnable()
    {
        _socket.selectEntered.AddListener(AlColocarPieza);
        _socket.selectExited.AddListener(AlRetirarPieza);
    }

    private void OnDisable()
    {
        _socket.selectEntered.RemoveListener(AlColocarPieza);
        _socket.selectExited.RemoveListener(AlRetirarPieza);
    }

    private void AlColocarPieza(SelectEnterEventArgs args)
    {
        var piezaInteractuable = args.interactableObject.transform.GetComponent<PiezaInteractuable>();
        if (piezaInteractuable == null)
        {
            Debug.LogWarning("[MesaDiagnostico] El objeto colocado no tiene componente PiezaInteractuable.");
            return;
        }

        PiezaData datos = piezaInteractuable.ObtenerDatos();
        if (datos != null)
        {
            Debug.Log($"[MesaDiagnostico] Pieza identificada: {datos.nombre} ({datos.numeroSerie}) -> Ubicación: {datos.ubicacion}");
            OnPiezaDetectada?.Invoke(datos);
        }
        else
        {
            Debug.LogWarning($"[MesaDiagnostico] Número de serie no encontrado en JSON: {piezaInteractuable.numeroSerie}");
        }
    }

    private void AlRetirarPieza(SelectExitEventArgs args)
    {
        Debug.Log("[MesaDiagnostico] Pieza retirada de la bandeja.");
        OnMesaVacia?.Invoke();
    }
}
