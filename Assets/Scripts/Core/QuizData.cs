using UnityEngine;

/// <summary>
/// Static data container for quiz questions per zone.
/// Each zone has one quiz question with 4 options and an explanation.
/// </summary>
[System.Serializable]
public class QuizQuestion
{
    public string question;
    public string[] options = new string[4];
    public int correctIndex;
    public string explanation;
}

/// <summary>
/// Provides quiz questions for each of the four zones.
/// </summary>
public static class QuizData
{
    public static readonly string[] zoneNames = { "Speed", "Adventure", "Entertainment", "Exploration" };

    public static readonly QuizQuestion[] questions = new QuizQuestion[]
    {
        // ─── Speed Zone ───
        new QuizQuestion
        {
            question = "ما هو أكبر ميدان سباق في القديية؟",
            options = { "حلبة القديية للسباقات", "حلبة سيلفرستون", "حلبة مونزا", "حلبة سوزوكا" },
            correctIndex = 0,
            explanation = "حلبة القديية للسباقات هي من أكبر وأسرع حلبات السباق في العالم."
        },
        // ─── Adventure Zone ───
        new QuizQuestion
        {
            question = "ما النشاط الذي يميز منطقة المغامرات في القديية؟",
            options = { "التسوق", "تسلق الصخور والمغامرات الجبلية", "السينما", "المطاعم" },
            correctIndex = 1,
            explanation = "منطقة المغامرات توفر أنشطة مثيرة مثل تسلق الصخور والمغامرات الجبلية."
        },
        // ─── Entertainment Zone ───
        new QuizQuestion
        {
            question = "ماذا تجد في منطقة الترفيه في القديية؟",
            options = { "ملاعب رياضية فقط", "مطاعم فقط", "مسارح وعروض ترفيهية متنوعة", "مزارع" },
            correctIndex = 2,
            explanation = "منطقة الترفيه تضم مسارح وعروض ترفيهية متنوعة لكل أفراد الأسرة."
        },
        // ─── Exploration Zone ───
        new QuizQuestion
        {
            question = "ما الذي يميز منطقة الاستكشاف في القديية؟",
            options = { "المباني الشاهقة", "الطبيعة والحدائق والمسارات الخضراء", "حلبات السباق", "المراكز التجارية" },
            correctIndex = 1,
            explanation = "منطقة الاستكشاف تتميز بالطبيعة والحدائق والمسارات الخضراء الجميلة."
        },
    };

    /// <summary>
    /// Returns the quiz question for a given zone index (0-3).
    /// </summary>
    public static QuizQuestion GetQuestion(int zoneIndex)
    {
        if (zoneIndex < 0 || zoneIndex >= questions.Length) return null;
        return questions[zoneIndex];
    }
}