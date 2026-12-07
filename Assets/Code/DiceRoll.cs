using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections;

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
    private bool clicking = false;

    void Start()
    {
        attackAction = InputSystem.actions.FindAction("Attack");
        resetAction = InputSystem.actions.FindAction("Jump");
        WinCondition.enabled = false;
    }

    void Update()
    {
        WinsReset();
        //YouWon();
    }

    private void OnTriggerStay(Collider other)
    {
        if(attackAction.WasPressedThisFrame())
        {
            if(clicking == false) 
            {
                clicking = true;

                Die1 = Random.Range(1, 7);
                Die2 = Random.Range(1, 7);

                if (skillBuff.isBuffed == true)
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
                    Wins += 0.5f;
                    //Debug.Log(Wins);
                    WinsResults.text = "WINS: " + Mathf.RoundToInt(Wins);
                }

                StartCoroutine(YouWonRoutine());
                clicking = false;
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

    private IEnumerator YouWonRoutine()
    {
        if (Wins > 7.0f)
        {
            WinCondition.enabled = true;
            yield return new WaitForSeconds(3.0f);
            Wins = 0.0f;
            WinsResults.text = "WINS: " + Wins;
            Die1 = 0.0f;
            Die2 = 0.0f;
            RollResults.text = "Rolled: " + Die1 + ", " + Die2 + ", " + buffedPoints + " = " + 0;
            WinCondition.enabled = false;
        }
    }

    //private void YouWon()
    //{
        //if(Wins >= 10.0f)
        //{
            //WinCondition.enabled = WinCondition.enabled;
        //}
    //}

}
