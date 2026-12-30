using UnityEngine;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Weapon/WeaponData")]
public class WeaponData : ScriptableObject
{
    [Header("Info")]
    [SerializeField] public string weaponName;
    [SerializeField] public int weaponId;
    [SerializeField] public string weaponType;

    [Header("Combat Stats")]
    [SerializeField] public float damage = 10f;
    [SerializeField] public float fireSpeed = 0.25f;

    [Header("Visuals & Audio")]
    [SerializeField] public GameObject model3D;
    [SerializeField] public AudioClip attackSound;
}
