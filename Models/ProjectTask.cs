namespace ProjectFlow.Models;

public enum WorkStatus { Planned, InProgress, Done }

public sealed class ProjectTask
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Title { get; }
    public DateTime Deadline { get; }
    public Participant Assignee { get; private set; }
    public WorkStatus Status { get; private set; } = WorkStatus.Planned;

    public ProjectTask(string title, DateTime deadline, Participant assignee)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Введите название задачи.");
        Title = title.Trim();
        Deadline = deadline.Date;
        Assignee = assignee ?? throw new ArgumentNullException(nameof(assignee));
    }

    public void ChangeStatus(WorkStatus status)
    {
        if (!Enum.IsDefined(status)) throw new ArgumentException("Некорректный статус.");
        Status = status;
    }

    public void AssignTo(Participant participant) => Assignee = participant;
    public bool IsOverdue => Status != WorkStatus.Done && Deadline < DateTime.Today;
}
