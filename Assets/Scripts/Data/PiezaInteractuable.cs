using UnityEngine;

public class PiezaInteractuable : MonoBehaviour
{
    [Tooltip("Debe coincidir exactamente con el numeroSerie de piezas.json")]
    public string numeroSerie;

    [SerializeField] private PiezaRepository piezaRepository;

    public PiezaData ObtenerDatos()
    {
        if (piezaRepository == null) return null;
        return piezaRepository.BuscarPorNumeroSerie(numeroSerie);
    }
}
