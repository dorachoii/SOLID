// DIP(Dependency Inversion Principle)
// High-level moduls should not depend on low-level modules.
// Both sould depend on abstractions.

// Use Git(abstract version control system)
// don't depend on specific details of how Git works internally.


interface IVersionControl
{
    void Commit(String message);
    void Push();
    void Pull();
}

class GitVersionControl: IVersionControl
{
    // public 필수
    public void Commit(String message)
    {
        Console.WriteLine($"Committing changes to Git with message: {message}");
    }

    public void Push()
    {
        Console.WriteLine("Pushing changes to remote Git repository.");
    }

    public void Pull()
    {
        Console.WriteLine("Pulling changes from remote Git repository");
    }
}

class DevelopmentTeam
{
    private IVersionControl versionControl;

    public DevelopmentTeam(IVersionControl vc)
    {
        versionControl = vc;
    }

    public void makeCommit(String message)
    {
        versionControl.Commit(message);
    }

    public void performPush()
    {
        versionControl.Push();
    }

    public void performPull()
    {
        versionControl.Pull();
    }
}