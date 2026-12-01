using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ShopTest : MonoBehaviour
{

    public GameObject ShopMenu;

    public Image coin;

    public bool Shopping = false;

    void Start()
    {
        if (SceneManager.GetActiveScene().buildIndex != 0)
        {
            ShopMenu.SetActive(false);
        }
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().buildIndex != 0)
        {
            if (Shopping)
            {
                ShopMenu.SetActive(true);
            }
            else
            {
                ShopMenu.SetActive(false);
            }
        }
    }

    public void Shoppe()
    {
        Shopping = !Shopping;

        if (Shopping)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }

        ShopMenu.SetActive(Shopping);
    }
}