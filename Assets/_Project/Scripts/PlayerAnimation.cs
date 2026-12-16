using UnityEngine;

// Передаёт аниматору, куда смотрит и идёт ли игрок.
// Анимации есть для "вниз", "вверх" и "вправо"; влево — это "вправо", отражённое через flipX.
public class PlayerAnimation : MonoBehaviour
{
    private PlayerController controller;
    private Animator animator;
    private SpriteRenderer sprite;

    private void Awake()
    {
        controller = GetComponent<PlayerController>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        Vector2 dir = controller.FacingDirection;

        // MoveX без знака: аниматору всё равно, лево или право.
        animator.SetFloat("MoveX", Mathf.Abs(dir.x));
        animator.SetFloat("MoveY", dir.y);
        animator.SetBool("IsMoving", controller.IsMoving);

        // Смотрим влево — отражаем картинку.
        if (dir.x < -0.1f) { sprite.flipX = true; }
        else if (dir.x > 0.1f) { sprite.flipX = false; }
    }
}
