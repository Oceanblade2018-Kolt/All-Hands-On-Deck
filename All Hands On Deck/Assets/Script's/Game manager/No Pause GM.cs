using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GM3 : MonoBehaviour
{
    //public PlayerController player;

    public PlayerInput PI;

    public Image enemyHealthBar;

    public EnemyShip enemy;

    //public bool enemiesGone = false;
    //public int enemyCount = 0;

    void Start()
    {

        if (SceneManager.GetActiveScene().buildIndex != 0)
        {
            //player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
            enemy = GameObject.FindGameObjectWithTag("Enemy Ship").GetComponent<EnemyShip>();
            //enemyHealthBar = GameObject.Find("Enemy Health Fill").GetComponent<Image>();
            PI = GetComponent<PlayerInput>();

            //enemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
        }
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().buildIndex != 0)
        {
            //enemyHealthBar.fillAmount = (float)enemy.health / (float)enemy.maxHealth;

            /*if (enemyCount <= 0)
            {
                enemiesGone = true;
            }*/

            /* 

            If you wanted to indicate some powerup in UI text do something like this
            if (player.jumpBoostActivated)
            {
                boostText.text = "Jump Boost Activated";

                healthBar.enabled = true;


            }
            else
            {
                boostText.text = "";
                healthBar.enabled = false;
            }

            */
        }
    }

    public void LoadLevel(int levelID)
    {
        if (levelID >= SceneManager.sceneCountInBuildSettings)
            Debug.Log("Scene ID too high: " + levelID);
        else
            SceneManager.LoadScene(levelID);
    }

    public void MainMenu()
    {
        LoadLevel(0);
    }

    public void Quit()
    {
        Application.Quit();
    }
}