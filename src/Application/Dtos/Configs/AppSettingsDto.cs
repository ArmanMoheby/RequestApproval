using Psm.Packages.KafkaConsumer.Dto;
using Psm.Packages.KafkaProducer.Dtos;

namespace RequestApproval.Application.Dtos.Configs;

public sealed record AppSettingsDto
{
 
    public required string ConnectionString { get; set; }
    public JwtSettings Jwt { get; set; } = new();

}