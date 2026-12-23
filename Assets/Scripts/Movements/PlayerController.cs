using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    public float walkSpeed, runSpeed, sensibilityH, sensibilityV;
    private float rotateHorizontal, rotateVertical;
    public float cameraSpeed;
    public bool invertAxisVision;
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private LayerMask interactMask;


    public GameObject player1;

    private bool isWalking = false;
    private bool isRunning = false;
    private InteractableObject currentAimedInteractable = null;
    private bool detected = false;

    private void Detect()
    {

        Camera playerCamera = FindCamPlayer();
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactMask))
        {
            currentAimedInteractable = hit.collider.GetComponentInParent<InteractableObject>();
            if (!detected && currentAimedInteractable != null)
            {
                currentAimedInteractable.ShowPrompt();
                detected = true;
            }


        }
        else
        {
            detected = false;
            if (currentAimedInteractable != null)
            {
                currentAimedInteractable.HidePrompt();
            }
        }
    }

    public string CurrentPrompt => currentAimedInteractable?.InteractionPrompt;
    private void ControlMovement()
    {
        Rigidbody rb = player1.GetComponent<Rigidbody>();


        float speed = isRunning ? runSpeed : walkSpeed;
        
        float moveZ= Input.GetAxis("Vertical") ;
        float moveX = Input.GetAxis("Horizontal");
        isWalking = !isRunning && (moveZ != 0 || moveX != 0);
        Vector3 movePlayer = (player1.transform.right * moveX + player1.transform.forward * moveZ) * speed * Time.deltaTime;
        rb.MovePosition(rb.position+movePlayer);

        Animator animator = player1.GetComponent<Animator>();
        animator.SetBool("isRunning", isRunning && (moveZ != 0 || moveX != 0));
        animator.SetBool("isWalking", isWalking);
        animator.SetFloat("movex", moveX);
        animator.SetFloat("movez", moveZ);
    }
    private void ControlCamera()
    {
        Camera playerCamera = FindCamPlayer();
        float mouseX = Input.GetAxis("Mouse X") * sensibilityH;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilityV;
        
        if (invertAxisVision)
        {
            rotateVertical += mouseY;
            rotateHorizontal -= mouseX;
        }
        else
        {
            rotateVertical -= mouseY;
            rotateHorizontal += mouseX;
        }
        rotateVertical = Mathf.Clamp(rotateVertical, -33, 33);
        player1.transform.localRotation = Quaternion.Euler(0, rotateHorizontal, 0);
        playerCamera.transform.localRotation = Quaternion.Euler(rotateVertical, playerCamera.transform.localRotation.y, 0);


        Animator animator = player1.GetComponent<Animator>();
        animator.SetBool("isRotating", Math.Abs(mouseX) >0.1 && !isWalking && !isRunning);
        animator.SetFloat("rotation", mouseX);
    }


    void Start()
    {
        if(runSpeed <= walkSpeed)
        {
            runSpeed = walkSpeed + 30;
        }

    }

    private Camera FindCamPlayer()
    {

        Camera playerCamera = player1.GetComponentInChildren<Camera>();
       

        return playerCamera;
    }

    

    void Update()
    {
        if (ChoiceListUI.IsOpen) return;
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            isRunning =! isRunning;
        }
        if (FindCamPlayer().enabled) { 
            ControlCamera();
            ControlMovement();
        }

        Detect();
        if (currentAimedInteractable != null && detected && Input.GetKeyDown(KeyCode.E))
            currentAimedInteractable.OnInteract();
    }


}
