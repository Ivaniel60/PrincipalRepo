using UnityEngine;
using System.IO;

public class DialogueController : MonoBehaviour
{
    private DialogueManager dialogue;

    [Header("Imagenes por género")]
    public GameObject maleImage;
    public GameObject femaleImage;

    [Header("Otros objetos")]
    public GameObject background;

    private int skinIndex;

    void Start()
    {
        dialogue = FindObjectOfType<DialogueManager>();

        // Cargar datos JSON
        LoadData();

       string[] intro =
        {
            "Finalmente, es hora de partir...",
            "Para honrar la memoria de mis difuntos padres",
            "Yo sere...",
            "...",
            "Asi es...",
            skinIndex == 0 ? "Sere el mas grande aventurero!!" 
                        : "Sere la mas grande aventurera!!",
            "...",
            "Pero primero..."
        };

        dialogue.StartDialogue(intro);


        dialogue.onDialogueEnd = StartImageBySkin;
    }

    void LoadData()
    {
        string path = Path.Combine(Application.persistentDataPath, "playerData.json");

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);

            skinIndex = data.skinIndex;
        }
        else
        {
            skinIndex = 0; // por defecto masculino
        }
    }

    void StartImageBySkin()
    {
        // Activar SOLO la imagen correcta
        maleImage.SetActive(skinIndex == 0);
        femaleImage.SetActive(skinIndex == 1);

        // Inicia fade in ya está en el Animator
        Invoke("DestroyImage", 3f);
    }

    void DestroyImage()
    {
        GameObject img = (skinIndex == 0) ? maleImage : femaleImage;

        Animator anim = img.GetComponent<Animator>();
        anim.SetBool("FadeOut", true);

        Invoke("CloseBackground", 3f);
    }

    void CloseBackground()
    {
        background.SetActive(false);

        // Apagar ambos solo por si acaso
        maleImage.SetActive(false);
        femaleImage.SetActive(false);
    }
}
