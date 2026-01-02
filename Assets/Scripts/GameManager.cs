using UnityEngine;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    private int score;
    public Text scoreText;
    public GameObject playButton;
    public GameObject game;
    public GameObject over;
    public Player player;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        Pause();
    }

    public void Play(){
        score = 0;
        scoreText.text = score.ToString();
        playButton.SetActive(false);
        game.SetActive(false);
        over.SetActive(false);

        Time.timeScale = 1f;
        player.enabled = true;

        Pipes[] pipes = FindObjectsOfType<Pipes>();

        for ( int i= 0; i< pipes.Length; i++)
        {
            Destroy (pipes [i].gameObject);
        }
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        player.enabled = false;
    }
    public void GameOver()
    {
        Debug.Log("Game Over");
        game.SetActive(true);
        over.SetActive(true);
        playButton.SetActive(true);

        Pause();
    }
    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString();
    }


}
