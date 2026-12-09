using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EnemyTwo : MonoBehaviour

{
   
   

    public GameObject explosionPrefab;

    private GameManager gameManager;

    private bool bounceFlag = false;

   
    //Bullet Prefab stuff for enemy
    public GameObject bulletPrefab;

    public float shootInterval = 1f;
    public float bulletSpeed = 2f;

    private float shootTimer = 0f;
    private Transform player;


    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
       //find the player to shoot at them 
        player = GameObject.FindGameObjectWithTag("Player").transform;


    }

    void Shoot()
    { //ALSO FOR THE ENEMY BULLET STUFF
        //enemy shoots towards player
        if (player == null)
            return;
      
        GameObject bullet = Instantiate(
            bulletPrefab,
            transform.position,
            Quaternion.identity
        );
        // Give the enemy bullet its own tag
        bullet.tag = "EnemyWeapons";
        bullet.AddComponent<EnemyBullet>();

        Vector2 direction = (player.position - transform.position).normalized;
        bullet.transform.right = direction;

        bullet.GetComponent<Rigidbody2D>().velocity = direction * bulletSpeed;

    }


    // Update is called once per frame
    void Update()
        //ALL OF THIS IS FOR THE ENEMY BULLET SHOOT STUFF
    {
        // ENEMY SHOOTING
        shootTimer += Time.deltaTime;

        if (shootTimer >= shootInterval)
        {
            Shoot();
            shootTimer = 0f;
        }


        // ENEMY MOVEMENT
        if (bounceFlag == false)
        {
            transform.Translate(new Vector3(3, 1, 0) * Time.deltaTime);
        }
        else
        {
            transform.Translate(new Vector3(-3, 1, 0) * Time.deltaTime);
        }


        // CHECK IF ENEMY HITS SCREEN EDGES
        if (transform.position.x >= gameManager.horizontalScreenSize ||
            transform.position.x <= -gameManager.horizontalScreenSize)
        {
            bounceFlag = !bounceFlag;
        }


        // DESTROY ENEMY IF IT LEAVES THE SCREEN
        if (transform.position.y <= -gameManager.verticalScreenSize * 1.25f ||
            transform.position.y >= gameManager.verticalScreenSize * 1.25f)
        {
            Destroy(gameObject);
        }
    }


    private void OnTriggerEnter2D(Collider2D whatDidIHit)
    {
        if (whatDidIHit.CompareTag("Player"))
        {
            whatDidIHit.GetComponent<PlayerController>().LoseALife();

            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            gameManager.PlaySound(5);

            Destroy(gameObject);
        }
        else if (whatDidIHit.CompareTag("Weapons"))
        {
            Destroy(whatDidIHit.gameObject);
          




            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            gameManager.PlaySound(5);
            gameManager.AddScore(5);

            Destroy(gameObject);
        }
    }
}
