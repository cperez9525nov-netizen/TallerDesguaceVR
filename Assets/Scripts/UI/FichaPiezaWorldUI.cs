using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FichaPiezaWorldUI : MonoBehaviour
{
    [Header("Conexión con Mesa")]
    [SerializeField] private MesaDiagnosticoController mesaDiagnostico;

    [Header("Paneles Principales")]
    [SerializeField] private GameObject panelReposo;
    [SerializeField] private GameObject panelDatosPieza;

    [Header("Cabecera")]
    [SerializeField] private TextMeshProUGUI txtNombrePieza;

    [Header("Pestañas y Contenido")]
    [SerializeField] private Button btnTabDescripcion;
    [SerializeField] private TextMeshProUGUI txtContenidoPestana;

    private PiezaData _piezaActual;

    private void Awake()
    {
        if (btnTabDescripcion != null)
        {
            btnTabDescripcion.onClick.AddListener(() => MostrarPestana(0));
        }

        MostrarEstadoReposo();
    }

    private void OnEnable()
    {
        if (mesaDiagnostico != null)
        {
            mesaDiagnostico.OnPiezaDetectada += CargarFichaPieza;
            mesaDiagnostico.OnMesaVacia += MostrarEstadoReposo;
        }
    }

    private void OnDisable()
    {
        if (mesaDiagnostico != null)
        {
            mesaDiagnostico.OnPiezaDetectada -= CargarFichaPieza;
            mesaDiagnostico.OnMesaVacia -= MostrarEstadoReposo;
        }
    }

    private void CargarFichaPieza(PiezaData pieza)
    {
        _piezaActual = pieza;
        panelReposo.SetActive(false);
        panelDatosPieza.SetActive(true);
        txtNombrePieza.text = pieza.nombre;
        MostrarPestana(0);
    }

    private void MostrarPestana(int indice)
    {
        if (_piezaActual == null) return;

        switch (indice)
        {
            case 0:
                txtContenidoPestana.text = $"<b>DESCRIPCIÓN TÉCNICA:</b>\n\n{_piezaActual.descripcion}";
                break;
        }
    }

    private void MostrarEstadoReposo()
    {
        _piezaActual = null;
        panelDatosPieza.SetActive(false);
        panelReposo.SetActive(true);
    }
}
