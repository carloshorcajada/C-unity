using System;
using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;

public class CameraRaycast : MonoBehaviour
{
    [SerializeField] private PlayerInputHandler playerInputHandler;
    [SerializeField] private Transform playerCamera;
    [SerializeField] private GameObject targetObject;
    [SerializeField] private LayerMask pickUpLayerMask;
    [SerializeField] private float pickUpDistance = 3f;
    [SerializeField] private ArmMechanic armMechanic;
    [SerializeField] private float moveSpeed = 3f; 

    private GameObject pickUpObject;
    private RaycastHit lastHit;
    private bool wasHiting = false;
    private Vector3 objPosition;
    private bool useIK = false;
    private bool cancel = false;

    private enum PickUpState { None, MovingToTarget, Holding, MovingToOrigin }
    private PickUpState pickUpAction = PickUpState.None;

    private Vector3 originalPositionTarget;

    public event Action<bool> OnControlMesh;

    private void OnEnable()
    {
        armMechanic.OnHitObject += PickingUp;
    }
    private void OnDisable()
    {
        armMechanic.OnHitObject -= PickingUp;
    }

    private void Start()
    {
        // guardamos posición local original
        originalPositionTarget = targetObject.transform.localPosition;
    }

    private void Update()
    {
        Debug.Log(pickUpObject);
        if (wasHiting)
            objPosition = lastHit.collider.transform.position;

        // Raycast para detectar objetos
        if (playerInputHandler.InteractTriggered && pickUpObject == null)
        {
            bool canPickUp = Physics.Raycast(playerCamera.position, playerCamera.forward, out RaycastHit hit, pickUpDistance, pickUpLayerMask);

            if (canPickUp)
            {
                lastHit = hit;
                wasHiting = true;

                pickUpAction = PickUpState.MovingToTarget;
                useIK = true;
                OnControlMesh?.Invoke(useIK);

                PickUp(hit);
            }
        }

        // Estado de recogida
        switch (pickUpAction)
        {
            case PickUpState.MovingToTarget:
                ControlTarget();
                break;
            case PickUpState.Holding:
                PickingUp();
                break;
            case PickUpState.MovingToOrigin:
                BackControlTarget();
                break;

        }

        // Soltar objeto
        if (playerInputHandler.DropTriggered && !cancel)
        {
            cancel = true;
        }


        if (cancel && pickUpObject != null)
        {
            Drop();
            pickUpAction = PickUpState.MovingToOrigin;
        } else if (cancel)
        {
            pickUpAction = PickUpState.MovingToOrigin;
        }
    }

    private void PickUp(RaycastHit hit)
    {
        pickUpObject = hit.transform.gameObject;
    }

    private void PickingUp()
    {
        pickUpObject.transform.SetParent(targetObject.transform);

        Rigidbody rb = pickUpObject.GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        pickUpObject.transform.localPosition = Vector3.zero;
        pickUpObject.transform.localRotation = Quaternion.identity;

        pickUpAction = PickUpState.MovingToOrigin;
    }

    private void Drop()
    {
        pickUpObject.transform.SetParent(null);

        Rigidbody rb = pickUpObject.GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = true;

        pickUpObject = null;
        wasHiting = false;

        pickUpAction = PickUpState.None;
    }

    private void ControlTarget()
    {
        targetObject.transform.position = Vector3.MoveTowards(
            targetObject.transform.position,
            objPosition,
            moveSpeed * Time.deltaTime
        );

        if ((targetObject.transform.position - objPosition).magnitude <= 0.05f)
        {
            targetObject.transform.position = objPosition;
            pickUpAction = PickUpState.Holding;
        }
    }

    private void BackControlTarget()
    {
        targetObject.transform.localPosition = Vector3.MoveTowards(
            targetObject.transform.localPosition,
            originalPositionTarget,
            moveSpeed * 2 * Time.deltaTime
        );

        if ((targetObject.transform.localPosition - originalPositionTarget).magnitude <= 0.05f)
        {

            targetObject.transform.localPosition = originalPositionTarget;
            useIK = false;
            OnControlMesh?.Invoke(useIK);
            cancel = false;
            //pickUpObject = null;
            pickUpAction = PickUpState.None;
        }
    }

    private void CalculeDistance()
    {

    }





}
