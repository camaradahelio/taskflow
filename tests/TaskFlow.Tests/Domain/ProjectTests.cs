using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Tests.Domain;

public class ProjectTests
{
    [Fact]
    public void Project_Create_ShouldSetDefaultStatusToActive()
    {
        // Arrange & Act
        var project = new Project("Projeto Teste", "Descrição", DateTime.UtcNow);

        // Assert
        project.Status.Should().Be(ProjectStatus.Active);
    }

    [Fact]
    public void Project_Create_ShouldGenerateUuidAutomatically()
    {
        // Arrange & Act
        var project = new Project("Projeto Teste", null, DateTime.UtcNow);

        // Assert
        project.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void Project_Update_ToArchivedStatus_ShouldSucceed()
    {
        // Arrange
        var project = new Project("Projeto Teste", null, DateTime.UtcNow);

        // Act — arquivamento via Update() (método unificado de atualização)
        var result = project.Update(project.Name, project.Description, ProjectStatus.Archived);

        // Assert
        result.IsSuccess.Should().BeTrue();
        project.Status.Should().Be(ProjectStatus.Archived);
    }
}
