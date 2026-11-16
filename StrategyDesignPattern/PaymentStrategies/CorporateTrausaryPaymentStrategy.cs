using System;

namespace StrategyDesignPattern.PaymentStrategies;

public class CorporateTrausaryPaymentStrategy : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        ///Yüksek hacimli şirket transferleri için optimize edilmiştir. Teslimat süresi sabit 12 saattir.
        /// Kritik Kural: Küçük işlemlerin bu hattı meşgul etmesini önlemek için, eğer tutar 50.000 birimin altındaysa sabit 100 birim minimum işlem cezası keser. Tutar 50.000 birim ve üzerindeyse yüzdelik komisyonu sıfırlar, sadece sabit 15 birim operasyon bedeli alır.

        System.Console.WriteLine($"Processing 'Corporate Treasury' Payment of {amount} units.");
    }
}
