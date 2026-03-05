using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

/// <summary>
/// Script que gestiona los elementos de la interfaz durante el juego
/// </summary>
public class UIManager : MonoBehaviour
{
    // Referencia al componente de texto donde se muestra el contador
    public TextMeshProUGUI mergeCountText;

    // Contador interno de fusiones realizadas
    private int mergeCount = 0;

    /// <summary>
    /// Método público que incrementa el contador de fusiones y actualiza el texto
    /// </summary>
    /// 

    // Suma contador
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Mergeable"))
        {
            mergeCount = mergeCount + 1;
            mergeCountText.text = mergeCount.ToString();
        }
    }

public void AddMerge()
    {
        mergeCountText.text = "Merges: " + mergeCount;
        mergeCount++;
    }
}