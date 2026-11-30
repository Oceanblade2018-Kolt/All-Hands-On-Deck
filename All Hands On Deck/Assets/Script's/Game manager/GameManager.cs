using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class TestGM : MonoBehaviour
{
    //public PlayerController player;

    public GameObject PauseMenu;

    public TextMeshProUGUI ammount;

    public Image coin;

    public bool paused = false;

    public Image enemyHealthBar;

    public EnemyShip enemy;

    //public bool enemiesGone = false;
    //public int enemyCount = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1;

        if (SceneManager.GetActiveScene().buildIndex != 0)
        {
            //player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
            enemy = GameObject.FindGameObjectWithTag("Enemy Ship").GetComponent<EnemyShip>();
            PauseMenu = GameObject.FindGameObjectWithTag("Pause");
            enemyHealthBar = GameObject.Find("Enemy Health Fill").GetComponent<Image>();

            PauseMenu.SetActive(false);

            //ammount = GameObject.Find("ammount").GetComponent<TextMeshProUGUI>();

            //coin = GameObject.Find("coin").GetComponent<Image>();

            //enemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //healthBar.fillAmount--;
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

            enemyHealthBar.fillAmount = (float)this.enemy.health / (float)this.enemy.maxHealth;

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
        //healthBar.fillAmount = (float)enemy.health/* / (float)enemy.maxHealth*/;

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