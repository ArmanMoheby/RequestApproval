using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestApproval.Application.Dtos.Configs;

public sealed class RequestApprovalOptions
{
    public const string SectionName = "RequestApproval";

    public decimal ManagerApprovalThreshold { get; set; }
}
