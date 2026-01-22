namespace DotnetSingletonScoped;

public class CustomService : ICustomService
{
    private readonly Guid _operationId = Guid.NewGuid();

    public Guid GetOperationID()
    {
        return _operationId;
    }
}
