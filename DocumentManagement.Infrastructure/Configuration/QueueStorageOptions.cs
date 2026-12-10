using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentManagement.Infrastructure.Configuration
{
    public sealed class QueueStorageOptions
    {
        public const string SectionName = "QueueStorage";
        public string QueueName { get; set; } = "document-events";
    }
}
