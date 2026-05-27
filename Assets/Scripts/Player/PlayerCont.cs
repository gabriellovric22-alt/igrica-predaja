using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCont : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 moveDirection;
    private int desiredLane = 1; // 0: lijevo, 1: sredina, 2: desno

    [Header("Postavke kretanja")]
    public float laneDistance = 4f; // Razmak između traka
    public float jumpForce = 12f;
    public float Gravity = -30f;

    public float maxSpeed;
    [SerializeField] private float forwardSpeed = 8f;
    [SerializeField] private float laneChangeSpeed = 10f;

    [Header("Provjera poda & Animacije")]
    public Transform groundCheck;    // Privuci prazan objekt koji je na dnu gume
    public LayerMask groundLayer;    // Postavi na tvoj "Ground" layer u Unityju
    private bool isGrounded;
    private Animator animator;       // Ako nemaš animator, slobodno zakomentiraj linije s njim

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        if (controller == null)
        {
            Debug.LogError("Na ovom objektu nedostaje CharacterController komponenta!");
        }
    }

    void Update()
    {
        // Ako igra nije počela, nemoj raditi ništa ispod ovoga
        if (!PlayerManager.isGamestarted)
            return;
       
        if (controller == null) return;

        // 1. KRETANJE NAPRIJED
        moveDirection.z = forwardSpeed;

        // Provjera poda pomoću sfere
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, 0.15f, groundLayer);
        }
        else
        {
            // Ako zaboraviš staviti groundCheck objekt, koristit ćemo ugrađenu provjeru iz controllera
            isGrounded = controller.isGrounded;
        }

        // Slanje podatka animatoru (ako postoji)
        if (animator != null)
        {
            animator.SetBool("isGrounded", isGrounded);
        }

        if (isGrounded)
        {
            moveDirection.y = -1f; // Lagani pritisak prema dolje za stabilnost

            if (SwipeManager.swipeUp)
            {
                moveDirection.y = jumpForce;
            }
        }
        else
        {
            // Primjenjujemo gravitaciju samo dok smo u zraku
            moveDirection.y += Gravity * Time.deltaTime;
        }
        if (SwipeManager.swipeDown)
        {
            StartCoroutine(Slide());
        }
        // 3. PROMJENA TRAKA (Lanes)
        if (SwipeManager.swipeRight)
        {
            desiredLane++;
            if (desiredLane == 3) desiredLane = 2;
        }

        if (SwipeManager.swipeLeft)
        {
            desiredLane--;
            if (desiredLane == -1) desiredLane = 0;
        }

        // Izračunaj ciljanu X poziciju
        float targetX = 0;
        if (desiredLane == 0) targetX = -laneDistance;
        else if (desiredLane == 2) targetX = laneDistance;

        // Izračunaj koliko se moramo pomaknuti lijevo/desno (X os)
        float xDiff = targetX - transform.position.x;
        float xMove = xDiff * laneChangeSpeed;

        // 4. FINALNO POMIKANJE KROZ CHARACTER CONTROLLER
        Vector3 finalMove = new Vector3(xMove, moveDirection.y, moveDirection.z);

        // Pomicanje (multipliciramo s Time.deltaTime da brzina bude neovisna o FPS-u)
        controller.Move(finalMove * Time.deltaTime);
        // povecavanje brzine
        if(forwardSpeed < maxSpeed)
        forwardSpeed += 0.1f * Time.deltaTime;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.transform.tag == "Obstacle")
        {
            PlayerManager.gameOver = true;
        }
    }

    private IEnumerator Slide()
    {
        animator.SetBool("isSliding",true);

        yield return new WaitForSeconds(1.3f);

        animator.SetBool("isSliding",false);
    }

}