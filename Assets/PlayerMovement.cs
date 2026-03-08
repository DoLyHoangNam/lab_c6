using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Animator anim;
    private SpriteRenderer sprite;
    // Sử dụng Hash để tối ưu hiệu năng theo yêu cầu Lab 8
    private int speedHash = Animator.StringToHash("Speed");

    void Start()
    {
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Lấy giá trị di chuyển (A/D hoặc mũi tên trái/phải)
        float move = Input.GetAxis("Horizontal");

        // Cập nhật tham số Speed trong Animator
        anim.SetFloat(speedHash, Mathf.Abs(move));

        // Tự động xoay mặt nhân vật dựa trên hướng đi
        if (move > 0) sprite.flipX = false;
        else if (move < 0) sprite.flipX = true;
    }
}