using UnityEngine;
using UnityEngine.InputSystem;

public class Shoot : MonoBehaviour
{
    bool fired = false;
    public GameObject bullet;
    void FixedUpdate()
    {

        var keyboard = Keyboard.current;
        if (keyboard.fKey.IsPressed() && !fired)
        {
            fire();
            fired = true;
        }
        else if (!keyboard.fKey.IsPressed())
        {
            fired = false;
        }
    }
    void fire()
    {
        GameObject shot = Instantiate(bullet, transform.position + new Vector3(0, 0, 0), transform.rotation * Quaternion.Euler(0, 0, 90));
        shot.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        Rigidbody rb = shot.GetComponent<Rigidbody>();
        rb.rotation = shot.transform.rotation;
        rb.AddForce(shot.transform.right * -50f, ForceMode.VelocityChange);
    }
}
