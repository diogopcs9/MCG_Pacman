using UnityEngine;

public class WinManager : MonoBehaviour
{
    [SerializeField] Animator DoorAnimator;

    void Start()
    {
        
    }

    public void Door()
    {
        DoorAnimator.SetTrigger("Abrir"); 
    }
}
