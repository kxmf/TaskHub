using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Api.Binders;

public class FromRouteTaskIdBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var idPartValues = bindingContext.ValueProvider.GetValue("id");

        if (idPartValues == ValueProviderResult.None || string.IsNullOrWhiteSpace(idPartValues.FirstValue))
        {
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Идентификатор задачи не задан");
            bindingContext.Result = ModelBindingResult.Failed();

            return Task.CompletedTask;
        }

        var id = idPartValues.FirstValue;

        if (!Guid.TryParse(id, out var parsedGuid))
        {
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Идентификатор задачи имеет некорректный формат");
            bindingContext.Result = ModelBindingResult.Failed();

            return Task.CompletedTask;
        }

        bindingContext.Result = ModelBindingResult.Success(parsedGuid);
        return Task.CompletedTask;
    }
}