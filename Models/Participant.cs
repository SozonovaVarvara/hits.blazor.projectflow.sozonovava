namespace ProjectFlow.Models;

// Абстракция и инкапсуляция: общий класс для участников.
public abstract class Participant
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; private set; }
    public abstract string Role { get; }

    protected Participant(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Введите имя участника.");
        Name = name.Trim();
    }

    // Полиморфизм: наследники реализуют этот метод по-разному.
    public abstract string GetInfo();
}

public sealed class Manager : Participant
{
    public Manager(string name) : base(name) { }
    public override string Role => "Менеджер";
    public override string GetInfo() => $"{Name} - {Role}, планирует работу команды.";
}

public sealed class Developer : Participant
{
    public Developer(string name) : base(name) { }
    public override string Role => "Разработчик";
    public override string GetInfo() => $"{Name} - {Role}, выполняет задачи проекта.";
}
