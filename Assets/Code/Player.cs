using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Player : MonoBehaviour
{
    InputAction moveAction;

    private CharacterController controller;
    private float speed = 5.0f;

    public TMP_Text IntroText = null;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");

        controller = GetComponent<CharacterController>();

        StartCoroutine(StartTextRoutine());
    }

    void Update()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        Vector2 direction = new Vector2(moveValue.x * Time.deltaTime, moveValue.y * Time.deltaTime);
        controller.Move(direction * speed);
        Bounds();
    }

    public void Normalize()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
    }

    private void Bounds()
    {
        //left bound
        if (transform.position.x < -10.89f)
        {
            transform.position = new Vector3(-10.89f, transform.position.y, -1.0372f);
        }

        //right bound
        else if (transform.position.x > -2.17f)
        {
            transform.position = new Vector3(-2.17f, transform.position.y, -1.0372f);
        }
    }

    private IEnumerator StartTextRoutine()
    {
        yield return new WaitForSeconds(7.0f);
        IntroText.enabled = !IntroText.enabled;
    }

}
