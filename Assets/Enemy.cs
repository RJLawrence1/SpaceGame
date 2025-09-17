using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] float moveSpeed = 1f;
    [SerializeField] Transform Spaceship;
    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, Spaceship.transform.position, moveSpeed * Time.deltaTime);

        if (transform.position == Spaceship.transform.position)
        {
            Destroy(Spaceship.gameObject);
        }
    }
}