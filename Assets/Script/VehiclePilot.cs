using UnityEngine;

public class VehiclePilot : MonoBehaviour
{
    // Siapa yang sedang mengemudikan vehicle (null kalau kosong)
    public GameObject pilot { get; private set; }
    public bool IsPiloted => pilot != null;

    // Dipanggil oleh sistem enter/exit vehicle (BoatEnter, CarEnter, PlaneEnter)
    public void SetPilot(GameObject p)
    {
        pilot = p;
    }

    public void ClearPilot()
    {
        pilot = null;
    }
}
