using UnityEngine;

public class MantisAnimator : MonoBehaviour
{
    [SerializeField] BallLauncher launcher;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if(!launcher.isActiveAndEnabled)
        {
            animator.SetBool("mouseIsInMiddle", true);
        }
        else
        {
            if(launcher.GetClampedAngle() <= -130)
            {
                animator.SetBool("mouseIsOnLeft", true);
                animator.SetBool("mouseIsOnRight", false);
                animator.SetBool("mouseIsInMiddle", false);
                //Debug.Log("MouseIsOnLeft");
            }
            
            if (launcher.GetClampedAngle() >= -130 && launcher.angle <= -60)
            {
                animator.SetBool("mouseIsInMiddle", true);
                animator.SetBool("mouseIsOnLeft", false);
                animator.SetBool("mouseIsOnRight", false);
                //Debug.Log("MouseIsInMiddle");
            }
            
            if (launcher.GetClampedAngle() >= -60)
            {
                animator.SetBool("mouseIsOnRight", true);
                animator.SetBool("mouseIsOnLeft", false);
                animator.SetBool("mouseIsInMiddle", false);
                //Debug.Log("MouseIsOnRight");
            }
        }
    }
}
