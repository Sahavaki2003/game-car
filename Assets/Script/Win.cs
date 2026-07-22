using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// public class Win : MonoBehaviour
// {
//     private void OnTriggerEnter2D(Collider2D collision)
//     {
//         SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
//     }
// }

public class Win : MonoBehaviour
{
    public string menuSceneName = "Menu";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        SceneManager.LoadScene("Menu");
        Debug.Log("You win!");
    }
}
