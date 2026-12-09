using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyThree : MonoBehaviour
{
    public GameObject explosionPrefab;
    public GameObject bulletPrefab;
    private GameObject player;
    private GameManager gameManager;
    private int lives = 2;
    private bool cooldown = false;
    private bool invincible = false;
    private bool firing = false;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        player = GameObject.Find("Player(Clone)");
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }
    private void OnTriggerEnter2D(Collider2D whatDidIHit)
    {
        if (whatDidIHit.tag == "Player")
        {
            whatDidIHit.GetComponent<PlayerController>().LoseALife();
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            gameManager.PlaySound(5);
            Destroy(this.gameObject);
        }
        else if (whatDidIHit.tag == "Weapons")
        {
            if (invincible)
            {
                return;
            }
            lives--;
            if (lives <= 0)
            {
                Destroy(whatDidIHit.gameObject);
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                gameManager.PlaySound(5);
                gameManager.AddScore(8);
                Destroy(this.gameObject);
            }
            else
            {
                FireBullets(1);
                invincible = true;
                StartCoroutine(InvincibleOff());
                GetComponent<SpriteRenderer>().color =
                                new Color(1, 1, 1, 0.4f);
            }
        }
    }

    IEnumerator InvincibleOff()
    {
        yield return new WaitForSeconds(3f);
        invincible = false;
        GetComponent<SpriteRenderer>().color = Color.white;
        gameManager.PlaySound(2);

    }

    void Movement()
    {
        if (player)
        {
            if (transform.position.y > (0.7 * gameManager.verticalScreenSize))
            {
                transform.Translate(new Vector3(0, 5, 0) * Time.deltaTime);
            }
            if (transform.position.x > player.transform.position.x && !firing)
            {
                transform.Translate(new Vector3(-5, 0, 0) * Time.deltaTime);
            }
            if (transform.position.x < player.transform.position.x && !firing)
            {
                transform.Translate(new Vector3(5, 0, 0) * Time.deltaTime);
            }
            if (transform.position.x > (player.transform.position.x - 0.5) && transform.position.x < (player.transform.position.x + 0.5) && !cooldown)
            {
                firing = true;
                StartCoroutine(Shooting());
            }
        }
        else
        {
            transform.Translate(new Vector3(0, -5, 0) * Time.deltaTime);
        }
    }

    IEnumerator Shooting()
    {
        FireBullets(1);
        cooldown = true;
        StartCoroutine(Cooldown());
        yield return new WaitForSeconds(0.5f);
        firing = false;
    }
    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(1.5f);
        cooldown = false;
    }

    void FireBullets(int times)
    {
        for (int i = 0; i < times; i++)
        {
            gameManager.PlaySound(3);
            Instantiate(bulletPrefab, transform.position + new Vector3(-0.5f, -0.5f, 0), Quaternion.Euler(0, 0, -45));
            Instantiate(bulletPrefab, transform.position + new Vector3(0, -0.5f, 0), Quaternion.identity);
            Instantiate(bulletPrefab, transform.position + new Vector3(0.5f, -0.5f, 0), Quaternion.Euler(0, 0, 45));
        }
    }
}
