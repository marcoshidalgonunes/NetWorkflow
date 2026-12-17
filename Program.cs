using NetWorkflow.App.Services;
using NetWorkflow.App.Steps;
using NetWorkflow.Domain.Contracts;
using NetWorkflow.Domain.Models;

IEnumerable<IPipeline<Item>> steps =
[
    new ValidatorStep<Item>(),
    new RecorderStep<Item>()
];

var pipeline = new ItemPipelineService<Item>(steps);

var item = new Item { Name = "Sample Item", Status = "New" };
pipeline.Execute(item);

Console.WriteLine($"Item '{item.Name}' processed with status '{item.Status}'");
