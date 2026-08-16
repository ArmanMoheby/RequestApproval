using RequestApproval.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestApproval.Application.Dtos.Request;

public sealed record RequestDto(
    long Id,
    string Title,
    decimal Amount,
    string? Description,
    RequestStatus Status,
    RequestAssignedRole AssignedRole,
    DateTime CreatedOn,
    string Createdby);
