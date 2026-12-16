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
    [SerializeField] private Button btnTabUbicacion;
    [SerializeField] private Button btnTabDiagnostico;
    [SerializeField] private TextMeshProUGUI txtContenidoPestana;
    [SerializeField] private Button btnTabManipulacion;
    [SerializeField] private Button btnTabLimpieza;

    private PiezaData _piezaActual;

    private void Awake()
    {
        MostrarReposo();
    }

    private void OnEnable()
    {
        if (mesaDiagnostico != null)
        {
            mesaDiagnostico.OnPiezaDetectada += MostrarDatosPieza;
            mesaDiagnostico.OnMesaVacia += MostrarReposo;
        }
        if (btnTabManipulacion != null)
            btnTabManipulacion.onClick.AddListener(MostrarManipulacion);

        if (btnTabLimpieza != null)
            btnTabLimpieza.onClick.AddListener(MostrarLimpieza);

        btnTabDescripcion?.onClick.AddListener(MostrarTabDescripcion);
        btnTabUbicacion?.onClick.AddListener(MostrarTabUbicacion);
        btnTabDiagnostico?.onClick.AddListener(MostrarTabDiagnostico);
    }

    private void OnDisable()
    {
        if (mesaDiagnostico != null)
        {
            mesaDiagnostico.OnPiezaDetectada -= MostrarDatosPieza;
            mesaDiagnostico.OnMesaVacia -= MostrarReposo;
        }
        if (btnTabManipulacion != null)
            btnTabManipulacion.onClick.RemoveListener(MostrarManipulacion);

        if (btnTabLimpieza != null)
            btnTabLimpieza.onClick.RemoveListener(MostrarLimpieza);

        btnTabDescripcion?.onClick.RemoveListener(MostrarTabDescripcion);
        btnTabUbicacion?.onClick.RemoveListener(MostrarTabUbicacion);
        btnTabDiagnostico?.onClick.RemoveListener(MostrarTabDiagnostico);
    }

    public void MostrarReposo()
    {
        _piezaActual = null;
        if (panelDatosPieza != null) panelDatosPieza.SetActive(false);
        if (panelReposo != null) panelReposo.SetActive(true);
    }

    public void MostrarDatosPieza(PiezaData pieza)
    {
        _piezaActual = pieza;
        if (panelReposo != null) panelReposo.SetActive(false);
        if (panelDatosPieza != null) panelDatosPieza.SetActive(true);

        if (txtNombrePieza != null)
        {
            txtNombrePieza.text = $"{pieza.nombre} ({pieza.numeroSerie})";
        }

        MostrarTabDescripcion();
    }

    private void MostrarTabDescripcion()
    {
        if (_piezaActual == null || txtContenidoPestana == null) return;
        txtContenidoPestana.text = _piezaActual.descripcion;
    }

    private void MostrarTabUbicacion()
    {
        if (_piezaActual == null || txtContenidoPestana == null) return;
        txtContenidoPestana.text = $"Ubicación en almacén:\n{_piezaActual.ubicacion}";
    }

    private void MostrarTabDiagnostico()
    {
        if (_piezaActual == null || txtContenidoPestana == null) return;
        txtContenidoPestana.text = $"Diagnóstico:\n{_piezaActual.diagnostico}";
    }
    
    public void MostrarManipulacion()
    {
        if (_piezaActual == null || txtContenidoPestana == null) return;
        txtContenidoPestana.text = string.IsNullOrWhiteSpace(_piezaActual.manipulacion)
            ? "Sin instrucciones de manipulación registradas."
            : _piezaActual.manipulacion;
    }

    public void MostrarLimpieza()
    {
        if (_piezaActual == null || txtContenidoPestana == null) return;
        txtContenidoPestana.text = string.IsNullOrWhiteSpace(_piezaActual.limpieza)
            ? "Sin instrucciones de limpieza registradas."
            : _piezaActual.limpieza;
            
    }        
            
    
}