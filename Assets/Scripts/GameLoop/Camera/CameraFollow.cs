using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private Vector3 target;
    [SerializeField] private GameObject player;
    [SerializeField] private float speed;
    [SerializeField][Range(-1, -20f)] private float z_offset;
    [SerializeField][Range(10f, -10f)] private float x_offset;
    [SerializeField][Range(10f, -10f)] private float y_offset;
    void FixedUpdate()
    {
        target = new Vector3(
            player.transform.position.x + x_offset,
            player.transform.position.y + y_offset,
            z_offset);
        transform.position = Vector3.Lerp(transform.position, target, speed * Time.fixedDeltaTime);
    }
}
