using System;
using System.Threading;
using System.Threading.Tasks;

Console.WriteLine("Notifications.Worker iniciado");
Console.WriteLine("Aguardando eventos de RabbitMQ...");

// Background worker simples que fica aguardando sinais
// Implementação real de consumer será feita no próximo passo
await Task.Delay(Timeout.Infinite);

