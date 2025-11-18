using UnityEngine;
/// <summary>
/// send player input info to car controller
/// </summary>
namespace SpinMotion
{
    [RequireComponent(typeof(CarController))]
    public class BoatUserControl : MonoBehaviour
    {
        private CarControl m_Boat; // the car controller we want to use

        private void Awake()
        {
            // get the car controller
            m_Boat = GetComponent<CarControl>();
        }

        private void FixedUpdate()
        {
            // pass the input to the car!
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
            float handbrake = Input.GetAxis("Jump");
            m_Boat.Move(h, v, v, handbrake);
            m_Boat.Move(h, v, v, 0f);
        }
    }
}
