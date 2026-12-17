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
        bool processed = true;
        int index = 0;

        bool ExecuteStep(IPipeline<TItem> step)
        {
            return step.Execute(item);
        }

        while (index < _steps.Count && (processed = ExecuteStep(_steps[index++])))
        {
            Console.WriteLine(
                $"Executed step '{_steps[index - 1].Name}' for item '{item.Name}' with status {item.Status}");
        }

        return processed;
    }
}