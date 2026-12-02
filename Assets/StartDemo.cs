using UnityEngine;
using UnityEngine.SceneManagement;

public class StartDemo : MonoBehaviour
{
    public void PlayDemo()
    {
        SceneManager.LoadScene("DemoGame");
    }
}
