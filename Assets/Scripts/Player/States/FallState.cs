using UnityEngine;

public class FallState : IState
{
    private PlayerController playerController;

    public FallState(PlayerController _playerController)
    {
        playerController = _playerController;
    }

    public void OnEnter()
    {
        Debug.Log("FallState::OnEnter()");
    }

    public void OnExit()
    {
        Debug.Log("FallState::OnExit()");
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
        // Debug.Log("FallState::Update()");
    }
}
