using NetWorkflow.Domain.Contracts;
using NetWorkflow.Domain.Models;

namespace NetWorkflow.App.Steps;

public class RecorderStep<TDto> : IPipeline<TDto>
    where TDto : Dto
{
    public string Name => "Recorder";

    public bool Execute(TDto item)
    {
        item.Status = "Recording";
        // Implement recording logic here
        item.Status = "Recorded";
        return true;
    }
}