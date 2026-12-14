using UnityEngine;

public class Walk : IState
{
    int speed;
    PlayerController player;

    public Walk(PlayerController player)
    {
        this.player = player;
    }
    public void Enter()
    {
        speed = 15 + player.Speed;
        player.animator.SetBool("Idle", false);
        player.animator.SetBool("Move", true);
    }

    public void Exit()
    {
        player.animator.SetBool("Move", false);
    }

    public void UpdateState()
    {
        player.movement.x = Input.GetAxisRaw("Horizontal");
        player.movement.y = Input.GetAxisRaw("Vertical");

        if (player.movement.x < 0) player.LeftOrRight(true);
        else if (player.movement.x > 0) player.LeftOrRight(false);

        player.rb.MovePosition(player.rb.position + player.movement * speed * Time.deltaTime);
        if (player.movement.x == 0 && player.movement.y == 0)
        {
            player.stateMachine.ChangeState(player.stateMachine.IdleState);
        }
        //if (Input.GetKeyDown(KeyCode.E)) player.stateMachine.ChangeState(player.stateMachine.ShootState);
        if (player.hurted == true) player.stateMachine.ChangeState(player.stateMachine.HurtState);
        if (player.Contact.CurrentHealth <= 0) player.stateMachine.ChangeState(player.stateMachine.DieState);
    }
}
