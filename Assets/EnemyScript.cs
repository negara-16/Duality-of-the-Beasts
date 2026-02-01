using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Enemy_type
{
    Reproducible, firend, enemy, boos
};

public class EnemyScript : MonoBehaviour
{
    public Enemy_type type;

    public float Desrection_main = 0f;
    public float Desction_max = 22.5f;
    public float MoveSpeed = 3f; // سرعت حرکت

    public GameObject target; // هدف دشمن
    public game_maneger game_Maneger;

    private Vector2 originalPosition;

    void Start()
    {
        originalPosition = transform.position;
    }

    public bool GetSlice(float angle)
    {
        return angle >= Desrection_main && angle <= Desction_max;
    }

    private void Update()
    {
        if (target != null)
        {
            // محاسبه جهت به سمت هدف
            Vector2 direction = (target.transform.position - transform.position).normalized;

            // حرکت به سمت هدف
            transform.Translate(direction * MoveSpeed * Time.deltaTime);
        }
     
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Door"))
        {
            game_Maneger.LostOneLife();
            Destroy(gameObject);
        }
    }
}
