using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
public class CartelPRLInteractivo : MonoBehaviour
{
    [SerializeField] private GameObject panelInfoPRL;

    [Tooltip("Si es true, se muestra al apuntar con el rayo; si es false, al hacer clic (Select).")]
    [SerializeField] private bool activarAlApuntar = true;

    private XRSimpleInteractable _interactable;
    private bool _desplegado;

    private void Awake()
    {
        _interactable = GetComponent<XRSimpleInteractable>();
        if (panelInfoPRL != null)
        {
            panelInfoPRL.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (activarAlApuntar)
        {
            _interactable.hoverEntered.AddListener(AlEntrarRayo);
            _interactable.hoverExited.AddListener(AlSalirRayo);
        }
        else
        {
            _interactable.selectEntered.AddListener(AlSeleccionar);
        }
    }

    private void OnDisable()
    {
        _interactable.hoverEntered.RemoveListener(AlEntrarRayo);
        _interactable.hoverExited.RemoveListener(AlSalirRayo);
        _interactable.selectEntered.RemoveListener(AlSeleccionar);
    }

    private void AlEntrarRayo(HoverEnterEventArgs args) => panelInfoPRL?.SetActive(true);

    private void AlSalirRayo(HoverExitEventArgs args) => panelInfoPRL?.SetActive(false);

    private void AlSeleccionar(SelectEnterEventArgs args)
    {
        _desplegado = !_desplegado;
        panelInfoPRL?.SetActive(_desplegado);
    }
}
