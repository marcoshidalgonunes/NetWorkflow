using NetWorkflow.Domain.Contracts;
using NetWorkflow.Domain.Models;

namespace NetWorkflow.App.Steps;

public class ValidatorStep<TDto> : IPipeline<TDto>
    where TDto : Dto
{
    public string Name => "Validator";

    public bool Execute(TDto item)
    {
        item.Status = "Validating";
        if (item is not Item itemValue
            || !string.IsNullOrEmpty(itemValue.Name))
        {
            item.Status = "Validated";
            return true;
        }
        else
        {
            item.Status = "Invalid";
            return false;
        }
    }
}