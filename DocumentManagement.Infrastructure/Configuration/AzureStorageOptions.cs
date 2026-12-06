using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentManagement.Infrastructure.Configuration
{
    public enum StorageAuthenticationMode
    {
        ConnectionString,
        ManagedIdentity
    }

    public sealed class AzureStorageOptions
    {
        public const string SectionName = "AzureStorage";
        public StorageAuthenticationMode AuthenticationMode { get; set; } = StorageAuthenticationMode.ConnectionString;

        public string ConnectionString { get; set; } = string.Empty;

        public string ServiceUri { get; set; } = string.Empty;

        public string ContainerName { get; set; } = "documents";
    }
}
