using System;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class AdvancedFootIK : MonoBehaviour
{
    [System.Serializable]

    public class Foot
    {
        public Transform bone;
        public Transform target;
        public Transform hint;
        public Transform groundProbe;

        public bool locked;
        public bool wasLocked;
        public Vector3 lockedPos;
        public Quaternion lockedRot;

        public Vector3 stepStart;
        public Vector3 stepEnd;
        public float stepT;

        public bool right;
        public float stepHeight = 0.15f;
        public float stepThreshold = 0.35f;
    }
    public float stepDuration = 0.15f;
    public float stepHeight = 0.15f;
    public MouseLook playerController;
    public GameObject feetRigController;
    public Foot left;
    public Foot right;
    public Transform pelvis;
    public LayerMask groundLayer;
    public float rayHeight = 1f;
    public float rayDistance = 1f;
    public float baseStepSpeed = 4f;
    public float strideScale = 0.5f;
    public float pelvisAdjustSpeed = 10f;
    public float pelvisRotSpeed = 6f;
    public float targetOffsety = 1;
    public Rigidbody rb;
    public Vector3 initialPelvis;
    void LateUpdate()
    {
        AdjustPelvis();
        footTick(left);
        footTick(right);
    }

    void Start()
    {
        initialPelvis = pelvis.localPosition;
    }

    void AdjustPelvis()
    {
        if (!left.wasLocked || !right.wasLocked) return;

        float leftY = left.lockedPos.y;
        float rightY = right.lockedPos.y;

        // choose lowest foot (prevents stretching)
        float targetFootY = Mathf.Min(leftY, rightY);

        // desired pelvis height
        float targetPelvisY = targetFootY + 0.78f; // foot height offset

        Vector3 targetPos = pelvis.position;
        targetPos.y = targetPelvisY;

        // smooth it
        pelvis.position = targetPos;

    }

    void footTick(Foot foot)
    {
        Vector3 backLoc = foot.bone.position;
        Vector3 fwdLoc = foot.bone.GetChild(1).position;
        Vector3 rayLoc = (fwdLoc + backLoc) / 2f;

        foot.locked = playerController.state == MouseLook.State.Idle;

        TwoBoneIKConstraint ik =
            feetRigController.transform
            .GetChild(Convert.ToInt32(foot.right))
            .GetComponent<TwoBoneIKConstraint>();

        // Smoothly enable/disable IK.
        float targetWeight = foot.locked ? 1f : 0f;

        ik.weight = Mathf.Lerp(
            ik.weight,
            targetWeight,
            Time.deltaTime * 10f
        );

        if (!foot.locked)
        {
            foot.wasLocked = false;
            return;
        }

        // Find the actual ground directly underneath the foot.
        if (!Physics.Raycast(
            rayLoc + Vector3.up * rayHeight,
            Vector3.down,
            out RaycastHit groundHit,
            rayDistance + rayHeight,
            groundLayer))
        {
            return;
        }

        Debug.DrawRay(
            rayLoc + Vector3.up * rayHeight,
            Vector3.down * (rayDistance + rayHeight),
            Color.red,
            0f,
            true
        );

        // The actual point on the terrain.
        foot.lockedPos = groundHit.point;

        // The terrain's orientation.
        Vector3 surfaceNormal = groundHit.normal;

        // Keep the foot facing the player's forward direction,
        // while making its Y axis follow the terrain.
        foot.lockedRot = Quaternion.LookRotation(
            Vector3.ProjectOnPlane(
                transform.parent.parent.forward,
                surfaceNormal
            ),
            surfaceNormal
        );

        foot.target.SetPositionAndRotation(
            foot.lockedPos + Vector3.up * targetOffsety,
            foot.lockedRot * Quaternion.Euler(116f, 0f, 0f)
        );

        foot.wasLocked = true;
    }
}