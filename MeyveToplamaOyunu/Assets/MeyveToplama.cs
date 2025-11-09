
using System;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class FruitCollecter : MonoBehaviour
{
    [SerializeField] private ScoreBoard scoreBoard;

    private void Start()
    {
        scoreBoard = GameObject.Find("ScoreBoard").GetComponent<ScoreBoard>();
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (this.tag)
        {
            case "Apple":
                scoreBoard.SkorEkle(2);
                Destroy(this.gameObject);
                break;

            case "Banana":
                scoreBoard.SkorEkle(4);
                Destroy(this.gameObject);
                break;

            case "Pear":
                scoreBoard.SkorEkle(3);
                Destroy(this.gameObject);
                break;

            case "Orange":
                scoreBoard.SkorEkle(1);
                Destroy(this.gameObject);
                break;

            case "Pineapple":
                scoreBoard.SkorEkle(5);
                Destroy(this.gameObject);
                break;
            
            case "Rock":
                scoreBoard.SkorEksilt(3);
                Destroy(this.gameObject);
                break;
        }

    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Ground")
        {
            Destroy(this.gameObject);
        }
    }
}


