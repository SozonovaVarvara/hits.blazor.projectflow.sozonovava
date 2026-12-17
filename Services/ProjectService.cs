using ProjectFlow.Models;

namespace ProjectFlow.Services;

public sealed class ProjectService
{
    private readonly List<Project> _projects = new();
    private readonly List<Participant> _participants = new();
    public IReadOnlyList<Project> Projects => _projects.AsReadOnly();
    public IReadOnlyList<Participant> Participants => _participants.AsReadOnly();

    public ProjectService()
    {
        Participant anna = AddParticipant("Анна", true);
        Participant ivan = AddParticipant("Иван", false);
        Participant maria = AddParticipant("Мария", false);
        var project = AddProject("Разработка веб-сайта", "Создание сайта для компании", DateTime.Today.AddDays(14));
        project.AddMember(anna);
        project.AddMember(ivan);
        project.AddMember(maria);
        project.AddTask("Разработать дизайн", DateTime.Today.AddDays(2), anna).ChangeStatus(WorkStatus.Done);
        project.AddTask("Создать структуру сайта", DateTime.Today.AddDays(5), ivan).ChangeStatus(WorkStatus.Done);
        project.AddTask("Протестировать сайт", DateTime.Today.AddDays(10), maria).ChangeStatus(WorkStatus.InProgress);
        var second = AddProject("Мобильное приложение", "Планирование нового приложения", DateTime.Today.AddDays(21));
        second.AddMember(ivan);
        second.AddMember(maria);
        second.AddTask("Собрать требования", DateTime.Today.AddDays(7), ivan);
        second.AddTask("Подготовить прототип", DateTime.Today.AddDays(12), maria);
    }

    public Participant AddParticipant(string name, bool isManager)
    {
        Participant participant = isManager ? new Manager(name) : new Developer(name);
        _participants.Add(participant);
        return participant;
    }

    public Project AddProject(string name, string description, DateTime deadline)
    {
        var project = new Project(name, description, deadline);
        _projects.Add(project);
        return project;
    }
}
