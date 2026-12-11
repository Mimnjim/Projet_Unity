using TMPro;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Role", menuName = "ScriptableObjects/Role", order = 1)]
public class Role: ScriptableObject
{
    public string m_RoleName = "Default";
    public Color m_Color = Color.magenta;
    public bool m_IsHidden = false;

    public void Setup(Image background, TextMeshProUGUI nameText, TextMeshProUGUI isHiddenText)
    {
        background.color = m_Color;
        nameText.text = m_RoleName;
        isHiddenText.text = m_IsHidden ? "Caché" : "Public";

    }
    
}