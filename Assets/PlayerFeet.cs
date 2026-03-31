using System;
using Unity.VisualScripting;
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
        [HideInInspector] public bool locked;
        [HideInInspector] public bool wasLocked;
        [HideInInspector] public Vector3 lockedPos;
        [HideInInspector] public Quaternion lockedRot;
        [HideInInspector] public Vector3 stepStart;
        [HideInInspector] public Vector3 stepEnd;
        [HideInInspector] public float stepT;
        public bool right;
        public float stepHeight = 0.15f;
        public float stepThreshold = 0.35f;
    }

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
    public Rigidbody rb;

    void Update()
    {
        footTick(left);
        footTick(right);
    }

    void footTick(Foot foot)
    {
        Vector3 backLoc = foot.bone.transform.position;
        Vector3 fwdLoc = foot.bone.GetChild(1).transform.position;
        Vector3 kneeLoc = foot.bone.parent.GetChild(0).position;
        Vector3 rayLoc = (fwdLoc + backLoc) / 2;
        Vector3 downDir = foot.bone.transform.forward;
        Vector3 kneeDownDir = foot.bone.parent.GetChild(0).up;


        foot.locked = playerController.state == MouseLook.State.Idle;
        if (foot.locked && !foot.wasLocked)
        {
            Physics.Raycast(rayLoc, downDir, out RaycastHit rayHit, rayDistance, groundLayer);
            Debug.DrawLine(rayLoc, downDir * rayDistance, Color.red, 4, true);

            Physics.Raycast(kneeLoc, kneeDownDir, out RaycastHit kneeRayHit, rayDistance, groundLayer);
            Debug.DrawLine(kneeLoc, kneeDownDir * rayDistance, Color.blue, 4, true);
            Vector3 surfaceNormal = rayHit.normal;

            foot.wasLocked = true;

            feetRigController.transform.GetChild(Convert.ToInt32(foot.right)).GetComponent<TwoBoneIKConstraint>().weight = 1;

            foot.lockedPos = kneeRayHit.point;

            foot.lockedRot = Quaternion.LookRotation(Vector3.ProjectOnPlane(transform.forward, surfaceNormal), surfaceNormal);
        }
        if (foot.locked)
        {
            foot.target.SetPositionAndRotation(foot.lockedPos, foot.lockedRot);
        }
        if (!foot.locked)
        {
            foot.wasLocked = false;
            feetRigController.transform.GetChild(Convert.ToInt32(foot.right)).GetComponent<TwoBoneIKConstraint>().weight = 0;
        }
    }
}