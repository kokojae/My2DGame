using UnityEngine;

public class JumpState : IState
{
    private PlayerController playerController;

    public JumpState(PlayerController _playerController)
    {
        playerController = _playerController;
    }

    public void OnEnter()
    {
        Debug.Log("JumpState::OnEnter()");
    }

    public void OnExit()
    {
        Debug.Log("JumpState::OnExit()");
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
        // Debug.Log("JumpState::Update()");
    }
}
