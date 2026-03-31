using UnityEngine;

public class TriggerForwarder : MonoBehaviour
{
    public MouseLook receiver; // your existing script

    void OnTriggerEnter(Collider other)
    {
        receiver.OnParentTriggerEnter(other);
    }

    void OnTriggerExit(Collider other)
    {
        receiver.OnParentTriggerExit(other);
    }
    }