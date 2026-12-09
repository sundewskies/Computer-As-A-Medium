using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D whatDidIHit)
    {
        if (whatDidIHit.CompareTag("Player"))
        {
            whatDidIHit.GetComponent<PlayerController>().LoseALife();

            Destroy(gameObject);
        }
    }

            
            
            
            // Start is called before the first frame update
void Start()
            {

            }

            // Update is called once per frame
            void Update()
            {

            }
        }
  
