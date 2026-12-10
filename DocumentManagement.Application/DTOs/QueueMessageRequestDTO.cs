using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentManagement.Application.DTOs
{
    public sealed class QueueMessageRequestDTO
    {
        public string EventType { get; set; } = string.Empty;

        public string DocumentId { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public DateTime UploadedAt { get; set; }
    }
}
