namespace StrategyDesignPattern.PaymentStrategies;

public interface IPaymentStrategy
{
    void Pay(decimal amount);
}