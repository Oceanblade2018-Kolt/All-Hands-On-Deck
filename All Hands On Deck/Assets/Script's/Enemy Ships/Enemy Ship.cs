using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EnemyShip : MonoBehaviour
{

    ShipController player;

    AlphaEnemy1 alpha1;

    public float health = 3f;
    public float maxHealth = 3f;

    public bool enemyMoved = false;

    public bool EnemyCanAttack = false;

    public GameObject HB;

    public GameObject[] EAO;

    [SerializeField] public Transform healthBar;
    public Vector3 _healthBarOriginalScale;

    public static System.Random AttackingRND = new System.Random();
    public static System.Random MovingRND = new System.Random();

    public int AttackingInt;
    public int MovingInt;

    private void Awake()
    {
        _healthBarOriginalScale = healthBar.localScale;
    }
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<ShipController>();
        EAO = GameObject.FindGameObjectsWithTag("Enemy Attack Outline");
        //alpha1.healthBar1 = gameObject.transform.Find("Health_bar1");
        DeactivateEAO();

        //GameObject p =

        Initialize();

    }

    void Update()
    {
        if (health > 0)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

                foreach (GameObject obj in EAO)
                {
                    if (hit.collider != null && hit.collider.gameObject == obj)
                    {
                        EnemyShip enemy = obj.GetComponentInParent<EnemyShip>();
                        //AlphaEnemy1 ae1 = obj.GetComponentInParent<AlphaEnemy1>();
                        if (enemy != null)
                        {
                            TakeDamage();
                            //health -= 1;
                            Debug.Log("Enemy Clicked");
                            DeactivateEAO();
                            if (player != null)
                            {
                                player.PlayerCanAttack = false;
                            }
                        }
                        if (alpha1 != null)
                        {
                            //alpha1.health1--;
                            alpha1.TakeDamage1();
                            //DeactivateEAO();
                            Debug.Log("Alpha Enemy 1 was clicked");
                            if (player != null)
                            {
                                player.PlayerCanAttack = false;
                            }
                        }

                    }
                    /*else
                    {
                    DeactivateEAO();
                    if (alpha1 != null)
                    alpha1.alphaBool = false;
                    }*/
                    //
                }

                //player.health -= 2f;

            }
            //player.health -= 2;
            if (EnemyCanAttack)
            {
                AttackPlayer();
                EnemyCanAttack = false;
                player.PlayerCanAttack = true;
            }
            if (player != null)
            {
                if (!player.PlayerCanAttack)
                {
                    AttackPlayer();
                    player.PlayerCanAttack = true;
                }
            }



            //Debug.Log("health");
        }
        else
        {
            Destroy(gameObject);
        }


    }

    public void AttackPlayer()
    {
        AttackingInt = AttackingRND.Next(0, 2);
        //Debug.Log("Random Number: " +  AttackingInt);
        if (AttackingInt == 0)
        {
            MovingInt = MovingRND.Next(0, 4);
            Debug.Log(MovingInt);
            if (MovingInt == 0)
            {
                this.transform.localPosition += new Vector3(0f, 1f, 0f);
                Debug.Log("Down");

            }
            else if (MovingInt == 1)
            {
                this.transform.localPosition -= new Vector3(0f, 1f, 0f);
                Debug.Log("Up");
            }
            else if (MovingInt == 2)
            {
                this.transform.localPosition += new Vector3(1f, 0f, 0f);
            }
            else if (MovingInt == 3)
            {
                this.transform.localPosition -= new Vector3(1f, 0f, 0f);
            }


        }
        if (AttackingInt == 1)
        {
            player.health -= 1f;
        }

    }

    public void DeactivateEAO()
    {
        foreach (GameObject obj in EAO)
        {
            obj.SetActive(false);
        }
        /*foreach (GameObject obj in alpha1.EAO1)
        {
        obj.SetActive(false);
        }*/
    }

    public void Attack()
    {
        Debug.Log("Right Click Works ?");
        foreach (GameObject obj in EAO)
        {
            obj.SetActive(true);
            Debug.Log("Right Button Clicked");
        }
        /*foreach (GameObject obj in alpha1.EAO1)
        {
        obj.SetActive(true);
        }*/



        /*foreach (GameObject obj in EnemysAttackOutline)
        {
        obj.SetActive(false);
        }*/
    }


    public void TakeDamage(/*float damage*/)
    {
        //if (_hasBeenCounted) return;

        health -= 1;
        health = Math.Max(health, 0);
        UpdateHealthBar();

        if (health <= 0)
        {
            //_hasBeenCounted = true;
            //OnEnemyDestroyed?.Invoke(this);
            gameObject.SetActive(false);
        }
    }

    private void UpdateHealthBar()
    {
        float healthPercent = health / maxHealth;
        Vector3 scale = _healthBarOriginalScale;
        scale.x = _healthBarOriginalScale.x * healthPercent;
        healthBar.localScale = scale;
    }

    public void Initialize(/*float healthMultiplier*/) 
    {
        //_hasBeenCounted = false;
        //_maxLives = data.lives * healthMultiplier;
        health = maxHealth;
        UpdateHealthBar();
    }

    public void test(float test)
    {
        UpdateHealthBar();
    }

}