using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public float minX = -7.5f;
    public float maxX = 7.5f;
    public float buttonStep = 2.0f;

    [Header("Collision Settings")]
    public float catchRadius = 1.1f;

    public event Action<int> OnCoinCaught;

    private GameDirector director;

    void Start()
    {
        Application.targetFrameRate = 60;
        director = FindFirstObjectByType<GameDirector>();
    }

    void Update()
    {
        if (director != null && director.IsGameOver)
        {
            return;
        }

        float inputX = Input.GetAxisRaw("Horizontal");
        if (Mathf.Abs(inputX) > 0.01f)
        {
            Move(inputX * moveSpeed * Time.deltaTime);
        }
    }

    public void LButtonDown()
    {
        if (director != null && director.IsGameOver)
        {
            return;
        }
        Move(-buttonStep);
    }

    public void RButtonDown()
    {
        if (director != null && director.IsGameOver)
        {
            return;
        }
        Move(buttonStep);
    }

    private void Move(float deltaX)
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + deltaX, minX, maxX);
        transform.position = pos;
    }

    public void CatchCoin(int value)
    {
        OnCoinCaught?.Invoke(value);

        if (director != null)
        {
            director.AddMoney(value);
        }
    }
}
