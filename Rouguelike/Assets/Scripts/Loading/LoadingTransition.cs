using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingTransition : MonoBehaviour
{
    public Animator animator;
    public string sceneToLoad;

    public void StartTransition(string sceneName)
    {
        sceneToLoad = sceneName;
        gameObject.SetActive(true); // Activa el panel
        animator.SetTrigger("Start"); // Inicia la animación
        
    }

    public void OnAnimationEnd()
    {
        SceneManager.LoadScene("Loading");
    }
}
