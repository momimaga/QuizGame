using System;
using System.Collections.Generic;

/// <summary>
/// Represents a quiz question.
/// </summary>
public class Question
{
    public string Text { get; set; }
    public List<string> Options { get; set; }
    public int CorrectOptionIndex { get; set; }

    public Question(string text, List<string> options, int correctOptionIndex)
    {
        Text = text;
        Options = options;
        CorrectOptionIndex = correctOptionIndex;
    }

    /// <summary>
    /// Checks if the user's answer is correct.
    /// </summary>
    public bool IsCorrect(int userAnswer)
    {
        return userAnswer == CorrectOptionIndex;
    }
}

// Den här klassen skapade jag med hjälp av ChatGPT, men jag valde att ta bort extra metoder som t.ex.
// Display() för att hålla klassen enkel och fokuserad på datan.