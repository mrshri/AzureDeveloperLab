using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentManagement.Infrastructure.Configuration
{
    public sealed class AzureStorageOptions
    {
        public const string SectionName = "AzureStorage";

        public string ConnectionString { get; set; } = string.Empty;

        public string ContainerName { get; set; } = "documents";
    }
}
