using NetWorkflow.Domain.Contracts;

namespace NetWorkflow.Domain.Models;

public class Item : Dto
{
    public required string Name { get; set; }
}