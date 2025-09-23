using UnityEngine;

public class MoveState : IState
{
    private PlayerController playerController;

    public MoveState(PlayerController _playerController)
    {
        playerController = _playerController;
    }

    public void OnEnter()
    {
        Debug.Log("MoveState::OnEnter()");
    }

    public void OnExit()
    {
        Debug.Log("MoveState::OnExit()");
    }

    public void FixedUpdate(float deltaTime)
    {
        if (playerController != null)
        {
            if (playerController.rb != null)
            {
                playerController.rb.linearVelocity = new Vector2(
                    playerController.moveInput.x * playerController.moveSpeed * deltaTime,
                    playerController.rb.linearVelocity.y
                 );
            }
        }
    }

    public void Update(float deltaTime)
    {
        // Debug.Log("MoveState::Update()");
    }
}
