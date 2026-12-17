using NetWorkflow.Domain.Contracts;
using NetWorkflow.Domain.Models;

namespace NetWorkflow.App.Services;

public class ItemPipelineService<TItem>(IEnumerable<IPipeline<TItem>> steps) : IPipeline<TItem>
    where TItem : Item
{
    private readonly IReadOnlyList<IPipeline<TItem>> _steps = [.. steps];

    public string Name => "ItemPipeline";

    public bool Execute(TItem item)
    {
        bool processed = false;

        foreach (var step in _steps)
        {
            Console.WriteLine(
                $"Executing step: {step.Name} for item '{item.Name}' with status {item.Status}");

            processed = step.Execute(item);
        }

        return processed;
    }
}