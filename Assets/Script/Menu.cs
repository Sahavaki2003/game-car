using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene"); // tìm đến cái scene bạn muốn load, ở đây mình đặt tên là SampleScene, bạn có thể đổi tên tùy ý nhé
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
