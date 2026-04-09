using Darts.Domain.Rules;

namespace Darts.Web.Services;

public static class CheckoutSuggestionCalculator
{
    public sealed record CheckoutSuggestion(string[] Darts);

    // Priority order: highest-scoring triples first, then bull, then singles, then outer bull, then doubles.
    // This naturally mirrors how a professional player thinks (T20 first, etc.).
    private static readonly (string Label, int Value)[] s_options =
    [
        ("T20", 60), ("T19", 57), ("T18", 54), ("T17", 51), ("T16", 48),
        ("T15", 45), ("T14", 42), ("T13", 39), ("T12", 36), ("T11", 33),
        ("T10", 30), ("T9",  27), ("T8",  24), ("T7",  21), ("T6",  18),
        ("T5",  15), ("T4",  12), ("T3",   9), ("T2",   6), ("T1",   3),
        ("Bull", 50),
        ("20", 20), ("19", 19), ("18", 18), ("17", 17), ("16", 16),
        ("15", 15), ("14", 14), ("13", 13), ("12", 12), ("11", 11),
        ("10", 10), ("9",   9), ("8",   8), ("7",   7), ("6",   6),
        ("5",   5), ("4",   4), ("3",   3), ("2",   2), ("1",   1),
        ("25", 25),
        ("D20", 40), ("D19", 38), ("D18", 36), ("D17", 34), ("D16", 32),
        ("D15", 30), ("D14", 28), ("D13", 26), ("D12", 24), ("D11", 22),
        ("D10", 20), ("D9",  18), ("D8",  16), ("D7",  14), ("D6",  12),
        ("D5",  10), ("D4",   8), ("D3",   6), ("D2",   4), ("D1",   2),
    ];

    /// <summary>
    /// Returns the preferred checkout suggestion for the given remaining score,
    /// number of darts left in the current turn, and out rule.
    /// Returns null when no checkout is possible within the given constraints.
    /// </summary>
    public static CheckoutSuggestion? GetSuggestion(int remainingScore, int dartsLeft, OutRule outRule)
    {
        if (remainingScore <= 0 || dartsLeft <= 0) return null;

        string[]? darts = outRule == OutRule.DoubleOut
            ? SolveDoubleOut(remainingScore, dartsLeft)
            : SolveStraightOut(remainingScore, dartsLeft);

        return darts is null ? null : new CheckoutSuggestion(darts);
    }

    // --- DoubleOut ---

    private static string[]? SolveDoubleOut(int score, int dartsLeft)
    {
        // Maximum checkout with DoubleOut is T20+T20+Bull = 170.
        // Score of 1 is impossible (no D0.5 exists).
        if (score > 170 || score == 1) return null;

        // 1-dart
        string[]? f = DoubleFinish(score);
        if (f is not null) return f;

        // 2-dart
        if (dartsLeft >= 2)
        {
            foreach (var (label, value) in s_options)
            {
                int rem = score - value;
                if (rem < 2) continue;
                f = DoubleFinish(rem);
                if (f is not null) return [label, .. f];
            }
        }

        // 3-dart
        if (dartsLeft >= 3)
        {
            foreach (var (label1, value1) in s_options)
            {
                int rem1 = score - value1;
                // After first dart, at most 2 darts remain.
                // Max 2-dart DoubleOut checkout is T20 (60) + Bull (50) = 110.
                if (rem1 < 2 || rem1 > 110) continue;
                foreach (var (label2, value2) in s_options)
                {
                    int rem2 = rem1 - value2;
                    if (rem2 < 2) continue;
                    f = DoubleFinish(rem2);
                    if (f is not null) return [label1, label2, .. f];
                }
            }
        }

        return null;
    }

    // A finishing dart for DoubleOut must be a double (D1–D20 or Bull/D25).
    private static string[]? DoubleFinish(int score)
    {
        if (score == 50) return ["Bull"];
        if (score is >= 2 and <= 40 && score % 2 == 0) return [$"D{score / 2}"];
        return null;
    }

    // --- StraightOut ---

    private static string[]? SolveStraightOut(int score, int dartsLeft)
    {
        // Max per dart is 60 (T20).
        if (score > 60 * dartsLeft) return null;

        // 1-dart
        string[]? f = AnyFinish(score);
        if (f is not null) return f;

        // 2-dart
        if (dartsLeft >= 2)
        {
            foreach (var (label, value) in s_options)
            {
                int rem = score - value;
                if (rem < 1) continue;
                f = AnyFinish(rem);
                if (f is not null) return [label, .. f];
            }
        }

        // 3-dart
        if (dartsLeft >= 3)
        {
            foreach (var (label1, value1) in s_options)
            {
                int rem1 = score - value1;
                if (rem1 < 1 || rem1 > 120) continue;
                foreach (var (label2, value2) in s_options)
                {
                    int rem2 = rem1 - value2;
                    if (rem2 < 1) continue;
                    f = AnyFinish(rem2);
                    if (f is not null) return [label1, label2, .. f];
                }
            }
        }

        return null;
    }

    // Any single-dart score is a valid StraightOut finish.
    private static string[]? AnyFinish(int score)
    {
        foreach (var (label, value) in s_options)
        {
            if (value == score) return [label];
        }
        return null;
    }
}
