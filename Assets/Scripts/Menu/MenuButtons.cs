using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuButtons : MonoBehaviour
{
    [SerializeField]private Button quitButton;
    [SerializeField]private Button playButton;

    private const string GAMELOOP_SCENE_NAME = "GameLoop";

    private void Start()
    {
        playButton.onClick.AddListener(() =>{
            UnityEngine.SceneManagement.SceneManager.LoadScene(GAMELOOP_SCENE_NAME);
        });
        quitButton.onClick.AddListener(() =>{
            Application.Quit();
            Debug.Log("Game was closed");
        });
    }
}
