using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    public static ScreenManager instance; // Singleton para acceder desde cualquier lado
    public string nextSceneName;        // Nombre de la escena que queremos cargar

    void Awake()
    {
        // Asegurarnos de que solo haya un GameManager
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Persistir entre escenas
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
}
