// Антипатерн: Управління через прапорці
public class BadBot
{
    bool isDead, seesPlayer, isAttacking;
    int hp;

    public void Update()
    {
        if (!isDead)
        {
            if (seesPlayer && !isAttacking && hp >= 20)
            {
                isAttacking = true;
            }
            else if (hp < 20 && seesPlayer)
            {
                isAttacking = false;
            }
        }
    }
}