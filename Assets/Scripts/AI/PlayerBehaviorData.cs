using System;
using UnityEngine;

[Serializable]

public class PlayerBehaviorData
{
    
    public int attackCount;
    public int defendCount;
    

    public int totalActions; 
    public float averageReactionTime;
    private float totalReactionTime;
    private int reactionSamples;
    public float lastAttackTimestamp = 0f;
    public bool attackedDuringBossDefend = false;


    public PlayerBehaviorData()
    {
        attackCount = 0;
        defendCount = 0;
        totalActions = 0;
        averageReactionTime = 0f;
        totalReactionTime = 0f;
        reactionSamples = 0;
       
    }
    

    public void RecordPlayerActionWeighted(string actionType, float weight)
    {

        int w = Mathf.Max(1, Mathf.RoundToInt(weight)); 
        
        switch (actionType)
        {
            case "Attack":
                attackCount += w;
                break;
            case "Defend":
                defendCount += w;
                break;
         
            default:
                Debug.LogWarning($"[PlayerBehaviorData] Unknown weighted action: {actionType}");
                break;
        }

        totalActions += w;
    } 



   
    public void RecordReactionTime(float elapsed)
    {
        if (elapsed < 0.3f) return;
        float delta = Mathf.Clamp(elapsed, 0f, 3f);
        totalReactionTime += delta;
        reactionSamples++;
        averageReactionTime = totalReactionTime / Mathf.Max(1, reactionSamples);
    }

    public void RecordAttack()
    {
        attackCount++;
        lastAttackTimestamp = Time.time;
        totalActions++;
    }

    public void RecordDefend()
    {
        defendCount++;
        totalActions++;
    }


    public int GetCombatSamples()
    {
        return Mathf.Max(1, attackCount + defendCount);
    }

    public float GetAttackShareCombat()
    {
        int total = GetCombatSamples();
        return (float)attackCount / total;
    }

    public float GetDefendShareCombat()
    {
        int total = GetCombatSamples();
        return (float)defendCount / total;
    }

    //felejtes
    public void DecayMemory(float decayFactor = 0.7f)
    {
        attackCount = Mathf.RoundToInt(attackCount * decayFactor);
        defendCount = Mathf.RoundToInt(defendCount * decayFactor); 
        totalActions = Mathf.RoundToInt(totalActions * decayFactor);

      
            
    }

   
}
    
