using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using invitation_api.Configuration;
using invitation_api.Models.interfaces;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

namespace invitation_api.Services
{
    public class RabbitMQService : IMessageProducer
    {
        private readonly RabbitMqSettings _settings;


        public RabbitMQService(IOptions<RabbitMqSettings> options)
        {
            _settings = options.Value;
        }

        async public void SendMessage<T>(T message)
        {

            var factory = new ConnectionFactory()
            {
                HostName = _settings.HostName,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            var jsonString = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(jsonString);
            try
            {
                await channel.BasicPublishAsync(
                    exchange: _settings.ExchangeName,
                    routingKey: _settings.QueueName,
                    body: body
                );
                Console.WriteLine($" [x] Sent {message}");
            }
            catch (PublishException ex)
            {
                // Captura o erro se a mensagem foi rejeitada ou não pôde ser roteada
                Console.WriteLine($"❌ Falha ao publicar mensagem: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Outros erros (ex: conexão perdida)
                Console.WriteLine($"Ocorreu um erro inesperado: {ex.Message}");
            }
        }
    }
}