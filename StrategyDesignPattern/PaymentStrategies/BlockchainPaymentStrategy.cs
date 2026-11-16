using System;

namespace StrategyDesignPattern.PaymentStrategies;

public class BlockchainPaymentStrategy : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        ///arayı arka planda dijital varlığa çevirip hedef ülkede anında yerel paraya bozar. Sabit 2 birim ağ (gas) ücreti ve tutar üzerinden %0.2 dönüşüm maliyeti alır.
        /// 7/24 kesintisiz çalıştığı için hafta sonu gecikmesi yoktur, teslimat süresi her zaman 1 saattir.
        /// Kritik Kural: Eğer gönderici Standart üyelik tipindeyse ekstra 5 birim güvenlik/işlem bedeli ekler; Premium ve Kurumsal üyelerden bu bedeli almaz.
        /// 
        System.Console.WriteLine($"Processing blockchain payment of {amount} units.");
    }
}
