using UnityEngine;

public class movement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3.5f;

    private void Update()
    {
        Movement();
    }

    private void Movement()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");

        Vector3 direction = new Vector3(horizontal, 0f, 0f);


        transform.Translate(direction * (moveSpeed * Time.deltaTime), Space.World);
    }
}