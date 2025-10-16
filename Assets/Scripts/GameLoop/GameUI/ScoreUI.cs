using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip coinSound;
    private TextMeshProUGUI _textMeshPro;
    private int currentScore;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if(audioSource == null)
        {
            audioSource= gameObject.AddComponent<AudioSource>();
        }    
        currentScore = 0;
        _textMeshPro = GetComponentInChildren<TextMeshProUGUI>();
        UpdateText();    
    }
    public void UpdateScore(int score)
    {
        currentScore += score;
        UpdateText();
        audioSource.PlayOneShot(coinSound);
    }
    private void UpdateText()
    {
        _textMeshPro.text = currentScore.ToString();     
    }
}
