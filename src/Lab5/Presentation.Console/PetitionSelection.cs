using Core.Scenarios;
using Mediator;
using Spectre.Console;
using GetPendingPetitionsQuery = Core.Scenarios.GetPendingPetitionsQuery;

namespace Presentation.Console;

public sealed class PetitionSelection(ISender sender, IAnsiConsole console)
{
    public async Task<IReadOnlyList<PendingPetition>> ShowAsync()
    {
        IReadOnlyList<PendingPetition> petitions = await sender.Send(new GetPendingPetitionsQuery());
        if (petitions.Count == 0)
        {
            console.WriteLine("Ожидающих петиций нет");
            return petitions;
        }

        Table table = new Table().AddColumn("Номер").AddColumn("Автор").AddColumn("Тема");
        for (int i = 0; i < petitions.Count; i++)
        {
            table.AddRow(
                new Text((i + 1).ToString()),
                new Text(petitions[i].AuthorCallSign),
                new Text(petitions[i].Topic));
        }

        console.Write(table);
        return petitions;
    }

    public async Task<Guid?> SelectAsync()
    {
        IReadOnlyList<PendingPetition> petitions = await ShowAsync();
        if (petitions.Count == 0)
            return null;

        int number = console.Prompt(new TextPrompt<int>("Номер петиции:")
            .ValidationErrorMessage("Введите число")
            .Validate(value => value >= 1 && value <= petitions.Count
                ? ValidationResult.Success()
                : ValidationResult.Error("Нет петиции с таким номером")));

        return petitions[number - 1].Id;
    }
}
