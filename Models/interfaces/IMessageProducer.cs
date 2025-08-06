using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace invitation_api.Models.interfaces
{
    public interface IMessageProducer
    {
            void SendMessage<T>(T message);
    }
}