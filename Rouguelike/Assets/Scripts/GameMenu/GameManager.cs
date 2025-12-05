using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] weapons;
    public GameObject[] Skins;

    private int currentWeaponIndex = 0;
    private int currentSkinIndex = 0;

    void Start()
    {
        // Cargar datos usando TU SaveSystem
        PlayerData data = SaveSystem.LoadData();

        currentSkinIndex = data.skinIndex;
        currentWeaponIndex = data.weaponIndex;

        EquipSkin(currentSkinIndex);
        EquipWeapon(currentWeaponIndex);

        Debug.Log("Datos cargados en GameManager: skin=" + currentSkinIndex + ", weapon=" + currentWeaponIndex);
    }

    void Update()
    {}

    // ===================== EQUIPAR SKIN =========================
    public void EquipSkin(int index)
    {
        currentSkinIndex = index;

        for (int i = 0; i < Skins.Length; i++)
            Skins[i].SetActive(i == index);
    }

    // ===================== EQUIPAR ARMA =========================
    public void EquipWeapon(int index)
    {
        currentWeaponIndex = index;

        for (int i = 0; i < weapons.Length; i++)
            weapons[i].SetActive(i == index);

        Debug.Log("Arma equipada: " + index);
    }
}
