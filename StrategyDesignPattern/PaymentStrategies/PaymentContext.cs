using Microsoft.Extensions.DependencyInjection;

namespace StrategyDesignPattern.PaymentStrategies;

public class PaymentContext
{
    private IPaymentStrategy? _paymentStrategy;
    public IPaymentStrategy? PaymentStrategy
    {
        get => _paymentStrategy;
        set
        {
            if (value is IPaymentStrategy)
                _paymentStrategy = value;
            else
                throw new ArgumentException("Invalid payment strategy");
        }
    }

    public void PayAsync(decimal amount)
    {
        _paymentStrategy?.Pay(amount);
    }

    public void SetPaymentStrategy(IPaymentStrategy paymentStrategy)
    {
        PaymentStrategy = paymentStrategy;
    }
}