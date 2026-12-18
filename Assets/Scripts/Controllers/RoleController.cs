using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoleController : MonoBehaviour
{
    [SerializeField] private Image m_Background;
    [SerializeField] private TextMeshProUGUI m_NameText;
    
    
    [SerializeField] private TextMeshProUGUI m_FeaturesText;
    [SerializeField] private TextMeshProUGUI m_DescriptionText;
    [SerializeField] private Image m_RoleImage;

    public void Setup(Role role)
    {
        m_Background.color = role.m_Color;
        m_NameText.text = role.m_RoleName;
        m_FeaturesText.text = role.m_Features;
        m_DescriptionText.text = role.m_Description;

        Debug.Log("Rôle : " + role.m_RoleName);
        Debug.Log("Sprite reçu : " + role.m_Image.name);
        Debug.Log("Image ciblée : " + m_RoleImage.name);

        m_RoleImage.sprite = role.m_Image;

        Debug.Log("Sprite après affectation : " + m_RoleImage.sprite.name);

        m_RoleImage.enabled = true;
        m_RoleImage.preserveAspect = true;

        // m_Features.text = role.m_IsHidden ? "Hidden" : "Public";


    }


    // [SerializeField]
    // private Role[] m_Roles;

    // [SerializeField]
    // private GameObject m_RolePrefab;

    // [SerializeField]
    // private Transform m_Root;


    // private void Start()
    // {
    //     foreach ( Role role in m_Roles)
    //     {
    //         GameObject newRole = Instantiate(m_RolePrefab, Vector3.zero, Quaternion.identity);
    //         newRole.transform.SetParent(m_Root);

    //         Image roleBackground = newRole.GetComponent<Image>();
    //         TextMeshProUGUI[] roleTexts = newRole.transform.GetComponentsInChildren<TextMeshProUGUI>();
    //         role.Setup(roleBackground, roleTexts[0], roleTexts[1]);
    //     }
    // }
}
