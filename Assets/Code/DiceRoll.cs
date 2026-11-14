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

    //public GameObject Buff;

    //private float Wins = 0.0f;

    InputAction attackAction;

    void Start()
    {
        attackAction = InputSystem.actions.FindAction("Attack");

        //rolledType = otherComponent.GetComponent<SkillBuff>();

        //Buff = GameObject.Find("SkillBuff");
    }

    void Update()
    {
        //if (attackAction.IsPressed())
        //{
            //Roll();
        //}
    }

    private void OnTriggerStay(Collider other)
    {
        if (attackAction.WasPressedThisFrame())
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

        }
    }

}
