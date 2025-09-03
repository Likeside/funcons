using UnityEngine;

public class LoadingOut : MonoBehaviour
{
    static LoadingOut _instance;
    public static LoadingOut Instance {
        get {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<LoadingOut>(FindObjectsInactive.Include);
            }
            return _instance;
        }
    }

    public CanvasGroup canvasGroup;
}
