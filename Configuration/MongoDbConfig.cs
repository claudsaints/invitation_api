using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace invitation_api.Configuration
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = null!;
        public string DatabaseName { get; set; } = null!;
    }
}