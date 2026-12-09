using UnityEngine;
using UnityEngine.InputSystem;

public class SabotageAbility : AbilitySuperclass
{
    protected override void ApplyAbilityEffect()
    {
        PlayerInput player1 = PlayerInput.GetPlayerByIndex(0);
        PlayerInput player2 = PlayerInput.GetPlayerByIndex(1);

        if (player1 == null || player2 == null)
        {
            return;
        }

        if (affectedPlayer == player1.gameObject)
        {
            // Apply sabotage effect to player2
            affectedPlayer = player2.gameObject;

            PlayerMovement playerMovement = affectedPlayer.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.Sabotage();
            }
        }
        else if (affectedPlayer == player2.gameObject)
        {
            // Apply sabotage effect to player1
            affectedPlayer = player1.gameObject;

            PlayerMovement playerMovement = affectedPlayer.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.Sabotage();
            }
        }
    }
}
