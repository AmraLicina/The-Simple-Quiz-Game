using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Logic : MonoBehaviour
{
    [SerializeField] GameObject gameName;
    [SerializeField] GameObject startButton;
    [SerializeField] GameObject dialougeBox;
    [SerializeField] Typewriter typewriter;
    [SerializeField] GameObject characterSelect;

    public TMP_Text dialogueText;
    public GameObject topicButtons;
    public GameObject skipButton;
    public GameObject jaNeinButtons;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialougeBox.SetActive(false);
        characterSelect.SetActive(false);
    }

    void Update()
    {
        if (skipButton.activeSelf && Input.GetKeyDown(KeyCode.Space))
        {
            StartDialougeNextPressed();
        }
    }

    // Update is called once per frame
    public void OnStartPressed()
    {
        gameName.SetActive(false);
        startButton.SetActive(false);
        dialougeBox.SetActive(true);
    }

    public void StartDialougeNextPressed(){
        characterSelect.SetActive(true);
    }

    public void ChosenCharacterHideRest(){
        dialougeBox.SetActive(false);
        characterSelect.SetActive(false);
    }

    public void ShowTopicSelection(){
        dialougeBox.SetActive(true);
        dialogueText.text = "Wähle dein Thema.";
        skipButton.SetActive(false);
        topicButtons.SetActive(true);
    }

    public void exitGame(){
        Debug.Log("Spiel wird beendet");
        Application.Quit();
    }

    public void AskForNewTopic(){
        dialogueText.text = "Möchtest du ein neues Thema wählen?";
        jaNeinButtons.SetActive(true);
    }

    public void OnYesClicked(){
        jaNeinButtons.SetActive(false);
        ShowTopicSelection();
    }

    public void OnNoClicked(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

//Tier Thema Manager erstellen (genau wie geographie Manager)
//Testen
//Nach quiz frage einbauen: "Möchtest du ein neues Thema wählen?" Ja/Nein
//Bei ja springt es wieder zur themenauswahl

