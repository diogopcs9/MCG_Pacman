using UnityEngine;
using TMPro; // 1. IMPORTAR A BIBLIOTECA TMPro

public class KeysManager : MonoBehaviour
{
   // 2. Criar um campo para ligar o nosso texto
    [SerializeField] TextMeshProUGUI Keys_Text;
    [SerializeField] WinManager win;
    // 3. Variavel privada para guardar a pontuacao
    private int keys = 0;
    // Start e chamado antes do primeiro frame
void Start()
{
// 4. Definir o texto inicial
    Keys_Text.text = "Keys: " + keys;
}

// 6. Metodo proprio para atualizar o texto
public void UpdateKeysText()
{
        if (Keys_Text != null)
        {
            keys++;
            Keys_Text.text = "Keys: " + keys;
            if (keys >= 4)
            {
                Debug.Log("Porta aberta", this);
                win.Door();
            }
        }
}
}
