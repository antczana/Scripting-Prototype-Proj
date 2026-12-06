using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class DiceRoll : MonoBehaviour
{
    public TMP_Text RollResults = null;
    private float Die1 = 0.0f;
    private float Die2 = 0.0f;
    private float Rolled = 0.0f;
    public SkillBuff skillBuff;
    private float buffedPoints = 0.0f;

    private float Wins = 0.0f;
    public TMP_Text WinsResults = null;
    public TMP_Text WinCondition = null;

    InputAction attackAction;
    InputAction resetAction;

    void Start()
    {
        attackAction = InputSystem.actions.FindAction("Attack");
        resetAction = InputSystem.actions.FindAction("Jump");
        WinCondition.enabled = !WinCondition.enabled;
    }

    void Update()
    {
        WinsReset();
        YouWon();
    }

    private void OnTriggerStay(Collider other)
    {
        if(attackAction.WasPressedThisFrame())
        {
            Die1 = Random.Range(1, 7);
            Die2 = Random.Range(1, 7);

            if(skillBuff.isBuffed == true)
            {
                buffedPoints = 2.0f;
            }
            else
            {
                buffedPoints = 0.0f;
            }

            Rolled = Die1 + Die2 + buffedPoints;

            RollResults.text = "Rolled: " + Die1 + ", " + Die2 + ", " + buffedPoints + " = " + Rolled;

            if (Rolled > 7.0f)
            {
                Wins += 0.33f;
                //Debug.Log(Mathf.RoundToInt(Wins));
                WinsResults.text = "WINS: " + Mathf.RoundToInt(Wins);
            }
        }
    }

    private void WinsReset()
    {
        if(resetAction.WasPressedThisFrame())
        {
            Wins = 0.0f;
            WinsResults.text = "WINS: " + Wins;
        }
    }

    private void YouWon()
    {
        if(Wins >= 10.0f)
        {
            WinCondition.enabled = WinCondition.enabled;
        }
    }

}
