using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuScript : MonoBehaviour
{

    [SerializeField] private GameObject _pauseMenu;
    public void Pause()
    {
       
            _pauseMenu.SetActive(!_pauseMenu.activeInHierarchy);
       
            Cursor.visible = _pauseMenu.activeInHierarchy;
        
       
    }

    public void QuitGame()
    {
        NetworkManager.Singleton.Shutdown();
                
        SceneManager.LoadScene("MainMenu");
    }
}
