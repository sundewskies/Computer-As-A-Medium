using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;




public class GameManager : MonoBehaviour
{

    public GameObject powerupPrefab;
    public GameObject playerPrefab;
    public GameObject enemyOnePrefab;
    public GameObject enemyTwoPrefab;
    public GameObject enemyThreePrefab;
    public GameObject cloudPrefab;
    public GameObject gameOverText;
    public GameObject restartText;
    public GameObject coinPrefab;
    public GameObject ShieldPrefab;

    public AudioClip powerupSound;
    public AudioClip powerdownSound;
    public AudioClip shootingSound;
    public AudioClip coinSound;
    public AudioClip explosionSound;
    public GameObject audioPlayer;

    public TextMeshProUGUI livesText;
    public TextMeshProUGUI ScoreText;
    public TextMeshProUGUI powerupText;

//ADDED HIGHSCORE STUFF & RESET BUTTON 
 public TextMeshProUGUI HighScoreText;
    private int highScore;




    public float horizontalScreenSize;
    public float verticalScreenSize;

    public int score = 0;
    public int cloudMove;

    private bool gameOver;



    // Start is called before the first frame update
    void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);

        HighScoreText.text = "High Score: " + highScore;


        horizontalScreenSize = 10f;
        verticalScreenSize = 6.5f;
        score = 0;
        cloudMove = 1;
        gameOver = false;
        Instantiate(playerPrefab, transform.position, Quaternion.identity);
        CreateSky();
        InvokeRepeating("CreateEnemy", 1, 2);
        InvokeRepeating("CreateEnemyTwo", 5, 3);
        InvokeRepeating("CreateEnemyThree", 10, 5);
        InvokeRepeating("CreateCoin", 5, Random.Range(0.2f, 3.5f));
        StartCoroutine(SpawnPowerup());
        powerupText.text = "No powerups yet!";

        restartText.SetActive(false);






    }
    // Update is called once per frame
    void Update()
    {

    }
    void CreatePowerup()
    {
        Instantiate(powerupPrefab,
            new Vector3(Random.Range(-horizontalScreenSize * 0.8f,
            horizontalScreenSize * 0.8f), verticalScreenSize, 0),
            Quaternion.identity);
    }
    IEnumerator SpawnPowerup()
    {
        float spawnTime = Random.Range(3, 5);
        yield return new WaitForSeconds(spawnTime);
        CreatePowerup();
        StartCoroutine(SpawnPowerup());
    }

    void CreateEnemy()
    {
        Instantiate(enemyOnePrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f, verticalScreenSize, 0), Quaternion.Euler(180, 0, 0));
    }
    void CreateEnemyTwo()
    {
        Instantiate(enemyTwoPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f, verticalScreenSize, 0), Quaternion.Euler(180, 0, 0));
    }
    void CreateEnemyThree()
    {
        if (GameObject.Find("EnemyThree(Clone)") == null)
        {
            Instantiate(enemyThreePrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f, verticalScreenSize, 0), Quaternion.Euler(180, 0, 0));
        }
    }

    void CreateCoin()
    {
        Instantiate(coinPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f, verticalScreenSize, 0), Quaternion.Euler(180, 0, 0));
    }

    void CreateSky()
    {
        for (int i = 0; i < 60; i++)
        {
            Instantiate(cloudPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize), Random.Range(-verticalScreenSize, verticalScreenSize), 0), Quaternion.identity);
        }
    }

    public void ManagePowerupText(int powerupType)
    {
        switch (powerupType)
        {
            case 1:
                powerupText.text = "Speed!";
                break;
            case 2:
                powerupText.text = "Double Weapon!";
                break;
            case 3:
                powerupText.text = "Triple Weapon!";
                break;
            case 4:
                powerupText.text = "Shield!";
                break;
            default:
                powerupText.text = "No powerups yet!";
                break;

        }
    }

    public void PlaySound(int whichSound)
    {
        switch (whichSound)
        {
            case 1:
                audioPlayer.GetComponent<AudioSource>().PlayOneShot(powerupSound);
                break;
            case 2:
                audioPlayer.GetComponent<AudioSource>().PlayOneShot(powerdownSound);
                break;
            case 3:
                audioPlayer.GetComponent<AudioSource>().PlayOneShot(shootingSound);
                break;
            case 4:
                audioPlayer.GetComponent<AudioSource>().PlayOneShot(coinSound);
                break;
            case 5:
                audioPlayer.GetComponent<AudioSource>().PlayOneShot(explosionSound);
                break;
        }
    }

    public void AddScore(int earnedScore)
    {
        score += earnedScore;
        Debug.Log("Score: " + score);
        ScoreText.text = "Score: " + score;
        // Check if current score beats the high score
        if (score > highScore)

            highScore = score;

        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();

        HighScoreText.text = "High Score: " + highScore;

    }

    public void ChangeLivesText (int currentLives)
    {
        livesText.text = "Lives: " + currentLives;
    }

    public void GameOver()
    {
        gameOverText.SetActive(true);
        restartText.SetActive(true);
        gameOver = true;
        CancelInvoke();
        cloudMove = 0;

    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
