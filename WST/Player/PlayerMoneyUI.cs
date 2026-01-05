using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMoneyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneytext;
    [SerializeField] private GameObject[] objects;

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "StartScene")
        {
            foreach (GameObject obj in objects)
            {
                obj.SetActive(false);
            }
        }
    }

    private void Update()
    {
        moneytext.text = $"Gold : {MoneyManager.Instance.Money}";
    }
}
