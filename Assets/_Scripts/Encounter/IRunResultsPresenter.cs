using System;

public interface IRunResultsPresenter
{
    void Show(RunRecap recap, Action onRunAgain);
    void Hide();
}