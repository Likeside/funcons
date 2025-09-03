using UnityEngine;
using UnityEngine.SceneManagement;

public class EditorRunner : MonoBehaviour
{
    public static bool inited;

    void Awake()
    {
        if (SceneManager.GetActiveScene().buildIndex == 0)
        {
            inited = true;
        }
        
        if (inited == false)
        {
            SceneManager.LoadScene(0);
        }
    }
}
