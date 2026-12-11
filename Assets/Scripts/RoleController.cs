using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoleController : MonoBehaviour
{
    [SerializeField]
    private Role[] m_Roles;

    [SerializeField]
    private GameObject m_RolePrefab;

    [SerializeField]
    private Transform m_Root;

    private void Start()
    {
        foreach ( Role role in m_Roles)
        {
            GameObject newRole = Instantiate(m_RolePrefab, Vector3.zero, Quaternion.identity);
            newRole.transform.SetParent(m_Root);

            Image roleBackground = newRole.GetComponent<Image>();
            TextMeshProUGUI[] roleTexts = newRole.transform.GetComponentsInChildren<TextMeshProUGUI>();
            role.Setup(roleBackground, roleTexts[0], roleTexts[1]);
        }
    }
}
