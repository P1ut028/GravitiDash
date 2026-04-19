using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private float speed;

    public void Init(float moveSpeed)
    {
        speed = moveSpeed;
    }

    void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;
        transform.Translate(Vector3.left * speed * Time.deltaTime);
        if (transform.position.x < -10f)
            Destroy(gameObject);
    }
}