using System;
using System.Collections.Generic;

public sealed class GuardDialogueCatalog : IGuardDialogueSource
{
    private readonly Dictionary<string, GuardLines> _lines = new Dictionary<string, GuardLines>();

    public GuardDialogueCatalog(IEnumerable<GuardLines> lines)
    {
        if (lines == null)
        {
            throw new ArgumentNullException(nameof(lines));
        }

        foreach (GuardLines entry in lines)
        {
            if (entry == null)
            {
                throw new ArgumentException("The dialogue list contains an empty entry.", nameof(lines));
            }

            if (_lines.ContainsKey(entry.GuardId))
            {
                throw new ArgumentException("Duplicate guard id '" + entry.GuardId + "'.", nameof(lines));
            }

            _lines.Add(entry.GuardId, entry);
        }
    }

    public bool TryGet(string guardId, out GuardLines lines)
    {
        if (string.IsNullOrEmpty(guardId))
        {
            lines = null;
            return false;
        }

        return _lines.TryGetValue(guardId, out lines);
    }

    public static GuardDialogueCatalog CreateDefault()
    {
        return new GuardDialogueCatalog(new List<GuardLines>
        {
            new GuardLines(
                "g_gus",
                new[] { "Sounds legit. Might even be worth my time.", "Alright, that checks out. Barely." },
                new[] { "Eh. Could be true. Could be cheap talk.", "Prove it. Preferably with cash." },
                new[] { "That story's cheaper than my shoes.", "You'd better have more than that." },
                new[] { "Last time you told me something else. I remember faces.", "Funny. Your price just changed." },
                new[] { "Now we're speaking my language.", "Hm. Everything has a price. Go on." },
                new[] { "Don't insult my intelligence.", "Save the act. I've seen better." }),

            new GuardLines(
                "g_marcus",
                new[] { "Okay. Okay. That sounds plausible.", "Fine. Just keep your hands where I can see them." },
                new[] { "Something's off. I can't tell what.", "Why are you so calm?" },
                new[] { "I don't buy it. Who sent you?", "That's exactly what a spy would say." },
                new[] { "You said something different before. I KNEW it.", "Your story keeps changing. Suspicious." },
                new[] { "Wait... you sound like you belong here.", "Hm. Plumbers do get everywhere." },
                new[] { "Stop trying to rush me!", "Don't push me. I'm watching you." }),

            new GuardLines(
                "g_dolores",
                new[] { "Sure, whatever. Sounds fine to me.", "Good. Less paperwork for me." },
                new[] { "Ugh. I guess that's possible.", "Can we speed this up?" },
                new[] { "That's a lot of effort for a bad story.", "I'm too tired for this nonsense." },
                new[] { "Didn't you say something else? Ugh, forget it.", "Pick one story. I can't keep track." },
                new[] { "Finally, someone who keeps it simple.", "Mm. Easy. I like easy." },
                new[] { "Now you're making extra work for me.", "Too complicated. My head hurts." }),

            new GuardLines(
                "g_vince",
                new[] { "A person of taste. Please, continue.", "Charming. Truly. Carry on." },
                new[] { "Hmm, I'm not entirely convinced, darling.", "Say that again, but with feeling." },
                new[] { "How unconvincing. And in my lobby!", "Your story has no style at all." },
                new[] { "Last time you said otherwise. Inconsistent AND unfashionable.", "Your story changed. How tacky." },
                new[] { "Ooh, you have an eye for quality.", "Keep talking. I'm listening. And glowing." },
                new[] { "Do NOT raise your voice near the hair.", "Rude. Absolutely rude." }),

            new GuardLines(
                "g_helga",
                new[] { "Acceptable. Proceed.", "Documentation sounds in order." },
                new[] { "Unclear. State it again, clearly.", "I will need to verify that." },
                new[] { "That does not match my orders.", "Insufficient. Try again." },
                new[] { "Your account differs from earlier. Noted.", "Inconsistent. The boss will hear of this." },
                new[] { "You are acquainted with the boss? Continue.", "Family of the boss deserves respect." },
                new[] { "Bribery will be reported.", "That is highly improper." }),

            new GuardLines(
                "g_nina",
                new[] { "Ooh, I like that. Tell me more later!", "Mm, juicy. And it sounds true." },
                new[] { "Wait, what happened next?", "Hmm, there's a gap in that story." },
                new[] { "I know a lie when I hear one, and I hear many.", "That's not how gossip works!" },
                new[] { "Wait, you told someone else something different!", "Your story changed. I have notes." },
                new[] { "Oh no, really? Go on, I'm all ears!", "That's heartbreaking. And fascinating." },
                new[] { "Boring! Give me something real.", "That's no story at all." })
        });
    }
}