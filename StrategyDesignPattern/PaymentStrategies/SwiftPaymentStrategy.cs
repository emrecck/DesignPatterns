using System;

namespace StrategyDesignPattern.PaymentStrategies;

public class SwiftPaymentStrategy : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        /// SWIFT ödemeleri genellikle bankalar arası uluslararası transferler için kullanılır.
        /// Sabit 10 birim işlem ücreti ve tutar üzerinden %0.5 dönüşüm maliyeti alır.
        /// Teslimat süresi genellikle 1-3 iş günü arasındadır.
        System.Console.WriteLine($"Processing SWIFT payment of {amount} units.");
    }
}
