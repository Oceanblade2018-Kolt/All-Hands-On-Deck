using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EnemyShip : MonoBehaviour
{

    public float health = 3f;
    public float maxHealth = 3f;

    public GameObject healthBar;

    public GameObject[] EAO;


    void Start()
    {
        EAO = GameObject.FindGameObjectsWithTag("Enemy Attack Outline");
        DeactivateEAO();

        //GameObject p = 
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
                            health -= 1;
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

    /*public void Attack()
    {

        foreach (GameObject obj in EAO)
        {
            obj.SetActive(true);
            Debug.Log("Right Button Clicked");
        }



        foreach (GameObject obj in EnemysAttackOutline)
        {
            obj.SetActive(false);
        }
    }*/

}
