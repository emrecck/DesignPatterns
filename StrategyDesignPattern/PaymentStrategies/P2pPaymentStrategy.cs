using System;

namespace StrategyDesignPattern.PaymentStrategies;

public class P2pPaymentStrategy : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        ///Parayı sınır ötesine geçirmek yerine hedef ülkedeki yerel havuz hesaplarından ödeme yapar. Komisyon oranı sadece %0.4'tür ve teslimat süresi 4 saattir.
        /// Kritik Kural: Havuz likiditesini korumak amacıyla, eğer transfer tutarı 10.000 birimin üzerindeyse, 10.000 birimi aşan kısım için ekstra %1 likidite primi keser. (Hafta sonundan etkilenmez).

        System.Console.WriteLine($"Processing 'P2P Payment' of {amount} units.");
    }
}
