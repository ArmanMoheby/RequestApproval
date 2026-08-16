using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Psm.Core.Exceptions;
using RequestApproval.Api.Extensions;

namespace RequestApproval.Api.Middlewares;

internal sealed class ExceptionHandlingMiddleware(
    ILogger<ExceptionHandlingMiddleware> logger)
    : IMiddleware, IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        switch (exception)
        {
            case DbUpdateException dbUpdateException:
                await HandleDbUpdateExceptionAsync(
                    httpContext,
                    dbUpdateException,
                    cancellationToken);

                return true;

            case BadRequestException badRequestException:
                await httpContext.WriteToResponseAsync(
                    badRequestException.Message,
                    HttpStatusCode.BadRequest,
                    badRequestException.ValidationErrors);

                return true;

            case BaseException baseException:
                await httpContext.WriteToResponseAsync(
                    baseException.Message,
                    baseException.HttpStatusCode);

                return true;

            case UnauthorizedAccessException:
                await httpContext.WriteToResponseAsync(
                    "دسترسی غیرمجاز است.",
                    HttpStatusCode.Unauthorized);

                return true;

            default:
                logger.LogError(
                    exception,
                    "Unhandled exception while calling endpoint: {RequestPath}",
                    httpContext.Request.Path);

                await httpContext.WriteToResponseAsync(
                    "خطایی در پردازش درخواست رخ داد.",
                    HttpStatusCode.InternalServerError);

                return true;
        }
    }

    public async Task InvokeAsync(
        HttpContext context,
        RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            await TryHandleAsync(
                context,
                exception,
                context.RequestAborted);
        }
    }

    private async Task HandleDbUpdateExceptionAsync(
        HttpContext httpContext,
        DbUpdateException exception,
        CancellationToken cancellationToken)
    {
        var sqlException = FindSqlException(exception);

        if (sqlException is null)
        {
            logger.LogError(
                exception,
                "Database update failed.");

            await httpContext.WriteToResponseAsync(
                "خطا در ذخیره اطلاعات در دیتابیس.",
                HttpStatusCode.Conflict);

            return;
        }

        var message = sqlException.Number switch
        {
            547 =>
                "مقدار وارد شده با کلید خارجی مطابقت ندارد (Foreign Key Violation).",

            2627 =>
                "رکورد تکراری است (Unique Constraint Violation).",

            2601 =>
                "رکورد تکراری است (Duplicate Key Violation).",

            1205 =>
                "عملیات به علت Deadlock در دیتابیس متوقف شد.",

            18456 =>
                "احراز هویت دیتابیس ناموفق بود.",

            4060 =>
                "امکان اتصال به دیتابیس مشخص شده وجود ندارد.",

            8152 =>
                "طول داده وارد شده بیشتر از ظرفیت ستون دیتابیس است.",

            2628 =>
                "طول یکی از داده‌های وارد شده بیشتر از ظرفیت ستون دیتابیس است.",

            _ =>
                "خطا در ذخیره اطلاعات در دیتابیس."
        };

        logger.LogError(
            exception,
            "SQL Server error. Number: {SqlErrorNumber}",
            sqlException.Number);

        await httpContext.WriteToResponseAsync(
            message,
            HttpStatusCode.Conflict);
    }

    private static SqlException? FindSqlException(
        Exception exception)
    {
        while (exception is not null)
        {
            if (exception is SqlException sqlException)
                return sqlException;

            exception = exception.InnerException!;
        }

        return null;
    }
}