using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StrategyDesignPattern;
using StrategyDesignPattern.PaymentStrategies;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddKeyedTransient<IPaymentStrategy, BlockchainPaymentStrategy>("blockchain");
builder.Services.AddKeyedTransient<IPaymentStrategy, CorporateTrausaryPaymentStrategy>("corporate");
builder.Services.AddKeyedTransient<IPaymentStrategy, P2pPaymentStrategy>("p2p");
builder.Services.AddKeyedTransient<IPaymentStrategy, SwiftPaymentStrategy>("swift");
builder.Services.AddTransient<PaymentContext>();

using var app = builder.Build();
var paymentContext = app.Services.GetRequiredService<PaymentContext>();
//var paymentContext = ServiceTool.GetService<PaymentContext>(builder.Services);

Start:
while (true)
{
    Console.WriteLine("Enter payment owner name:");
    var paymentOwnerName = Console.ReadLine();
    PaymentProcess.PaymentOwnerName = paymentOwnerName;
    System.Console.WriteLine($"Payment owner name set to: {PaymentProcess.PaymentOwnerName}");

ChangePayment:
    Console.WriteLine("Choose a payment method: blockchain, corporate, p2p, swift");
    var paymentMethod = Console.ReadLine();

    if (string.IsNullOrEmpty(paymentMethod))
    {
        Console.WriteLine("Invalid payment method");
        goto Start;
    }

    PaymentProcess.PaymentMethod = paymentMethod;
    System.Console.WriteLine($"Payment method set to: {PaymentProcess.PaymentMethod}");

    //var paymentStrategy = ServiceTool.GetKeyedService<IPaymentStrategy>(builder.Services, paymentMethod!);
    var paymentStrategy = app.Services.GetKeyedService<IPaymentStrategy>(paymentMethod!);

    paymentContext!.SetPaymentStrategy(paymentStrategy!);

Question:
    System.Console.WriteLine($"Do you want to proceed with {PaymentProcess.PaymentMethod} payment or change it? (1-yes/2-no)");
    System.Console.WriteLine("Please for 1 to proceed or 2 to change the payment method. Press 3 to exit. 4 to see the payment summary.");
Choice:
    var proceedChoice = Console.ReadLine();
    if (proceedChoice == "2")
    {
        goto ChangePayment;
    }
    if (proceedChoice == "3")
    {
        System.Console.WriteLine("Exiting the payment process.");
        break;
    }
    if (proceedChoice == "4")
    {
        DisplayPaymentSummary();
        goto Choice;
    }


    paymentContext!.PayAsync(100m);
    Console.WriteLine("Payment processed successfully. Thank you for using our service.");
    System.Console.WriteLine("Do you want to make another payment? (yes/no)");
    var anotherPayment = Console.ReadLine();
    if (anotherPayment?.ToLower() == "yes")
    {
        goto Question;
    }
    break Start;
}
void DisplayPaymentSummary()
{
    System.Console.WriteLine($"Payment owner: {PaymentProcess.PaymentOwnerName}");
    System.Console.WriteLine($"Payment method: {PaymentProcess.PaymentMethod}");
}


