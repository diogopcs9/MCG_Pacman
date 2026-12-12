using UnityEngine;
using TMPro;

public class KeysManager : MonoBehaviour
{

    [SerializeField] GameObject BotaoWin;

    [SerializeField] TextMeshProUGUI Keys_Text;
    [SerializeField] WinManager win;

    private int keys = 0;

    void Start()
    {
        if (Keys_Text != null)
            Keys_Text.text = "Keys: " + keys;
    }


    public void UpdateKeysText()
    {
        if (Keys_Text != null)
        {
            keys++;
            Keys_Text.text = "Keys: " + keys;

            if (keys >= 4)
            {
                Debug.Log("Porta aberta", this);


                if (BotaoWin != null)
                    BotaoWin.SetActive(true);


            }
        }
    }
}
