using DocumentManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentManagement.Application.Interfaces
{
    public interface IQueueStorageService
    {
        Task SendAsync<T>(T message, CancellationToken cancellationToken);

        Task<QueueMessageDto?> ReceiveAsync(CancellationToken cancellationToken);

        Task DeleteAsync(
            string messageId,
            string popReceipt,
            CancellationToken cancellationToken);
    }
}
