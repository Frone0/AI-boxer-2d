using UnityEngine;

public class SrikesCount : MonoBehaviour
{
    [SerializeField] RewardCounter rewardCounter;

    void Start()
    {
    }

    public void RightStrike(float FightForce)
    {
        rewardCounter.Hit(FightForce);
    }

    public void LeftStrike(float FightForce)
    {      
        rewardCounter.Hit(FightForce);
    }

}
