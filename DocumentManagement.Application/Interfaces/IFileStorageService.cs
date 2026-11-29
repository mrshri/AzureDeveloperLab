using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentManagement.Application.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> UploadAsync(Stream file, string fileName, CancellationToken cancellationToken);
        Task<Stream> DownloadAsync(string fileName, CancellationToken cancellationToken);

        Task DeleteAsync(string fileName, CancellationToken cancellationToken);
    }
}
