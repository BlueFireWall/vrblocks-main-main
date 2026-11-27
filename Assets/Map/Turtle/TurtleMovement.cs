
#nullable enable

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class TurtleMovement : MonoBehaviour
{
    private AudioSource audioSource = null!;

    public AudioClip turtleCollisionAudio = null!;
    public AudioClip turtleFallAudio = null!;
    public AudioClip turtleJumpAudio = null!;
    public AudioClip turtleSuccessAudio = null!;

    public GameObject? miniMapTurtle;
    public MiniMapBlockSpawner? miniMapBlockSpawner;
    private Animator? miniMapTurtleAnimator;

    public float movementDuration = 2.0f;
    public float animationSpeed = 1.0f;
    public float failBounciness = 0.3f;
    public Vector3 moveDistance = Vector3.zero;

    public bool canReset = false;
    public bool canFail = false;

    private Vector3 resetPosition = Vector3.zero;
    private Quaternion resetRotation = Quaternion.identity;
    private float resetBounciness = 0.0f;
    private RigidbodyConstraints resetConstraints;

    private LTDescr? tween;
    private Animator animator = null!;
    private Rigidbody rb = null!;
    private BoxCollider turtleCollider = null!;

    private bool isGrounded = false;
    public bool shouldJump = false;
    private bool canBeGrounded = true;

    public UnityEvent EndOfMovementEvent = new UnityEvent();
    public UnityEvent FailEvent = new UnityEvent();
    public UnityEvent SuccessEvent = new UnityEvent();
    public UnityEvent ResetEvent = new UnityEvent();

    public GameObject forwardArrow = null!;

    private void SetIsWalking(bool value)
    {
        animator.SetBool("isWalking", value);

        if (miniMapTurtleAnimator != null)
        {
            miniMapTurtleAnimator.SetBool("isWalking", value);
        }
    }

    private void SetAnimSpeed(float value)
    {
        animator.SetFloat("animSpeed", value);

        if (miniMapTurtleAnimator != null)
        {
            miniMapTurtleAnimator.SetFloat("animSpeed", value);
        }
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        turtleCollider = GetComponent<BoxCollider>();

        if (miniMapBlockSpawner == null)
        {
            miniMapBlockSpawner =
                FindAnyObjectByType<MiniMapBlockSpawner>();
        }

        if (miniMapBlockSpawner != null)
        {
            if (miniMapTurtle == null)
            {
                miniMapTurtle =
                    GameObject.Find("/MiniMapSpawner/Turtle");
            }

            if (miniMapTurtle != null)
            {
                if (!miniMapTurtle.TryGetComponent(
                    out Animator existingAnimator))
                {
                    existingAnimator =
                        miniMapTurtle.AddComponent<Animator>();

                    existingAnimator.runtimeAnimatorController =
                        animator.runtimeAnimatorController;
                }

                miniMapTurtleAnimator = existingAnimator;
            }
        }

        resetPosition = transform.position;
        resetRotation = transform.rotation;
        resetBounciness = turtleCollider.material.bounciness;
        resetConstraints = rb.constraints;

        SetAnimSpeed(animationSpeed);
    }

    public void FixedUpdate()
    {
        if (!Physics.Raycast(
            transform.position,
            -transform.up,
            moveDistance.y * 2f))
        {
            Fail(() =>
            {
                audioSource.PlayOneShot(turtleFallAudio);
            });
        }

        if (shouldJump && isGrounded)
        {
            PerformJump();
            shouldJump = false;
            StartCoroutine(WaitAndCanBeGrounded());
        }

        if (miniMapTurtle != null &&
            miniMapBlockSpawner != null)
        {
            miniMapTurtle.transform.localPosition =
                miniMapBlockSpawner.turtleUpdateOffset +
                miniMapBlockSpawner.startPositionOffset +
                transform.localPosition;

            miniMapTurtle.transform.localRotation =
                transform.localRotation;
        }
    }

    private IEnumerator WaitAndCanBeGrounded()
    {
        yield return new WaitForSeconds(0.5f);

        EndMovement();
        canBeGrounded = true;
    }

    private void OnCollisionStay()
    {
        if (canBeGrounded)
        {
            isGrounded = true;
            canBeGrounded = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.isTrigger)
        {
            if (isGrounded)
            {
                FailOnHitNose();
            }
            else
            {
                FailOnHitBack();
            }
        }
    }

    public bool ConditionFacingWall()
    {
        Debug.DrawRay(
            transform.position,
            transform.forward,
            Color.red,
            10f
        );

        if (Physics.Raycast(
            transform.position,
            transform.forward,
            out RaycastHit hit,
            0.25f))
        {
            if (hit.transform.parent != null &&
                hit.transform.parent.gameObject.name == "MapSpawner")
            {
                return true;
            }
        }

        return false;
    }

    public bool ConditionFacingCliff()
    {
        Vector3 rayOrigin =
            transform.position + transform.forward * 0.5f;

        Debug.DrawRay(
            rayOrigin,
            -transform.up,
            Color.red,
            10f
        );

        if (!Physics.Raycast(
            rayOrigin,
            -transform.up,
            out RaycastHit hit,
            1.00f))
        {
            Debug.Log(
                "ConditionFacingMapEdge: Cliff detected!"
            );

            return true;
        }

        return false;
    }

    public bool ConditionFacingStepDown()
    {
        Vector3 rayOrigin =
            transform.position + transform.forward * 0.5f;

        Debug.DrawRay(
            rayOrigin,
            -transform.up,
            Color.red,
            10f
        );

        bool aheadLevel = Physics.Raycast(
            rayOrigin,
            -transform.up,
            out _,
            0.05f
        );

        bool aheadNotEmpty = Physics.Raycast(
            rayOrigin,
            -transform.up,
            out _,
            1.00f
        );

        bool isStepDown = !aheadLevel && aheadNotEmpty;

        if (isStepDown)
        {
            Debug.Log(
                "ConditionFacingStepDown: Ahead floor not level with turtle."
            );
        }

        return isStepDown;
    }

    public bool ConditionTrue()
    {
        return true;
    }

    public bool ConditionFalse()
    {
        return false;
    }

    public void Reset()
    {
        if (!canReset)
        {
            return;
        }

        canReset = false;
        canFail = false;

        SetIsWalking(false);
        forwardArrow.SetActive(false);

        tween?.reset();

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        turtleCollider.material.bounciness =
            resetBounciness;

        transform.SetPositionAndRotation(
            resetPosition,
            resetRotation
        );

        rb.constraints = resetConstraints;

        ResetEvent.Invoke();
    }

    private void EndMovement()
    {
        SetIsWalking(false);
        forwardArrow.SetActive(false);

        EndOfMovementEvent.Invoke();
    }

    public void PerformWalkForward()
    {
        forwardArrow.SetActive(true);
        SetIsWalking(true);

        Vector3 targetPosition =
            transform.position +
            Vector3.Scale(transform.forward, moveDistance);

        tween = null;

        if (Math.Abs(
            targetPosition.x - transform.position.x) > 0.01f)
        {
            tween = transform.LeanMoveX(
                targetPosition.x,
                movementDuration
            );
        }
        else
        {
            tween = transform.LeanMoveZ(
                targetPosition.z,
                movementDuration
            );
        }

        tween
            .setEase(LeanTweenType.easeInOutQuad)
            .setOnComplete(EndMovement);
    }

    public void PerformRotateRight()
    {
        PerformRotate(90.0f);
    }

    public void PerformRotateLeft()
    {
        PerformRotate(-90.0f);
    }

    private void PerformRotate(float angle)
    {
        SetIsWalking(true);

        tween = transform.LeanRotateY(
            transform.rotation.eulerAngles.y + angle,
            movementDuration
        );

        tween
            .setEase(LeanTweenType.easeInOutQuad)
            .setOnComplete(EndMovement);
    }

    private void HandleJump()
    {
        StartCoroutine(WaitAndSetJump());
    }

    private IEnumerator WaitAndSetJump()
    {
        yield return null;
        shouldJump = true;
    }

    private void PerformJump()
    {
        animator.SetTrigger("Jump");

        if (miniMapTurtleAnimator != null)
        {
            miniMapTurtleAnimator.SetTrigger("Jump");
        }
    }

    private void AddJumpForce()
    {
        // Called by the jump animation.

        audioSource.PlayOneShot(turtleJumpAudio);

        float jumpForce = Mathf.Sqrt(
            moveDistance.y *
            1.5f *
            2f *
            Mathf.Abs(Physics.gravity.y)
        );

        rb.AddForce(
            transform.up * jumpForce,
            ForceMode.Impulse
        );

        isGrounded = false;

        PerformWalkForward();
    }

    private void FailOnHitBack()
    {
        Fail(() =>
        {
            audioSource.PlayOneShot(
                turtleCollisionAudio
            );

            rb.AddTorque(
                new Vector3(
                    UnityEngine.Random.Range(-10f, 10f),
                    0f,
                    UnityEngine.Random.Range(-10f, 10f)
                ),
                ForceMode.Impulse
            );
        });
    }

    private void FailOnHitNose()
    {
        Fail(() =>
        {
            audioSource.PlayOneShot(
                turtleCollisionAudio
            );

            float force = Mathf.Sqrt(
                moveDistance.y *
                0.3f *
                2f *
                Mathf.Abs(Physics.gravity.y)
            );

            rb.AddForce(
                (-transform.forward + transform.up) * force,
                ForceMode.Impulse
            );

            rb.AddTorque(
                -transform.right * 5f,
                ForceMode.Impulse
            );
        });
    }

    private IEnumerator WaitAndReset()
    {
        yield return new WaitForSeconds(3.0f);
        Reset();
    }

    public void Fail(Action? failAction = null)
    {
        if (!canFail)
        {
            return;
        }

        canFail = false;

        FailEvent.Invoke();

        rb.constraints = RigidbodyConstraints.None;

        turtleCollider.material.bounciness =
            failBounciness;

        tween?.reset();

        failAction?.Invoke();

        canReset = true;

        StartCoroutine(WaitAndReset());
    }

    public void Success()
    {
        canFail = false;
        canReset = false;

        tween?.reset();

        SetIsWalking(false);

        audioSource.PlayOneShot(
            turtleSuccessAudio
        );

        SuccessEvent.Invoke();
    }
}
