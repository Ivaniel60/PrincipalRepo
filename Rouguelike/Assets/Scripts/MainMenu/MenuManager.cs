using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
   public LoadingTransition transition;
   public GameObject newGamePanel;

     public void LoadGame()
     {
        Debug.Log("Load Game pressed");
     }

     public void ExitGame()
     {
        Debug.Log("Exit Game pressed");
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
     }

   // ===================== NEWGAMEPANEL =========================

   public void NewGame()
   {
      newGamePanel.SetActive(true);
   }
    
   void Update()
   {
         if (Input.GetKeyDown(KeyCode.Escape))
         {
               Back();
         }
   }

    public void Back()
    {
        newGamePanel.SetActive(false);
    }

    public void NextMenu()
    {
        ScreenManager.instance.nextSceneName = "Customize";
        transition.StartTransition("Loading");
    }
}
