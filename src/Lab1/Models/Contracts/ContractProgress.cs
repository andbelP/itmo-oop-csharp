namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public readonly record struct ContractProgress
{
    public decimal ElapsedTime { get; }

    public decimal ExtractedVolume { get; }

    public ContractProgress(decimal elapsedTime, decimal extractedVolume)
    {
        if (elapsedTime < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(elapsedTime), "Elapsed time cannot be negative.");
        }

        if (extractedVolume < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(extractedVolume), "Extracted volume cannot be negative.");
        }

        ElapsedTime = elapsedTime;
        ExtractedVolume = extractedVolume;
    }
}
