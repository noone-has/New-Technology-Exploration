using UnityEngine;

public static class Score
{
    private static int _score;
    public static int ScoreValue => _score;

    /// <summary>
    /// Adjust the score value
    /// </summary>
    /// <param name="delta"></param>
    /// <returns>The new score.</returns>
    public static int AdjustScoreValue(int delta)
    {
        _score += delta;

        return _score;
    }
}
