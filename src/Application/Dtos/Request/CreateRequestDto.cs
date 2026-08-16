using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RequestApproval.Application.Dtos.Request;

public sealed record CreateRequestDto(
    string Title,
    decimal Amount,
    string? Description);
