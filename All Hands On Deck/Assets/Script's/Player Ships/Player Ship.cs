using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System;

public class ShipController : MonoBehaviour
{

    GMT gm;
    public GameObject TopMoveUI;
    public GameObject BottomMoveUI;
    public GameObject LeftMoveUI;
    public GameObject RightMoveUI;



    public GameObject TopDetect;
    public GameObject BottomDetect;
    public GameObject LeftDetect;
    public GameObject RightDetect;

    public GameObject[] AllMoveUI;

    public GameObject[] detectionOverlay;

    public Button move;

    public TopMoveDetector topMoveDetection;
    public BottomMoveDetector bottomDetection;
    public LeftMoveDetector leftMoveDetection;
    public RightMoveDetector rightMoveDetection;

    public float health = 3f;
    public float maxHealth = 3f;

    public GameObject[] EnemysAttackOutline;

    EnemyShip enemy;

    public Transform healthLocation;

    public Camera camera;

    public Canvas canvas;

    private RectTransform rectTransform;

    //GameObject MoveDetector;

    private bool shipClicked = false;

    public bool moved = false;

    public bool PlayerCanAttack = true;

    public Vector3 _healthBarOriginalScale;

    [SerializeField] public Transform healthBar;

    private void Awake()
    {
        _healthBarOriginalScale = healthBar.localScale;
    }

    void Start()
    {
        detectionOverlay = GameObject.FindGameObjectsWithTag("Move Spaces");
        EnemysAttackOutline = GameObject.FindGameObjectsWithTag("Enemy Attack Outline");
        gm = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GMT>();
        DeactivateAllMoveUI();
        //DeactivateAllAttackUI();

        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (health <= 0f) //player health/death
        {
            if (gm != null)
            {
                gm.playerCount--; // ("GMT") has to be the name of the game object //update this in playerController
            }
            Destroy(gameObject);
        }
        UpdatePlayerHealthBar();
        //EnemysAttackOutline = GameObject.FindGameObjectsWithTag("Enemy Attack Outline");

        /*if (topMoveDetection.TopDetected)
        {
            Debug.Log("TopDetectWorking");
        }*/
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

            //Debug.Log(hit.collider.gameObject);
            /*if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                shipClicked = !shipClicked;

                if (topMoveDetection.TopDetected)
                    TopMoveUI.SetActive(shipClicked);
                else
                    TopMoveUI.SetActive(false);

                if (bottomDetection.BottomDetected)
                    BottomMoveUI.SetActive(shipClicked);
                else
                    BottomMoveUI.SetActive(false);

                if (leftMoveDetection.LeftDetected)
                    LeftMoveUI.SetActive(shipClicked);
                else
                    LeftMoveUI.SetActive(false);

                if (rightMoveDetection.RightDetected)
                    RightMoveUI.SetActive(shipClicked);
                else
                    RightMoveUI.SetActive(false);


            }*/
            if (hit.collider != null && hit.collider.gameObject == LeftMoveUI)
            {
                this.transform.position = LeftMoveUI.transform.position;
                DeactivateAllMoveUI();
                Debug.Log("Left Move UI Clicked");
                PlayerCanAttack = false;
            }
            if (hit.collider != null && hit.collider.gameObject == RightMoveUI)
            {
                this.transform.position = RightMoveUI.transform.position;
                DeactivateAllMoveUI();
                Debug.Log("Right Move UI Clicked");
                PlayerCanAttack = false;
            }
            if (hit.collider != null && hit.collider.gameObject == TopMoveUI)
            {
                this.transform.position = TopMoveUI.transform.position;
                DeactivateAllMoveUI();
                Debug.Log("Top Move UI Clicked");
                PlayerCanAttack = false;
            }
            if (hit.collider != null && hit.collider.gameObject == BottomMoveUI)
            {
                this.transform.position = BottomMoveUI.transform.position;
                DeactivateAllMoveUI();
                Debug.Log("Bottom Move UI Clicked");
                PlayerCanAttack = false;
            }
            /*foreach (GameObject obj in EnemysAttackOutline)
            {
                if (hit.collider != null && hit.collider.gameObject == obj)
                {
                    EnemyShip enemy = obj.GetComponentInParent<EnemyShip>();
                    if (enemy != null)
                    {
                        enemy.health -= 1;
                        Debug.Log("Enemy Clicked");
                        DeactivateAllAttackUI();
                    }

                }
            }*/
        }


    }

    private void DeactivateAllMoveUI()
    {
        foreach (GameObject moveUI in AllMoveUI)
        {
            moveUI.SetActive(false);
        }
        foreach (GameObject detect in detectionOverlay)
        {
            detect.SetActive(true);
        }
    }

    public void Move()
    {
        if (PlayerCanAttack)
        {
            Debug.Log("Button First Check Passes");
            /*if (topMoveDetection.TopDetected)
            {
                Debug.Log("Button ");
            }*/
            /*if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);*/

                /*Vector2 detect = TopDetect.transform.position;
                RaycastHit2D detection = Physics2D.Raycast(detect, Vector2.right, 1f, detectLayer);

                if(detection.collider != null)
                {
                    Debug.Log("Ray Detected");
                }*/

                //if (hit.collider != null && hit.collider.gameObject == gameObject)
                //{
            shipClicked = !shipClicked;
            Debug.Log("First Change:" + shipClicked);
            foreach (GameObject detect in detectionOverlay)
            {
                detect.SetActive(true);
            }

            if (topMoveDetection.TopDetected)
                TopMoveUI.SetActive(shipClicked);
            else
                TopMoveUI.SetActive(false);

            if (bottomDetection.BottomDetected)
                BottomMoveUI.SetActive(shipClicked);
            else
                BottomMoveUI.SetActive(false);

            if (leftMoveDetection.LeftDetected)
                LeftMoveUI.SetActive(shipClicked);
            else
                LeftMoveUI.SetActive(false);

            if (rightMoveDetection.RightDetected)
                RightMoveUI.SetActive(shipClicked);
            else
                RightMoveUI.SetActive(false);
            shipClicked = !shipClicked;
            Debug.Log("Second Change:" + shipClicked);
            foreach (GameObject detect in detectionOverlay)
            {
                detect.SetActive(false);
            }



        }

    }
    public void Attack()
    {
        if (PlayerCanAttack)
        {

            foreach (GameObject obj in EnemysAttackOutline)
            {
                obj.SetActive(true);
                Debug.Log("Right Button Clicked");
            }
            
        }



        /*foreach (GameObject obj in EnemysAttackOutline)
        {
            obj.SetActive(false);
        }*/
    }

    /*private void DeactivateAllAttackUI()
    {
        foreach (GameObject obj in EnemysAttackOutline)
        {
            obj.SetActive(false);
        }
    }*/

    public void PlayerTakeDamage(/*float damage*/)
    {
        //if (_hasBeenCounted) return;

        health -= 1;
        health = Math.Max(health, 0);
        UpdatePlayerHealthBar();

        if (health <= 0)
        {
            //_hasBeenCounted = true;
            //OnEnemyDestroyed?.Invoke(this);
            gameObject.SetActive(false);
        }
    }

    private void UpdatePlayerHealthBar()
    {
        float healthPercent = health / maxHealth;
        Vector3 scale = _healthBarOriginalScale;
        scale.x = _healthBarOriginalScale.x * healthPercent;
        healthBar.localScale = scale;
    }

    public void InitializePlayer(/*float healthMultiplier*/)
    {
        //_hasBeenCounted = false;
        //_maxLives = data.lives * healthMultiplier;
        health = maxHealth;
        UpdatePlayerHealthBar();
    }

}