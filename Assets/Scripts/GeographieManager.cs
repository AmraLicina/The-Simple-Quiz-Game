using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GeographieManager : MonoBehaviour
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
       "Frage 1: Welcher Ozean liegt zwischen Nordamerika und Europa?",
       "Frage 2: Welche Stadt ist die Hauptstadt von Brasilien?",
       "Frage 3: Wie heißt die größte Insel der Welt?",
       "Frage 4: Welche Nationalflagge ist die einzige, die die nicht rechteckig ist?" 
    };

    private string[,] answers = {
        {"Pazifischer Ozean", "Atlantischer Ozean", "Indischer Ozean", "Arktischer Ozean"},
        {"Rio de Janeiro", "Brasília", "Salvador", "Manaus"},
        {"Madagaskar", "Großbritannien", "Grönland", "Sumatra"},
        {"Vatikanstaat", "Mosambik", "Bermuda", "Nepal"}
    };

    private int[] correctAnswers = {1, 1, 2, 3};

    public void GeographieSelected(){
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
