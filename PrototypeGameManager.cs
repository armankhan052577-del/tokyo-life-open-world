using UnityEngine;

public class PrototypeGameManager : MonoBehaviour
{
    public GameObject player;
    public GameObject car;
    bool driving;

    void Start()
    {
        if (car) car.SetActive(false);
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.E)) return;
        driving = !driving;
        if (player) player.SetActive(!driving);
        if (car) car.SetActive(driving);
    }
}
