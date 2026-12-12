using UnityEngine;

public class WinManager : MonoBehaviour
{
    [SerializeField] Animator DoorAnimator;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void Door()
    {
        DoorAnimator.SetTrigger("Abrir"); 
    }
}
