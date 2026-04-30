using System.Globalization;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using IdentityFold.Application.Common.Interfaces;
using IdentityFold.Application.Common.Models;
using IdentityFold.Domain.Entities;
using MediatR;

namespace IdentityFold.Application.Features.Users;

public static class BatchImportUsers
{
    public record Command(
        Stream FileStream,
        string FileName
    ) : IRequest<Result<ImportResult>>;

    public record ImportResult(
        int TotalRows,
        int SuccessCount,
        int FailureCount,
        List<string> Errors
    );

    public class Handler : IRequestHandler<Command, Result<ImportResult>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public Handler(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<Result<ImportResult>> Handle(Command request, CancellationToken ct)
        {
            var errors = new List<string>();
            var successCount = 0;
            var totalRows = 0;

            try
            {
                using var reader = new StreamReader(request.FileStream, Encoding.UTF8);
                using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    MissingFieldFound = null
                });

                var records = csv.GetRecords<UserImportRecord>().ToList();
                totalRows = records.Count;

                foreach (var record in records)
                {
                    try
                    {
                        // Validate
                        if (string.IsNullOrWhiteSpace(record.Email))
                        {
                            errors.Add($"行 {totalRows - records.Count + 1}: 邮箱不能为空");
                            continue;
                        }

                        if (await _userRepository.ExistsByEmailAsync(record.Email, ct))
                        {
                            errors.Add($"行 {totalRows - records.Count + 1}: 邮箱 {record.Email} 已存在");
                            continue;
                        }

                        // Create user
                        var user = User.Create(
                            record.Username ?? record.Email.Split('@')[0],
                            record.Email,
                            record.Phone
                        );

                        // Set default password if provided
                        if (!string.IsNullOrWhiteSpace(record.Password))
                        {
                            var hashedPassword = _passwordHasher.HashPassword(record.Password);
                            user.SetPassword(hashedPassword);
                        }

                        await _userRepository.InsertAsync(user, ct);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"行 {totalRows - records.Count + 1}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                return Result<ImportResult>.Fail($"文件解析失败: {ex.Message}");
            }

            return Result<ImportResult>.Ok(new ImportResult(
                totalRows,
                successCount,
                errors.Count,
                errors
            ));
        }
    }

    public class UserImportRecord
    {
        public string? Username { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Password { get; set; }
    }
}
