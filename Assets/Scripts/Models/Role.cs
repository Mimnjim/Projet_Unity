using TMPro;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Role", menuName = "ScriptableObjects/Role", order = 1)]
public class Role: ScriptableObject
{
    public string m_RoleName = "Default";
    public Color m_Color = Color.magenta;
    // public bool m_IsHidden = false;
    public Sprite m_Image;
    public string m_Description = "Description";
    public string m_Features = "Features";

}