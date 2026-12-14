using System;
using System.Collections.Generic;

namespace SendEmailApi.Models;

public partial class Email
{
    public Guid Id { get; set; }

    public string? ToMail { get; set; }

    public string? Subject { get; set; }

    public string? Body { get; set; }

    public DateTime? RegTime { get; set; }
}
