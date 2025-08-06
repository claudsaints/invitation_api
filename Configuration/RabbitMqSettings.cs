using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace invitation_api.Configuration
{
    public class RabbitMqSettings
    {

        public string? HostName { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }

        public string? ExchangeName { get; set; }
        public string? QueueName { get; set; }
    }
}