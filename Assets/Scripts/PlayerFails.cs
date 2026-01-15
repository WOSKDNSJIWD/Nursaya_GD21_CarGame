using UnityEngine;
using UnityEngine.SceneManagement;


public class PlayerFails : MonoBehaviour
{
    [SerializeField] private GameObject GameOverScreen; //экран поражения

    private bool isGameOver = false;




    private void OnCollisionEnter(Collision collision)
    {
        // Проверяем, с чем столкнулись
        if (collision.gameObject.CompareTag("Enemy") && !isGameOver)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        isGameOver = true;

        // Останавливаем время (чтобы игра "замерла")
        Time.timeScale = 0f;

        // Показываем экран поражения
        if (GameOverScreen != null)
            GameOverScreen.SetActive(true);
        Debug.Log("Game Over! You collided with an enemy.");


    }

    // Update is called once per frame
    public void RestartGame()
    {
        
        Time.timeScale = 1f; // возвращаем время
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
