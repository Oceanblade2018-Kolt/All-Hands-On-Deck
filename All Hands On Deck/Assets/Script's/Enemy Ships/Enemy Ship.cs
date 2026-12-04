using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EnemyShip : MonoBehaviour
{

    public float health = 3f;
    public float maxHealth = 3f;

    public GameObject HB;

    public GameObject[] EAO;

    [SerializeField] public Transform healthBar;
    public Vector3 _healthBarOriginalScale;


    private void Awake()
    {
        _healthBarOriginalScale = healthBar.localScale;
    }
    void Start()
    {
        EAO = GameObject.FindGameObjectsWithTag("Enemy Attack Outline");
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
                        if (enemy != null)
                        {
                            TakeDamage();
                            //health -= 1;
                            Debug.Log("Enemy Clicked");
                            DeactivateEAO();
                        }

                    }
                }



            }




            Debug.Log("health");
        }
        else
        {
            Destroy(gameObject);
        }


    }

    private void DeactivateEAO()
    {
        foreach (GameObject obj in EAO)
        {
            obj.SetActive(false);
        }
    }

    public void Attack()
    {
        Debug.Log("Right Click Works ?");
        foreach (GameObject obj in EAO)
        {
            obj.SetActive(true);
            Debug.Log("Right Button Clicked");
        }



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
