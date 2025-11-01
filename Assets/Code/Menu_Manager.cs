using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu_Manager : MonoBehaviour{

    public GameObject MenuPanel;
    public GameObject CreditPanel;
    public GameObject HowToPanel;
    public GameObject QuizPanel;

    // Use this for initialization
    void Start(){
        MenuPanel.SetActive(true);
        CreditPanel.SetActive(false);
        HowToPanel.SetActive(false);
        QuizPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update(){

    }

    public void PlayButtonClicked()
    {
        SceneManager.LoadScene("BuahBerbiji");
    }
    public void CreditButtonClicked()
    {
        MenuPanel.SetActive(false);
        CreditPanel.SetActive(true);
        HowToPanel.SetActive(false);
        QuizPanel.SetActive(false);
    }
    public void HowToButtonClicked()
    {
        MenuPanel.SetActive(false);
        CreditPanel.SetActive(false);
        HowToPanel.SetActive(true);
        QuizPanel.SetActive(false);
    }
    public void Quit_Clicked()
    {
        Application.Quit();
    }
    public void BackButtonClicked()
    {
        MenuPanel.SetActive(true);
        CreditPanel.SetActive(false);
        HowToPanel.SetActive(false);
        QuizPanel.SetActive(false);
    }
    public void QuizButtonClicked()
    {
        MenuPanel.SetActive(false);
        CreditPanel.SetActive(false);
        HowToPanel.SetActive(false);
        QuizPanel.SetActive(true);
    }
}