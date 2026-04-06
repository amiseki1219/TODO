using UnityEngine;
using UnityEngine.UI;

public class DestroyPrefab : MonoBehaviour
{
    [SerializeField] private Button deleteButton;

    private void Awake()
    {
        if (deleteButton != null)
        {
            deleteButton.onClick.AddListener(DestroySelf);
        }
        else 
        {
            Debug.LogWarning("Deleteボタン未設定", this);
        }
    }
    public void DestroySelf()
    {
        Debug.Log("Destroying self", this);
        Destroy(gameObject);

    }
}
