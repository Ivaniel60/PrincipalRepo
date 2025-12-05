using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewGameManager : MonoBehaviour
{
    public LoadingTransition transition;
    
    public void NewGame()
    {
        ScreenManager.instance.nextSceneName = "Customize";
        transition.StartTransition("Loading");
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Back();
        }
    }
    void Back()
    {
        ScreenManager.instance.nextSceneName = "Menu";
        transition.StartTransition("Loading");
    }
}
