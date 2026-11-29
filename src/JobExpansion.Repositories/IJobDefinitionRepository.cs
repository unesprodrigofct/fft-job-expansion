using JobExpansion.Domain;

namespace JobExpansion.Repositories;

public interface IJobDefinitionRepository
{
    IReadOnlyList<JobDefinition> Load();
}
