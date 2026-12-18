using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GMT : MonoBehaviour
{
    //ShipController player;

    public GameObject PauseMenu;

    public PlayerInput PI;

    public bool paused = false;

    public Image enemyHealthBar;

    public EnemyShip enemy;

    public int enemyCount = 0;

    public int playerCount = 0; //player health/death

    void Start()
    {
        Time.timeScale = 1;

        if (SceneManager.GetActiveScene().buildIndex != 0)
        {
            //player = GameObject.FindGameObjectWithTag("Player").GetComponent<ShipController>();
            enemy = GameObject.FindGameObjectWithTag("Enemy Ship").GetComponent<EnemyShip>();
            PauseMenu = GameObject.FindGameObjectWithTag("Pause");
            //enemyHealthBar = GameObject.Find("Enemy Health Fill").GetComponent<Image>();
            PI = GetComponent<PlayerInput>();

            PauseMenu.SetActive(false);

            enemyCount = GameObject.FindGameObjectsWithTag("Enemy Ship").Length;

            playerCount = GameObject.FindGameObjectsWithTag("Player").Length; //player health/death
        }
    }

    void Update()
    {
        playerCount = GameObject.FindGameObjectsWithTag("Player").Length; //player health/death

        if (SceneManager.GetActiveScene().buildIndex != 0)
        {
            if (paused)
            {
                Time.timeScale = 0;

                PauseMenu.SetActive(true);
            }
            else
            {
                Time.timeScale = 1;

                PauseMenu.SetActive(false);
            }

            if (playerCount <= 0) //player health/death
            {
                LoadLevel(2);
            }

            //enemyHealthBar.fillAmount = (float)enemy.health / (float)enemy.maxHealth;

            if (enemyCount <= 0)
            {
                LoadLevel(3);
            }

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

    public void Pause()
    {
        paused = !paused;

        Cursor.visible = paused;

        if (paused)
        {
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1;
        }

        PauseMenu.SetActive(paused);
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