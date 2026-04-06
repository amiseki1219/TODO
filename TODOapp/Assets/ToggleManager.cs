using UnityEngine;
using UnityEngine.UI;

public class ToggleManager : MonoBehaviour
{
    private Toggle toggle;
    [SerializeField] private GameObject checkmark;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        toggle = GetComponent<Toggle>();
        checkmark.SetActive(false); //チェックマークを非表示に
        toggle.onValueChanged.AddListener(OnToggleValueChanged); //Toggleの値が変更された時のイベントリスナーを追加
        
    }

    void OnToggleValueChanged(bool isOn)
    {
        if (isOn)
        {
            checkmark.SetActive(true); //チェックマークを表示
        }
        else
        {
            checkmark.SetActive(false); //チェックマークを非表示
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
