using UnityEngine;
using System.Collections;
using UnityEngine.Events;

public class CharacterMover : MonoBehaviour
{
    [SerializeField] Transform pointCenter;
    [SerializeField] Transform pointRight;
    [SerializeField] float speed;
    private Animator animator;

    [Header("Animationsnamen")]
    public string walkBackClip = "WalkBack";
    public string walkRightClip = "WalkRight";
    public string walkFrontClip = "WalkFront";

    public UnityEvent onArrived;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    public void StartWalking()
    {
        StartCoroutine(WalkRoutine());
    }

    private IEnumerator WalkRoutine(){
        animator.Play(walkBackClip);
        yield return MoveTo(pointCenter.position);

        animator.Play(walkRightClip);
        yield return MoveTo(pointRight.position);

        animator.Play(walkFrontClip);
        animator.speed = 0;

        onArrived.Invoke();
    }

    private IEnumerator MoveTo(Vector3 target){
        while(Vector3.Distance(transform.position, target) > 0.01f){
            transform.position = Vector3.MoveTowards(
                transform.position, target, speed * Time.deltaTime
            );
            yield return null;
        }
    }
}
