using UnityEngine;

public class ConsoleCaller : MonoBehaviour
{
    public void OpenConsole()
    {
        Reporter.Instance.doShow();
    }
}
