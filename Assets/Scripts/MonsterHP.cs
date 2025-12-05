using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterHP : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] Transform hp;
    [SerializeField] Camera cam;

    // Start is called before the first frame update
    void Start()
    {
        cam = GameObject.Find("OVRCameraRig/TrackingSpace/CenterEyeAnchor").GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        Quaternion q_hp = Quaternion.LookRotation(hp.transform.position - cam.transform.position);
        Vector3 hp_angle = Quaternion.RotateTowards(hp.rotation,q_hp,500).eulerAngles;
        hp.rotation = Quaternion.Euler(0,hp_angle.y,0);
    }
}
