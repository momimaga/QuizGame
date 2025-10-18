using System;
using System.Collections.Generic;

/// <summary>
/// Handles the quiz logic and keeps track of the score.
/// </summary>
public class Quizgame
{
    private List<Question> _questions;
    private int _score;

    public Quizgame()
    {
        _questions = GenerateQuestions(); // Could be loaded from file in future
        _score = 0;
    }

    /// <summary>
    /// Starts the quiz and loops through each question.
    /// </summary>
    public void Start()
    {
        Console.WriteLine("Välkommen till Quiz-spelet!\n");

        // Randomizing question order - inspirerat av ChatGPT:s förslag att blanda frågor
        var random = new Random();
        var randomizedQuestions = new List<Question>(_questions);
        randomizedQuestions.Sort((a, b) => random.Next(-1, 2));

        foreach (var question in randomizedQuestions)
        {
            AskQuestion(question);
        }

        Console.WriteLine($"\nSpelet är slut! Din poäng: {_score} av {_questions.Count}");
    }

    /// <summary>
    /// Asks a single question and updates the score based on user's answer.
    /// </summary>
    private void AskQuestion(Question question)
    {
        Console.WriteLine(question.Text);
        for (int i = 0; i < question.Options.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {question.Options[i]}");
        }

        int userAnswer = GetUserAnswer(question.Options.Count);

        if (question.IsCorrect(userAnswer - 1))
        {
            Console.WriteLine("Rätt svar!\n");
            _score++;
        }
        else
        {
            Console.WriteLine($"Fel svar. Rätt svar var: {question.Options[question.CorrectOptionIndex]}\n");
        }
    }

    /// <summary>
    /// Validates and returns user input.
    /// </summary>
    private int GetUserAnswer(int optionCount)
    {
        int answer;
        while (true)
        {
            Console.Write("Ditt svar (1-" + optionCount + "): ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out answer) && answer >= 1 && answer <= optionCount)
            {
                return answer;
            }
            Console.WriteLine("Ogiltigt svar, försök igen.");
        }
    }

    /// <summary>
    /// Generates hardcoded questions - AI hjälpte till med exempel.
    /// </summary>
    private List<Question> GenerateQuestions()
    {
        return new List<Question>
        {
            new Question("Vad heter Sveriges huvudstad?", new List<string> { "Göteborg", "Stockholm", "Malmö" }, 1),
            new Question("Vilket år började andra världskriget?", new List<string> { "1939", "1945", "1914" }, 0),
            new Question("Vilken planet är närmast solen?", new List<string> { "Venus", "Merkurius", "Mars" }, 1),
        };
    }
}


//Jag tog inspiration från AI för hur man blandar frågor med Random, men ändrade från att använda
//OrderBy(r => Guid.NewGuid()) till Sort() med en Random för bättre prestanda och förståelse.