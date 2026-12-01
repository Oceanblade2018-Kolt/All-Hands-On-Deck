using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ShopTest : MonoBehaviour
{

    public GameObject ShopMenu;

    public Image coin;

    public bool Shoppe = false;

    void Start()
    {
        if (SceneManager.GetActiveScene().buildIndex != 0)
        {
            ShopMenu = GameObject.FindGameObjectWithTag("Pause");

            ShopMenu.SetActive(false);
        }
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().buildIndex != 0)
        {
            if (Shoppe)
            {
                ShopMenu.SetActive(true);
            }
            else
            {
                ShopMenu.SetActive(false);
            }
        }
    }

    public void Shopping()
    {
        Shoppe = !Shoppe;

        if (Shoppe)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }

        ShopMenu.SetActive(Shoppe);
    }
}