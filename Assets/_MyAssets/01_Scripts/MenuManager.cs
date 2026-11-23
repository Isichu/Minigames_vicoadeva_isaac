using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void MiniGame1()
    {
        SceneManager.LoadScene("MiniGame1");
    }
    public void MiniGame2()
    {
        SceneManager.LoadScene("MiniGame2");
    }
    public void MiniGame3()
    {
        SceneManager.LoadScene("MiniGame3");
    }
}
