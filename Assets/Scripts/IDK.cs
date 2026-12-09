using UnityEngine;
using TMPro; // 1. IMPORTAR A BIBLIOTECA TMPro
using UnityEngine.InputSystem; // INPUT
public class CrystalManager : MonoBehaviour
{
    // 2. Criar um campo para ligar o nosso texto
    [SerializeField] TextMeshProUGUI Lives_Text;
    // 3. Variavel privada para guardar a pontuacao
    private int score = 0;
    // Start e chamado antes do primeiro frame
    void Start()
    {
        // 4. Definir o texto inicial
        UpdateScoreText();
    }
    // Update e chamado uma vez por frame
    void Update()
    {

        // 5. Logica de teste: Aumentar a pontuacao

        // ao carregar na barra de espacos
        if (Keyboard.current.spaceKey.wasReleasedThisFrame)
        {
            score = score + 10;
            UpdateScoreText();
        }
    }
    // 6. Metodo proprio para atualizar o texto
    void UpdateScoreText()
    {
        if (Lives_Text != null)
        {
            // Concatena "Score: " com a variavel ’score’
            Lives_Text.text = "Score: " + score;
        }
    }
}