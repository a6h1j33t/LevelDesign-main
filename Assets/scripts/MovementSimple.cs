using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementSimple : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 10f;

    CharacterController _characterController;
    public bool IsGround;

    void Awake() => _characterController = GetComponent<CharacterController>();

    void FixedUpdate()
    {
        float horizontal = Input.GetAxis("Horizonal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(horizontal, 0, vertical);
        Vector3 movement = transform.TransformDirection(direction) * _moveSpeed;
        IsGround = _characterController.SimpleMove(movement);
    }
}
