using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coins : MonoBehaviour
{
    private ScoreUI scoreUI;
    private CircleCollider2D _collider;
    void Start()
    {
        scoreUI = FindAnyObjectByType<ScoreUI>();
        _collider = GetComponent<CircleCollider2D>();
        _collider.isTrigger = true;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            scoreUI.UpdateScore(1);
        }
    }
}
