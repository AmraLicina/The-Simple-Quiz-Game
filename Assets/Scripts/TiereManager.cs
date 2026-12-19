using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TiereManager : MonoBehaviour
{
    [SerializeField] TMP_Text dialogueText;
    [SerializeField] GameObject topicButtons;
    [SerializeField] GameObject answerButtons;
    [SerializeField] GameObject skipButton;
    [SerializeField] Text[] answerLabels;
    [SerializeField] Logic gameManager;

    private int questionIndex;
    private int score;
    private bool quizFinished;

    void Start(){
        skipButton.SetActive(false);
    }

    void Update()
    {
        if (skipButton.activeSelf && Input.GetKeyDown(KeyCode.Space))
        {
            OnNextClicked();
        }
    }

    private string[] questions = {
       "Frage 1: Was ist das schnellste Landtier der Welt?",
       "Frage 2: Wie nennt man eine Gruppe von Löwen?",
       "Frage 3: Wie viele Herzen hat ein Oktopus?",
       "Frage 4: Mit welchem Körperteil schmecken Schmetterlinge?" 
    };

    private string[,] answers = {
        {"Kojote", "Gazelle", "Gepard", "Elefant"},
        {"Kolonie", "Rudel", "Meute", "Rotte"},
        {"drei", "acht", "vier", "sechs"},
        {"Zunge", "Antennen", "Flügel", "Füße"}
    };

    private int[] correctAnswers = {2, 1, 0, 3};

    public void TiereSelected(){
        topicButtons.SetActive(false);
        answerButtons.SetActive(true);
        skipButton.SetActive(false);
        questionIndex = 0;
        score = 0;
        quizFinished = false;
        ShowQuestion();
    }

    private void ShowQuestion(){
        dialogueText.text = questions[questionIndex];

        for(int i = 0; i < answerLabels.Length; i++){
            answerLabels[i].text = answers[questionIndex, i];
        }
    }

    public void OnAnswerClicked(int chosen){
        answerButtons.SetActive(false);

        if(chosen == correctAnswers[questionIndex]){
            score++;
            dialogueText.text = "Richtig! Du erhältst einen Punkt!";
        } else {
            string right = answers[questionIndex, correctAnswers[questionIndex]];
            dialogueText.text = "Falsch! Die richtige Antwort ist: " + right;
        }

        skipButton.SetActive(true);
    }

    public void OnNextClicked(){
        if(quizFinished){
            skipButton.SetActive(false);
            gameManager.AskForNewTopic();
            return;
        }

        skipButton.SetActive(false);
        questionIndex++;

        if(questionIndex >= questions.Length){
            dialogueText.text = "Das Quiz ist abgeschlossen! Du hast " + score + " von " + questions.Length + " Fragen richtig beantwortet!";
            quizFinished = true;
            skipButton.SetActive(true);
        } else {
            answerButtons.SetActive(true);
            ShowQuestion();
        }
    }
}
