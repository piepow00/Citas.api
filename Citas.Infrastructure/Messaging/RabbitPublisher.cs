using System.Text;
using RabbitMQ.Client;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System;


namespace Citas.Infrastructure.Messaging
{
    public class RabbitPublisher
    {
        private readonly string _hostName = "127.0.0.1";
        private readonly int _port = 5672;
        private readonly string _userName = "admin";
        private readonly string _password = "admin";
        private readonly string _queueName = "cita_finalizada";

        public void PublicarCitaFinalizada(object mensaje)
        {
            var factory = new ConnectionFactory()
            {
                HostName = _hostName,
                Port = _port,
                UserName = _userName,
                Password = _password,
                VirtualHost = "/",
                RequestedHeartbeat = TimeSpan.FromSeconds(30),
                AutomaticRecoveryEnabled = true
            };

            using (var connection = factory.CreateConnection())
            using (var channel = connection.CreateModel())
            {
                channel.QueueDeclare(
                   queue: _queueName,
                   durable: false,
                   exclusive: false,
                   autoDelete: false,
                   arguments: null);

                var json = JsonConvert.SerializeObject(mensaje);
                var body = Encoding.UTF8.GetBytes(json);

                channel.BasicPublish(
                    exchange: string.Empty,
                    routingKey: _queueName,
                    basicProperties: null,
                    body: body);
            }
        }
    }
}
