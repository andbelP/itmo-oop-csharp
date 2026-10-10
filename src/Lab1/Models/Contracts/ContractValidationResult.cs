namespace Itmo.ObjectOrientedProgramming.Lab1.Models.Contracts;

public record ContractValidationResult
{
    private ContractValidationResult() { }

    public record ResultSuccess() : ContractValidationResult;

    public record ResultFailure(string Message) : ContractValidationResult;
}