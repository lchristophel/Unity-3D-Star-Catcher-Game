using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] private float speed = 6f;
    [SerializeField] private transform star;
    [SerializeField] private float fallSpeed = 3f;
    [SerializeField] private float speedUp = 0.5f;
    [SerializeField] private float lives = 5f;
    private float score = 0f;

    void Start()
    {
        ResetStar();
    }

    void Update()
    {
        float XStarPosition = transform.position.x;

        if (Input.GetKey(KeyCode.RightArrow))
        {
            XStarPosition += speed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            XStarPosition -= speed * Time.deltaTime;
        }
        // Si Foncion mathématique Clamp pour limiter la position de l'étoile entre -4 et 4
        XStarPosition = Mathf.Clamp(XStarPosition, -4f, 4f);
        // Alors obligation de mettre à jour la position de l'étoile avec la nouvelle position X
        transform.position = new Vector3(XStarPosition, star.position.y, star.position.z);

        star.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (Vector3.Distance(transform.position, star.position) < 0.5f)
        {
            score++;
            Debug.Log("Score: " + score);
            fallSpeed += speedUp;
            ResetStar();
        }
        else if (star.position.y <= 0f)
        {
            lives--;
            Debug.Log("Lives: " + lives);
            ResetStar();
        }

        if (lives == 0)
        {
            enabled = false;
            Debug.Log("Game Over");
        }
    }

    void ResetStar()
    {
        star.position = new Vector3(Random.Range(-4f, 4f), star.position.y, star.position.z);
    }
}
