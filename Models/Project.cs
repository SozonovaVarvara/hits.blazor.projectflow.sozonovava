namespace ProjectFlow.Models;

public sealed class Project : IReportable
{
    private readonly List<ProjectTask> _tasks = new();
    private readonly List<Participant> _members = new();

    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public string Description { get; }
    public DateTime Deadline { get; }
    public IReadOnlyList<ProjectTask> Tasks => _tasks.AsReadOnly();
    public IReadOnlyList<Participant> Members => _members.AsReadOnly();
    public int CompletedCount => _tasks.Count(t => t.Status == WorkStatus.Done);
    public int InProgressCount => _tasks.Count(t => t.Status == WorkStatus.InProgress);
    public int OverdueCount => _tasks.Count(t => t.IsOverdue);
    public int Progress => _tasks.Count == 0 ? 0 : (int)Math.Round(100.0 * CompletedCount / _tasks.Count);

    public Project(string name, string description, DateTime deadline)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Введите название проекта.");
        Name = name.Trim();
        Description = description.Trim();
        Deadline = deadline.Date;
    }

    public void AddMember(Participant member)
    {
        if (!_members.Any(m => m.Id == member.Id)) _members.Add(member);
    }

    // Композиция: проект создаёт задачу и хранит её внутри себя.
    public ProjectTask AddTask(string title, DateTime deadline, Participant assignee)
    {
        if (!_members.Any(m => m.Id == assignee.Id))
            throw new ArgumentException("Исполнитель должен быть участником проекта.");
        if (deadline.Date > Deadline)
            throw new ArgumentException("Срок задачи не может быть позже срока проекта.");
        var task = new ProjectTask(title, deadline, assignee);
        _tasks.Add(task);
        return task;
    }

    public void ReassignTask(ProjectTask task, Guid memberId)
    {
        if (!_tasks.Contains(task)) throw new ArgumentException("Задача не найдена.");
        var member = _members.FirstOrDefault(m => m.Id == memberId)
            ?? throw new ArgumentException("Участник не найден.");
        task.AssignTo(member);
    }

    public string GenerateReport() =>
        $"Проект: {Name}\nСрок: {Deadline:dd.MM.yyyy}\n" +
        $"Участников: {_members.Count}\nВсего задач: {_tasks.Count}\n" +
        $"Запланировано: {_tasks.Count - CompletedCount - InProgressCount}\n" +
        $"В работе: {InProgressCount}\nВыполнено: {CompletedCount}\n" +
        $"Просрочено: {OverdueCount}\nПрогресс: {Progress}%\n" +
        string.Join("\n", _members.Select(m => $"{m.GetInfo()} Задач: {_tasks.Count(t => t.Assignee.Id == m.Id)}."));
}
