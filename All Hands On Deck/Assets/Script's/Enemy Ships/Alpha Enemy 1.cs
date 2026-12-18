using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AlphaEnemy1 : MonoBehaviour
{
    EnemyShip enemyShip;
    public float health1 = 3f;
    public float maxHealth1 = 3f;

    ShipController player;

    //public GameObject HB;

    public GameObject[] EAO1;

    public bool alphaBool = false;

    [SerializeField] public Transform healthBar1;
    public Vector3 _healthBarOriginalScale1;

    public static System.Random AttackingRND = new System.Random();
    public static System.Random MovingRND = new System.Random();

    public int AttackingInt;
    public int MovingInt;


    private void Awake()
    {
        _healthBarOriginalScale1 = healthBar1.localScale;
    }
    void Start()
    {
        //EAO1 = GameObject.Find("");
        //enemyShip.DeactivateEAO();
        //GameObject p =
        EAO1 = GameObject.FindGameObjectsWithTag("Enemy Attack Outline");
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<ShipController>();
        enemyShip = GameObject.Find("Enemy Ship").GetComponent<EnemyShip>();

        Initialize1();

    }

    void Update()
    {
        if (health1 > 0)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

                foreach (GameObject obj in EAO1)
                {
                    //
                    if (hit.collider != null && hit.collider.gameObject == obj)
                    {
                        AlphaEnemy1 enemy = obj.GetComponentInParent<AlphaEnemy1>();
                        if (enemy != null)
                        {
                            alphaBool = true;
                            TakeDamage1();
                            //health -= 1;
                            Debug.Log("Enemy Clicked");
                            //if (enemyShip != null)
                            //{
                            /*foreach (GameObject obj in enemyShip.EAO)
                            {
                                Debug.Log("DisableNativeShip");
                                obj.SetActive(false);
                            }*/
                            //}
                            DeactivateEAO1();
                            if (player != null)
                            {
                                player.PlayerCanAttack = false;
                            }
                        }

                    }
                }
                //



            }


            if (player != null)
            {
                if (!player.PlayerCanAttack)
                {
                    AlphaAttackPlayer();
                    player.PlayerCanAttack = true;
                }
            }



            Debug.Log("health");

        }
        else
        {
            Destroy(gameObject);
        }


    }

    private void DeactivateEAO1()
    {
        foreach (GameObject obj in EAO1)
        {
            obj.SetActive(false);
        }

    }

    /*public void Attack1()
    {
    Debug.Log("Right Click Works ?");
    foreach (GameObject obj in EAO1)
    {
    obj.SetActive(true);
    Debug.Log("Right Button Clicked");
    }




    }*/


    public void TakeDamage1(/*float damage*/)
    {
        //if (_hasBeenCounted) return;
        Debug.Log("TakeDamage1");
        health1 -= 1;
        health1 = Math.Max(health1, 0);
        UpdateHealthBar1();

        if (health1 <= 0)
        {
            //_hasBeenCounted = true;
            //OnEnemyDestroyed?.Invoke(this);
            gameObject.SetActive(false);
        }
    }

    private void UpdateHealthBar1()
    {
        float healthPercent = health1 / maxHealth1;
        Vector3 scale = _healthBarOriginalScale1;
        scale.x = _healthBarOriginalScale1.x * healthPercent;
        healthBar1.localScale = scale;
    }

    public void Initialize1(/*float healthMultiplier*/)
    {
        //_hasBeenCounted = false;
        //_maxLives = data.lives * healthMultiplier;
        health1 = maxHealth1;
        UpdateHealthBar1();
    }

    public void test1(float test)
    {
        UpdateHealthBar1();
    }

    public void AlphaAttackPlayer()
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
}