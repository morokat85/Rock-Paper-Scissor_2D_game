
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameController : MonoBehaviour
{
    Image imgYou;
    Image imgCom;

    TMP_Text txtYou;
    TMP_Text txtCom;
    TMP_Text txtResult;

    int cntYou = 0;
    int cntCom = 0;

    GameObject unknownYou;
    GameObject unknownCom;

    // Find all UI objects
    private void InitGame()
    {
        imgYou = GameObject.Find("ImgYou").GetComponent<Image>();
        imgCom = GameObject.Find("ImgCom").GetComponent<Image>();

        txtYou = GameObject.Find("TxtYou").GetComponent<TMP_Text>();
        txtCom = GameObject.Find("TxtCom").GetComponent<TMP_Text>();
        txtResult = GameObject.Find("TxtResult").GetComponent<TMP_Text>();

        // Starting text and scores
        txtResult.text = "Select the button below";
        txtYou.text = "0";
        txtCom.text = "0";
        unknownYou = GameObject.Find("Unknown");
        unknownCom = GameObject.Find("Unknown (1)");
    }

    void Start()
    {
        InitGame();
    }

    void Update()
    {
        // Exit game when pressing Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    // When player clicks a button
    public void OnButtonClick(GameObject buttonObject)
    {
        Debug.Log(buttonObject.name + " clicked");

        // Get number from button name
        int you = int.Parse(buttonObject.name.Substring(0, 1));

        CheckResult(you);
    }

    // Check who wins
    void CheckResult(int yourResult)
    {
        // Computer randomly chooses 1, 2 or 3
        int com = Random.Range(1, 4);

        // Compare player and computer
        int k = yourResult - com;

        if (k == 0)
        {
            txtResult.text = "Draw.";
        }
        else if (k == 1 || k == -2)
        {
            txtResult.text = "You win.";
            cntYou++;
        }
        else
        {
            txtResult.text = "Computer win.";
            cntCom++;
        }

        // Update images and scores
        SetResult(yourResult, com);
    }

    // Update images and scores
    void SetResult(int you, int com)
    {
        unknownYou.SetActive(false);
        unknownCom.SetActive(false);
        // Show player's choice
        imgYou.sprite = Resources.Load<Sprite>("img_" + you);

        // Show computer's choice
        imgCom.sprite = Resources.Load<Sprite>("img_" + com);

        // Flip computer image
        imgCom.transform.localScale = new Vector3(-1, 1, 1);

        // Update scores
        txtYou.text = cntYou.ToString();
        txtCom.text = cntCom.ToString();
    }
}
