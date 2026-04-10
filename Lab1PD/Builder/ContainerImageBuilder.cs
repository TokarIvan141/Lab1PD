namespace Lab1PD.Builder;

public class ContainerImageBuilder
{
    private readonly ContainerImage _container = new();

    public ContainerImageBuilder SetBaseOs(string os)
    {
        _container.BaseOs = os;
        return this;
    }

    public ContainerImageBuilder SetEntryPoint(string command)
    {
        _container.EntryPoint = command;
        return this;
    }

    public ContainerImageBuilder ExposePort(string port)
    {
        _container.ExposedPorts.Add(port);
        return this;
    }

    public ContainerImageBuilder AddEnvironmentVariable(string key, string value)
    {
        _container.EnvironmentVariables[key] = value;
        return this;
    }

    public ContainerImage Build()
    {
        if (string.IsNullOrEmpty(_container.BaseOs))
        {
            throw new InvalidOperationException("Base OS is required to build a container image.");
        }
        return _container;
    }
}
