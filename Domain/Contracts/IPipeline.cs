using NetWorkflow.Domain.Models;

namespace NetWorkflow.Domain.Contracts;

public interface IPipeline<T> where T : Dto
{
    string Name { get; }
    
    bool Execute(T item);
}