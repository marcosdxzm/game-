using System;

public sealed class MoneyChangedEvent
{
    public MoneyChangedEvent(int amount, int balance)
    {
        Amount = amount;
        Balance = balance;
    }

    public int Amount { get; }
    public int Balance { get; }
}

public sealed class EconomyManager
{
    private readonly EventBus eventBus;

    public EconomyManager(EventBus eventBus, int startingCash = 1000)
    {
        this.eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        Cash = startingCash;
    }

    public int Cash { get; private set; }

    public void AddMoney(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Cash += amount;
        eventBus.Publish(new MoneyChangedEvent(amount, Cash));
    }

    public bool Spend(int amount)
    {
        if (amount <= 0 || Cash < amount)
        {
            return false;
        }

        Cash -= amount;
        eventBus.Publish(new MoneyChangedEvent(-amount, Cash));
        return true;
    }
}
