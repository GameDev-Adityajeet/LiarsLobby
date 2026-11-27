using System;
using System.Collections.Generic;

public static class GateMemoryDescriber
{
    public static string Describe(GateSession gate)
    {
        if (gate == null)
        {
            throw new ArgumentNullException(nameof(gate));
        }

        string name = gate.Guard.DisplayName;
        int count = gate.Attempts.Count;

        if (count == 0)
        {
            return name + ": you never said a word.";
        }

        List<string> claims = new List<string>();
        string firstId = gate.Attempts[0].Claim.Id;
        bool allSame = true;

        foreach (GateAttemptRecord attempt in gate.Attempts)
        {
            claims.Add(attempt.Claim.DisplayName.ToLowerInvariant());

            if (attempt.Claim.Id != firstId)
            {
                allSame = false;
            }
        }

        if (count == 1)
        {
            return name + ": you said " + claims[0] + ".";
        }

        if (allSame)
        {
            string times = count == 2 ? "twice" : count + " times";
            return name + ": you said " + claims[0] + " " + times + ".";
        }

        return name + ": you said " + string.Join(", then ", claims) + ".";
    }
}