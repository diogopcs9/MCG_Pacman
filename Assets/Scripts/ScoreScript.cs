using UnityEngine;
using TMPro; // 1. IMPORTAR A BIBLIOTECA TMPro

public class ScoreManager : MonoBehaviour
{
    // 2. Criar um campo para ligar o nosso texto
    [SerializeField] TextMeshProUGUI Score_Text;
    // 3. Variavel privada para guardar a pontuacao
    private int score = 0;
    // Start e chamado antes do primeiro frame
void Start()
{
// 4. Definir o texto inicial
    Score_Text.text = "Score: " + score;
}
// 6. Metodo proprio para atualizar o texto
public void UpdateScoreText()
{
        if (Score_Text != null)
        {
            score = score + 10;
            Score_Text.text = "Score: " + score;
        // Concatena "Score: " com a variavel ’score’

        }
}
}
