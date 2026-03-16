using UnityEngine;

public class PlayerPowerUp : MonoBehaviour
{
    public bool canDash = false;

    public void ActivatePower(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.Dash:
                UnlockDash();
                break;
        }
    }

    void UnlockDash()
    {
        canDash = true;
        Debug.Log("Dash Unlocked!");
    }
}