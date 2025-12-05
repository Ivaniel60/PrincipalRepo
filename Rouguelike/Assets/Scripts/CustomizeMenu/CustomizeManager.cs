using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[System.Serializable]
public class PlayerData
{
    public int weaponIndex;
    public int skinIndex;
}

public class CustomizeManager : MonoBehaviour
{
    public LoadingTransition transition;
    public GameObject slowTransition;

    public GameObject[] weapons;
    public GameObject[] Skins;

    private int currentWeaponIndex = 0;
    private int currentSkinIndex = 0;

    private string savePath;

    void Start()
    {
        savePath = Path.Combine(Application.persistentDataPath, "playerData.json");

        for (int i = 0; i < weapons.Length; i++)
            weapons[i].SetActive(i == 0);

        for (int i = 0; i < Skins.Length; i++)
            Skins[i].SetActive(i == 0);

            SaveData();
    }

    public void StartGame()
    {
        slowTransition.SetActive(true);
    }

    public void LoadScene()
    {
        SceneManager.LoadScene("Game");
    }

    // ===================== BACK =========================

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Back();
        }
    }

    void Back()
    {
        ScreenManager.instance.nextSceneName = "Menu";
        transition.StartTransition("Loading");
    }

    // ===================== SKINS =========================
    public void NextSkin()
    {
        Skins[currentSkinIndex].SetActive(false);

        currentSkinIndex++;
        if (currentSkinIndex >= Skins.Length)
            currentSkinIndex = 0;

        Skins[currentSkinIndex].SetActive(true);
        SaveData();
    }

    public void PreviousSkin()
    {
        Skins[currentSkinIndex].SetActive(false);

        currentSkinIndex--;
        if (currentSkinIndex < 0)
            currentSkinIndex = Skins.Length - 1;

        Skins[currentSkinIndex].SetActive(true);
        SaveData();
    }

    // ===================== WEAPONS =========================
    public void NextWeapon()
    {
        weapons[currentWeaponIndex].SetActive(false);

        currentWeaponIndex++;
        if (currentWeaponIndex >= weapons.Length)
            currentWeaponIndex = 0;

        weapons[currentWeaponIndex].SetActive(true);
        SaveData();
    }

    public void PreviousWeapon()
    {
        weapons[currentWeaponIndex].SetActive(false);

        currentWeaponIndex--;
        if (currentWeaponIndex < 0)
            currentWeaponIndex = weapons.Length - 1;

        weapons[currentWeaponIndex].SetActive(true);
        SaveData();
    }

    // ===================== SAVE =========================
    void SaveData()
    {
        PlayerData data = new PlayerData
        {
            weaponIndex = currentWeaponIndex,
            skinIndex = currentSkinIndex
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        //Debug.Log("Datos guardados en: " + savePath);
    }

    /*void LoadData()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);

            currentWeaponIndex = data.weaponIndex;
            currentSkinIndex = data.skinIndex;

            Debug.Log("Datos cargados correctamente.");
        }
        else
        {
            Debug.Log("No se encontró archivo de guardado, usando valores por defecto.");
            currentWeaponIndex = 0;
            currentSkinIndex = 0;
        }
    }*/
}
